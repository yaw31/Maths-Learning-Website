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
    public partial class CompetitionQuestionManager : System.Web.UI.Page
    {
        private string connStr = ConfigurationManager.ConnectionStrings["ConnectionString"].ConnectionString;
        private int currentCompetitionID;
        private string currentUserID;
        private string currentUsername;

        protected void Page_Load(object sender, EventArgs e)
        {
            if (!int.TryParse(Request.QueryString["CompetitionID"], out currentCompetitionID))
            {
                Response.Redirect("~/CompetitionManager.aspx");
                return;
            }

            // (Security check is unchanged)
            if (!User.Identity.IsAuthenticated) { Response.Redirect("~/Login.aspx"); return; }
            currentUsername = User.Identity.Name;
            currentUserID = GetUserIDString(currentUsername);
            string userRole = GetUserRoleFromDatabase(currentUsername);
            if (userRole?.ToLower() != "contentadmin" && userRole?.ToLower() != "systemadmin")
            {
                Response.Redirect("~/AccessDenied.aspx");
                return;
            }

            if (!IsPostBack)
            {
                LoadCompetitionDetails(); // <-- RENAMED
                BindCompQuestionsGrid();
                pnlOptionsMCQ.Visible = true;
                pnlOptionsMS.Visible = false;
                pnlOptionsTF.Visible = false;
            }
        }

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

        private void LoadCompetitionDetails()
        {
            string query = "SELECT Title FROM Competitions WHERE CompetitionID = @ID";
            using (SqlConnection conn = new SqlConnection(connStr))
            using (SqlCommand cmd = new SqlCommand(query, conn))
            {
                cmd.Parameters.AddWithValue("@ID", currentCompetitionID);
                conn.Open();
                object result = cmd.ExecuteScalar();
                if (result != null)
                {
                    lblCompetitionTitle.Text = result.ToString(); // This label still works
                }
            }
        }

        private void BindCompQuestionsGrid()
        {
            DataTable dt = new DataTable();
            string query = "SELECT CompetitionQuestionID, QuestionText, QuestionType, Marks FROM CompetitionQuestions WHERE CompetitionID = @ID ORDER BY CompetitionQuestionID";
            using (SqlConnection conn = new SqlConnection(connStr))
            using (SqlCommand cmd = new SqlCommand(query, conn))
            {
                cmd.Parameters.AddWithValue("@ID", currentCompetitionID);
                SqlDataAdapter da = new SqlDataAdapter(cmd);
                da.Fill(dt);
            }
            gvCompetitionQuestions.DataSource = dt;
            gvCompetitionQuestions.DataBind();
        }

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
                    string queryQuestion = @"
                        INSERT INTO CompetitionQuestions (CompetitionID, QuestionText, QuestionType, Marks) 
                        VALUES (@CompID, @Text, @Type, @Marks);
                        SELECT SCOPE_IDENTITY();";
                    int newQuestionID;
                    using (SqlCommand cmdQuestion = new SqlCommand(queryQuestion, conn, transaction))
                    {
                        cmdQuestion.Parameters.AddWithValue("@CompID", currentCompetitionID);
                        cmdQuestion.Parameters.AddWithValue("@Text", questionText);
                        cmdQuestion.Parameters.AddWithValue("@Type", type);
                        cmdQuestion.Parameters.AddWithValue("@Marks", marks);
                        newQuestionID = Convert.ToInt32(cmdQuestion.ExecuteScalar());
                    }

                    // 2. Insert into CompetitionQuestionOptions table
                    if (type == "MCQ")
                    {
                        InsertCompOption(conn, transaction, newQuestionID, txtOptionA_MCQ.Text, rbCorrectMCQ.Checked);
                        InsertCompOption(conn, transaction, newQuestionID, txtOptionB_MCQ.Text, rbCorrectMCQ_B.Checked);
                        InsertCompOption(conn, transaction, newQuestionID, txtOptionC_MCQ.Text, rbCorrectMCQ_C.Checked);
                        InsertCompOption(conn, transaction, newQuestionID, txtOptionD_MCQ.Text, rbCorrectMCQ_D.Checked);
                    }
                    else if (type == "MS")
                    {
                        InsertCompOption(conn, transaction, newQuestionID, txtOptionA_MS.Text, chkCorrectMS_A.Checked);
                        InsertCompOption(conn, transaction, newQuestionID, txtOptionB_MS.Text, chkCorrectMS_B.Checked);
                        InsertCompOption(conn, transaction, newQuestionID, txtOptionC_MS.Text, chkCorrectMS_C.Checked);
                        InsertCompOption(conn, transaction, newQuestionID, txtOptionD_MS.Text, chkCorrectMS_D.Checked);
                    }
                    else if (type == "TF")
                    {
                        InsertCompOption(conn, transaction, newQuestionID, "True", rblCorrectTF.SelectedValue == "True");
                        InsertCompOption(conn, transaction, newQuestionID, "False", rblCorrectTF.SelectedValue == "False");
                    }

                    // 3. Commit the transaction
                    transaction.Commit();

                    
                    BindCompQuestionsGrid();
                    litInsertMessage.Text = "<div class='alert alert-success mt-2'>Question added successfully!</div>";
                    txtQuestionText.Text = string.Empty;
                }
                catch (Exception ex)
                {
                    transaction.Rollback();
                    litInsertMessage.Text = "<div class='alert alert-danger mt-2'>Insert Failed: " + ex.Message + "</div>";
                    LogManager.LogEvent(currentUsername, currentUserID, "DB_INSERT_FAIL", ex.Message, "CompetitionQuestionManager.aspx");
                }
            }
        }

        // --- *** RENAMED & MODIFIED *** ---
        private void InsertCompOption(SqlConnection conn, SqlTransaction trans, int qID, string text, bool isCorrect)
        {
            if (string.IsNullOrEmpty(text.Trim()) && ddlType.SelectedValue != "TF") return;
            string query = "INSERT INTO CompetitionQuestionOptions (CompetitionQuestionID, OptionText, IsCorrect) VALUES (@QID, @Text, @Correct)";
            using (SqlCommand cmd = new SqlCommand(query, conn, trans))
            {
                cmd.Parameters.AddWithValue("@QID", qID);
                cmd.Parameters.AddWithValue("@Text", text);
                cmd.Parameters.AddWithValue("@Correct", isCorrect);
                cmd.ExecuteNonQuery();
            }
        }

        // --- *** RENAMED *** ---
        protected void gvCompetitionQuestions_RowEditing(object sender, GridViewEditEventArgs e)
        {
            gvCompetitionQuestions.EditIndex = e.NewEditIndex;
            BindCompQuestionsGrid();
        }

        // --- *** RENAMED & MODIFIED *** ---
        protected void gvCompetitionQuestions_RowUpdating(object sender, GridViewUpdateEventArgs e)
        {
            GridViewRow row = gvCompetitionQuestions.Rows[e.RowIndex];
            int questionID = Convert.ToInt32(gvCompetitionQuestions.DataKeys[e.RowIndex].Value);
            string questionText = ((TextBox)row.FindControl("txtQuestionTextEdit")).Text.Trim();
            string questionType = ((DropDownList)row.FindControl("ddlQuestionTypeEdit")).SelectedValue;
            int.TryParse(((TextBox)row.FindControl("txtMarksEdit")).Text.Trim(), out int marks);
            if (marks == 0) marks = 1;

            string query = "UPDATE CompetitionQuestions SET QuestionText = @Text, QuestionType = @Type, Marks = @Marks WHERE CompetitionQuestionID = @ID";

            using (SqlConnection conn = new SqlConnection(connStr))
            using (SqlCommand cmd = new SqlCommand(query, conn))
            {
                cmd.Parameters.AddWithValue("@Text", questionText);
                cmd.Parameters.AddWithValue("@Type", questionType);
                cmd.Parameters.AddWithValue("@Marks", marks);
                cmd.Parameters.AddWithValue("@ID", questionID);
                try { conn.Open(); cmd.ExecuteNonQuery(); }
                catch (Exception ex) { litInsertMessage.Text = "<div class='alert alert-danger'>Update Failed: " + ex.Message + "</div>"; }
            }
            gvCompetitionQuestions.EditIndex = -1;
            BindCompQuestionsGrid();
        }

        // --- *** RENAMED *** ---
        protected void gvCompetitionQuestions_RowCancelingEdit(object sender, GridViewCancelEditEventArgs e)
        {
            gvCompetitionQuestions.EditIndex = -1;
            BindCompQuestionsGrid();
        }

        // --- *** RENAMED & MODIFIED *** ---
        protected void gvCompetitionQuestions_RowDeleting(object sender, GridViewDeleteEventArgs e)
        {
            int questionID = Convert.ToInt32(gvCompetitionQuestions.DataKeys[e.RowIndex].Value);
            string query = "DELETE FROM CompetitionQuestions WHERE CompetitionQuestionID = @ID";
            using (SqlConnection conn = new SqlConnection(connStr))
            using (SqlCommand cmd = new SqlCommand(query, conn))
            {
                cmd.Parameters.AddWithValue("@ID", questionID);
                try { conn.Open(); cmd.ExecuteNonQuery(); }
                catch (Exception ex) { litInsertMessage.Text = "<div class='alert alert-danger'>Delete Failed: " + ex.Message + "</div>"; }
            }
            BindCompQuestionsGrid();
        }

        // --- 4. *** ADDED SECURITY HELPER METHODS *** ---

        private string GetUserRoleFromDatabase(string username)
        {
            string role = null;
            string connStr = ConfigurationManager.ConnectionStrings["ConnectionString"].ConnectionString;

            using (SqlConnection conn = new SqlConnection(connStr))
            {
                string query = "SELECT Role FROM Users WHERE Username = @Username";
                SqlCommand cmd = new SqlCommand(query, conn);
                cmd.Parameters.AddWithValue("@Username", username);

                try
                {
                    conn.Open();
                    object result = cmd.ExecuteScalar();
                    if (result != null)
                    {
                        role = result.ToString();
                    }
                }
                catch (Exception ex)
                {
                    // Log the exception
                    System.Diagnostics.Debug.WriteLine("DB Error retrieving admin role: " + ex.Message);
                }
            }
            return role;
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