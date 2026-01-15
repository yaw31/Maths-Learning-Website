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
    public partial class TutorStudentProgress : System.Web.UI.Page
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
                BindStudentProgressGrid(currentTutorID);
            }
        }

        // --- This method is moved from TutorDashboard.aspx.cs ---
        private void BindStudentProgressGrid(string tutorID)
        {
            DataTable dt = new DataTable();
            string query = @"
            SELECT 
                U.UserID, U.Username, U.FirstName, U.LastName, 
                C.CourseID, C.CourseName,
                M.ModuleName, SP.ProgressPercent,
                COALESCE(
                    (SELECT AVG(Score) FROM Scores WHERE UserID = U.UserID AND ModuleID = M.ModuleID AND CourseID = C.CourseID), 
                    0.0
                ) AS AverageScore
            FROM Users U
            JOIN StudentProgress SP ON U.UserID = SP.UserID
            JOIN Courses C ON SP.CourseID = C.CourseID
            JOIN Modules M ON SP.ModuleID = M.ModuleID
            WHERE C.TutorID = @TutorID
            ORDER BY U.LastName, C.CourseName";

            using (SqlConnection conn = new SqlConnection(connStr))
            using (SqlCommand cmd = new SqlCommand(query, conn))
            {
                cmd.Parameters.AddWithValue("@TutorID", tutorID);
                try
                {
                    conn.Open();
                    SqlDataAdapter da = new SqlDataAdapter(cmd);
                    da.Fill(dt);
                }
                catch (Exception ex)
                {
                    litMessage.Text = "<div class='alert alert-danger'>Error loading student data: " + ex.Message + "</div>";
                }
            }
            gvStudentProgress.DataSource = dt;
            gvStudentProgress.DataBind();
        }
        private string GetUserRoleFromDatabase(string username)
        {
            string role = null;
            string query = "SELECT Role FROM Users WHERE Username = @Username";
            using (SqlConnection conn = new SqlConnection(connStr))
            using (SqlCommand cmd = new SqlCommand(query, conn))
            {
                cmd.Parameters.AddWithValue("@Username", username);
                try { conn.Open(); object result = cmd.ExecuteScalar(); if (result != null) { role = result.ToString().Trim(); } }
                catch (Exception ex) { System.Diagnostics.Debug.WriteLine(ex.Message); }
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
                try { conn.Open(); object result = cmd.ExecuteScalar(); if (result != null) { userID = result.ToString().Trim(); } }
                catch (Exception ex) { System.Diagnostics.Debug.WriteLine(ex.Message); }
            }
            return userID;
        }
    }
}