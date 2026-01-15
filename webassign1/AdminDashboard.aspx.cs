using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data.SqlClient;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace webassign1
{
    public partial class AdminDashboard : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            if (!User.Identity.IsAuthenticated)
            {
                Response.Redirect("~/Login.aspx");
                return;
            }

            if (!IsPostBack)
            {
                string username = User.Identity.Name;
                lblAdminName.Text = username;

                // 1. GET THE SPECIFIC ADMIN ROLE
                string userRole = GetUserRoleFromDatabase(username);

                // 2. APPLY VISIBILITY RULES BASED ON ROLE
                ApplyRoleBasedVisibility(userRole);
            }
        }
        private void ApplyRoleBasedVisibility(string userRole)
        {
            bool isContentAdmin = userRole.Equals("ContentAdmin", StringComparison.OrdinalIgnoreCase);
            bool isSystemAdmin = userRole.Equals("SystemAdmin", StringComparison.OrdinalIgnoreCase);

            // --- Security Logic ---

            // Panels: Control visibility of the content areas
            pnlContentAdmin.Visible = isContentAdmin;
            pnlSystemAdmin.Visible = isSystemAdmin;

            // Tabs: Control visibility of the navigation tabs (li elements)
            liContentTab.Visible = isContentAdmin;
            liSystemTab.Visible = isSystemAdmin;

            // --- User Experience (UX) Logic ---

            // If the user has access to a tab, make that tab active
            if (isContentAdmin)
            {
                // If they are a Content Admin, ensure the Content tab is active by default
                pnlContentAdmin.CssClass = "tab-pane fade show active";
                liContentTab.Attributes["class"] = "nav-item active"; // Set the tab to active
            }
            else if (isSystemAdmin)
            {
                // If they are only a System Admin, make the System tab the default active view
                pnlSystemAdmin.CssClass = "tab-pane fade show active";
                liSystemTab.Attributes["class"] = "nav-item active";
            }
            else
            {
                // If the user somehow reached this page but is neither admin, deny access
                Response.Redirect("~/AccessDenied.aspx");
            }
        }

        // *** You must copy the GetUserRoleFromDatabase(string username) method from DashboardRouter.aspx.cs here. ***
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

  
        protected void btnManageModules_Click(object sender, EventArgs e)
        {
            Response.Redirect("~/ModuleManager.aspx");
        }

        protected void btnManageQuestions_Click(object sender, EventArgs e)
        {
            Response.Redirect("~/QuestionManager.aspx");
        }

        protected void btnManageUsers_Click(object sender, EventArgs e)
        {
            Response.Redirect("~/UserManager.aspx");
        }

        protected void btnViewLogs_Click(object sender, EventArgs e)
        {
            Response.Redirect("~/SystemLogs.aspx");
        }

        protected void btnManageAchievements_Click(object sender, EventArgs e)
        {
            Response.Redirect("~/AchievementManager.aspx");
        }
        protected void btnManageCompetitions_Click(object sender, EventArgs e)
        {
            Response.Redirect("~/CompetitionManager.aspx");
        }
        protected void btnSystemSettings_Click(object sender, EventArgs e)
        {
            Response.Redirect("~/SystemSettings.aspx");
        }
    }
}