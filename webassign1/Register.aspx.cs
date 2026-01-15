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
using BCrypt.Net;
using System.Net;
using System.IO;
using System.Web.Script.Serialization;
using System.Net.Mail;

namespace webassign1
{
    // 2. ADD THIS SMALL HELPER CLASS (to read Google's response)
    public class RecaptchaResponse
    {
        public bool success { get; set; }
        public List<string> error_codes { get; set; }
    }

    public partial class Register : System.Web.UI.Page
    {
        private string connStr = ConfigurationManager.ConnectionStrings["ConnectionString"].ConnectionString;
        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                // ... (your existing PopulateCountryDropdown code) ...
                var countries = CultureInfo.GetCultures(CultureTypes.SpecificCultures)
                    .Select(c => new RegionInfo(c.LCID).EnglishName)
                    .Distinct()
                    .OrderBy(c => c)
                    .ToList();
                ddlCountry.DataSource = countries;
                ddlCountry.DataBind();
                ddlCountry.Items.Insert(0, new ListItem("-- Select Country --", ""));
            }
        }

        protected void ddlRole_SelectedIndexChanged(object sender, EventArgs e)
        {
            pnlStudentType.Visible = ddlRole.SelectedValue == "Student";
        }

        private string GenerateNewUserID(string prefix)
        {
            // Find the current highest ID for the given prefix
            // We use CAST and ORDER BY to ensure we get the largest number correctly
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
                        string lastID = result.ToString().Trim(); // e.g., "S005"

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


        // 3. ADD THIS VALIDATION METHOD
        public bool ValidateRecaptcha()
        {
            try
            {
                string secretKey = ConfigurationManager.AppSettings["RecaptchaSecretKey"];
                var response = Request.Form["g-recaptcha-response"];
                var client = new WebClient();
                var result = client.DownloadString(
                    $"https://www.google.com/recaptcha/api/siteverify?secret={secretKey}&response={response}");

                var js = new JavaScriptSerializer();
                var data = js.Deserialize<RecaptchaResponse>(result);

                return data.success;
            }
            catch (Exception ex)
            {
                LogManager.LogEvent(null, null, "RECAPTCHA_FAIL", ex.Message, "Register.aspx");
                return false;
            }
        }


        // 4. MODIFY YOUR btnRegister_Click METHOD
        protected void btnRegister_Click(object sender, EventArgs e)
        {
            if (!Page.IsValid) return;

            if (!ValidateRecaptcha())
            {
                litMessage.Text = "<div class='alert alert-danger mt-2'>Please check the \"I'm not a robot\" box.</div>";
                return;
            }

            // Get all user data
            string username = txtUsername.Text.Trim();
            string email = txtEmail.Text.Trim();
            string hashedPassword = BCrypt.Net.BCrypt.HashPassword(txtPassword.Text);
            string firstName = txtFirstName.Text.Trim();
            string lastName = txtLastName.Text.Trim();
            string gender = ddlGender.SelectedValue.Trim();
            string country = ddlCountry.Text.Trim();
            string role = ddlRole.SelectedValue;
            string studentType = (role == "Student" && pnlStudentType.Visible) ? ddlStudentType.SelectedValue : null;

            // --- 2. GENERATE TOKEN AND NEW USERID ---
            string token = Guid.NewGuid().ToString();
            string newUserID = GenerateNewUserID(GetPrefixFromRole(role));

            // --- 3. MODIFY QUERY TO ADD TOKEN AND VERIFIED STATUS ---
            string query = @"
            INSERT INTO Users 
            (UserID, Username, Password, FirstName, LastName, Email, Gender, Country, Role, StudentType, 
             EmailVerificationToken, IsEmailVerified) 
            VALUES 
            (@ID, @User, @Pass, @First, @Last, @Email, @Gender, @Country, @Role, @Type, 
             @Token, 0)"; // 0 = false (not verified)

            using (SqlConnection conn = new SqlConnection(connStr))
            using (SqlCommand cmd = new SqlCommand(query, conn))
            {
                cmd.Parameters.AddWithValue("@ID", newUserID);
                cmd.Parameters.AddWithValue("@User", username);
                cmd.Parameters.AddWithValue("@Pass", hashedPassword);
                cmd.Parameters.AddWithValue("@First", firstName);
                cmd.Parameters.AddWithValue("@Last", lastName);
                cmd.Parameters.AddWithValue("@Email", email);
                cmd.Parameters.AddWithValue("@Gender", string.IsNullOrEmpty(gender) ? (object)DBNull.Value : gender);
                cmd.Parameters.AddWithValue("@Country", country);
                cmd.Parameters.AddWithValue("@Role", role);
                cmd.Parameters.AddWithValue("@Type", studentType ?? (object)DBNull.Value);
                cmd.Parameters.AddWithValue("@Token", token); // Add the new token

                try
                {
                    conn.Open();
                    cmd.ExecuteNonQuery();

                    // --- 4. SEND THE VERIFICATION EMAIL ---
                    SendVerificationEmail(email, token);

                    LogManager.LogEvent(username, newUserID, "USER_REGISTERED", "New user registered. Awaiting email verification.", "Register.aspx");

                    // --- 5. DO NOT LOG THEM IN. SHOW A MESSAGE. ---
                    // FormsAuthentication.RedirectFromLoginPage(username, false); // <-- REMOVE THIS
                    litMessage.Text = "<div class='alert alert-success mt-2'>Registration successful! Please check your email (" + email + ") to activate your account.</div>";

                    pnlRegisterForm.Visible = false;
                }
                catch (SqlException ex)
                {
                    if (ex.Number == 2627) // Unique constraint violation
                    {
                        // Check if the error message is about the Email constraint
                        if (ex.Message.Contains("UQ_Users_Email"))
                        {
                            litMessage.Text = "<div class='alert alert-danger mt-2'>Registration Failed: This email address is already in use.</div>";
                        }
                        // Check if the error is about the Username (assuming it has a unique constraint too)
                        else if (ex.Message.Contains("UQ_Users_Username"))
                        {
                            litMessage.Text = "<div class='alert alert-danger mt-2'>Registration Failed: This username is already taken.</div>";
                        }
                        else
                        {
                            // A generic message if we're not sure which unique part failed
                            litMessage.Text = "<div class='alert alert-danger mt-2'>Registration Failed: The username or email is already in use.</div>";
                        }
                    }
                    else
                    {
                        litMessage.Text = $"<div class='alert alert-danger mt-2'>System Error: Could not create account.</div>";
                        LogManager.LogEvent(username, null, "DB_REGISTER_FAILED", ex.Message, "Register.aspx");
                    }
                }
                catch (Exception ex)
                {
                    // Catch email errors
                    litMessage.Text = $"<div class='alert alert-danger mt-2'>System Error: Could not send verification email. {ex.Message}</div>";
                    LogManager.LogEvent(username, newUserID, "MAIL_SEND_FAIL", ex.Message, "Register.aspx");
                }
            }
        }
        private string GetPrefixFromRole(string role)
        {
            switch (role.ToUpper())
            {
                case "STUDENT": return "S";
                case "PARENT": return "P";
                case "TUTOR": return "T";
                default: return "U";
            }
        }
        private void SendVerificationEmail(string userEmail, string token)
        {
            // Construct the verification link
            string verifyUrl = $"{Request.Url.Scheme}://{Request.Url.Authority}{ResolveUrl("~/VerifyEmail.aspx")}?token={token}";

            // Get email settings from Web.config
            string fromEmail = ConfigurationManager.AppSettings["ContactFormFromEmail"];
            string appPassword = ConfigurationManager.AppSettings["ContactFormAppPassword"];

            MailMessage msg = new MailMessage();
            msg.From = new MailAddress(fromEmail, "WuGee Math Support");
            msg.To.Add(new MailAddress(userEmail));
            msg.Subject = "Activate Your WuGee Math Account";
            msg.Body = $"Welcome to WuGee Math!\n\n" +
                       $"Click the link below to activate your account:\n\n" +
                       $"{verifyUrl}\n\n" +
                       $"If you did not register, please ignore this email.";

            SmtpClient client = new SmtpClient("smtp.gmail.com", 587);
            client.EnableSsl = true;
            client.Credentials = new System.Net.NetworkCredential(fromEmail, appPassword);

            // This will throw an exception if it fails, which btnRegister_Click will catch
            client.Send(msg);
        }
    }
}