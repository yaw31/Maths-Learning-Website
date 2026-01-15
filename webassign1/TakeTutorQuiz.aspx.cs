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
    public partial class TakeTutorQuiz : System.Web.UI.Page
    {
        private string connStr = ConfigurationManager.ConnectionStrings["ConnectionString"].ConnectionString;
        private int currentAssignmentID;
        private int currentCourseID; // Stored to check security
        private string currentUserID;
        private string currentUsername;

        // In TakeTutorQuiz.aspx.cs
        protected void Page_Load(object sender, EventArgs e)
        {
            // --- 1. Security & Setup (Unchanged) ---
            if (!User.Identity.IsAuthenticated)
            {
                Response.Redirect("~/Login.aspx");
                return;
            }

            currentUsername = User.Identity.Name;
            currentUserID = GetUserIDString(currentUsername);

            if (!int.TryParse(Request.QueryString["AssignmentID"], out currentAssignmentID))
            {
                litMessage.Text = "<div class='alert alert-danger'>Invalid Quiz ID.</div>";
                btnSubmitQuiz.Enabled = false;
                return;
            }

            
            if (!LoadQuizDetails()) 
            {
                btnSubmitQuiz.Enabled = false;
                return;
            }

            // This security check also needs to run on every load.
            if (!IsStudentEnrolled(currentUserID, currentCourseID))
            {
                LogManager.LogEvent(currentUsername, currentUserID, "ACCESS_DENIED", $"Student attempted to access Tutor Quiz (AssignmentID {currentAssignmentID}) (not enrolled).", "TakeTutorQuiz.aspx");
                Response.Redirect("~/AccessDenied.aspx");
                return;
            }         


            // --- 3. Load Details & Security Check ---
            if (!IsPostBack)
            {
              
                string existingGrade = GetExistingSubmission(currentUserID, currentAssignmentID);

                if (existingGrade != null)
                {
                    ShowExistingScore(existingGrade);
                }
                else
                {
                    ShowQuiz();
                }
            }
        }

        // --- Data Loaders ---

        // Loads Quiz Title and sets the CourseID for security
        private bool LoadQuizDetails()
        {
            string query = "SELECT Title, CourseID FROM Assignments WHERE AssignmentID = @ID AND AssignmentType = 'CustomQuiz'";
            using (SqlConnection conn = new SqlConnection(connStr))
            using (SqlCommand cmd = new SqlCommand(query, conn))
            {
                cmd.Parameters.AddWithValue("@ID", currentAssignmentID);
                conn.Open();
                SqlDataReader reader = cmd.ExecuteReader();
                if (reader.Read())
                {
                    lblQuizTitle.Text = reader["Title"].ToString();
                    currentCourseID = Convert.ToInt32(reader["CourseID"]);
                    return true;
                }
                else
                {
                    litMessage.Text = "<div class='alert alert-danger'>Quiz not found or is not a valid custom quiz.</div>";
                    return false;
                }
            }
        }

        private void LoadTutorQuestions()
        {
            DataTable dtQuestions = new DataTable();
            string query = "SELECT TutorQuestionID, QuestionText, QuestionType, Marks FROM TutorQuestions WHERE AssignmentID = @ID ORDER BY TutorQuestionID";

            using (SqlConnection conn = new SqlConnection(connStr))
            using (SqlCommand cmd = new SqlCommand(query, conn))
            {
                cmd.Parameters.AddWithValue("@ID", currentAssignmentID);
                SqlDataAdapter da = new SqlDataAdapter(cmd);
                da.Fill(dtQuestions);
            }

            rptTutorQuestions.DataSource = dtQuestions;
            rptTutorQuestions.DataBind();
        }

        // --- Dynamic Rendering ---
        protected void rptTutorQuestions_ItemDataBound(object sender, RepeaterItemEventArgs e)
        {
            if (e.Item.ItemType == ListItemType.Item || e.Item.ItemType == ListItemType.AlternatingItem)
            {
                DataRowView drv = e.Item.DataItem as DataRowView;
                int tutorQuestionID = Convert.ToInt32(drv["TutorQuestionID"]);
                string questionType = drv["QuestionType"].ToString().Trim().ToUpper();

                RadioButtonList rblOptions = (RadioButtonList)e.Item.FindControl("rblOptions");
                CheckBoxList cblOptions = (CheckBoxList)e.Item.FindControl("cblOptions");

                DataTable dtOptions = GetTutorQuestionOptions(tutorQuestionID);

                switch (questionType)
                {
                    case "MCQ":
                    case "TF":
                        rblOptions.DataSource = dtOptions;
                        rblOptions.DataBind();
                        rblOptions.Visible = true;
                        break;
                    case "MS":
                        cblOptions.DataSource = dtOptions;
                        cblOptions.DataBind();
                        cblOptions.Visible = true;
                        break;
                }
            }
        }

        // Helper to get options for a single TUTOR question
        private DataTable GetTutorQuestionOptions(int tutorQuestionID)
        {
            DataTable dt = new DataTable();
            string query = "SELECT TutorOptionID, OptionText FROM TutorQuestionOptions WHERE TutorQuestionID = @QID";
            using (SqlConnection conn = new SqlConnection(connStr))
            using (SqlCommand cmd = new SqlCommand(query, conn))
            {
                cmd.Parameters.AddWithValue("@QID", tutorQuestionID);
                conn.Open();
                SqlDataAdapter da = new SqlDataAdapter(cmd);
                da.Fill(dt);
            }
            return dt;
        }

        // Grading Logic
        protected void btnSubmitQuiz_Click(object sender, EventArgs e)
        {
         
            if (btnSubmitQuiz.Text == "Re-attempt Quiz")
            {
                // Delete the old submission
                string query = "DELETE FROM AssignmentSubmissions WHERE AssignmentID = @AID AND UserID = @UserID";
                using (SqlConnection conn = new SqlConnection(connStr))
                using (SqlCommand cmd = new SqlCommand(query, conn))
                {
                    cmd.Parameters.AddWithValue("@AID", currentAssignmentID);
                    cmd.Parameters.AddWithValue("@UserID", currentUserID);
                    conn.Open();
                    cmd.ExecuteNonQuery();
                }
                Response.Redirect(Request.RawUrl);
                return;
            }

            // 2. If not re-attempting, grade the quiz
            int score = 0;
            int totalMarks = 0;
            int totalQuestions = rptTutorQuestions.Items.Count;

            foreach (RepeaterItem item in rptTutorQuestions.Items)
            {
                if (item.ItemType == ListItemType.Item || item.ItemType == ListItemType.AlternatingItem)
                {
                    int questionID = Convert.ToInt32(((HiddenField)item.FindControl("hfTutorQuestionID")).Value);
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
                            isCorrect = CheckTutorSingleAnswer(Convert.ToInt32(rblOptions.SelectedValue));
                        }
                    }
                    else if (questionType == "MS")
                    {
                        var selectedIDs = new List<int>();
                        foreach (ListItem li in cblOptions.Items) { if (li.Selected) selectedIDs.Add(Convert.ToInt32(li.Value)); }
                        isCorrect = CheckTutorMultipleAnswers(questionID, selectedIDs);
                    }
                    if (isCorrect)
                        score += marks;
                }
            }

            decimal finalScorePercent = (totalMarks > 0) ? ((decimal)score / totalMarks) * 100 : 0;

            litMessage.Text = $"<div class='alert alert-success'>Quiz Complete! You scored {score} out of {totalMarks} ({finalScorePercent:F0}%).</div>";

          
            // 3. Save the score
            SaveTutorQuizScore(currentAssignmentID, currentUserID, finalScorePercent);
            int? newStreak = StreakManager.UpdateStudentStreak(currentUserID);
            if (newStreak.HasValue)
            {
                AchievementHandler.CheckAndAwardAchievements(currentUserID, "StreakDay", newStreak.Value);
            }

           
            rptTutorQuestions.Visible = false;
            btnSubmitQuiz.Visible = false;

           
            lblFinalScore.Text = finalScorePercent.ToString("F0");
            lblFinalMarks.Text = $"{score} / {totalMarks}";
            litMotivationalMessage.Text = GetMotivationalMessage(finalScorePercent);

          
            lnkBackToCourse.NavigateUrl = $"~/ViewCourse.aspx?CourseID={currentCourseID}";

            //Show the results card
            pnlResults.Visible = true;
        }

        // --- Grading Helper Methods (Querying TUTOR tables) ---

        private bool CheckTutorSingleAnswer(int selectedOptionID)
        {
            string query = "SELECT IsCorrect FROM TutorQuestionOptions WHERE TutorOptionID = @OID AND IsCorrect = 1";
            using (SqlConnection conn = new SqlConnection(connStr))
            using (SqlCommand cmd = new SqlCommand(query, conn))
            {
                cmd.Parameters.AddWithValue("@OID", selectedOptionID);
                try
                {
                    conn.Open();
                    object result = cmd.ExecuteScalar();
                    return (result != null && Convert.ToBoolean(result));
                }
                catch (Exception ex)
                {
                    LogManager.LogEvent(currentUsername, currentUserID, "DB_QUERY_FAIL", "CheckTutorSingleAnswer failed: " + ex.Message, "TakeTutorQuiz.aspx");
                    return false;
                }
            }
        }

        private bool CheckTutorMultipleAnswers(int questionID, List<int> selectedOptionIDs)
        {
            var correctOptionIDs = new List<int>();
            string query = "SELECT TutorOptionID FROM TutorQuestionOptions WHERE TutorQuestionID = @QID AND IsCorrect = 1";

            using (SqlConnection conn = new SqlConnection(connStr))
            using (SqlCommand cmd = new SqlCommand(query, conn))
            {
                cmd.Parameters.AddWithValue("@QID", questionID);
                try
                {
                    conn.Open();
                    SqlDataReader reader = cmd.ExecuteReader();
                    while (reader.Read())
                    {
                        correctOptionIDs.Add(Convert.ToInt32(reader["TutorOptionID"]));
                    }
                }
                catch (Exception ex)
                {
                    LogManager.LogEvent(currentUsername, currentUserID, "DB_QUERY_FAIL", "CheckTutorMultipleAnswers failed: " + ex.Message, "TakeTutorQuiz.aspx");
                    return false;
                }
            }

            // Compare the lists (must be a perfect match)
            if (selectedOptionIDs.Count != correctOptionIDs.Count)
                return false;

            foreach (int id in selectedOptionIDs)
            {
                if (!correctOptionIDs.Contains(id))
                    return false;
            }

            return (selectedOptionIDs.Count > 0);
        }
        
        // ---  Checks for an existing grade ---
        private string GetExistingSubmission(string userID, int assignmentID)
        {
            string query = "SELECT TutorGrade FROM AssignmentSubmissions WHERE UserID = @UserID AND AssignmentID = @AssignmentID";
            using (SqlConnection conn = new SqlConnection(connStr))
            using (SqlCommand cmd = new SqlCommand(query, conn))
            {
                cmd.Parameters.AddWithValue("@UserID", userID);
                cmd.Parameters.AddWithValue("@AssignmentID", assignmentID);
                try
                {
                    conn.Open();
                    object result = cmd.ExecuteScalar();
                    return result?.ToString(); // Returns the grade (e.g., "90%...") or null
                }
                catch (Exception ex)
                {
                    LogManager.LogEvent(currentUsername, currentUserID, "DB_QUERY_FAIL", "GetExistingSubmission failed: " + ex.Message, "TakeTutorQuiz.aspx");
                    return null;
                }
            }
        }
        // --- NEW HELPER: Shows the score and hides the quiz ---
        private void ShowExistingScore(string grade)
        {
            litMessage.Text = $"<div class='alert alert-info'>You have already completed this quiz. Your last score was: <strong>{grade}</strong>.</div>";
            rptTutorQuestions.Visible = false; // Hide questions
            btnSubmitQuiz.Text = "Re-attempt Quiz"; // Change button text
        }
        // --- NEW HELPER: Shows the quiz ---
        private void ShowQuiz()
        {
            litMessage.Text = ""; // Clear any messages
            rptTutorQuestions.Visible = true;
            btnSubmitQuiz.Text = "Submit Quiz";
            LoadTutorQuestions(); // Load the questions
        }

        // --- Save Score Method ---
        private void SaveTutorQuizScore(int assignmentID, string userID, decimal score)
        {
            // This method saves the *auto-graded* quiz score to the submission table
            string query = @"
            IF EXISTS (SELECT 1 FROM AssignmentSubmissions WHERE AssignmentID = @AID AND UserID = @UserID)
                UPDATE AssignmentSubmissions 
                SET TutorGrade = @Grade, SubmissionDate = GETDATE()
                WHERE AssignmentID = @AID AND UserID = @UserID
            ELSE
                INSERT INTO AssignmentSubmissions (AssignmentID, UserID, TutorGrade, SubmissionDate) 
                VALUES (@AID, @UserID, @Grade, GETDATE())";

            using (SqlConnection conn = new SqlConnection(connStr))
            using (SqlCommand cmd = new SqlCommand(query, conn))
            {
                cmd.Parameters.AddWithValue("@AID", assignmentID);
                cmd.Parameters.AddWithValue("@UserID", userID);
                cmd.Parameters.AddWithValue("@Grade", score.ToString("F0") + "% (Auto-Graded)"); // Save as "80% (Auto-Graded)"
                cmd.Parameters.AddWithValue("@Text", (object)DBNull.Value);
                cmd.Parameters.AddWithValue("@Feedback", (object)DBNull.Value);
                try
                {
                    conn.Open();
                    cmd.ExecuteNonQuery();
                }
                catch (Exception ex)
                {
                    LogManager.LogEvent(currentUsername, currentUserID, "DB_SAVE_FAIL", "Failed to save tutor quiz score: " + ex.Message, "TakeTutorQuiz.aspx");
                }
            }
        }
        protected void btnTryAgain_Click(object sender, EventArgs e)
        {
            // The existing 'Re-attempt' logic from your btnSubmitQuiz
            string query = "DELETE FROM AssignmentSubmissions WHERE AssignmentID = @AID AND UserID = @UserID";
            using (SqlConnection conn = new SqlConnection(connStr))
            using (SqlCommand cmd = new SqlCommand(query, conn))
            {
                cmd.Parameters.AddWithValue("@AID", currentAssignmentID);
                cmd.Parameters.AddWithValue("@UserID", currentUserID);
                conn.Open();
                cmd.ExecuteNonQuery();
            }
            Response.Redirect(Request.RawUrl);
        }
        // --- Security Helper Methods  ---
        private string GetMotivationalMessage(decimal score)
        {
            if (score == 100)
            {
                return "<p class='lead'>Perfect score! You are a quiz master! 🏆</p>";
            }
            else if (score >= 80)
            {
                return "<p class='lead'>Great job! You really know your stuff!</p>";
            }
            else if (score >= 70)
            {
                return "<p class='lead'>Good work! Keep it up.</p>";
            }
            else
            {
                return "<p class='lead'>Good effort! You can re-attempt if you like.</p>";
            }
        }
        private bool IsStudentEnrolled(string userID, int courseID)
        {
            string query = "SELECT COUNT(1) FROM StudentProgress WHERE UserID = @UserID AND CourseID = @CourseID";
            using (SqlConnection conn = new SqlConnection(connStr))
            using (SqlCommand cmd = new SqlCommand(query, conn))
            {
                cmd.Parameters.AddWithValue("@UserID", userID);
                cmd.Parameters.AddWithValue("@CourseID", courseID);
                conn.Open();
                int count = (int)cmd.ExecuteScalar();
                return (count > 0);
            }
        }
        private string GetUserIDString(string username)
        {
            string userID = null;
            string query = "SELECT UserID FROM Users WHERE Username = @Username";

            using (SqlConnection conn = new SqlConnection(connStr))
            using (SqlCommand cmd = new SqlCommand(query, conn))
            {
                cmd.Parameters.AddWithValue("@Username", username);
                try
                {
                    conn.Open();
                    object result = cmd.ExecuteScalar();
                    if (result != null)
                    {
                        userID = result.ToString().Trim();
                    }
                }
                catch (Exception ex)
                {
                    System.Diagnostics.Debug.WriteLine("UserID Lookup Error: " + ex.Message);
                }
            }
            return userID;
        }

    }
}