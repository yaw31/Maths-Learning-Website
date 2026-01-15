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
    public partial class TutorCourseList : System.Web.UI.Page
    {
        private string connStr = ConfigurationManager.ConnectionStrings["ConnectionString"].ConnectionString;
        private string currentTutorID = null;

        protected void Page_Load(object sender, EventArgs e)
        {
            // --- Security Check ---
            if (!User.Identity.IsAuthenticated)
            {
                Response.Redirect("~/Login.aspx");
                return;
            }
            string username = User.Identity.Name;
            string userRole = GetUserRoleFromDatabase(username);
            if (userRole?.ToLower() != "tutor")
            {
                Response.Redirect("~/AccessDenied.aspx");
                return;
            }
            currentTutorID = GetUserIDString(username);
            // --- End Security Check ---

            if (!IsPostBack)
            {
                BindCoursesGrid();
            }
        }

        // --- All of these methods are moved from TutorDashboard.aspx.cs ---

        private void BindCoursesGrid()
        {
            DataTable dt = new DataTable();
            string query = "SELECT CourseID, CourseName, CourseCode, IsPublic FROM Courses WHERE TutorID = @TutorID ORDER BY CourseName";
            using (SqlConnection conn = new SqlConnection(connStr))
            using (SqlCommand cmd = new SqlCommand(query, conn))
            {
                cmd.Parameters.AddWithValue("@TutorID", currentTutorID);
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
            gvCourses.DataSource = dt;
            gvCourses.DataBind();
        }

        protected void btnCreateCourse_Click(object sender, EventArgs e)
        {
            if (!Page.IsValid) return; 

            string courseName = txtCourseName.Text.Trim();
            bool isPublic = chkIsPublic.Checked;
            string courseCode = Guid.NewGuid().ToString().Substring(0, 6).ToUpper();
            string query = "INSERT INTO Courses (TutorID, CourseName, CourseCode, IsPublic) VALUES (@TutorID, @Name, @Code, @Public)";

            using (SqlConnection conn = new SqlConnection(connStr))
            using (SqlCommand cmd = new SqlCommand(query, conn))
            {
                cmd.Parameters.AddWithValue("@TutorID", currentTutorID);
                cmd.Parameters.AddWithValue("@Name", courseName);
                cmd.Parameters.AddWithValue("@Code", courseCode);
                cmd.Parameters.AddWithValue("@Public", isPublic);
                try
                {
                    conn.Open();
                    cmd.ExecuteNonQuery();
                    litMessage.Text = $"<div class='alert alert-success'>Course '{courseName}' created successfully with code {courseCode}.</div>";
                }
                catch (Exception ex)
                {
                    litMessage.Text = "<div class='alert alert-danger'>Error creating course: " + ex.Message + "</div>";
                }
            }
            BindCoursesGrid();
            txtCourseName.Text = string.Empty;
            chkIsPublic.Checked = false;
        }

        protected void gvCourses_RowDeleting(object sender, GridViewDeleteEventArgs e)
        {
            int courseID = Convert.ToInt32(gvCourses.DataKeys[e.RowIndex].Value);
            string query = "DELETE FROM Courses WHERE CourseID = @CourseID AND TutorID = @TutorID";
            using (SqlConnection conn = new SqlConnection(connStr))
            using (SqlCommand cmd = new SqlCommand(query, conn))
            {
                cmd.Parameters.AddWithValue("@CourseID", courseID);
                cmd.Parameters.AddWithValue("@TutorID", currentTutorID);
                try
                {
                    conn.Open();
                    cmd.ExecuteNonQuery();
                }
                catch (Exception ex)
                {
                    litMessage.Text = "<div class='alert alert-danger'>Error deleting course: " + ex.Message + "</div>";
                }
            }
            BindCoursesGrid();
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
    }
}