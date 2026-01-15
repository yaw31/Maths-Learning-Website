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
    public partial class TutorDashboard : System.Web.UI.Page
    {
        private string connStr = ConfigurationManager.ConnectionStrings["ConnectionString"].ConnectionString;
        

        protected void Page_Load(object sender, EventArgs e)
        {
            // --- Security Check (Unchanged) ---
            if (!User.Identity.IsAuthenticated)
            {
                Response.Redirect("~/Login.aspx");
                return;
            }

            string username = User.Identity.Name;
            string userRole = GetUserRoleFromDatabase(username);

            if (userRole?.ToLower() != "tutor")
            {
                LogManager.LogEvent(username, GetUserIDString(username), "ACCESS_DENIED", "Attempted to access TutorDashboard.", "TutorDashboard.aspx");
                Response.Redirect("~/AccessDenied.aspx");
                return;
            }

            lblTutorName.Text = username;

        }

        // --- New Button Click Events ---

        protected void btnManageCourses_Click(object sender, EventArgs e)
        {
            // We will create this page in the next step
            Response.Redirect("~/TutorCourseList.aspx");
        }

        protected void btnViewProgress_Click(object sender, EventArgs e)
        {
            // We will create this page in the next step
            Response.Redirect("~/TutorStudentProgress.aspx");
        }


        // --- Helper Methods (Unchanged, needed for security) ---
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