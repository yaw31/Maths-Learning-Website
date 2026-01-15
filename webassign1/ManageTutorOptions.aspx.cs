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
    public partial class ManageTutorOptions : System.Web.UI.Page
    {
        private string connStr = ConfigurationManager.ConnectionStrings["ConnectionString"].ConnectionString;
        private int currentTutorQuestionID;
        private int currentAssignmentID;
        private string currentTutorID;
        private string currentUsername;
        protected void Page_Load(object sender, EventArgs e)
        {
   
            if (!int.TryParse(Request.QueryString["TutorQuestionID"], out currentTutorQuestionID))
            {
                Response.Redirect("~/TutorDashboard.aspx");
                return;
            }

            if (!User.Identity.IsAuthenticated)
            {
                Response.Redirect("~/Login.aspx");
                return;
            }

            currentUsername = User.Identity.Name;
            currentTutorID = GetUserIDString(currentUsername);

            // Security check to ensure this TutorQuestionID belongs to the logged-in tutor
            if (!VerifyQuestionOwnership())
            {
                LogManager.LogEvent(currentUsername, currentTutorID, "ACCESS_DENIED", $"Tutor attempted to access TutorQuestionID {currentTutorQuestionID} (not owned).", "ManageTutorOptions.aspx");
                Response.Redirect("~/AccessDenied.aspx");
                return;
            }

            if (!IsPostBack)
            {
                LoadQuestionText();
                BindOptionsGrid();
            }
        }
        // Load the question text at the top of the page
        private void LoadQuestionText()
        {
            string query = "SELECT QuestionText, AssignmentID FROM TutorQuestions WHERE TutorQuestionID = @QID";
            using (SqlConnection conn = new SqlConnection(connStr))
            using (SqlCommand cmd = new SqlCommand(query, conn))
            {
                cmd.Parameters.AddWithValue("@QID", currentTutorQuestionID);
                conn.Open();
                SqlDataReader reader = cmd.ExecuteReader();
                if (reader.Read())
                {
                    lblQuestionText.Text = "Options for: " + reader["QuestionText"].ToString();
                    currentAssignmentID = Convert.ToInt32(reader["AssignmentID"]);
                    lnkBackToQuiz.NavigateUrl = $"~/ManageTutorQuiz.aspx?AssignmentID={currentAssignmentID}";
                }
            }
        }

        // Bind the GridView with existing options
        private void BindOptionsGrid()
        {
            DataTable dt = new DataTable();
            string query = "SELECT TutorOptionID, OptionText, IsCorrect FROM TutorQuestionOptions WHERE TutorQuestionID = @QID";
            using (SqlConnection conn = new SqlConnection(connStr))
            using (SqlCommand cmd = new SqlCommand(query, conn))
            {
                cmd.Parameters.AddWithValue("@QID", currentTutorQuestionID);
                conn.Open();
                SqlDataAdapter da = new SqlDataAdapter(cmd);
                da.Fill(dt);
            }
            gvTutorOptions.DataSource = dt;
            gvTutorOptions.DataBind();
        }

        // C: Create
        protected void btnInsertOption_Click(object sender, EventArgs e)
        {
            if (!Page.IsValid)
            {
                return;
            }

            string optionText = txtOptionText.Text;
            bool isCorrect = chkIsCorrect.Checked;

            string query = "INSERT INTO TutorQuestionOptions (TutorQuestionID, OptionText, IsCorrect) VALUES (@QID, @Text, @Correct)";
            using (SqlConnection conn = new SqlConnection(connStr))
            using (SqlCommand cmd = new SqlCommand(query, conn))
            {
                cmd.Parameters.AddWithValue("@QID", currentTutorQuestionID);
                cmd.Parameters.AddWithValue("@Text", optionText);
                cmd.Parameters.AddWithValue("@Correct", isCorrect);
                conn.Open();
                cmd.ExecuteNonQuery();
            }
            BindOptionsGrid();
            txtOptionText.Text = string.Empty;
            chkIsCorrect.Checked = false;
        }

        // U: Update
        protected void gvTutorOptions_RowEditing(object sender, GridViewEditEventArgs e)
        {
            gvTutorOptions.EditIndex = e.NewEditIndex;
            BindOptionsGrid();
        }

        protected void gvTutorOptions_RowUpdating(object sender, GridViewUpdateEventArgs e)
        {
            GridViewRow row = gvTutorOptions.Rows[e.RowIndex];
            int optionID = Convert.ToInt32(gvTutorOptions.DataKeys[e.RowIndex].Value);

            string optionText = ((TextBox)row.FindControl("txtOptionTextEdit")).Text;
            bool isCorrect = ((CheckBox)row.FindControl("chkIsCorrectEdit")).Checked;

            string query = "UPDATE TutorQuestionOptions SET OptionText = @Text, IsCorrect = @Correct WHERE TutorOptionID = @OID";
            using (SqlConnection conn = new SqlConnection(connStr))
            using (SqlCommand cmd = new SqlCommand(query, conn))
            {
                cmd.Parameters.AddWithValue("@Text", optionText);
                cmd.Parameters.AddWithValue("@Correct", isCorrect);
                cmd.Parameters.AddWithValue("@OID", optionID);
                conn.Open();
                cmd.ExecuteNonQuery();
            }
            gvTutorOptions.EditIndex = -1;
            BindOptionsGrid();
        }

        protected void gvTutorOptions_RowCancelingEdit(object sender, GridViewCancelEditEventArgs e)
        {
            gvTutorOptions.EditIndex = -1;
            BindOptionsGrid();
        }

        // D: Delete
        protected void gvTutorOptions_RowDeleting(object sender, GridViewDeleteEventArgs e)
        {
            int optionID = Convert.ToInt32(gvTutorOptions.DataKeys[e.RowIndex].Value);
            string query = "DELETE FROM TutorQuestionOptions WHERE TutorOptionID = @OID";
            using (SqlConnection conn = new SqlConnection(connStr))
            using (SqlCommand cmd = new SqlCommand(query, conn))
            {
                cmd.Parameters.AddWithValue("@OID", optionID);
                conn.Open();
                cmd.ExecuteNonQuery();
            }
            BindOptionsGrid();
        }
        private bool VerifyQuestionOwnership()
        {
            // This query joins TutorQuestions -> Assignments -> Courses
            // to see if the TutorID on the Course matches the current user.
            string query = @"
            SELECT COUNT(1)
            FROM TutorQuestions TQ
            JOIN Assignments A ON TQ.AssignmentID = A.AssignmentID
            JOIN Courses C ON A.CourseID = C.CourseID
            WHERE TQ.TutorQuestionID = @TutorQuestionID 
              AND C.TutorID = @TutorID";

            using (SqlConnection conn = new SqlConnection(connStr))
            using (SqlCommand cmd = new SqlCommand(query, conn))
            {
                cmd.Parameters.AddWithValue("@TutorQuestionID", currentTutorQuestionID);
                cmd.Parameters.AddWithValue("@TutorID", currentTutorID);
                try
                {
                    conn.Open();
                    int count = (int)cmd.ExecuteScalar();
                    return (count > 0); 
                }
                catch (Exception ex)
                {
      
                    LogManager.LogEvent(User.Identity.Name, currentTutorID, "DB_SECURITY_CHECK_FAIL", ex.Message, "ManageTutorOptions.aspx");
                    return false;
                }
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
