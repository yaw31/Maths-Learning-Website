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
    public partial class MyCourses : System.Web.UI.Page
    {
        private string connStr = ConfigurationManager.ConnectionStrings["ConnectionString"].ConnectionString;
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
            string userRole = GetUserRoleFromDatabase(currentUsername);

            if (userRole?.ToLower() != "student")
            {
                Response.Redirect("~/AccessDenied.aspx");
                return;
            }

            if (!IsPostBack)
            {
                BindMyCourses();
            }

        }
        // --- R: READ (Bind Student's Enrolled Courses) ---
        private void BindMyCourses()
        {
            DataTable dt = new DataTable();
            // This query finds all *distinct* courses the student is in
            string query = @"
            SELECT DISTINCT
                C.CourseID,
                C.CourseName,
                (T.FirstName + ' ' + T.LastName) AS TutorName
            FROM StudentProgress SP
            JOIN Courses C ON SP.CourseID = C.CourseID
            JOIN Users T ON C.TutorID = T.UserID
            WHERE SP.UserID = @UserID AND SP.CourseID IS NOT NULL
            ORDER BY C.CourseName";

            using (SqlConnection conn = new SqlConnection(connStr))
            using (SqlCommand cmd = new SqlCommand(query, conn))
            {
                cmd.Parameters.AddWithValue("@UserID", currentUserID);
                try
                {
                    conn.Open();
                    SqlDataAdapter da = new SqlDataAdapter(cmd);
                    da.Fill(dt);
                }
                catch (Exception ex)
                {
                    litMessage.Text = "<div class='alert alert-danger'>Error loading courses: " + ex.Message + "</div>";
                }
            }

            if (dt.Rows.Count > 0)
            {
                rptMyCourses.DataSource = dt;
                rptMyCourses.DataBind();
                rptMyCourses.Visible = true;
                pnlNoCourses.Visible = false;
            }
            else
            {
                // No courses found, hide the repeater and show the panel
                rptMyCourses.Visible = false;
                pnlNoCourses.Visible = true;
            }
        }
        // --- C: CREATE (Join Course Button) ---
        protected void btnJoinCourse_Click(object sender, EventArgs e)
        {
            string courseCode = txtCourseCode.Text.Trim();
            if (string.IsNullOrEmpty(courseCode))
            {
                litMessage.Text = "<div class='alert alert-warning'>Please enter a course code.</div>";
                return;
            }

            // 1. Find the CourseID and its modules from the code
            int foundCourseID = 0;
            DataTable dtModules = new DataTable();

            using (SqlConnection conn = new SqlConnection(connStr))
            {
                conn.Open();
                // Find the CourseID
                string courseQuery = "SELECT CourseID FROM Courses WHERE CourseCode = @CourseCode AND IsPublic = 1";
                using (SqlCommand cmd = new SqlCommand(courseQuery, conn))
                {
                    cmd.Parameters.AddWithValue("@CourseCode", courseCode);
                    object result = cmd.ExecuteScalar();
                    if (result != null)
                    {
                        foundCourseID = Convert.ToInt32(result);
                    }
                }

                if (foundCourseID == 0)
                {
                    litMessage.Text = "<div class='alert alert-danger'>Invalid or private course code. Please try again.</div>";
                    return;
                }

                // 2. Get all modules for that course
                string modulesQuery = "SELECT ModuleID FROM CourseModules WHERE CourseID = @CourseID";
                using (SqlCommand cmd = new SqlCommand(modulesQuery, conn))
                {
                    cmd.Parameters.AddWithValue("@CourseID", foundCourseID);
                    SqlDataAdapter da = new SqlDataAdapter(cmd);
                    da.Fill(dtModules);
                }
            }
            // Check if any modules were found.
            if (dtModules.Rows.Count == 0)
            {
                litMessage.Text = "<div class='alert alert-warning'>This course is valid, but the tutor has not added any modules to it yet.</div>";
                return; 
            }
     
            try
            {
                using (SqlConnection conn = new SqlConnection(connStr))
                {
                    conn.Open();
                    foreach (DataRow row in dtModules.Rows)
                    {
                        string moduleID = row["ModuleID"].ToString().Trim();
                        int progressToInsert = 0;

                        // Check for 100% self-study progress
                        string checkQuery = "SELECT ProgressPercent FROM StudentProgress WHERE UserID = @UserID AND ModuleID = @ModuleID AND CourseID IS NULL";
                        using (SqlCommand checkCmd = new SqlCommand(checkQuery, conn))
                        {
                            checkCmd.Parameters.AddWithValue("@UserID", currentUserID);
                            checkCmd.Parameters.AddWithValue("@ModuleID", moduleID);
                            object result = checkCmd.ExecuteScalar();
                            if (result != null && Convert.ToInt32(result) == 100)
                            {
                                progressToInsert = 100;
                            }
                        }

                        // Insert the new tutor-led record
                        string insertQuery = "INSERT INTO StudentProgress (UserID, ModuleID, ProgressPercent, CourseID) VALUES (@UserID, @ModuleID, @Progress, @CourseID)";
                        using (SqlCommand insertCmd = new SqlCommand(insertQuery, conn))
                        {
                            insertCmd.Parameters.AddWithValue("@UserID", currentUserID);
                            insertCmd.Parameters.AddWithValue("@ModuleID", moduleID);
                            insertCmd.Parameters.AddWithValue("@Progress", progressToInsert);
                            insertCmd.Parameters.AddWithValue("@CourseID", foundCourseID);
                            insertCmd.ExecuteNonQuery();
                        }
                    }
                }
                litMessage.Text = "<div class='alert alert-success'>Successfully joined course!</div>";
            }
            catch (SqlException ex)
            {
                if (ex.Number == 2627) // Unique key violation
                {
                    litMessage.Text = "<div class='alert alert-warning'>You are already enrolled in this course.</div>";
                }
                else
                {
                    litMessage.Text = "<div class='alert alert-danger'>SQL Error: " + ex.Message + "</div>";
                }
            }

            BindMyCourses(); 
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