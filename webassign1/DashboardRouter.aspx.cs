using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data.SqlClient;
using System.Linq;
using System.Web;
using System.Web.Security;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace webassign1
{
    public partial class DashboardRouter : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            // 1. Check if the user is authenticated (logged in)
            if (User.Identity.IsAuthenticated)
            {
                string username = User.Identity.Name;

                // 2. Retrieve the user's role from the database
                string userRole = GetUserRoleFromDatabase(username);

                // 3. Redirect based on the retrieved role
                if (!string.IsNullOrEmpty(userRole))
                {
                    // Normalize role to lowercase for case-insensitive comparison
                    switch (userRole.ToLower())
                    {
                        case "student":
                            Response.Redirect("~/StudentDashboard.aspx");
                            break;
                        case "tutor":
                            Response.Redirect("~/TutorDashboard.aspx");
                            break;
                        case "parent":
                            Response.Redirect("~/ParentDashboard.aspx");
                            break;
                        case "contentadmin":
                        case "systemadmin":
                            // Both specific admin roles redirect to the single Admin Dashboard
                            Response.Redirect("~/AdminDashboard.aspx");
                            break;
                        default:
                            // Log out if the role is valid but unknown

                            FormsAuthentication.SignOut();
                            Response.Redirect("~/Login.aspx?error=invalidrole");
                            break;
                    }
                }
                else
                {
                    // Role not found, log user out
                    FormsAuthentication.SignOut();
                    Response.Redirect("~/Login.aspx?error=rolenotfound");
                }
            }
            else
            {
                // If user is not authenticated, redirect to login
                Response.Redirect("~/Login.aspx");
            }
        }

        // *** Actual Database Interaction Method ***
        private string GetUserRoleFromDatabase(string username)
        {
            string role = null;
            string connStr = ConfigurationManager.ConnectionStrings["ConnectionString"].ConnectionString;

            using (SqlConnection conn = new SqlConnection(connStr))
            {
                // Select the Role based on the Username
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
                    System.Diagnostics.Debug.WriteLine("DB Error retrieving role: " + ex.Message);
                }
            }
            return role;
        }

    }
}