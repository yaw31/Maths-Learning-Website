using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.IO;

namespace webassign1
{
    public partial class AchivementManager : System.Web.UI.Page
    {
        private string connStr = ConfigurationManager.ConnectionStrings["ConnectionString"].ConnectionString;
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
        protected void Page_Load(object sender, EventArgs e)
        {
            // 1. Check authentication
            if (!User.Identity.IsAuthenticated)
            {
                Response.Redirect("~/Login.aspx");
                return;
            }

            string username = User.Identity.Name;
            string userRole = GetUserRoleFromDatabase(username);

            // 2. Only allow ContentAdmin role
            if (userRole?.ToLower() != "contentadmin")
            {
                Response.Redirect("~/AccessDenied.aspx");
                return;
            }
            if (!IsPostBack)
            {
                BindAchievementGrid();
            }

        }
        // --- R: READ (Data Binding) ---
        private void BindAchievementGrid()
        {
            DataTable dt = new DataTable();
            string query = "SELECT AchievementID, AchievementName, Description, BadgeURL, TriggerType, TriggerValue FROM Achievements ORDER BY AchievementID DESC";

            using (SqlConnection conn = new SqlConnection(connStr))
            using (SqlCommand cmd = new SqlCommand(query, conn))
            {
                try
                {
                    conn.Open();
                    SqlDataAdapter da = new SqlDataAdapter(cmd);
                    da.Fill(dt);
                }
                catch (Exception ex)
                {
                    litMessage.Text = "<div class='alert alert-danger'>Database Error on Load: " + ex.Message + "</div>";
                    return;
                }
            }
            gvAchievements.DataSource = dt;
            gvAchievements.DataBind();
        }

        // --- C: CREATE (Insert Button Click) ---
        protected void btnInsertAchievement_Click(object sender, EventArgs e)
        {
            // 1. Check all validators
            if (!Page.IsValid)
            {
                return;
            }
            // 2. GET ALL FORM VALUES 
            string name = txtAchievementName.Text;
            string description = txtDescription.Text;
            string triggerType = ddlTriggerType.SelectedValue;
            int.TryParse(txtTriggerValue.Text, out int triggerValue);
            string virtualPath = ""; 

            // 3. FILE UPLOAD LOGIC 
            if (fuBadgeImage.HasFile)
            {
                try
                {
                    string fileName = Path.GetFileName(fuBadgeImage.FileName);
                    string physicalSavePath = Server.MapPath("~/Images/achievements/");
                    string fullSavePath = Path.Combine(physicalSavePath, fileName);
                    fuBadgeImage.SaveAs(fullSavePath);
                    virtualPath = "/Images/achievements/" + fileName;
                }
                catch (Exception ex)
                {
                    litMessage.Text = "<div class='alert alert-danger mt-2'>File Upload Failed: " + ex.Message + "</div>";
                    return; 
                }
            }     
            string query = @"INSERT INTO Achievements 
                     (AchievementName, Description, BadgeURL, TriggerType, TriggerValue) 
                     VALUES (@Name, @Desc, @URL, @Type, @Value)";

            using (SqlConnection conn = new SqlConnection(connStr))
            using (SqlCommand cmd = new SqlCommand(query, conn))
            {
                cmd.Parameters.AddWithValue("@Name", name);
                cmd.Parameters.AddWithValue("@Desc", description);
                cmd.Parameters.AddWithValue("@URL", virtualPath); 

                // Add trigger parameters
                if (string.IsNullOrEmpty(triggerType))
                {
                    cmd.Parameters.AddWithValue("@Type", DBNull.Value);
                    cmd.Parameters.AddWithValue("@Value", DBNull.Value);
                }
                else
                {
                    cmd.Parameters.AddWithValue("@Type", triggerType);
                    cmd.Parameters.AddWithValue("@Value", triggerValue);
                }
                try
                {
                    conn.Open();
                    cmd.ExecuteNonQuery();
                    BindAchievementGrid();
                    litMessage.Text = "<div class='alert alert-success mt-2'>Achievement added successfully!</div>";

                    // Clear the form
                    txtAchievementName.Text = txtDescription.Text = string.Empty;
                    ddlTriggerType.SelectedIndex = 0;
                    txtTriggerValue.Text = "1";
                }
                catch (Exception ex)
                {
                    litMessage.Text = "<div class='alert alert-danger mt-2'>Insert Failed: " + ex.Message + "</div>";
                }
            }
        }

        // --- U: UPDATE (Row Editing/Updating) ---
        protected void gvAchievements_RowEditing(object sender, GridViewEditEventArgs e)
        {
            gvAchievements.EditIndex = e.NewEditIndex;
            BindAchievementGrid();
        }

        protected void gvAchievements_RowUpdating(object sender, GridViewUpdateEventArgs e)
        {
            GridViewRow row = gvAchievements.Rows[e.RowIndex];
            int achievementID = Convert.ToInt32(gvAchievements.DataKeys[e.RowIndex].Value);
            // Get all values from the edit controls
            string name = ((TextBox)row.FindControl("txtAchievementNameEdit")).Text.Trim();
            string description = ((TextBox)row.FindControl("txtDescriptionEdit")).Text.Trim();
            string url = ((TextBox)row.FindControl("txtBadgeURLEdit")).Text.Trim();
            // GET TRIGGER VALUES
            string triggerType = ((DropDownList)row.FindControl("ddlTriggerTypeEdit")).SelectedValue;
            int.TryParse(((TextBox)row.FindControl("txtTriggerValueEdit")).Text, out int triggerValue);

            string query = @"UPDATE Achievements 
                     SET AchievementName = @Name, 
                         Description = @Desc, 
                         BadgeURL = @URL,
                         TriggerType = @Type,
                         TriggerValue = @Value
                     WHERE AchievementID = @ID";

            using (SqlConnection conn = new SqlConnection(connStr))
            using (SqlCommand cmd = new SqlCommand(query, conn))
            {
                cmd.Parameters.AddWithValue("@Name", name);
                cmd.Parameters.AddWithValue("@Desc", description);
                cmd.Parameters.AddWithValue("@URL", url);
                cmd.Parameters.AddWithValue("@ID", achievementID);

                if (string.IsNullOrEmpty(triggerType))
                {
                    cmd.Parameters.AddWithValue("@Type", DBNull.Value);
                    cmd.Parameters.AddWithValue("@Value", DBNull.Value);
                }
                else
                {
                    cmd.Parameters.AddWithValue("@Type", triggerType);
                    cmd.Parameters.AddWithValue("@Value", triggerValue);
                }
                try
                {
                    conn.Open();
                    cmd.ExecuteNonQuery();
                    LogManager.LogEvent(User.Identity.Name, GetUserIDString(User.Identity.Name), "ACHIEVEMENT_UPDATED", $"Achievement {achievementID} updated.", "AchievementManager.aspx");
                }
                catch (Exception ex)
                {
                    litMessage.Text = "<div class='alert alert-danger mt-2'>Update Failed: " + ex.Message + "</div>";
                    LogManager.LogEvent(User.Identity.Name, GetUserIDString(User.Identity.Name), "DB_UPDATE_FAILED", ex.Message, "AchievementManager.aspx");
                }
            }
            gvAchievements.EditIndex = -1; 
            BindAchievementGrid();
        }

        protected void gvAchievements_RowCancelingEdit(object sender, GridViewCancelEditEventArgs e)
        {
            gvAchievements.EditIndex = -1; // Exit Edit Mode
            BindAchievementGrid();
        }

        // --- D: DELETE (Row Deleting) ---
        protected void gvAchievements_RowDeleting(object sender, GridViewDeleteEventArgs e)
        {
            int achievementID = Convert.ToInt32(gvAchievements.DataKeys[e.RowIndex].Value);

            string currentUsername = User.Identity.Name;
            string currentUserID = GetUserIDString(currentUsername); 

            // Check UserAchievements table first to prevent deleting an earned badge
            string query = "DELETE FROM Achievements WHERE AchievementID = @ID";

            using (SqlConnection conn = new SqlConnection(connStr))
            using (SqlCommand cmd = new SqlCommand(query, conn))
            {
                cmd.Parameters.AddWithValue("@ID", achievementID);

                try
                {
                    conn.Open();
                    cmd.ExecuteNonQuery();
                    LogManager.LogEvent(currentUsername, currentUserID, "ACHIEVEMENT_DELETED", $"Achievement {achievementID} deleted.", "AchievementManager.aspx");
                    BindAchievementGrid();
                }
                catch (SqlException ex)
                {
             
                    if (ex.Number == 547)
                    {
                        litMessage.Text = "<div class='alert alert-danger mt-2'>Delete Failed: This achievement has already been earned by students and cannot be deleted.</div>";
                    }
                    else
                    {
                        litMessage.Text = "<div class='alert alert-danger mt-2'>Delete Failed: " + ex.Message + "</div>";
                    }
                    LogManager.LogEvent(currentUsername, currentUserID, "DB_DELETE_FAILED", ex.Message, "AchievementManager.aspx");
                }
            }
        }

        // --- Helper Function (Required for Logging) ---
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