using System;
using System.Configuration;
using System.Data.SqlClient;
using System.IO;
using System.Net;
using System.Web;
using System.Web.Script.Serialization;
using System.Web.Security;

namespace webassign1
{
    public partial class GoogleLoginCallback : System.Web.UI.Page
    {
        private string connStr = ConfigurationManager.ConnectionStrings["ConnectionString"].ConnectionString;

        protected void Page_Load(object sender, EventArgs e)
        {
            string code = Request.QueryString["code"];
            if (code != null)
            {
                string clientId = "682134350369-jfpb8osh0uotjb9reu1tcqgnbdueaqvn.apps.googleusercontent.com";
                string clientSecret = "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";
               // string redirectUri = "https://localhost:44332/GoogleLoginCallback.aspx";
                string redirectUri = HttpContext.Current.Request.Url.GetLeftPart(UriPartial.Authority) + "/GoogleLoginCallback.aspx";

                string tokenRequestUri = "https://oauth2.googleapis.com/token";
                string postData = $"code={code}&client_id={clientId}&client_secret={clientSecret}&redirect_uri={redirectUri}&grant_type=authorization_code";

                using (var client = new WebClient())
                {
                    try
                    {
                        // --- Step 1: Exchange code for access token ---
                        client.Headers[HttpRequestHeader.ContentType] = "application/x-www-form-urlencoded";
                        string response = client.UploadString(tokenRequestUri, postData);

                        dynamic tokenInfo = new JavaScriptSerializer().DeserializeObject(response);
                        string accessToken = tokenInfo["access_token"];

                        // --- Step 2: Get user info (including the unique ID) ---
                        string userInfoJson = client.DownloadString("https://www.googleapis.com/oauth2/v2/userinfo?access_token=" + accessToken);
                        dynamic user = new JavaScriptSerializer().DeserializeObject(userInfoJson);

                        string email = user["email"];
                        string name = user["name"];
                        string googleId = user["id"]; // Get the unique Google ID

                        // --- Step 3: Check if this Google user already exists in your DB ---
                        string wuGeeUsername = FindUserByGoogleId(googleId);

                        if (wuGeeUsername != null)
                        {
                            // --- SCENARIO A: RETURNING USER (REVISED) ---

                            // 1. Get the custom timeout
                            string sTimeout = GetSetting("SessionTimeout");
                            if (!int.TryParse(sTimeout, out int timeoutMinutes))
                            {
                                timeoutMinutes = 60; // Default
                            }

                            // 2. Get the user's role
                            string userRole = GetUserRoleFromDatabase(wuGeeUsername);

                            // 3. Create the custom ticket
                            FormsAuthenticationTicket ticket = new FormsAuthenticationTicket(
                                1,                                  // Version
                                wuGeeUsername,                      // User's name
                                DateTime.Now,                       // Issue date
                                DateTime.Now.AddMinutes(timeoutMinutes), // Expiration date (from DB)
                                false,                              // Not persistent
                                userRole                            // Store role in ticket
                            );

                            string encryptedTicket = FormsAuthentication.Encrypt(ticket);
                            HttpCookie authCookie = new HttpCookie(FormsAuthentication.FormsCookieName, encryptedTicket);
                            authCookie.Expires = ticket.Expiration;
                            Response.Cookies.Add(authCookie);

                            Response.Redirect("~/DashboardRouter.aspx");
                        }
                        else
                        {
                            // --- SCENARIO B: NEW USER  ---
                            // User is new. Save their info to the Session.
                            Session["GoogleEmail"] = email;
                            Session["GoogleName"] = name;
                            Session["GoogleUserID"] = googleId; // Pass the unique ID

                            // NOW redirect them to the page to complete registration
                            Response.Redirect("~/CompleteGoogleRegistration.aspx");
                        }
                    }
                    catch (System.Threading.ThreadAbortException)
                    {
                        
                        // A redirect is happening. This is normal behavior.
                        // We catch it and do nothing, allowing the redirect to complete.
                    }
                    catch (Exception ex)
                    {
                       
                        LogManager.LogEvent(null, null, "GOOGLE_LOGIN_FAIL", ex.Message, "GoogleLoginCallback.aspx");
                        Response.Redirect("~/Login.aspx?error=googlefailed");
                    }
                }
            }
            else
            {
                // User cancelled the Google login
                Response.Redirect("~/Login.aspx?error=googlecancelled");
            }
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

        /// <summary>
        /// Checks the database for an existing user via their unique Google ID.
        /// </summary>
        /// <returns>The user's WuGee Username if found, otherwise null.</returns>
        private string FindUserByGoogleId(string googleId)
        {
            string query = "SELECT Username FROM Users WHERE GoogleUserID = @GoogleID";
            using (SqlConnection conn = new SqlConnection(connStr))
            using (SqlCommand cmd = new SqlCommand(query, conn))
            {
                cmd.Parameters.AddWithValue("@GoogleID", googleId);
                try
                {
                    conn.Open();
                    object result = cmd.ExecuteScalar();
                    if (result != null)
                    {
                        return result.ToString();
                    }
                }
                catch (Exception ex)
                {
                    LogManager.LogEvent(null, null, "DB_QUERY_FAIL", "FindUserByGoogleId failed: " + ex.Message, "GoogleLoginCallback.aspx");
                }
            }
            return null; // User not found
        }
    }
}