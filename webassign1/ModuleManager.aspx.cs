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
    public partial class ModuleManager : System.Web.UI.Page
    {
        private string connStr = ConfigurationManager.ConnectionStrings["ConnectionString"].ConnectionString;
        protected void Page_Load(object sender, EventArgs e)
        {
            
            if (!User.Identity.IsAuthenticated)
            {
                Response.Redirect("~/Login.aspx");
                return;
            }
            string userRole = GetUserRoleFromDatabase(User.Identity.Name);
            if (userRole?.ToLower() != "contentadmin" && userRole?.ToLower() != "systemadmin")
            {
                Response.Redirect("~/AccessDenied.aspx");
                return;
            }

            if (!IsPostBack)
            {
                BindModuleGrid();
            }
        }

        // --- R: READ (Data Binding) ---
        private void BindModuleGrid()
        {
            DataTable dt = new DataTable();

            string query = @"
                SELECT 
                    ModuleID, 
                    ModuleName, 
                    Description, 
                    TargetAudience, 
                    DifficultyLevel, 
                    LessonContent 
                FROM Modules 
                ORDER BY ModuleID DESC";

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
                    litInsertMessage.Text = "<div class='alert alert-danger'>Database Error: " + ex.Message + "</div>";
                }
            }
            gvModules.DataSource = dt;
            gvModules.DataBind();
        }



        // --- C: CREATE (Insert Button Click) ---
        protected void btnInsertModule_Click(object sender, EventArgs e)
        {
            if (!Page.IsValid)
            {
                return;
            }
            string moduleName = txtModuleName.Text.Trim();
            string description = txtDescription.Text.Trim();
            string audience = ddlTargetAudience.SelectedValue;
            string lessonContent = txtLessonContent.Text.Trim();
            int difficulty = 1; // Placeholder

            // Assumes ModuleID is NCHAR and needs to be generated
            string newModuleID = "M" + Guid.NewGuid().ToString().Substring(0, 5).ToUpper();

            // REMOVED TutorID from query
            string query = @"INSERT INTO Modules 
                   (ModuleID, ModuleName, Description, TargetAudience, DifficultyLevel, LessonContent) 
                   VALUES (@ModuleID, @Name, @Desc, @Audience, @Diff, @Content)";

            using (SqlConnection conn = new SqlConnection(connStr))
            using (SqlCommand cmd = new SqlCommand(query, conn))
            {
                cmd.Parameters.AddWithValue("@ModuleID", newModuleID);
                cmd.Parameters.AddWithValue("@Name", moduleName);
                cmd.Parameters.AddWithValue("@Desc", description);
                cmd.Parameters.AddWithValue("@Audience", audience);
                cmd.Parameters.AddWithValue("@Diff", difficulty);
                cmd.Parameters.AddWithValue("@Content", string.IsNullOrEmpty(lessonContent) ? (object)DBNull.Value : lessonContent);

                try
                {
                    conn.Open();
                    cmd.ExecuteNonQuery();
                    BindModuleGrid();
                    litInsertMessage.Text = "<div class='alert alert-success mt-2'>Module added successfully!</div>";
                    txtModuleName.Text = string.Empty;
                    txtDescription.Text = string.Empty;
                    txtLessonContent.Text = string.Empty;
                    ddlTargetAudience.SelectedIndex = 0;
                }
                catch (Exception ex)
                {
                    litInsertMessage.Text = "<div class='alert alert-danger mt-2'>Insert Failed: " + ex.Message + "</div>";
                }
            }
        }

        // --- U: UPDATE (Row Editing/Updating) ---
        protected void gvModules_RowEditing(object sender, GridViewEditEventArgs e)
        {
            gvModules.EditIndex = e.NewEditIndex;
            BindModuleGrid();
        }

        protected void gvModules_RowUpdating(object sender, GridViewUpdateEventArgs e)
        {
            GridViewRow row = gvModules.Rows[e.RowIndex];
            string moduleID = gvModules.DataKeys[e.RowIndex].Values["ModuleID"].ToString().Trim();

     
            string moduleName = ((TextBox)row.FindControl("txtModuleNameEdit")).Text.Trim();
            string description = ((TextBox)row.FindControl("txtDescriptionEdit")).Text.Trim();
            string audience = ((DropDownList)row.FindControl("ddlTargetAudienceEdit")).SelectedValue;
            string lessonContent = ((TextBox)row.FindControl("txtLessonContentEdit")).Text.Trim();
            int difficulty = Convert.ToInt32(((TextBox)row.FindControl("txtDifficultyLevelEdit")).Text);

            string query = @"UPDATE Modules SET 
                         ModuleName = @Name, 
                         Description = @Desc, 
                         TargetAudience = @Audience, 
                         DifficultyLevel = @Diff,
                         LessonContent = @Content
                       WHERE ModuleID = @ID";

            using (SqlConnection conn = new SqlConnection(connStr))
            using (SqlCommand cmd = new SqlCommand(query, conn))
            {
                cmd.Parameters.AddWithValue("@Name", moduleName);
                cmd.Parameters.AddWithValue("@Desc", description);
                cmd.Parameters.AddWithValue("@Audience", audience);
                cmd.Parameters.AddWithValue("@Diff", difficulty);
                cmd.Parameters.AddWithValue("@Content", string.IsNullOrEmpty(lessonContent) ? (object)DBNull.Value : lessonContent);
                cmd.Parameters.AddWithValue("@ID", moduleID);

                try
                {
                    conn.Open();
                    cmd.ExecuteNonQuery();
                }
                catch (Exception ex)
                {
                    litInsertMessage.Text = "<div class='alert alert-danger mt-2'>Update Failed: " + ex.Message + "</div>";
                }
            }
            gvModules.EditIndex = -1;
            BindModuleGrid();
        }

        protected void gvModules_RowCancelingEdit(object sender, GridViewCancelEditEventArgs e)
        {
            gvModules.EditIndex = -1; 
            BindModuleGrid();
        }

        // --- D: DELETE (Row Deleting) ---
        protected void gvModules_RowDeleting(object sender, GridViewDeleteEventArgs e)
        {
            string moduleID = gvModules.DataKeys[e.RowIndex].Values["ModuleID"].ToString().Trim();
            string currentUsername = User.Identity.Name;
            string currentUserID = GetUserIDString(currentUsername);

            string query = "DELETE FROM Modules WHERE ModuleID = @ID";

            using (SqlConnection conn = new SqlConnection(connStr))
            using (SqlCommand cmd = new SqlCommand(query, conn))
            {
                cmd.Parameters.AddWithValue("@ID", moduleID);
                try
                {
                    conn.Open();
                    cmd.ExecuteNonQuery();
                    LogManager.LogEvent(currentUsername, currentUserID, "MODULE_DELETED", $"Module {moduleID} deleted.", "ModuleManager.aspx");
                    BindModuleGrid();
                }
                catch (Exception ex)
                {
                    litInsertMessage.Text = "<div class='alert alert-danger mt-2'>Delete Failed. Check for related data.</div>";
                    LogManager.LogEvent(currentUsername, currentUserID, "DB_DELETE_FAILED", ex.Message, "ModuleManager.aspx");
                }
            }
        }

        // --- Helper Functions (Required for Security/Logging) ---
        private string GetUserRoleFromDatabase(string username)
        {
            string role = null;
            string query = "SELECT Role FROM Users WHERE Username = @Username";
            using (SqlConnection conn = new SqlConnection(connStr))
            using (SqlCommand cmd = new SqlCommand(query, conn))
            {
                cmd.Parameters.AddWithValue("@Username", username);
                try { 
                    conn.Open(); 
                    object result = cmd.ExecuteScalar(); 
                    if (result != null) { 
                        role = result.ToString().Trim(); 
                    } 
                }
                catch (Exception ex) { 
                    System.Diagnostics.Debug.WriteLine(ex.Message); 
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
                try { conn.Open(); object result = cmd.ExecuteScalar(); if (result != null) { userID = result.ToString().Trim(); } }
                catch (Exception ex) { System.Diagnostics.Debug.WriteLine(ex.Message); }
            }
            return userID;
        }
        public string Truncate(object value, int maxLength)
        {
            string text = Convert.ToString(value);
            if (string.IsNullOrEmpty(text)) return string.Empty;
            if (text.Length <= maxLength) return text;
            return text.Substring(0, maxLength) + "...";
        }
    }
}