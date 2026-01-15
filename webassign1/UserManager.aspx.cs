using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using System.Globalization;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using BCrypt.Net;

namespace webassign1
{
    public partial class UserManager : System.Web.UI.Page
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

            // 1. Check if the user is authenticated at all
            if (!User.Identity.IsAuthenticated)
            {
                Response.Redirect("~/Login.aspx"); // Send unauthenticated users to log in
                return;
            }

            string username = User.Identity.Name;
            string userRole = GetUserRoleFromDatabase(username);

            // 2. CRITICAL CHECK: Only allow SystemAdmin role
            if(userRole?.ToLower() != "systemadmin")
            {
                // Redirect to a neutral page or an explicit denial page
                Response.Redirect("~/AccessDenied.aspx");
                return;
            }
       
           
            if (!IsPostBack)
            {
                PopulateCountryDropdown(ddlNewCountry);
                BindUserGrid();           
            }
        }
        protected void ddlNewRole_SelectedIndexChanged(object sender, EventArgs e)
        {
            // Show the panel only if "Student" is selected
            pnlNewStudentType.Visible = (ddlNewRole.SelectedValue.ToUpper() == "STUDENT");
        }

        protected void txtNewPassword_PreRender(object sender, EventArgs e)
        {
            // This is the workaround for the password field clearing in an UpdatePanel.
            // It manually adds the password back to the 'value' attribute.
            if (IsPostBack)
            {
                txtNewPassword.Attributes["value"] = txtNewPassword.Text;
            }
        }


        // --- R: READ (Data Binding) ---
        private void BindUserGrid()
        {
            DataTable dt = new DataTable();
         
            string query = @"
                SELECT 
                    UserID, 
                    Username, 
                    Email, 
                    Role, 
                    StudentType,
                    FirstName,   
                    LastName,    
                    Gender,      
                    Country      
                FROM Users 
                ORDER BY UserID ASC";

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
            gvUsers.DataSource = dt;
            gvUsers.DataBind();
        }

        // --- U: UPDATE (Row Editing/Updating) ---
        protected void gvUsers_RowEditing(object sender, GridViewEditEventArgs e)
        {
            gvUsers.EditIndex = e.NewEditIndex;
            BindUserGrid();

            GridViewRow row = gvUsers.Rows[e.NewEditIndex];
            DropDownList ddlCountryEdit = (DropDownList)row.FindControl("ddlCountryEdit");

            if (ddlCountryEdit != null)
            {   
                PopulateCountryDropdown(ddlCountryEdit);
                
                string currentCountry = (gvUsers.DataKeys[e.NewEditIndex].Values["Country"] ?? string.Empty).ToString();
                if (!string.IsNullOrEmpty(currentCountry))
                {
                    ddlCountryEdit.SelectedValue = currentCountry;
                }
            }
        }

        protected void gvUsers_RowUpdating(object sender, GridViewUpdateEventArgs e)
        {
            GridViewRow row = gvUsers.Rows[e.RowIndex];
            string userID = gvUsers.DataKeys[e.RowIndex].Value.ToString().Trim();

            DropDownList ddlRoleEdit = (DropDownList)row.FindControl("ddlRoleEdit");
            string role = ddlRoleEdit?.SelectedValue.Trim();
            DropDownList ddlCountryEdit = (DropDownList)row.FindControl("ddlCountryEdit");
            string country = ddlCountryEdit?.SelectedValue;

            string studentType = null;
            DropDownList ddlStudentTypeEdit = (DropDownList)row.FindControl("ddlStudentTypeEdit");
            string newRole = ddlRoleEdit?.SelectedValue.Trim().ToUpper(); 

            if (newRole == "STUDENT" && ddlStudentTypeEdit != null)
            {               
                studentType = ddlStudentTypeEdit.SelectedValue.Trim();
            }

            DropDownList ddlGenderEdit = (DropDownList)row.FindControl("ddlGenderEdit");
            string gender = ddlGenderEdit?.SelectedValue.Trim();

            // Retrieve Values from TEMPLATE FIELDS (Textboxes for Bound Fields) 
  
            string username = ((TextBox)row.FindControl("txtUsernameEdit"))?.Text.Trim();
            string email = ((TextBox)row.FindControl("txtEmailEdit"))?.Text.Trim();
            string firstName = ((TextBox)row.FindControl("txtFirstNameEdit"))?.Text.Trim();
            string lastName = ((TextBox)row.FindControl("txtLastNameEdit"))?.Text.Trim();
            


            // --- EXECUTE UPDATE QUERY (Includes all additional user fields) ---
            string query = @"
                UPDATE Users 
                SET 
                    Username = @User, 
                    Email = @Email, 
                    FirstName = @First, 
                    LastName = @Last,
                    Gender = @Gender,
                    Country = @Country,
                    Role = @Role, 
                    StudentType = @Type 
                WHERE UserID = @ID";

            using (SqlConnection conn = new SqlConnection(connStr))
            using (SqlCommand cmd = new SqlCommand(query, conn))
            {
                // Parameter setup: Use DBNull.Value for null or empty strings
                cmd.Parameters.AddWithValue("@User", username ?? (object)DBNull.Value);
                cmd.Parameters.AddWithValue("@Email", email ?? (object)DBNull.Value);
                cmd.Parameters.AddWithValue("@First", firstName ?? (object)DBNull.Value);
                cmd.Parameters.AddWithValue("@Last", lastName ?? (object)DBNull.Value);
                cmd.Parameters.AddWithValue("@Gender", gender ?? (object)DBNull.Value);
                cmd.Parameters.AddWithValue("@Country", country ?? (object)DBNull.Value);
                cmd.Parameters.AddWithValue("@Role", role ?? (object)DBNull.Value);
                cmd.Parameters.AddWithValue("@Type", string.IsNullOrEmpty(studentType) ? (object)DBNull.Value : studentType);
                cmd.Parameters.AddWithValue("@ID", userID);

                try
                {
                    conn.Open();
                    cmd.ExecuteNonQuery();
                    LogManager.LogEvent(username, userID, "USER_UPDATED", $"Account details modified for UserID: {userID}.", "UserManager.aspx");
                }
                catch (Exception ex)
                {
                    LogManager.LogEvent(username, userID, "DB_UPDATE_FAILED", $"Failed to update user {userID}: {ex.Message}", "UserManager.aspx");
                    litMessage.Text = "<div class='alert alert-danger mt-2'>Update Failed: " + ex.Message + "</div>";
                }
            }

            gvUsers.EditIndex = -1;
            BindUserGrid();
        }

        protected void gvUsers_RowCancelingEdit(object sender, GridViewCancelEditEventArgs e)
        {
            gvUsers.EditIndex = -1; // Exit Edit Mode
            BindUserGrid();
        }

        // --- D: DELETE (Row Deleting) ---
        protected void gvUsers_RowDeleting(object sender, GridViewDeleteEventArgs e)
        {
            string userID = Convert.ToString(gvUsers.DataKeys[e.RowIndex].Value);

            // IMPORTANT: Check for related data (enrollments, links, streaks) before deleting!
            string query = "DELETE FROM Users WHERE UserID = @ID";

            using (SqlConnection conn = new SqlConnection(connStr))
            using (SqlCommand cmd = new SqlCommand(query, conn))
            {
                cmd.Parameters.AddWithValue("@ID", userID);

                try
                {
                    conn.Open();
                    cmd.ExecuteNonQuery();
                    BindUserGrid();
                    litMessage.Text = "<div class='alert alert-success mt-2'>User deleted successfully.</div>";
                }
                catch (Exception ex)
                {
                    litMessage.Text = "<div class='alert alert-danger mt-2'>Delete Failed. Check for related data.</div>";
                }
            }
        }
        private string GenerateNewUserID(string prefix)
        {
            // Find the current highest ID for the given prefix
            // use CAST and ORDER BY to ensure we get the largest number correctly
            string query = @"
                SELECT TOP 1 UserID
                FROM Users 
                WHERE UserID LIKE @Prefix + '[0-9]%' 
                ORDER BY UserID DESC";

            string newID = prefix + "001"; 

            using (SqlConnection conn = new SqlConnection(connStr))
            using (SqlCommand cmd = new SqlCommand(query, conn))
            {
                cmd.Parameters.AddWithValue("@Prefix", prefix);
                try
                {
                    conn.Open();
                    object result = cmd.ExecuteScalar();

                    if (result != null)
                    {
                        string lastID = result.ToString().Trim(); 

                        // Extract the numeric part 
                        string numericPartString = lastID.Substring(prefix.Length);

                        if (int.TryParse(numericPartString, out int lastNumber))
                        {
                            int nextNumber = lastNumber + 1;
                            // Format the new number with leading zeros 
                            newID = prefix + nextNumber.ToString("D3");
                        }
                    }
                }
                catch (Exception ex)
                {
                    System.Diagnostics.Debug.WriteLine("UserID Generation Error: " + ex.Message);             
                    newID = prefix + Guid.NewGuid().ToString().Substring(0, 4).ToUpper();
                }
            }
            return newID;
        }
        private void PopulateCountryDropdown(DropDownList ddl)
        {
            // Your code to load countries
            var countries = CultureInfo.GetCultures(CultureTypes.SpecificCultures)
                .Select(c => new RegionInfo(c.LCID).EnglishName)
                .Distinct()
                .OrderBy(c => c)
                .ToList();

            ddl.DataSource = countries;
            ddl.DataBind();
            ddl.Items.Insert(0, new ListItem("-- Select Country --", ""));
        }
        protected void btnInsertNewUser_Click(object sender, EventArgs e)
        {
            if (!Page.IsValid)
            {
                return;
            }
            // Retrieve all fields, ensuring they are trimmed
            string newUsername = txtNewUsername.Text.Trim();
            string newHashedPassword = BCrypt.Net.BCrypt.HashPassword(txtNewPassword.Text);
            string newFirstName = txtNewFirstName.Text.Trim();
            string newLastName = txtNewLastName.Text.Trim();
            string newEmail = txtNewEmail.Text.Trim();
            string newGender = ddlNewGender.SelectedValue.Trim();
            string newCountry = ddlNewCountry.SelectedValue;
            string newRole = ddlNewRole.SelectedValue;

            string newStudentType = null;
            if (newRole.ToUpper() == "STUDENT")
            {
                newStudentType = ddlNewStudentType.SelectedValue;
            }
            string prefix;
            switch (newRole.ToUpper())
            {
                case "STUDENT": prefix = "S"; break;
                case "TUTOR": prefix = "T"; break;
                case "PARENT": prefix = "P"; break;
                case "CONTENTADMIN": prefix = "CA"; break;
                case "SYSTEMADMIN": prefix = "SA"; break;
                default: prefix = "U"; break;
            }
            string newUserID = GenerateNewUserID(prefix);

            // 2. SQL Insertion
            string query = @"
                INSERT INTO Users 
                (UserID, Username, Password, FirstName, LastName, Email, Gender, Country, Role, StudentType) 
                VALUES 
                (@ID, @User, @Pass, @First, @Last, @Email, @Gender, @Country, @Role, @Type)";

            using (SqlConnection conn = new SqlConnection(connStr))
            using (SqlCommand cmd = new SqlCommand(query, conn))
            {
                cmd.Parameters.AddWithValue("@ID", newUserID);
                cmd.Parameters.AddWithValue("@User", newUsername);
                cmd.Parameters.AddWithValue("@Pass", newHashedPassword);
                cmd.Parameters.AddWithValue("@First", newFirstName ?? (object)DBNull.Value);
                cmd.Parameters.AddWithValue("@Last", newLastName ?? (object)DBNull.Value);
                cmd.Parameters.AddWithValue("@Email", newEmail ?? (object)DBNull.Value);
                cmd.Parameters.AddWithValue("@Gender", newGender ?? (object)DBNull.Value);
                cmd.Parameters.AddWithValue("@Country", newCountry ?? (object)DBNull.Value);
                cmd.Parameters.AddWithValue("@Role", newRole);
                cmd.Parameters.AddWithValue("@Type", newStudentType ?? (object)DBNull.Value);

                try
                {
                    conn.Open();
                    cmd.ExecuteNonQuery();
                    BindUserGrid();
                    upnlUserGrid.Update();
                    LogManager.LogEvent(newUsername, newUserID, "USER_CREATED", $"New user created with role: {newRole}.", "UserManager.aspx");
                    litInsertUserMessage.Text = $"<div class='alert alert-success mt-2'>User {newUsername} ({newRole}) created successfully with ID {newUserID}.</div>";
                   
                    txtNewUsername.Text = string.Empty;
                    txtNewPassword.Text = string.Empty;
                    txtNewPassword.Attributes["value"] = string.Empty;
                    txtNewFirstName.Text = string.Empty;
                    txtNewLastName.Text = string.Empty;
                    txtNewEmail.Text = string.Empty;
                    ddlNewGender.SelectedIndex = 0;
                    ddlNewCountry.SelectedIndex = 0;
                    ddlNewRole.SelectedIndex = 0;
                    pnlNewStudentType.Visible = false;
                }
                catch (Exception ex)
                {
                    LogManager.LogEvent(newUsername, null, "DB_INSERT_FAILED", $"Failed to create user: {ex.Message}", "UserManager.aspx");
                    litInsertUserMessage.Text = $"<div class='alert alert-danger mt-2'>Creation Failed: {ex.Message}</div>";
                }
            }

        }
    }
}