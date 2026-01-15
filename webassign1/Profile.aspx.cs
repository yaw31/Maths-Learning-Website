using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data.SqlClient;
using System.Globalization;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace webassign1
{
    public partial class Profile : System.Web.UI.Page
    {
        private string connStr = ConfigurationManager.ConnectionStrings["ConnectionString"].ConnectionString;
        private string currentUserID = null;
        private string currentUsername = null;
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
                    System.Diagnostics.Debug.WriteLine("Role Check Error (Profile): " + ex.Message);
                }
            }
            return role;
        }
        protected void Page_Load(object sender, EventArgs e)
        {
            if (!User.Identity.IsAuthenticated)
            {
                Response.Redirect("~/Login.aspx");
                return;
            }

            currentUsername = User.Identity.Name;
            currentUserID = GetUserIDString(currentUsername); // Assumes helper method is here
            string userRole = GetUserRoleFromDatabase(currentUsername);
            if (userRole?.ToLower() == "student")
            {
                pnlParentLink.Visible = true;
            }

            if (!IsPostBack)
            {
                PopulateCountryDropdown(ddlCountry);
                LoadProfileData();
            }
        }
        private void PopulateCountryDropdown(DropDownList ddl)
        {
            // This is the code you provided, which is correct
            var countries = CultureInfo.GetCultures(CultureTypes.SpecificCultures)
                .Select(c => new RegionInfo(c.LCID).EnglishName)
                .Distinct()
                .OrderBy(c => c)
                .ToList();

            ddl.DataSource = countries;
            ddl.DataBind();
            ddl.Items.Insert(0, new ListItem("-- Select Country --", ""));
        }
        private void LoadProfileData()
        {
            string query = "SELECT Username, UserID, FirstName, LastName, Email, Gender, Country, GoogleUserID FROM Users WHERE UserID = @UserID";

            using (SqlConnection conn = new SqlConnection(connStr))
            using (SqlCommand cmd = new SqlCommand(query, conn))
            {
                cmd.Parameters.AddWithValue("@UserID", currentUserID);
                try
                {
                    conn.Open();
                    SqlDataReader reader = cmd.ExecuteReader();
                    if (reader.Read())
                    {
                        // (Your existing code to fill textboxes is unchanged)
                        txtUsername.Text = reader["Username"].ToString().Trim();
                        txtUserID.Text = reader["UserID"].ToString().Trim();
                        txtFirstName.Text = reader["FirstName"].ToString().Trim();
                        txtLastName.Text = reader["LastName"].ToString().Trim();
                        txtEmail.Text = reader["Email"].ToString().Trim();
                        string gender = reader["Gender"].ToString().Trim();
                        if (ddlGender.Items.FindByValue(gender) != null) { ddlGender.SelectedValue = gender; }
                        string country = reader["Country"].ToString().Trim();
                        if (ddlCountry.Items.FindByValue(country) != null) { ddlCountry.SelectedValue = country; }                       

                        // --- 2. ADD THIS NEW LOGIC ---
                        string googleId = reader["GoogleUserID"]?.ToString();

                        if (!string.IsNullOrEmpty(googleId))
                        {
                            // This is a Google user
                            divChangePassword.Visible = false;

                            // Make the profile panel full-width for a cleaner look
                            divProfileDetails.Attributes["class"] = "col-lg-12";
                        }
                        else
                        {
                            // This is a local password user
                            divChangePassword.Visible = true;
                            divProfileDetails.Attributes["class"] = "col-lg-6";
                        }
                    }
                }
                catch (Exception ex)
                {
                    litMessage.Text = "<div class='alert alert-danger'>Could not load profile: " + ex.Message + "</div>";
                }
            }
        }

        protected void btnUpdateProfile_Click(object sender, EventArgs e)
        {
            string query = @"
            UPDATE Users SET 
                FirstName = @First, 
                LastName = @Last,  
                Gender = @Gender, 
                Country = @Country 
            WHERE UserID = @UserID";

            using (SqlConnection conn = new SqlConnection(connStr))
            using (SqlCommand cmd = new SqlCommand(query, conn))
            {
                cmd.Parameters.AddWithValue("@First", txtFirstName.Text.Trim());
                cmd.Parameters.AddWithValue("@Last", txtLastName.Text.Trim());
                cmd.Parameters.AddWithValue("@Gender", ddlGender.SelectedValue);
                cmd.Parameters.AddWithValue("@Country", ddlCountry.SelectedValue);
                cmd.Parameters.AddWithValue("@UserID", currentUserID);

                try
                {
                    conn.Open();
                    cmd.ExecuteNonQuery();
                    litMessage.Text = "<div class='alert alert-success'>Profile updated successfully!</div>";
                    LogManager.LogEvent(currentUsername, currentUserID, "PROFILE_UPDATED", "User updated their own profile.", "Profile.aspx");
                }
                catch (Exception ex)
                {
                    litMessage.Text = "<div class='alert alert-danger'>Update Failed: " + ex.Message + "</div>";
                    LogManager.LogEvent(currentUsername, currentUserID, "PROFILE_UPDATE_FAIL", ex.Message, "Profile.aspx");
                }
            }
        }

        protected void btnChangePassword_Click(object sender, EventArgs e)
        {
            string oldPass = txtOldPassword.Text;
            string newPass = txtNewPassword.Text;

            string queryCheck = "SELECT Password FROM Users WHERE UserID = @UserID";

            using (SqlConnection conn = new SqlConnection(connStr))
            {
                conn.Open(); // Open the connection once

                // 3. Verify the old password
                string storedHash = null;
                using (SqlCommand cmdCheck = new SqlCommand(queryCheck, conn))
                {
                    cmdCheck.Parameters.AddWithValue("@UserID", currentUserID);


                    try
                    {
                        object result = cmdCheck.ExecuteScalar();
                        if (result != null)
                        {
                            storedHash = result.ToString();
                        }
                    }
                    catch (Exception ex)
                    {
                        litMessage.Text = "<div class='alert alert-danger'>Password Check Failed: " + ex.Message + "</div>";
                        return;
                    }
                } // cmdCheck is disposed

                // 5. Perform the BCrypt verification
                bool isOldPasswordCorrect = false;
                if (storedHash != null)
                {
                    isOldPasswordCorrect = BCrypt.Net.BCrypt.Verify(oldPass, storedHash);
                }

                if (!isOldPasswordCorrect)
                {
                    litMessage.Text = "<div class='alert alert-danger'>Current Password is incorrect.</div>";
                    return;
                }

                // 6. Update to the new, HASHED password
                string newHashedPassword = BCrypt.Net.BCrypt.HashPassword(newPass);

                string queryUpdate = "UPDATE Users SET Password = @NewPassword WHERE UserID = @UserID";
                using (SqlCommand cmdUpdate = new SqlCommand(queryUpdate, conn))
                {              

                    cmdUpdate.Parameters.AddWithValue("@NewPassword", newHashedPassword);

                    cmdUpdate.Parameters.AddWithValue("@UserID", currentUserID);
                    cmdUpdate.ExecuteNonQuery();
                }

                litMessage.Text = "<div class='alert alert-success'>Password changed successfully!</div>";
                LogManager.LogEvent(currentUsername, currentUserID, "PASSWORD_CHANGED", "User changed their password.", "Profile.aspx");
            } // Connection is closed
        
        }
        protected void btnGenerateCode_Click(object sender, EventArgs e)
        {
            // 1. Generate a random 6-character code
            string newCode = GenerateRandomCode();
            DateTime expiry = DateTime.Now.AddHours(24);

            // 2. Save code and expiry date to the database for this user
            string query = "UPDATE Users SET ParentLinkCode = @Code, ParentLinkCodeExpiry = @Expiry WHERE UserID = @UserID";

            using (SqlConnection conn = new SqlConnection(connStr)) // connStr must be a class variable
            using (SqlCommand cmd = new SqlCommand(query, conn))
            {
                cmd.Parameters.AddWithValue("@Code", newCode);
                cmd.Parameters.AddWithValue("@Expiry", expiry);
                cmd.Parameters.AddWithValue("@UserID", currentUserID); // currentUserID must be a class variable

                try
                {
                    conn.Open();
                    cmd.ExecuteNonQuery();

                    // 3. Show the new code to the student
                    txtLinkCode.Text = newCode;
                    litCodeMessage.Text = "<div class='alert alert-success mt-2'>Code is valid for 24 hours.</div>";
                }
                catch (Exception ex)
                {
                    litCodeMessage.Text = "<div class='alert alert-danger mt-2'>Could not generate code: " + ex.Message + "</div>";
                }
            }
        }
        private string GenerateRandomCode(int length = 6)
        {
            const string chars = "ABCDEFGHJKLMNPQRSTUVWXYZ23456789"; // Removed confusing chars like I, 1, O, 0
            Random random = new Random();
            return new string(Enumerable.Repeat(chars, length)
                .Select(s => s[random.Next(s.Length)]).ToArray());
        }

    }
}