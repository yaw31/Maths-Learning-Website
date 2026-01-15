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
    public partial class GradeAssignment : System.Web.UI.Page
    {
        private string connStr = ConfigurationManager.ConnectionStrings["ConnectionString"].ConnectionString;
        private int currentAssignmentID;
        private string currentTutorID;
        protected void Page_Load(object sender, EventArgs e)
        {
            // --- 1. Security & Setup ---
            if (!User.Identity.IsAuthenticated)
            {
                Response.Redirect("~/Login.aspx");
                return;
            }

            currentTutorID = GetUserIDString(User.Identity.Name); // Get Tutor's NCHAR ID

            if (!int.TryParse(Request.QueryString["AssignmentID"], out currentAssignmentID))
            {
                litMessage.Text = "<div class='alert alert-danger'>Invalid Assignment ID.</div>";
                return;
            }

            // --- 2. Security Check: Does this tutor own this assignment? ---
            if (!IsPostBack)
            {
                if (!VerifyAssignmentOwnership())
                {
                    LogManager.LogEvent(User.Identity.Name, currentTutorID, "ACCESS_DENIED", $"Tutor attempted to access AssignmentID {currentAssignmentID} (not owned).", "GradeAssignment.aspx");
                    Response.Redirect("~/AccessDenied.aspx");
                    return;
                }

                LoadAssignmentDetails();
                BindSubmissionsGrid();
            }
        }
        // --- Data Loading Methods ---

        private void LoadAssignmentDetails()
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
                    // Set the "Back" button link to the correct CourseManager page
                    lnkBackToCourse.NavigateUrl = $"~/CourseManager.aspx?CourseID={reader["CourseID"]}";
                }
            }
        }
        private void BindSubmissionsGrid()
        {
            DataTable dt = new DataTable();
            // Join Submissions with Users to get student's name
            string query = @"
            SELECT 
                S.SubmissionID, 
                U.Username, 
                S.SubmissionDate, 
                S.SubmissionText,
                S.FileName,         
                S.FilePath,                   
                S.TutorGrade, 
                S.TutorFeedback
            FROM AssignmentSubmissions S
            JOIN Users U ON S.UserID = U.UserID
            WHERE S.AssignmentID = @AssignmentID
            ORDER BY S.SubmissionDate DESC";

            using (SqlConnection conn = new SqlConnection(connStr))
            using (SqlCommand cmd = new SqlCommand(query, conn))
            {
                cmd.Parameters.AddWithValue("@AssignmentID", currentAssignmentID);
                SqlDataAdapter da = new SqlDataAdapter(cmd);
                da.Fill(dt);
            }
            gvSubmissions.DataSource = dt;
            gvSubmissions.DataBind();
        }
        // --- GridView Event Handlers (CRUD) ---

        protected void gvSubmissions_RowEditing(object sender, GridViewEditEventArgs e)
        {
            gvSubmissions.EditIndex = e.NewEditIndex;
            BindSubmissionsGrid();
        }
        protected void gvSubmissions_RowUpdating(object sender, GridViewUpdateEventArgs e)
        {
            GridViewRow row = gvSubmissions.Rows[e.RowIndex];
            int submissionID = Convert.ToInt32(gvSubmissions.DataKeys[e.RowIndex].Value);

            // Get the new grade and feedback from the textboxes
            string grade = ((TextBox)row.FindControl("txtTutorGrade")).Text.Trim();
            string feedback = ((TextBox)row.FindControl("txtTutorFeedback")).Text.Trim();

            string query = @"
            UPDATE AssignmentSubmissions 
            SET TutorGrade = @Grade, TutorFeedback = @Feedback 
            WHERE SubmissionID = @SubID";

            using (SqlConnection conn = new SqlConnection(connStr))
            using (SqlCommand cmd = new SqlCommand(query, conn))
            {
                cmd.Parameters.AddWithValue("@Grade", grade);
                cmd.Parameters.AddWithValue("@Feedback", feedback);
                cmd.Parameters.AddWithValue("@SubID", submissionID);
                try
                {
                    conn.Open();
                    cmd.ExecuteNonQuery();
                    litMessage.Text = "<div class='alert alert-success'>Grade saved successfully.</div>";
                }
                catch (Exception ex)
                {
                    litMessage.Text = "<div class='alert alert-danger'>Error saving grade: " + ex.Message + "</div>";
                    LogManager.LogEvent(User.Identity.Name, currentTutorID, "DB_UPDATE_FAIL", "Failed to grade submission: " + ex.Message, "GradeAssignment.aspx");
                }
            }

            gvSubmissions.EditIndex = -1;
            BindSubmissionsGrid();
        }
        protected void gvSubmissions_RowCancelingEdit(object sender, GridViewCancelEditEventArgs e)
        {
            gvSubmissions.EditIndex = -1;
            BindSubmissionsGrid();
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
                return (count > 0); // Returns true if the tutor owns this assignment
            }
        }
        // Helper to truncate text for display
        public string Truncate(object value, int maxLength)
        {
            string text = Convert.ToString(value);
            if (string.IsNullOrEmpty(text)) return string.Empty;
            if (text.Length <= maxLength) return text;
            return text.Substring(0, maxLength) + "...";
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