using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace webassign1
{
    public partial class TakeCompetition : System.Web.UI.Page
    {
        private string connStr = ConfigurationManager.ConnectionStrings["ConnectionString"].ConnectionString;
        private string currentUserID;
        private string currentUsername;
        private int currentCompetitionID;
        

        protected void Page_Load(object sender, EventArgs e)
        {
            if (!User.Identity.IsAuthenticated) { Response.Redirect("~/Login.aspx"); return; }
            currentUsername = User.Identity.Name;
            currentUserID = GetUserIDString(currentUsername);
            if (GetStudentTypeFromDatabase(currentUsername)?.ToLower() != "secondary") { Response.Redirect("~/AccessDenied.aspx"); return; }

            // SET IDs ON EVERY PAGE LOAD 
            if (!int.TryParse(Request.QueryString["CompID"], out currentCompetitionID))
            {
                ShowError("Invalid Competition ID.");
                return;
            }

         

            SetNavMenuVisibility(false);
            if (!IsPostBack)
            {
                // --- 4. VALIDATE AND START QUIZ (Only on first load) ---
                string validationError = ValidateCompetitionAndStart();
                if (validationError != null)
                {
                    ShowError(validationError);
                }
            }
        }

        // --- *** NEW HELPER METHOD *** ---
        // This gets the linked Quiz ID from the Competition ID
        private int GetAssignmentIDFromCompetition(int compID)
        {
            string query = "SELECT CompetitionID FROM Competitions WHERE CompetitionID = @CompID";
            using (SqlConnection conn = new SqlConnection(connStr))
            using (SqlCommand cmd = new SqlCommand(query, conn))
            {
                cmd.Parameters.AddWithValue("@CompID", compID);
                conn.Open();
                object result = cmd.ExecuteScalar();
                if (result != null && result != DBNull.Value)
                {
                    return Convert.ToInt32(result);
                }
            }
            return 0; // Not found
        }

        private string ValidateCompetitionAndStart()
        {
            string query = "SELECT Title, StartDate, EndDate, DurationMinutes FROM Competitions WHERE CompetitionID = @CompID";
            DateTime startDate, endDate;
            int durationMinutes;

            using (SqlConnection conn = new SqlConnection(connStr))
            using (SqlCommand cmd = new SqlCommand(query, conn))
            {
                cmd.Parameters.AddWithValue("@CompID", currentCompetitionID);
                conn.Open();
                SqlDataReader reader = cmd.ExecuteReader();
                if (!reader.Read()) { return "This competition does not exist."; }

                lblCompetitionTitle.Text = reader["Title"].ToString();
                startDate = (DateTime)reader["StartDate"];
                endDate = (DateTime)reader["EndDate"];
                durationMinutes = (int)reader["DurationMinutes"];
                reader.Close();
            }

            if (DateTime.Now < startDate) { return $"This competition has not started yet. It begins on {startDate:g}."; }
            if (DateTime.Now > endDate) { return "This competition has already ended."; }

            (bool hasTaken, decimal score) = CheckIfAlreadyTaken();
            if (hasTaken) { return $"You have already completed this challenge. Your score was: <strong>{score:F0}%</strong>"; }

            StartTimer(durationMinutes);
            LoadCompetitionQuestions(); 
            pnlQuiz.Visible = true;
            return null;
        }

        private (bool, decimal) CheckIfAlreadyTaken()
        {
            // (Unchanged - This is correct)
            string query = "SELECT Score FROM CompetitionResults WHERE CompetitionID = @CompID AND UserID = @UserID";
            using (SqlConnection conn = new SqlConnection(connStr))
            using (SqlCommand cmd = new SqlCommand(query, conn))
            {
                cmd.Parameters.AddWithValue("@CompID", currentCompetitionID);
                cmd.Parameters.AddWithValue("@UserID", currentUserID);
                conn.Open();
                object result = cmd.ExecuteScalar();
                if (result != null) { return (true, Convert.ToDecimal(result)); }
            }
            return (false, 0);
        }

        private void StartTimer(int durationMinutes)
        {
            // (Unchanged - This is correct)
            DateTime endTime = DateTime.Now.AddMinutes(durationMinutes);
            Session["CompEndTime"] = endTime;
            string isoEndTime = endTime.ToString("o");
            Page.ClientScript.RegisterStartupScript(this.GetType(), "StartTimer", $"startCountdown('{isoEndTime}');", true);
        }

        private void ShowError(string message)
        {
            pnlQuiz.Visible = false;
            btnSubmitQuiz.Visible = false;
            litMessage.Text = $"<div class='alert alert-danger'>{message}</div>";
            SetNavMenuVisibility(true);
        }

        // --- 3. Grading Logic ---

        protected void btnSubmitQuiz_Click(object sender, EventArgs e)
        {
         
            DateTime endTime = (DateTime)Session["CompEndTime"];
            int timeTakenSeconds = 0;
            if (endTime == null) { ShowError("Your session timed out."); return; }
            TimeSpan timeTaken = DateTime.Now - (endTime.AddMinutes(-GetDurationFromDB()));
            timeTakenSeconds = (int)timeTaken.TotalSeconds;
            if (DateTime.Now > endTime) { litMessage.Text = "<div class='alert alert-warning'>Time's up!</div>"; }

            // 2. Grade the Quiz
            (int score, int totalMarks) = GradeCompetitionQuiz(); 
            decimal finalScorePercent = (totalMarks > 0) ? ((decimal)score / totalMarks) * 100 : 0;

            // 3. Save to CompetitionResults
   
            SaveCompetitionResult(finalScorePercent, timeTakenSeconds);

            // 4. Update Streak & Achievements
            int? newStreak = StreakManager.UpdateStudentStreak(currentUserID);
            if (newStreak.HasValue) { AchievementHandler.CheckAndAwardAchievements(currentUserID, "StreakDay", newStreak.Value); }
            AchievementHandler.CheckAndAwardAchievements(currentUserID, "QuizScore", (int)finalScorePercent);

            // 5. Show final message 
            pnlQuiz.Visible = false;
            btnSubmitQuiz.Visible = false;
            litMessage.Text = $@"<div class='alert alert-success'>
                                <h4>Challenge Complete!</h4>
                                <p>Your results have been submitted.</p>
                                <p><strong>Final Score:</strong> {finalScorePercent:F0}% ({score} / {totalMarks})</p>
                                <p><strong>Time Taken:</strong> {TimeSpan.FromSeconds(timeTakenSeconds):mm\:ss}</p>
                                <a href='Competitions.aspx' class='btn btn-success'>Back to Competitions</a>
                             </div>";
            SetNavMenuVisibility(true);
        }

        // --- *** ALL FUNCTION NAMES ARE NOW CORRECT *** ---

        private (int, int) GradeCompetitionQuiz()
        {
            int score = 0;
            int totalMarks = 0;
            foreach (RepeaterItem item in rptCompetitionQuestions.Items)
            {
                if (item.ItemType == ListItemType.Item || item.ItemType == ListItemType.AlternatingItem)
                {
                    int questionID = Convert.ToInt32(((HiddenField)item.FindControl("hfCompetitionQuestionID")).Value);
                    string questionType = ((HiddenField)item.FindControl("hfQuestionType")).Value.ToUpper().Trim();
                    int marks = Convert.ToInt32(((HiddenField)item.FindControl("hfMarks")).Value);
                    totalMarks += marks;

                    RadioButtonList rblOptions = (RadioButtonList)item.FindControl("rblOptions");
                    CheckBoxList cblOptions = (CheckBoxList)item.FindControl("cblOptions");

                    bool isCorrect = false;
                    if (questionType == "MCQ" || questionType == "TF")
                    {
                        if (rblOptions.SelectedValue != "")
                        {
                            isCorrect = CheckCompetitionSingleAnswer(Convert.ToInt32(rblOptions.SelectedValue));
                        }
                    }
                    else if (questionType == "MS")
                    {
                        var selectedIDs = new List<int>();
                        foreach (ListItem li in cblOptions.Items) { if (li.Selected) selectedIDs.Add(Convert.ToInt32(li.Value)); }
                        isCorrect = CheckCompetitionMultipleAnswers(questionID, selectedIDs);
                    }
                    if (isCorrect)
                        score += marks;
                }
            }
            return (score, totalMarks);
        }

        private void SaveCompetitionResult(decimal score, int timeTakenSeconds)
        {
    
            string query = @"INSERT INTO CompetitionResults (CompetitionID, UserID, Score, TimeTakenSeconds, DateCompleted) 
                             VALUES (@CompID, @UserID, @Score, @Time, GETDATE())";
            using (SqlConnection conn = new SqlConnection(connStr))
            using (SqlCommand cmd = new SqlCommand(query, conn))
            {
                cmd.Parameters.AddWithValue("@CompID", currentCompetitionID);
                cmd.Parameters.AddWithValue("@UserID", currentUserID);
                cmd.Parameters.AddWithValue("@Score", score);
                cmd.Parameters.AddWithValue("@Time", timeTakenSeconds);
                conn.Open();
                cmd.ExecuteNonQuery(); 
            }
        }

        private void LoadCompetitionQuestions()
        {
            DataTable dtQuestions = new DataTable();
            string query = "SELECT CompetitionQuestionID, QuestionText, QuestionType, Marks FROM CompetitionQuestions WHERE CompetitionID = @CompID ORDER BY CompetitionQuestionID";
            using (SqlConnection conn = new SqlConnection(connStr))
            using (SqlCommand cmd = new SqlCommand(query, conn))
            {
                cmd.Parameters.AddWithValue("@CompID", currentCompetitionID); 
                SqlDataAdapter da = new SqlDataAdapter(cmd);
                da.Fill(dtQuestions);
            }
            rptCompetitionQuestions.DataSource = dtQuestions;
            rptCompetitionQuestions.DataBind();
        }

        protected void rptCompetitionQuestions_ItemDataBound(object sender, RepeaterItemEventArgs e)
        {
            if (e.Item.ItemType == ListItemType.Item || e.Item.ItemType == ListItemType.AlternatingItem)
            {
                DataRowView drv = e.Item.DataItem as DataRowView;
                int questionID = Convert.ToInt32(drv["CompetitionQuestionID"]);
                string questionType = drv["QuestionType"].ToString().Trim().ToUpper();
                RadioButtonList rblOptions = (RadioButtonList)e.Item.FindControl("rblOptions");
                CheckBoxList cblOptions = (CheckBoxList)e.Item.FindControl("cblOptions");
                DataTable dtOptions = GetCompetitionQuestionOptions(questionID);
                switch (questionType)
                {
                    case "MCQ":
                    case "TF":
                        rblOptions.DataSource = dtOptions;
                        rblOptions.DataTextField = "OptionText";
                        rblOptions.DataValueField = "CompetitionOptionID";
                        rblOptions.DataBind();
                        rblOptions.Visible = true;
                        break;
                    case "MS":
                        cblOptions.DataSource = dtOptions;
                        cblOptions.DataTextField = "OptionText";
                        cblOptions.DataValueField = "CompetitionOptionID";
                        cblOptions.DataBind();
                        cblOptions.Visible = true;
                        break;
                }
            }
        }

        private DataTable GetCompetitionQuestionOptions(int competitionQuestionID)
        {
            DataTable dt = new DataTable();
            string query = "SELECT CompetitionOptionID, OptionText FROM CompetitionQuestionOptions WHERE CompetitionQuestionID = @QID";
            using (SqlConnection conn = new SqlConnection(connStr))
            using (SqlCommand cmd = new SqlCommand(query, conn))
            {
                cmd.Parameters.AddWithValue("@QID", competitionQuestionID);
                conn.Open();
                SqlDataAdapter da = new SqlDataAdapter(cmd);
                da.Fill(dt);
            }
            return dt;
        }

        private bool CheckCompetitionSingleAnswer(int selectedOptionID)
        {
            string query = "SELECT IsCorrect FROM CompetitionQuestionOptions WHERE CompetitionOptionID = @OID AND IsCorrect = 1";
            using (SqlConnection conn = new SqlConnection(connStr))
            using (SqlCommand cmd = new SqlCommand(query, conn))
            {
                cmd.Parameters.AddWithValue("@OID", selectedOptionID);
                conn.Open();
                object result = cmd.ExecuteScalar();
                return (result != null && Convert.ToBoolean(result));
            }
        }

        private bool CheckCompetitionMultipleAnswers(int questionID, List<int> selectedOptionIDs)
        {
            var correctOptionIDs = new List<int>();
            string query = "SELECT CompetitionOptionID FROM CompetitionQuestionOptions WHERE CompetitionQuestionID = @QID AND IsCorrect = 1";
            using (SqlConnection conn = new SqlConnection(connStr))
            using (SqlCommand cmd = new SqlCommand(query, conn))
            {
                cmd.Parameters.AddWithValue("@QID", questionID);
                conn.Open();
                SqlDataReader reader = cmd.ExecuteReader();
                while (reader.Read()) { correctOptionIDs.Add(Convert.ToInt32(reader["CompetitionOptionID"])); }
            }
            if (selectedOptionIDs.Count != correctOptionIDs.Count) return false;
            foreach (int id in selectedOptionIDs) { if (!correctOptionIDs.Contains(id)) return false; }
            return (selectedOptionIDs.Count > 0);
        }

        private int GetDurationFromDB()
        {
            string query = "SELECT DurationMinutes FROM Competitions WHERE CompetitionID = @CompID";
            using (SqlConnection conn = new SqlConnection(connStr))
            using (SqlCommand cmd = new SqlCommand(query, conn))
            {
                cmd.Parameters.AddWithValue("@CompID", currentCompetitionID);
                conn.Open();
                object result = cmd.ExecuteScalar();
                return (result != null) ? Convert.ToInt32(result) : 0;
            }
        }

        // --- Standard helper methods ---
        private string GetUserIDString(string username)
        {
            string userID = null;
            string query = "SELECT UserID FROM Users WHERE Username = @Username";
            using (SqlConnection conn = new SqlConnection(connStr))
            using (SqlCommand cmd = new SqlCommand(query, conn))
            {
                cmd.Parameters.AddWithValue("@Username", username);
                try { conn.Open(); object result = cmd.ExecuteScalar(); if (result != null) { userID = result.ToString().Trim(); } }
                catch (Exception ex) { System.Diagnostics.Debug.WriteLine(ex.Message); }
            }
            return userID;
        }

        private string GetStudentTypeFromDatabase(string username)
        {
            string studentType = null;
            string query = "SELECT StudentType FROM Users WHERE Username = @Username";
            using (SqlConnection conn = new SqlConnection(connStr))
            using (SqlCommand cmd = new SqlCommand(query, conn))
            {
                cmd.Parameters.AddWithValue("@Username", username);
                try { conn.Open(); object result = cmd.ExecuteScalar(); if (result != null) { studentType = result.ToString().Trim(); } }
                catch (Exception ex) { System.Diagnostics.Debug.WriteLine(ex.Message); }
            }
            return studentType;
        }

        private void SetNavMenuVisibility(bool isVisible)
        {
            // Find the 'navMain' control on the Site.Master page
            System.Web.UI.Control navBar = this.Master.FindControl("navMain");
            if (navBar != null)
            {
                navBar.Visible = isVisible;
            }
        }
    }
}
