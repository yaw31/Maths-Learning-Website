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
    public partial class ViewCourse : System.Web.UI.Page
    {
        private string connStr = ConfigurationManager.ConnectionStrings["ConnectionString"].ConnectionString;
        private int currentCourseID;
        private string currentUserID;
        private string currentUsername;
        protected void Page_Load(object sender, EventArgs e)
        {
            if (!User.Identity.IsAuthenticated)
            {
                Response.Redirect("~/Login.aspx");
                return;
            }

            currentUsername = User.Identity.Name;
            currentUserID = GetUserIDString(currentUsername);

            if (!int.TryParse(Request.QueryString["CourseID"], out currentCourseID))
            {
                litMessage.Text = "<div class='alert alert-danger'>Invalid Course ID.</div>";
                return;
            }

            if (!IsStudentEnrolled(currentUserID, currentCourseID))
            {
                LogManager.LogEvent(currentUsername, currentUserID, "ACCESS_DENIED", $"Student attempted to access CourseID {currentCourseID} (not enrolled).", "ViewCourse.aspx");
                Response.Redirect("~/AccessDenied.aspx");
                return;
            }

            if (!IsPostBack)
            {
                LoadCourseDetails();
                BindCourseModules();
                BindAssignmentsAndQuizzes();
                BindNotes();
            }
        }
        // --- 2. Data Loading Methods ---

        // Loads Course Name and Tutor Name
        private void LoadCourseDetails()
        {
            string query = @"
            SELECT C.CourseName, (T.FirstName + ' ' + T.LastName) AS TutorName 
            FROM Courses C
            JOIN Users T ON C.TutorID = T.UserID
            WHERE C.CourseID = @CourseID";

            using (SqlConnection conn = new SqlConnection(connStr))
            using (SqlCommand cmd = new SqlCommand(query, conn))
            {
                cmd.Parameters.AddWithValue("@CourseID", currentCourseID);
                conn.Open();
                SqlDataReader reader = cmd.ExecuteReader();
                if (reader.Read())
                {
                    lblCourseName.Text = reader["CourseName"].ToString();
                    lblTutorName.Text = reader["TutorName"].ToString();
                }
            }
        }
        // Binds the "Course Modules" repeater
        private void BindCourseModules()
        {
            DataTable dt = new DataTable();
            string query = @"
            SELECT M.ModuleID, M.ModuleName, M.TargetAudience, CM.CourseID
            FROM Modules M
            JOIN CourseModules CM ON M.ModuleID = CM.ModuleID
            WHERE CM.CourseID = @CourseID";

            using (SqlConnection conn = new SqlConnection(connStr))
            using (SqlCommand cmd = new SqlCommand(query, conn))
            {
                cmd.Parameters.AddWithValue("@CourseID", currentCourseID);
                SqlDataAdapter da = new SqlDataAdapter(cmd);
                da.Fill(dt);
            }
            if (dt.Rows.Count > 0)
            {
                rptCourseModules.DataSource = dt;
                rptCourseModules.DataBind();
                rptCourseModules.Visible = true;
                pnlNoModules.Visible = false;
            }
            else
            {
                rptCourseModules.Visible = false;
                pnlNoModules.Visible = true;
            }
        }
        // Binds the "Assignments & Notes" repeater
        private void BindAssignmentsAndQuizzes()
        {
            DataTable dt = new DataTable();
            // Select only Assignments and CustomQuizzes
            string query = @"
            SELECT 
                A.AssignmentID, A.Title, A.AssignmentType, A.Notes, A.DueDate,
                A.TutorFileName, A.TutorFilePath,  -- <-- ADDED THESE TWO
                CASE 
                    WHEN ASub.SubmissionID IS NOT NULL THEN 1
                    ELSE 0
                END AS HasSubmitted
            FROM Assignments A
            LEFT JOIN AssignmentSubmissions ASub ON A.AssignmentID = ASub.AssignmentID AND ASub.UserID = @UserID
            WHERE A.CourseID = @CourseID AND A.AssignmentType IN ('Assignment', 'CustomQuiz')
            ORDER BY A.DueDate";

            using (SqlConnection conn = new SqlConnection(connStr))
            using (SqlCommand cmd = new SqlCommand(query, conn))
            {
                cmd.Parameters.AddWithValue("@CourseID", currentCourseID);
                cmd.Parameters.AddWithValue("@UserID", currentUserID);
                SqlDataAdapter da = new SqlDataAdapter(cmd);
                da.Fill(dt);
            }

            if (dt.Rows.Count > 0)
            {
                rptAssignments.DataSource = dt;
                rptAssignments.DataBind();
                pnlNoAssignments.Visible = false;
                rptAssignments.Visible = true;
            }
            else
            {
                pnlNoAssignments.Visible = true;
                rptAssignments.Visible = false;
            }
        }
        private void BindNotes()
        {
            DataTable dt = new DataTable();
            // Select only Notes
            string query = @"SELECT Title, Notes 
                   FROM Assignments 
                   WHERE CourseID = @CourseID AND AssignmentType = 'Notes' 
                   ORDER BY AssignmentID";

            using (SqlConnection conn = new SqlConnection(connStr))
            using (SqlCommand cmd = new SqlCommand(query, conn))
            {
                cmd.Parameters.AddWithValue("@CourseID", currentCourseID);
                SqlDataAdapter da = new SqlDataAdapter(cmd);
                da.Fill(dt);
            }

            if (dt.Rows.Count > 0)
            {
                rptNotes.DataSource = dt;
                rptNotes.DataBind();
                pnlNoNotes.Visible = false;
                rptNotes.Visible = true;
            }
            else
            {
                pnlNoNotes.Visible = true;
                rptNotes.Visible = false;
            }
        }
        // --- 3. Security Helper Methods ---

        // Checks if this student is actually enrolled in this specific course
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
        // These helpers generate the correct link and text for the buttons
        public string GetStudentActionUrl(object assignmentID, object assignmentType)
        {
            string type = assignmentType.ToString();
            if (type == "CustomQuiz")
            {
                return $"TakeTutorQuiz.aspx?AssignmentID={assignmentID}";
            }
            if (type == "Assignment")
            {
                return $"SubmitAssignment.aspx?AssignmentID={assignmentID}";
            }
            return "#";
        }

        public string GetStudentActionText(object assignmentType, object hasSubmitted)
        {
            bool submitted = Convert.ToBoolean(hasSubmitted);
            string type = assignmentType.ToString();

            if (type == "CustomQuiz")
            {
                return submitted ? "Re-attempt Quiz" : "Start Custom Quiz";
            }
            if (type == "Assignment")
            {
                return submitted ? "View/Update Submission" : "View/Submit Assignment";
            }
            return "";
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