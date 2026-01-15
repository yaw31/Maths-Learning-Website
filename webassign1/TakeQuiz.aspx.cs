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
    public partial class TakeQuiz : System.Web.UI.Page
    {
        private string connStr = ConfigurationManager.ConnectionStrings["ConnectionString"].ConnectionString;
        private string moduleID;
        private string courseID;
        private string currentUserID;
        private string currentUsername;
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
        private string GetUserRoleFromDatabase(string username)
        {
            string studentType = null;
            string query = "SELECT Role FROM Users WHERE Username = @Username";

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
                        studentType = result.ToString().Trim();
                    }
                }
                catch (Exception ex)
                {
                    System.Diagnostics.Debug.WriteLine("Student Type Load Error: " + ex.Message);
                }
            }
            return studentType;
        }
        protected void Page_Load(object sender, EventArgs e)
        {
            if (!User.Identity.IsAuthenticated)
            {
                Response.Redirect("~/Login.aspx");
                return;
            }
            currentUsername = User.Identity.Name;
            currentUserID = GetUserIDString(currentUsername);

            string userRole = GetUserRoleFromDatabase(currentUsername);
            if (userRole?.ToLower() != "student")
            {
                Response.Redirect("~/AccessDenied.aspx");
                return;
            }

            moduleID = Request.QueryString["ModuleID"]?.Trim();
            courseID = Request.QueryString["CourseID"]?.Trim();
            if (string.IsNullOrEmpty(moduleID))
            {
                litMessage.Text = "<div class='alert alert-danger'>No module selected.</div>";
                return;
            }


            if (!IsPostBack)
            {
                // Hide the button by default. It will be shown by ShowExistingScore or btnStartQuiz_Click.
                btnSubmitQuiz.Visible = false;

                decimal? existingScore = GetExistingScore(currentUserID, moduleID, courseID);

                if (existingScore != null)
                {
                    // SCENARIO A: Quiz is ALREADY TAKEN
                    ShowExistingScore(existingScore.Value);
                }
                else
                {
                    // SCENARIO B: NEW QUIZ
                    ShowQuiz();
                }
            }
        }
        // --- Checks for an existing score ---
        private decimal? GetExistingScore(string userID, string moduleID, string courseID)
        {
            string query = "SELECT Score FROM Scores WHERE UserID = @UserID AND ModuleID = @ModuleID";

            
            if (string.IsNullOrEmpty(courseID))
            {
                query += " AND CourseID IS NULL";
            }
            else
            {
                query += " AND CourseID = @CourseID";
            }

            using (SqlConnection conn = new SqlConnection(connStr))
            using (SqlCommand cmd = new SqlCommand(query, conn))
            {
                cmd.Parameters.AddWithValue("@UserID", userID);
                cmd.Parameters.AddWithValue("@ModuleID", moduleID);
                if (!string.IsNullOrEmpty(courseID))
                {
                    cmd.Parameters.AddWithValue("@CourseID", Convert.ToInt32(courseID));
                }

                try
                {
                    conn.Open();
                    object result = cmd.ExecuteScalar();
                    if (result != null && result != DBNull.Value)
                    {
                        return Convert.ToDecimal(result);
                    }
                }
                catch (Exception ex)
                {
                    LogManager.LogEvent(currentUsername, currentUserID, "DB_QUERY_FAIL", "GetExistingScore failed: " + ex.Message, "TakeQuiz.aspx");
                }
            }
            return null; 
        }
        
        private void ShowQuiz()
        {
            litMessage.Text = "";
            pnlLesson.Visible = true;  
            pnlQuiz.Visible = false; 
            btnStartQuiz.Visible = true; 
            LoadLessonContent();
        }
        // ---  Shows the score and hides the quiz ---
        private void ShowExistingScore(decimal score)
        {
            LoadLessonContent();

            litMessage.Text = $"<div class='alert alert-info'>You have already completed this quiz. Your last score was: <strong>{score:F0}%</strong>. " +
                $"You can review the lesson below or re-attempt the quiz.</div>";

            pnlLesson.Visible = true; 
            pnlQuiz.Visible = false; 

            btnStartQuiz.Visible = false; 
          
            btnSubmitQuiz.Visible = true;
            btnSubmitQuiz.Text = "Re-attempt Quiz";
        }
        private void LoadQuestions()
        {
            DataTable dtQuestions = new DataTable();
            string query = "SELECT QuestionID, QuestionText, QuestionType, Marks FROM Questions WHERE ModuleID = @ModuleID";

            using (SqlConnection conn = new SqlConnection(connStr))
            using (SqlCommand cmd = new SqlCommand(query, conn))
            {
                cmd.Parameters.AddWithValue("@ModuleID", moduleID);
                conn.Open();
                SqlDataAdapter da = new SqlDataAdapter(cmd);
                da.Fill(dtQuestions);
            }

            rptQuestions.DataSource = dtQuestions;
            rptQuestions.DataBind();
        }
        private void LoadLessonContent()
        {
            // Query the Modules table for the LessonContent
            string query = "SELECT ModuleName, LessonContent FROM Modules WHERE ModuleID = @ModuleID";

            using (SqlConnection conn = new SqlConnection(connStr))
            using (SqlCommand cmd = new SqlCommand(query, conn))
            {
                cmd.Parameters.AddWithValue("@ModuleID", moduleID);
                try
                {
                    conn.Open();
                    SqlDataReader reader = cmd.ExecuteReader();
                    if (reader.Read())
                    {
                        lblModuleName.Text = reader["ModuleName"].ToString();
                        litLessonContent.Text = reader["LessonContent"].ToString();
                    }
                }
                catch (Exception ex)
                {
                    litMessage.Text = "<div class='alert alert-danger'>Could not load lesson content.</div>";
                    LogManager.LogEvent(User.Identity.Name, GetUserIDString(User.Identity.Name), "DB_LOAD_FAIL", "Failed to load LessonContent: " + ex.Message, "TakeQuiz.aspx");
                }
            }
        }
      
        protected void rptQuestions_ItemDataBound(object sender, RepeaterItemEventArgs e)
        {
            if (e.Item.ItemType == ListItemType.Item || e.Item.ItemType == ListItemType.AlternatingItem)
            {
                // 1. Get the data for the current question
                DataRowView drv = e.Item.DataItem as DataRowView;
                int questionID = Convert.ToInt32(drv["QuestionID"]);
                string questionType = drv["QuestionType"].ToString().Trim().ToUpper();

                // 2. Find the controls in the template
                RadioButtonList rblOptions = (RadioButtonList)e.Item.FindControl("rblOptions");
                CheckBoxList cblOptions = (CheckBoxList)e.Item.FindControl("cblOptions");

                // 3. Get the options for this question from the DB
                DataTable dtOptions = GetQuestionOptions(questionID);

                // 4. Show the correct control based on Type
                switch (questionType)
                {
                    case "MCQ":
                    case "TF": 
                        rblOptions.DataSource = dtOptions;
                        rblOptions.DataBind();
                        rblOptions.Visible = true;
                        break;

                    case "MS": // Multiple Select
                        cblOptions.DataSource = dtOptions;
                        cblOptions.DataBind();
                        cblOptions.Visible = true;
                        break;
                }
            }
        }
        // Helper method to get options for a single question
        private DataTable GetQuestionOptions(int questionID)
        {
            DataTable dt = new DataTable();
            string query = "SELECT OptionID, OptionText FROM QuestionOptions WHERE QuestionID = @QuestionID";
            using (SqlConnection conn = new SqlConnection(connStr))
            using (SqlCommand cmd = new SqlCommand(query, conn))
            {
                cmd.Parameters.AddWithValue("@QuestionID", questionID);
                conn.Open();
                SqlDataAdapter da = new SqlDataAdapter(cmd);
                da.Fill(dt);
            }
            return dt;
        }
        // Logic to check answers and save the score
        protected void btnSubmitQuiz_Click(object sender, EventArgs e)
        {
            // --- 1. Check if user wants to re-attempt ---
            if (btnSubmitQuiz.Text == "Re-attempt Quiz")
            {
                // Delete the old score record
                string query = "DELETE FROM Scores WHERE UserID = @UserID AND ModuleID = @ModuleID";
                if (string.IsNullOrEmpty(courseID))
                {
                    query += " AND CourseID IS NULL";
                }
                else
                {
                    query += " AND CourseID = @CourseID";
                }

                using (SqlConnection conn = new SqlConnection(connStr))
                using (SqlCommand cmd = new SqlCommand(query, conn))
                {
                    cmd.Parameters.AddWithValue("@UserID", currentUserID);
                    cmd.Parameters.AddWithValue("@ModuleID", moduleID);
                    if (!string.IsNullOrEmpty(courseID))
                    {
                        cmd.Parameters.AddWithValue("@CourseID", Convert.ToInt32(courseID));
                    }
                    conn.Open();
                    cmd.ExecuteNonQuery();
                }

                Session["QuizStartTime"] = DateTime.Now;
                litMessage.Text = ""; 
                pnlLesson.Visible = false;
                pnlQuiz.Visible = true;

                // Set the button text back to "Submit Answers"
                btnSubmitQuiz.Visible = true;
                btnSubmitQuiz.Text = "Submit Answers";

                // Load the questions for the quiz
                LoadQuestions();

                return; 
                       
            }
            int timeSpentMinutes = 1; // Default to 1 minute
            if (Session["QuizStartTime"] != null)
            {
                DateTime startTime = (DateTime)Session["QuizStartTime"];
                TimeSpan timeTaken = DateTime.Now - startTime;
                timeSpentMinutes = (int)Math.Ceiling(timeTaken.TotalMinutes);
                Session["QuizStartTime"] = null; // Clear the session variable
            }
            // Ensure never log 0 minutes
            if (timeSpentMinutes <= 0) timeSpentMinutes = 1;
            // --- 2. If not re-attempting, grade the quiz ---      

            int totalScoreEarned = 0;   
            int totalMarksPossible = 0;                                 

            foreach (RepeaterItem item in rptQuestions.Items)
            {
                if (item.ItemType == ListItemType.Item || item.ItemType == ListItemType.AlternatingItem)
                {
                    HiddenField hfQuestionID = (HiddenField)item.FindControl("hfQuestionID");
                    HiddenField hfQuestionType = (HiddenField)item.FindControl("hfQuestionType");

                    // Get the marks for this question
                    HiddenField hfMarks = (HiddenField)item.FindControl("hfMarks");
                    int marks = 1; // Default to 1 if missing
                    if (hfMarks != null && !string.IsNullOrEmpty(hfMarks.Value))
                    {
                        int.TryParse(hfMarks.Value, out marks);
                        if (marks == 0) marks = 1; // Ensure marks are at least 1
                    }
                    totalMarksPossible += marks; // Add to total possible marks
                                                 

                    if (hfQuestionID == null || hfQuestionType == null) continue;
                    int questionID = Convert.ToInt32(hfQuestionID.Value);
                    string questionType = hfQuestionType.Value.ToUpper().Trim();

                    RadioButtonList rblOptions = (RadioButtonList)item.FindControl("rblOptions");
                    CheckBoxList cblOptions = (CheckBoxList)item.FindControl("cblOptions");

                    bool isCorrect = false;

                    if (questionType == "MCQ" || questionType == "TF")
                    {
                        if (rblOptions.SelectedValue != "")
                        {
                            int selectedOptionID = Convert.ToInt32(rblOptions.SelectedValue);
                            isCorrect = CheckSingleAnswer(selectedOptionID);
                        }
                    }
                    else if (questionType == "MS")
                    {
                        var selectedOptionIDs = new System.Collections.Generic.List<int>();
                        foreach (ListItem li in cblOptions.Items)
                        {
                            if (li.Selected)
                            {
                                selectedOptionIDs.Add(Convert.ToInt32(li.Value));
                            }
                        }
                        isCorrect = CheckMultipleAnswers(questionID, selectedOptionIDs);
                    }

                    if (isCorrect)
                    {
                        totalScoreEarned += marks;
                    }
                }
            }
            // Calculate the final percentage based on marks
            decimal finalScorePercent = (totalMarksPossible > 0) ? ((decimal)totalScoreEarned / totalMarksPossible) * 100 : 0;

            // 3. Save the score
            SaveScore(currentUserID, moduleID, courseID, finalScorePercent, timeSpentMinutes);

            // 4. Update overall progress
            UpdateModuleProgress(currentUserID, moduleID, courseID, finalScorePercent);

            // 5. Update the streak
            int? newStreak = StreakManager.UpdateStudentStreak(currentUserID);
            if (newStreak.HasValue)
            {
                AchievementHandler.CheckAndAwardAchievements(currentUserID, "StreakDay", newStreak.Value);
            }
            AchievementHandler.CheckAndAwardAchievements(currentUserID, "QuizScore", (int)finalScorePercent);
            if (finalScorePercent >= 70) // Or whatever your "pass" score is to count as 'complete'
            {
                // Get the new total number of completed modules
                int totalModules = GetTotalModulesCompleted(currentUserID);
                // Check if this new total triggers any achievements
                AchievementHandler.CheckAndAwardAchievements(currentUserID, "ModuleCompleted", totalModules);
            }
            // 6. Reload the page to show the new score
            
            pnlLesson.Visible = false;
            pnlQuiz.Visible = false;
            btnSubmitQuiz.Visible = false;
            btnStartQuiz.Visible = false;

            // 2. Populate the results card
            lblFinalScore.Text = finalScorePercent.ToString("F0");
            lblFinalMarks.Text = $"{totalScoreEarned} / {totalMarksPossible}";
            litMotivationalMessage.Text = GetMotivationalMessage(finalScorePercent);

            // 3. Show the results card
            pnlResults.Visible = true;
        }
        // Checks if a single OptionID is marked as correct
        private bool CheckSingleAnswer(int selectedOptionID)
        {
            string query = "SELECT IsCorrect FROM QuestionOptions WHERE OptionID = @OID AND IsCorrect = 1";
            using (SqlConnection conn = new SqlConnection(connStr))
            using (SqlCommand cmd = new SqlCommand(query, conn))
            {
                cmd.Parameters.AddWithValue("@OID", selectedOptionID);
                conn.Open();
                object result = cmd.ExecuteScalar();
                // If a record is returned, it means the selected answer was correct.
                return (result != null && result != DBNull.Value);
            }
        }

        // --- REVISED HELPER 2: For Multiple Select (MS) ---
        private bool CheckMultipleAnswers(int questionID, System.Collections.Generic.List<int> selectedOptionIDs)
        {
            var correctOptionIDs = new System.Collections.Generic.List<int>();

            // 1. Get all OptionIDs that ARE correct
            string query = "SELECT OptionID FROM QuestionOptions WHERE QuestionID = @QID AND IsCorrect = 1";
            using (SqlConnection conn = new SqlConnection(connStr))
            using (SqlCommand cmd = new SqlCommand(query, conn))
            {
                cmd.Parameters.AddWithValue("@QID", questionID);
                conn.Open();
                SqlDataReader reader = cmd.ExecuteReader();
                while (reader.Read())
                {
                    correctOptionIDs.Add(Convert.ToInt32(reader["OptionID"]));
                }
            }

            // 2. Compare the lists (must be a perfect match)
            if (selectedOptionIDs.Count != correctOptionIDs.Count)
                return false;

            // Check if all selected items are in the correct list
            foreach (int id in selectedOptionIDs)
            {
                if (!correctOptionIDs.Contains(id))
                    return false;
            }

            return true;
        }

        // --- 3. HELPER METHODS FOR SAVING ---

        private void SaveScore(string userID, string moduleID, string couseID, decimal score, int timeSpent)
        {
            // Use a transaction to safely delete the old score and insert the new one
            using (SqlConnection conn = new SqlConnection(connStr))
            {
                conn.Open();
                SqlTransaction transaction = conn.BeginTransaction();
                try
                {
                    // 1. Delete any existing score for this exact quiz
                    string queryDelete = "DELETE FROM Scores WHERE UserID = @UserID AND ModuleID = @ModuleID";
                    if (string.IsNullOrEmpty(courseID))
                    {
                        queryDelete += " AND CourseID IS NULL";
                    }
                    else
                    {
                        queryDelete += " AND CourseID = @CourseID";
                    }
                    using (SqlCommand cmdDel = new SqlCommand(queryDelete, conn, transaction))
                    {
                        cmdDel.Parameters.AddWithValue("@UserID", userID);
                        cmdDel.Parameters.AddWithValue("@ModuleID", moduleID);
                        if (!string.IsNullOrEmpty(courseID))
                        {
                            cmdDel.Parameters.AddWithValue("@CourseID", Convert.ToInt32(courseID));
                        }
                        cmdDel.ExecuteNonQuery();
                    }

                    // 2. Insert the new score
                    string queryInsert = @"INSERT INTO Scores (UserID, ModuleID, CourseID, Score, TimeSpent) 
                                 VALUES (@UserID, @ModuleID, @CourseID, @Score, @TimeSpent)";
                    using (SqlCommand cmdIns = new SqlCommand(queryInsert, conn, transaction))
                    {
                        cmdIns.Parameters.AddWithValue("@UserID", userID);
                        cmdIns.Parameters.AddWithValue("@ModuleID", moduleID);
                        cmdIns.Parameters.AddWithValue("@CourseID", string.IsNullOrEmpty(couseID) ? (object)DBNull.Value : Convert.ToInt32(couseID));
                        cmdIns.Parameters.AddWithValue("@Score", score);
                        cmdIns.Parameters.AddWithValue("@TimeSpent", timeSpent);
                        cmdIns.ExecuteNonQuery();
                    }

                    // 3. Commit both changes
                    transaction.Commit();
                }
                catch (Exception ex)
                {
                    transaction.Rollback();
                    LogManager.LogEvent(User.Identity.Name, userID, "DB_SAVE_FAIL", "Failed to save score: " + ex.Message, "TakeQuiz.aspx");
                }
            }
        }

        private void UpdateModuleProgress(string userID, string moduleID, string couseID, decimal score)
        {
            int progressPercent = (score >= 70) ? 100 : 50;

            string query;
            if (string.IsNullOrEmpty(courseID))
            {
                query = @"UPDATE StudentProgress 
                          SET ProgressPercent = @Progress 
                          WHERE UserID = @UserID AND ModuleID = @ModuleID AND CourseID IS NULL";
            }
            else
            {
                query = @"UPDATE StudentProgress 
                          SET ProgressPercent = @Progress 
                          WHERE UserID = @UserID AND ModuleID = @ModuleID AND CourseID = @CourseID";
            }

            using (SqlConnection conn = new SqlConnection(connStr))
            using (SqlCommand cmd = new SqlCommand(query, conn))
            {
                cmd.Parameters.AddWithValue("@Progress", progressPercent);
                cmd.Parameters.AddWithValue("@UserID", userID);
                cmd.Parameters.AddWithValue("@ModuleID", moduleID);
                if (!string.IsNullOrEmpty(courseID))
                {
                    cmd.Parameters.AddWithValue("@CourseID", Convert.ToInt32(courseID));
                }
                try
                {
                    conn.Open();
                    cmd.ExecuteNonQuery();
                }
                catch (Exception ex)
                {
                    LogManager.LogEvent(User.Identity.Name, userID, "DB_UPDATE_FAIL", "Failed to update progress: " + ex.Message, "TakeQuiz.aspx");
                }
            }
        }
        // *** ADD THIS HELPER METHOD ***
        private int GetTotalModulesCompleted(string userID)
        {
            int count = 0;
            // This query counts all distinct modules the user has 100% in.
            string query = @"SELECT COUNT(DISTINCT ModuleID) 
                     FROM StudentProgress 
                     WHERE UserID = @UserID AND ProgressPercent = 100";

            using (SqlConnection conn = new SqlConnection(connStr))
            using (SqlCommand cmd = new SqlCommand(query, conn))
            {
                cmd.Parameters.AddWithValue("@UserID", userID);
                try
                {
                    conn.Open();
                    object result = cmd.ExecuteScalar();
                    if (result != null && result != DBNull.Value)
                    {
                        count = Convert.ToInt32(result);
                    }
                }
                catch (Exception ex)
                {
                    LogManager.LogEvent(currentUsername, currentUserID, "HELPER_FAIL", "GetTotalModulesCompleted failed: " + ex.Message, "TakeQuiz.aspx");
                }
            }
            return count;
        }
        private string GetMotivationalMessage(decimal score)
        {
            if (score == 100)
            {
                return "<p class='lead'>Perfect score! You are a math whiz! 🏆</p>";
            }
            else if (score >= 80)
            {
                return "<p class='lead'>Great job! You really know your stuff!</p>";
            }
            else if (score >= 70)
            {
                return "<p class='lead'>Good work! You've passed the module.</p>";
            }
            else
            {
                return "<p class='lead'>Good effort! Review the lesson and try again.</p>";
            }
        }
        protected void btnTryAgain_Click(object sender, EventArgs e)
        {
            
            Response.Redirect(Request.RawUrl);
        }

        protected void btnStartQuiz_Click(object sender, EventArgs e)
        {
            Session["QuizStartTime"] = DateTime.Now;
            pnlLesson.Visible = false;
            pnlQuiz.Visible = true;

         
            btnSubmitQuiz.Visible = true;
            btnSubmitQuiz.Text = "Submit Answers";

            LoadQuestions();
        }
    }
}