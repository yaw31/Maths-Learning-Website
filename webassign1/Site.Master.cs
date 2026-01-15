using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Threading.Tasks; 
using System.Web;
using System.Web.Script.Serialization; 
using System.Web.Security;
using System.Web.Services;         
using System.Web.UI;
using System.Web.UI.HtmlControls;
using System.Web.UI.WebControls;

namespace webassign1
{
    public partial class SiteMaster : MasterPage
    {
        private string connStr = ConfigurationManager.ConnectionStrings["ConnectionString"].ConnectionString;
        protected void Page_Load(object sender, EventArgs e)
        {
            SetNavigation();
            // Load announcement status only if logged in and not an async postback
            if (this.Context.User.Identity.IsAuthenticated && !ScriptManager.GetCurrent(Page).IsInAsyncPostBack)
            {
                CheckForUnreadAnnouncements();
            }

        }
        // --- 2. Main Navigation Logic ---
        private void SetNavigation()
        {
            // --- 1. HIDE ALL LINKS BY DEFAULT ---
            // This assumes you added an ID="navPublicCourses" to your new <li> item
            navPublicCourses.Visible = false; 
            navHome.Visible = false;
            navModules.Visible = false;
            navRegister.Visible = false;
            navLogin.Visible = false;
            navProfile.Visible = false;
            navDashboard.Visible = false;
            navLogout.Visible = false;
            navMyCourses.Visible = false;
            navAnnouncement.Visible = false;
            navMore.Visible = false;

            if (this.Context.User.Identity.IsAuthenticated)
            {
                // --- 2. USER IS LOGGED IN ---
                string username = this.Context.User.Identity.Name;
                string userRole = GetUserRoleFromDatabase(username);

                // Show base links for ALL logged-in users
                navDashboard.Visible = true;
                navProfile.Visible = true;
                navLogout.Visible = true;
                navAnnouncement.Visible = true;
                brandLink.HRef = ResolveUrl("~/DashboardRouter.aspx");

                // Show role-specific links
                switch (userRole?.ToLower())
                {
                    case "student":
                        navMyCourses.Visible = true;
                        navModules.Visible = true;
                        navPublicCourses.Visible = true; 
                        break;

                    case "tutor":
                    case "parent":
                    case "contentadmin":
                    case "systemadmin":
                 
                        break;
                }
            }
            else
            {
                // USER IS LOGGED OUT 
                navHome.Visible = true;
                navModules.Visible = true;
                navPublicCourses.Visible = true; 
                navRegister.Visible = true;
                navLogin.Visible = true;
                navMore.Visible = true;
                brandLink.HRef = ResolveUrl("~/Default.aspx");
            }
        }
        // This runs when the user clicks the bell icon
        protected void navBell_ServerClick(object sender, EventArgs e)
        {
            
            // 1. Load the messages into the repeater
            LoadAnnouncements();

            // 2. Mark all visible messages as 'Read'
            MarkAnnouncementsAsRead();

            // 3. Hide the red dot
            pnlNotificationDot.Visible = false;

            // 4. Manually refresh the UpdatePanel
            upnlNotifications.Update();
        }
        private void CheckForUnreadAnnouncements()
        {
            string query = "SELECT COUNT(1) FROM UserNotificationStatus WHERE UserID = @UserID AND IsRead = 0 AND IsDismissed = 0";
            using (SqlConnection conn = new SqlConnection(connStr))
            using (SqlCommand cmd = new SqlCommand(query, conn))
            {
                cmd.Parameters.AddWithValue("@UserID", GetUserIDString(this.Context.User.Identity.Name));
                try
                {
                    conn.Open();
                    int unreadCount = (int)cmd.ExecuteScalar();

                    // Set red dot visibility
                    pnlNotificationDot.Visible = (unreadCount > 0);
                }
                catch (Exception ex)
                {
                    System.Diagnostics.Debug.WriteLine("Error checking unread announcements: " + ex.Message);
                }
            }
        }

        protected void rptAnnouncements_ItemCommand(object source, RepeaterCommandEventArgs e)
        {
            if (e.CommandName == "Dismiss")
            {
                int statusID = Convert.ToInt32(e.CommandArgument);

                // Set IsDismissed = 1 in the database
                string query = "UPDATE UserNotificationStatus SET IsDismissed = 1, IsRead = 1 WHERE StatusID = @StatusID AND UserID = @UserID";
                using (SqlConnection conn = new SqlConnection(connStr))
                using (SqlCommand cmd = new SqlCommand(query, conn))
                {
                    cmd.Parameters.AddWithValue("@StatusID", statusID);
                    cmd.Parameters.AddWithValue("@UserID", GetUserIDString(this.Context.User.Identity.Name));
                    conn.Open();
                    cmd.ExecuteNonQuery();
                }

                // Refresh the list
                LoadAnnouncements();
                upnlNotifications.Update();
            }
        }
        private void LoadAnnouncements()
        {
            DataTable dt = new DataTable();
            string query = @"
            SELECT S.StatusID, A.Title, A.Message, A.CreatedDate 
            FROM Announcements A
            JOIN UserNotificationStatus S ON A.AnnouncementID = S.AnnouncementID
            WHERE S.UserID = @UserID AND S.IsDismissed = 0
            ORDER BY A.CreatedDate DESC";

            using (SqlConnection conn = new SqlConnection(connStr))
            using (SqlCommand cmd = new SqlCommand(query, conn))
            {
                cmd.Parameters.AddWithValue("@UserID", GetUserIDString(this.Context.User.Identity.Name));
                SqlDataAdapter da = new SqlDataAdapter(cmd);               
                da.Fill(dt);

            }

            rptAnnouncements.DataSource = dt;
            rptAnnouncements.DataBind();

            pnlNoNotifications.Visible = (dt.Rows.Count == 0);
        }
        private void MarkAnnouncementsAsRead()
        {
            string query = "UPDATE UserNotificationStatus SET IsRead = 1 WHERE UserID = @UserID AND IsRead = 0 AND IsDismissed = 0";
            using (SqlConnection conn = new SqlConnection(connStr))
            using (SqlCommand cmd = new SqlCommand(query, conn))
            {
                cmd.Parameters.AddWithValue("@UserID", GetUserIDString(this.Context.User.Identity.Name));
                conn.Open();
                cmd.ExecuteNonQuery();
            }
        }

        private string GetUserRoleFromDatabase(string username)
        {
            string role = null;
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
                        role = result.ToString().Trim();
                    }
                }
                catch (Exception ex)
                {
                 
                    System.Diagnostics.Debug.WriteLine("Role Check Error (MasterPage): " + ex.Message);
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