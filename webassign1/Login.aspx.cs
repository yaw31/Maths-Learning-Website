using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data.SqlClient;
using System.Linq;
using System.Web;
using System.Web.Security;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Net;
using System.IO;
using System.Web.Script.Serialization;
using BCrypt.Net;

namespace webassign1
{

    public partial class Login : System.Web.UI.Page
    {
        public class RecaptchaResponse
        {
            public bool success { get; set; }
            public System.Collections.Generic.List<string> error_codes { get; set; }
        }
        string connStr = ConfigurationManager.ConnectionStrings["ConnectionString"].ConnectionString;
        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                // Check if the reCAPTCHA should be shown
                if (Session["LoginAttempts"] != null && (int)Session["LoginAttempts"] >= 3)
                {
                    pnlRecaptcha.Visible = true;
                }
            }
        }
        // ADD THE VALIDATION METHOD 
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
                LogManager.LogEvent(null, null, "RECAPTCHA_FAIL", ex.Message, "Login.aspx");
                return false;
            }
        }
        protected void btnLogin_Click(object sender, EventArgs e)
        {
            // (Recaptcha check is unchanged)
            if (pnlRecaptcha.Visible)
            {
                if (!ValidateRecaptcha())
                {
                    lblMessage.Text = "Please check the \"I'm not a robot\" box.";
                    lblMessage.ForeColor = System.Drawing.Color.Red;
                    return;
                }
            }

            string username = txtUsername.Text.Trim();
            string password = txtPassword.Text;

            // --- 1. MODIFY QUERY to get IsEmailVerified ---
            string query = "SELECT UserID, Role, Password, IsEmailVerified FROM Users WHERE Username = @Username";

            using (SqlConnection conn = new SqlConnection(connStr))
            using (SqlCommand cmd = new SqlCommand(query, conn))
            {
                cmd.Parameters.AddWithValue("@Username", username);
                try
                {
                    conn.Open();
                    SqlDataReader reader = cmd.ExecuteReader();

                    if (reader.Read())
                    {
                        // --- 2. READ ALL DATA ---
                        string storedHash = reader["Password"].ToString();
                        string userID = reader["UserID"].ToString().Trim();
                        string userRole = reader["Role"].ToString().Trim();
                        bool isEmailVerified = (bool)reader["IsEmailVerified"];

                        bool isPasswordCorrect = false;
                        try
                        {
                            if (!string.IsNullOrEmpty(storedHash))
                            {
                                isPasswordCorrect = BCrypt.Net.BCrypt.Verify(password, storedHash);
                            }
                        }
                        catch (BCrypt.Net.SaltParseException)
                        {
                            LogManager.LogEvent(username, userID, "LOGIN_FAIL", "Invalid password hash (not BCrypt).", "Login.aspx");
                            isPasswordCorrect = false;
                        }

                        if (isPasswordCorrect)
                        {
                            // --- 3. ADD VERIFICATION CHECK ---
                            if (isEmailVerified)
                            {
                                // --- SCENARIO A: LOGIN SUCCESS ---
                                reader.Close();
                                Session["LoginAttempts"] = 0;

                          
                                string sTimeout = GetSetting("SessionTimeout");
                                if (!int.TryParse(sTimeout, out int timeoutMinutes)) { timeoutMinutes = 60; }
                                FormsAuthenticationTicket ticket = new FormsAuthenticationTicket(1, username, DateTime.Now, DateTime.Now.AddMinutes(timeoutMinutes), false, userRole);
                                string encryptedTicket = FormsAuthentication.Encrypt(ticket);
                                HttpCookie authCookie = new HttpCookie(FormsAuthentication.FormsCookieName, encryptedTicket);
                                authCookie.Expires = ticket.Expiration;
                                Response.Cookies.Add(authCookie);
                                LogManager.LogEvent(username, userID, "LOGIN_SUCCESS", "User authenticated.", "Login.aspx");
                                Response.Redirect("~/DashboardRouter.aspx");
                            }
                            else
                            {
                                // --- SCENARIO B: NOT VERIFIED ---
                                reader.Close();
                                HandleFailedLogin(username, userID, "Login failed (email not verified).");
                                lblMessage.Text = "Your account is not activated. Please check your email for the verification link.";
                            }
                        }
                        else
                        {
                            // --- SCENARIO C: PASSWORD FAILURE ---
                            reader.Close();
                            HandleFailedLogin(username, userID, "Invalid credentials (password mismatch).");
                        }
                    }
                    else
                    {
                        // --- SCENARIO D: USER NOT FOUND ---
                        reader.Close();
                        HandleFailedLogin(username, null, "Invalid credentials (user not found).");
                    }
                }
                catch (Exception ex)
                {
                   
                    lblMessage.Text = "A database error occurred. Please try again.";
                }
            }
        }
        private void HandleFailedLogin(string username, string userID, string logMessage)
        {
            // Initialize the counter if it doesn't exist
            if (Session["LoginAttempts"] == null)
            {
                Session["LoginAttempts"] = 0;
            }

            // Increment the counter
            int attempts = (int)Session["LoginAttempts"] + 1;
            Session["LoginAttempts"] = attempts;

            // Log the failure
            LogManager.LogEvent(username, userID, "LOGIN_FAILED", logMessage, "Login.aspx");

            // Show the reCAPTCHA if attempts reach 3
            if (attempts >= 3)
            {
                pnlRecaptcha.Visible = true;
            }


            lblMessage.Text = "Invalid username or password.";
            lblMessage.ForeColor = System.Drawing.Color.Red;
        }
        protected void btnGoogleLogin_Click(object sender, EventArgs e)
        {
            string clientId = "682134350369-jfpb8osh0uotjb9reu1tcqgnbdueaqvn.apps.googleusercontent.com";
            string clientSecret = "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";
            //string redirectUri = "https://localhost:44332/GoogleLoginCallback.aspx";
            string redirectUri = HttpContext.Current.Request.Url.GetLeftPart(UriPartial.Authority) + "/GoogleLoginCallback.aspx";


            string state = Guid.NewGuid().ToString();
            string url = "https://accounts.google.com/o/oauth2/v2/auth?" +
                         "response_type=code" +
                         "&scope=openid%20email%20profile" +
                         "&redirect_uri=" + HttpUtility.UrlEncode(redirectUri) +
                         "&client_id=" + clientId +
                         "&access_type=offline" +
                         "&prompt=consent";

            Response.Redirect(url);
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