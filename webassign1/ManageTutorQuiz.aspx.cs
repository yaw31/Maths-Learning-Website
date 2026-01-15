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
    public partial class ManageTutorQuiz : System.Web.UI.Page
    {

        private string connStr = ConfigurationManager.ConnectionStrings["ConnectionString"].ConnectionString;
        private int currentAssignmentID; // The ID of the quiz/assignment from the URL
        private string currentTutorID;
        private string currentUsername;

        protected void Page_Load(object sender, EventArgs e)
        {
            // Get AssignmentID from URL
            if (!int.TryParse(Request.QueryString["AssignmentID"], out currentAssignmentID))
            {
                Response.Redirect("~/TutorDashboard.aspx"); 
                return;
            }

            // --- 1. Security & Setup ---
            if (!User.Identity.IsAuthenticated)
            {
                Response.Redirect("~/Login.aspx");
                return;
            }

            currentUsername = User.Identity.Name;
            currentTutorID = GetUserIDString(currentUsername);

            // Security check: Does this tutor own this assignment?
            if (!VerifyAssignmentOwnership())
            {
                LogManager.LogEvent(currentUsername, currentTutorID, "ACCESS_DENIED", $"Tutor attempted to access AssignmentID {currentAssignmentID} (not owned).", "ManageTutorQuiz.aspx");
                Response.Redirect("~/AccessDenied.aspx");
                return;
            }

            if (!IsPostBack)
            {
                LoadQuizDetails();
                BindQuizQuestionsGrid();
              
                pnlOptionsMCQ.Visible = true;
                pnlOptionsMS.Visible = false;
                pnlOptionsTF.Visible = false;
            }
        }

        // --- Panel Visibility ---
        protected void ddlType_SelectedIndexChanged(object sender, EventArgs e)
        {
            string type = ddlType.SelectedValue;
            pnlOptionsMCQ.Visible = (type == "MCQ");
            pnlOptionsMS.Visible = (type == "MS");
            pnlOptionsTF.Visible = (type == "TF");

            rfvOptionA_MCQ.Enabled = (type == "MCQ");
            rfvOptionB_MCQ.Enabled = (type == "MCQ");
            rfvOptionC_MCQ.Enabled = (type == "MCQ");
            rfvOptionD_MCQ.Enabled = (type == "MCQ");

            rfvOptionA_MS.Enabled = (type == "MS");
            rfvOptionB_MS.Enabled = (type == "MS");
            rfvOptionC_MS.Enabled = (type == "MS");
            rfvOptionD_MS.Enabled = (type == "MS");
        }

        // --- Data Loaders ---
        private void LoadQuizDetails()
        {
            string query = "SELECT Title, CourseID FROM Assignments WHERE AssignmentID = @ID";
            using (SqlConnection conn = new SqlConnection(connStr))
            using (SqlCommand cmd = new SqlCommand(query, conn))
            {
                cmd.Parameters.AddWithValue("@ID", currentAssignmentID);
                conn.Open();
                SqlDataReader reader = cmd.ExecuteReader();
                if (reader.Read())
                {
                    lblAssignmentTitle.Text = reader["Title"].ToString();
                    lnkBackToCourse.NavigateUrl = $"~/CourseManager.aspx?CourseID={reader["CourseID"]}";
                }
            }
        }

        private void BindQuizQuestionsGrid()
        {
            DataTable dt = new DataTable();
            string query = "SELECT TutorQuestionID, QuestionText, QuestionType, Marks FROM TutorQuestions WHERE AssignmentID = @ID ORDER BY TutorQuestionID";
            using (SqlConnection conn = new SqlConnection(connStr))
            using (SqlCommand cmd = new SqlCommand(query, conn))
            {
                cmd.Parameters.AddWithValue("@ID", currentAssignmentID);
                SqlDataAdapter da = new SqlDataAdapter(cmd);
                da.Fill(dt);
            }
            gvTutorQuestions.DataSource = dt;
            gvTutorQuestions.DataBind();
        }

        // --- C: CREATE Question and Options ---
        protected void btnInsertQuestion_Click(object sender, EventArgs e)
        {
            if (!Page.IsValid)
            {
                return;
            }
            string type = ddlType.SelectedValue;
            string questionText = txtQuestionText.Text.Trim();
            int.TryParse(txtMarks.Text, out int marks); 
            if (marks == 0) marks = 1;
            

            using (SqlConnection conn = new SqlConnection(connStr))
            {
                conn.Open();
                SqlTransaction transaction = conn.BeginTransaction();
                try
                {
                    // 1. Insert into TutorQuestions table
                    string queryQuestion = @"
                        INSERT INTO TutorQuestions (AssignmentID, QuestionText, QuestionType, Marks) 
                        VALUES (@AID, @Text, @Type, @Marks);
                        SELECT SCOPE_IDENTITY();";

                    int newTutorQuestionID;
                    using (SqlCommand cmdQuestion = new SqlCommand(queryQuestion, conn, transaction))
                    {
                        cmdQuestion.Parameters.AddWithValue("@AID", currentAssignmentID);
                        cmdQuestion.Parameters.AddWithValue("@Text", questionText);
                        cmdQuestion.Parameters.AddWithValue("@Type", type);
                        cmdQuestion.Parameters.AddWithValue("@Marks", marks);
                        newTutorQuestionID = Convert.ToInt32(cmdQuestion.ExecuteScalar());
                    }

                    // 2. Insert into TutorQuestionOptions table
                    if (type == "MCQ")
                    {
                        InsertTutorOption(conn, transaction, newTutorQuestionID, txtOptionA_MCQ.Text, rbCorrectMCQ.Checked);
                        InsertTutorOption(conn, transaction, newTutorQuestionID, txtOptionB_MCQ.Text, rbCorrectMCQ_B.Checked);
                        InsertTutorOption(conn, transaction, newTutorQuestionID, txtOptionC_MCQ.Text, rbCorrectMCQ_C.Checked);
                        InsertTutorOption(conn, transaction, newTutorQuestionID, txtOptionD_MCQ.Text, rbCorrectMCQ_D.Checked);
                    }
                    else if (type == "MS")
                    {
                        InsertTutorOption(conn, transaction, newTutorQuestionID, txtOptionA_MS.Text, chkCorrectMS_A.Checked);
                        InsertTutorOption(conn, transaction, newTutorQuestionID, txtOptionB_MS.Text, chkCorrectMS_B.Checked);
                        InsertTutorOption(conn, transaction, newTutorQuestionID, txtOptionC_MS.Text, chkCorrectMS_C.Checked);
                        InsertTutorOption(conn, transaction, newTutorQuestionID, txtOptionD_MS.Text, chkCorrectMS_D.Checked);
                    }
                    else if (type == "TF")
                    {
                        InsertTutorOption(conn, transaction, newTutorQuestionID, "True", rblCorrectTF.SelectedValue == "True");
                        InsertTutorOption(conn, transaction, newTutorQuestionID, "False", rblCorrectTF.SelectedValue == "False");
                    }

                    transaction.Commit();
                    BindQuizQuestionsGrid();
                    litInsertMessage.Text = "<div class='alert alert-success mt-2'>Question added successfully!</div>";
                    txtQuestionText.Text = string.Empty; 
                }
                catch (Exception ex)
                {
                    transaction.Rollback();
                    litInsertMessage.Text = "<div class='alert alert-danger mt-2'>Insert Failed: " + ex.Message + "</div>";
                    LogManager.LogEvent(currentUsername, currentTutorID, "DB_INSERT_FAIL", ex.Message, "ManageTutorQuiz.aspx");
                }
            }
        }

        // Helper: Insert into TutorQuestionOptions
        private void InsertTutorOption(SqlConnection conn, SqlTransaction trans, int qID, string text, bool isCorrect)
        {
            if (string.IsNullOrEmpty(text.Trim()) && ddlType.SelectedValue != "TF") return;

            string query = "INSERT INTO TutorQuestionOptions (TutorQuestionID, OptionText, IsCorrect) VALUES (@QID, @Text, @Correct)";
            using (SqlCommand cmd = new SqlCommand(query, conn, trans))
            {
                cmd.Parameters.AddWithValue("@QID", qID);
                cmd.Parameters.AddWithValue("@Text", text);
                cmd.Parameters.AddWithValue("@Correct", isCorrect);
                cmd.ExecuteNonQuery();
            }
        }

        // --- U & D: GridView Events (Completed) ---

        protected void gvTutorQuestions_RowEditing(object sender, GridViewEditEventArgs e)
        {
            gvTutorQuestions.EditIndex = e.NewEditIndex;
            BindQuizQuestionsGrid();
        }

        protected void gvTutorQuestions_RowUpdating(object sender, GridViewUpdateEventArgs e)
        {
            GridViewRow row = gvTutorQuestions.Rows[e.RowIndex];
            int questionID = Convert.ToInt32(gvTutorQuestions.DataKeys[e.RowIndex].Value);

            string questionText = ((TextBox)row.FindControl("txtQuestionTextEdit")).Text.Trim();
            string questionType = ((DropDownList)row.FindControl("ddlQuestionTypeEdit")).SelectedValue;
            int.TryParse(((TextBox)row.FindControl("txtMarksEdit")).Text.Trim(), out int marks);
            if (marks == 0) marks = 1;

            string query = "UPDATE TutorQuestions SET QuestionText = @Text, QuestionType = @Type, Marks = @Marks WHERE TutorQuestionID = @ID";

            using (SqlConnection conn = new SqlConnection(connStr))
            using (SqlCommand cmd = new SqlCommand(query, conn))
            {
                cmd.Parameters.AddWithValue("@Text", questionText);
                cmd.Parameters.AddWithValue("@Type", questionType);
                cmd.Parameters.AddWithValue("@Marks", marks);
                cmd.Parameters.AddWithValue("@ID", questionID);
                try
                {
                    conn.Open();
                    cmd.ExecuteNonQuery();
                }
                catch (Exception ex)
                {
                    litInsertMessage.Text = "<div class='alert alert-danger'>Update Failed: " + ex.Message + "</div>";
                }
            }
            gvTutorQuestions.EditIndex = -1;
            BindQuizQuestionsGrid();
        }

        protected void gvTutorQuestions_RowCancelingEdit(object sender, GridViewCancelEditEventArgs e)
        {
            gvTutorQuestions.EditIndex = -1;
            BindQuizQuestionsGrid();
        }

        protected void gvTutorQuestions_RowDeleting(object sender, GridViewDeleteEventArgs e)
        {
            int questionID = Convert.ToInt32(gvTutorQuestions.DataKeys[e.RowIndex].Value);

            // Deleting the question will also auto-delete its options (ON DELETE CASCADE)
            string query = "DELETE FROM TutorQuestions WHERE TutorQuestionID = @ID";

            using (SqlConnection conn = new SqlConnection(connStr))
            using (SqlCommand cmd = new SqlCommand(query, conn))
            {
                cmd.Parameters.AddWithValue("@ID", questionID);
                try
                {
                    conn.Open();
                    cmd.ExecuteNonQuery();
                }
                catch (Exception ex)
                {
                    litInsertMessage.Text = "<div class='alert alert-danger'>Delete Failed: " + ex.Message + "</div>";
                }
            }
            BindQuizQuestionsGrid();
        }

        // --- Security & Helper Methods ---

        // Security check to ensure the tutor owns the course this assignment belongs to
        private bool VerifyAssignmentOwnership()
        {
            string query = @"
            SELECT COUNT(1) 
            FROM Assignments A
            JOIN Courses C ON A.CourseID = C.CourseID
            WHERE A.AssignmentID = @AssignmentID AND C.TutorID = @TutorID";

            using (SqlConnection conn = new SqlConnection(connStr))
            using (SqlCommand cmd = new SqlCommand(query, conn))
            {
                cmd.Parameters.AddWithValue("@AssignmentID", currentAssignmentID);
                cmd.Parameters.AddWithValue("@TutorID", currentTutorID);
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