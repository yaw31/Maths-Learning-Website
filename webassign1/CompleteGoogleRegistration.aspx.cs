using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data.SqlClient;
using System.Globalization;
using System.Linq;
using System.Web;
using System.Web.Security;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace webassign1
{
    public partial class CompleteGoogleRegistration : System.Web.UI.Page
    {
        private string connStr = ConfigurationManager.ConnectionStrings["ConnectionString"].ConnectionString;
        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                PopulateCountryDropdown(ddlCountry);
                // --- This is how the data is passed from the Google Login callback ---
                if (Session["GoogleEmail"] != null && Session["GoogleName"] != null && Session["GoogleUserID"] != null)
                {
                    txtEmail.Text = Session["GoogleEmail"].ToString();
                    txtFirstName.Text = Session["GoogleName"].ToString();
                   
                }
                else
                {
                    // If the session is empty, they don't belong here.
                    litMessage.Text = "<div class='alert alert-danger'>Could not retrieve Google information. Please try logging in again.</div>";
                    btnCompleteRegistration.Enabled = false;
                }
            }
        }
        // Show/Hide the "Student Type" dropdown
        protected void ddlRole_SelectedIndexChanged(object sender, EventArgs e)
        {
            pnlStudentType.Visible = (ddlRole.SelectedValue == "Student");
        }
        protected void btnCompleteRegistration_Click(object sender, EventArgs e)
        {
            if (!Page.IsValid) return;

            // Get all data from the form
            string email = txtEmail.Text;
            string firstName = txtFirstName.Text.Trim();
            string lastName = txtLastName.Text.Trim();
            string gender = ddlGender.SelectedValue; 
            string country = ddlCountry.SelectedValue;
            string role = ddlRole.SelectedValue;
            string studentType = (role == "Student") ? ddlStudentType.SelectedValue : null;

            // Get the Google ID from the Session
            string googleUserID = Session["GoogleUserID"]?.ToString();
            if (string.IsNullOrEmpty(googleUserID))
            {
                litMessage.Text = "<div class='alert alert-danger'>Session timed out. Please try logging in again.</div>";
                return;
            }

            // 2. Generate a new WuGee UserID
            string prefix;
            switch (role.ToUpper())
            {
                case "STUDENT": prefix = "S"; break;
                case "PARENT": prefix = "P"; break;
                case "TUTOR": prefix = "T"; break;
                default: prefix = "U"; break;
            }
            string newUserID = GenerateNewUserID(prefix); 

            // 3. Insert into Users table
            string query = @"
            INSERT INTO Users (UserID, Username, Email, FirstName, LastName, Gender, Country, Role, StudentType, GoogleUserID, Password) 
            VALUES (@UserID, @Username, @Email, @First, @Last, @Gender, @Country, @Role, @Type, @GoogleID, @Password)";

            using (SqlConnection conn = new SqlConnection(connStr))
            using (SqlCommand cmd = new SqlCommand(query, conn))
            {
                cmd.Parameters.AddWithValue("@UserID", newUserID);
                cmd.Parameters.AddWithValue("@Username", email); 
                cmd.Parameters.AddWithValue("@Email", email);
                cmd.Parameters.AddWithValue("@First", firstName);
                cmd.Parameters.AddWithValue("@Last", lastName);
                cmd.Parameters.AddWithValue("@Gender", gender);
                cmd.Parameters.AddWithValue("@Country", country); 
                cmd.Parameters.AddWithValue("@Role", role);
                cmd.Parameters.AddWithValue("@Type", studentType ?? (object)DBNull.Value);
                cmd.Parameters.AddWithValue("@GoogleID", googleUserID);
                cmd.Parameters.AddWithValue("@Password", Guid.NewGuid().ToString()); 

                try
                {
                    conn.Open();
                    cmd.ExecuteNonQuery();

                 
                    LogManager.LogEvent(email, newUserID, "GOOGLE_REGISTERED", "New user registered via Google.", "CompleteGoogleRegistration.aspx");
                    // GET TIMEOUT 
                    string sTimeout = GetSetting("SessionTimeout");
                    if (!int.TryParse(sTimeout, out int timeoutMinutes))
                    {
                        timeoutMinutes = 60; 
                    }

                    // CREATE TICKET 
                    FormsAuthenticationTicket ticket = new FormsAuthenticationTicket(
                        1, email, DateTime.Now, DateTime.Now.AddMinutes(timeoutMinutes), false, role);

                    string encryptedTicket = FormsAuthentication.Encrypt(ticket);
                    HttpCookie authCookie = new HttpCookie(FormsAuthentication.FormsCookieName, encryptedTicket);
                    authCookie.Expires = ticket.Expiration;
                    Response.Cookies.Add(authCookie);

                    Response.Redirect("~/DashboardRouter.aspx");
                }
                catch (SqlException ex)
                {
                    if (ex.Number == 2627) // Unique constraint violation
                    {
                        litMessage.Text = "<div class='alert alert-danger'>This email or username is already registered.</div>";
                    }
                    else
                    {
                        litMessage.Text = "<div class='alert alert-danger'>Database error: " + ex.Message + "</div>";
                    }
                }
            }
        }
        private void PopulateCountryDropdown(DropDownList ddl)
        {
            var countries = CultureInfo.GetCultures(CultureTypes.SpecificCultures)
                .Select(c => new RegionInfo(c.LCID).EnglishName)
                .Distinct()
                .OrderBy(c => c)
                .ToList();

            ddl.DataSource = countries;
            ddl.DataBind();
            ddl.Items.Insert(0, new ListItem("-- Select Country --", ""));
        }

        private string GenerateNewUserID(string prefix)
        {
            // Find the current highest ID for the given prefix
 
            string query = @"
                SELECT TOP 1 UserID
                FROM Users 
                WHERE UserID LIKE @Prefix + '[0-9]%' 
                ORDER BY UserID DESC";

            string newID = prefix + "001"; // Default starting ID: S001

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

                        // Extract the numeric part (starting after the prefix, e.g., "005")
                        string numericPartString = lastID.Substring(prefix.Length);

                        if (int.TryParse(numericPartString, out int lastNumber))
                        {
                            int nextNumber = lastNumber + 1;
                            // Format the new number with leading zeros (D3 ensures 001, 010, 100)
                            newID = prefix + nextNumber.ToString("D3");
                        }
                    }
                }
                catch (Exception ex)
                {
                    System.Diagnostics.Debug.WriteLine("UserID Generation Error: " + ex.Message);
                    // Fallback to avoid complete crash, but investigate why sequential failed
                    newID = prefix + Guid.NewGuid().ToString().Substring(0, 4).ToUpper();
                }
            }
            return newID;
        }
        private string GetSetting(string key)
        {
            string value = null;
            string query = "SELECT SettingValue FROM SystemSettings WHERE SettingKey = @Key";
            using (SqlConnection conn = new SqlConnection(connStr))
            using (SqlCommand cmd = new SqlCommand(query, conn))
            {
                cmd.Parameters.AddWithValue("@Key", key);
                try
                {
                    conn.Open();
                    object result = cmd.ExecuteScalar();
                    if (result != null) value = result.ToString();
                }
                catch (Exception ex)
                {
                    System.Diagnostics.Debug.WriteLine("Error getting setting: " + ex.Message);
                }
            }
            return value;
        }
    }
}