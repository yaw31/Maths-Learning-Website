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
    public partial class SystemSettings : System.Web.UI.Page
    {
        private string connStr = ConfigurationManager.ConnectionStrings["ConnectionString"].ConnectionString;
        private string currentUserID;
        private string currentUsername;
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
        protected void Page_Load(object sender, EventArgs e)
        {
            if (!User.Identity.IsAuthenticated) { Response.Redirect("~/Login.aspx"); return; }
            currentUsername = User.Identity.Name;
            currentUserID = GetUserIDString(currentUsername);
            if (GetUserRoleFromDatabase(currentUsername)?.ToLower() != "systemadmin") { Response.Redirect("~/AccessDenied.aspx"); return; }

            if (!IsPostBack)
            {
                LoadSettings();
                BindAnnouncementsGrid(); 
            }
        }
        // --- 1. LOAD SETTINGS ---
        private void LoadSettings()
        {
            try
            {
                using (SqlConnection conn = new SqlConnection(connStr))
                {
                    conn.Open();
                    // Load ONLY security settings
                    txtTimeout.Text = GetSetting(conn, "SessionTimeout");
                }
            }
            catch (Exception ex)
            {
                litMessage.Text = "<div class='alert alert-danger'>Error loading settings: " + ex.Message + "</div>";
            }
        }

        // --- 2. SAVE SETTINGS ---
        protected void btnSaveSettings_Click(object sender, EventArgs e)
        {

            try
            {
                using (SqlConnection conn = new SqlConnection(connStr))
                {
                    conn.Open();
                    SaveSetting(conn, "SessionTimeout", txtTimeout.Text);
                }
                litMessage.Text = "<div class='alert alert-success'>Security settings saved!</div>";
                LogManager.LogEvent(currentUsername, currentUserID, "SETTINGS_UPDATED", "Security settings modified.", "SystemSettings.aspx");
            }
            catch (Exception ex)
            {
                litMessage.Text = "<div class='alert alert-danger'>Error saving settings: " + ex.Message + "</div>";
                LogManager.LogEvent(currentUsername, currentUserID, "SETTINGS_SAVE_FAIL", ex.Message, "SystemSettings.aspx");
            }
        }
        private void BindAnnouncementsGrid()
        {
            DataTable dt = new DataTable();
            string query = "SELECT AnnouncementID, Title, Message, CreatedDate FROM Announcements ORDER BY CreatedDate DESC";
            using (SqlConnection conn = new SqlConnection(connStr))
            using (SqlCommand cmd = new SqlCommand(query, conn))
            {
                SqlDataAdapter da = new SqlDataAdapter(cmd);
                da.Fill(dt);
            }
            gvAnnouncements.DataSource = dt;
            gvAnnouncements.DataBind();
        }
        // Sends the new announcement to ALL users
        protected void btnSendAnnouncement_Click(object sender, EventArgs e)
        {
            if (!Page.IsValid)
            {
                return;
            }
            string title = txtAnnouncementTitle.Text;
            string message = txtAnnouncementMessage.Text;
            int newAnnouncementID;

            using (SqlConnection conn = new SqlConnection(connStr))
            {
                conn.Open();
                SqlTransaction transaction = conn.BeginTransaction();
                try
                {

                    string query1 = @"
                    INSERT INTO Announcements (Title, Message, CreatedByUserID) 
                    VALUES (@Title, @Message, @AdminID);
                    SELECT SCOPE_IDENTITY();"; 

                    using (SqlCommand cmd1 = new SqlCommand(query1, conn, transaction))
                    {
                        cmd1.Parameters.AddWithValue("@Title", title);
                        cmd1.Parameters.AddWithValue("@Message", message);
                        cmd1.Parameters.AddWithValue("@AdminID", currentUserID);
                        newAnnouncementID = Convert.ToInt32(cmd1.ExecuteScalar());
                    }
                    string query2 = @"
                    INSERT INTO UserNotificationStatus (UserID, AnnouncementID, IsRead, IsDismissed)
                    SELECT UserID, @AnnouncementID, 0, 0 
                    FROM Users";

                    using (SqlCommand cmd2 = new SqlCommand(query2, conn, transaction))
                    {
                        cmd2.Parameters.AddWithValue("@AnnouncementID", newAnnouncementID);
                        cmd2.ExecuteNonQuery();
                    }

                    transaction.Commit();
                    litMessage.Text = "<div class='alert alert-success'>Announcement sent to all users!</div>";
                    LogManager.LogEvent(currentUsername, currentUserID, "ANNOUNCEMENT_SENT", title, "SystemSettings.aspx");

                    // Clear form
                    txtAnnouncementTitle.Text = string.Empty;
                    txtAnnouncementMessage.Text = string.Empty;
                }
                catch (Exception ex)
                {
                    transaction.Rollback();
                    litMessage.Text = "<div class='alert alert-danger'>Error sending announcement: " + ex.Message + "</div>";
                    LogManager.LogEvent(currentUsername, currentUserID, "DB_INSERT_FAIL", ex.Message, "SystemSettings.aspx");
                }
            }
            BindAnnouncementsGrid(); 
        }
        protected void gvAnnouncements_RowDeleting(object sender, GridViewDeleteEventArgs e)
        {
            int annID = Convert.ToInt32(gvAnnouncements.DataKeys[e.RowIndex].Value);

            string query = "DELETE FROM Announcements WHERE AnnouncementID = @ID";
            using (SqlConnection conn = new SqlConnection(connStr))
            using (SqlCommand cmd = new SqlCommand(query, conn))
            {
                cmd.Parameters.AddWithValue("@ID", annID);
                conn.Open();
                cmd.ExecuteNonQuery();
            }

            LogManager.LogEvent(currentUsername, currentUserID, "ANNOUNCEMENT_DELETED", $"Announcement {annID} deleted.", "SystemSettings.aspx");
            BindAnnouncementsGrid();
        }
        // --- 3. HELPER FUNCTIONS ---

        // Helper to get a single setting value
        private string GetSetting(SqlConnection conn, string key)
        {
            string query = "SELECT SettingValue FROM SystemSettings WHERE SettingKey = @Key";
            using (SqlCommand cmd = new SqlCommand(query, conn))
            {
                cmd.Parameters.AddWithValue("@Key", key);
                object result = cmd.ExecuteScalar();
                return result != null ? result.ToString() : string.Empty;
            }
        }

        // Helper to save a single setting (Update or Insert)
        private void SaveSetting(SqlConnection conn, string key, string value)
        {
            // This query attempts to UPDATE; if no row exists, it will INSERT.
            string query = @"
            IF EXISTS (SELECT 1 FROM SystemSettings WHERE SettingKey = @Key)
                UPDATE SystemSettings SET SettingValue = @Value WHERE SettingKey = @Key
            ELSE
                INSERT INTO SystemSettings (SettingKey, SettingValue) VALUES (@Key, @Value)";

            using (SqlCommand cmd = new SqlCommand(query, conn))
            {
                cmd.Parameters.AddWithValue("@Key", key);
                cmd.Parameters.AddWithValue("@Value", value);
                cmd.ExecuteNonQuery();
            }
        }


    }
}