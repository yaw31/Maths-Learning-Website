using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data.SqlClient;
using System.Linq;
using System.Net.Mail;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace webassign1
{
    public partial class ForgotPassword : System.Web.UI.Page
    {
        private string connStr = ConfigurationManager.ConnectionStrings["ConnectionString"].ConnectionString;
        protected void Page_Load(object sender, EventArgs e)
        {

        }
        protected void btnSendLink_Click(object sender, EventArgs e)
        {
            if (!Page.IsValid) return;

            string email = txtEmail.Text.Trim();
            string token = Guid.NewGuid().ToString(); // Create a unique token
            DateTime expiry = DateTime.Now.AddMinutes(20); // Link is valid for 20 minutes
            string userID = null;

            // 1. Find user and save the token to their account
            using (SqlConnection conn = new SqlConnection(connStr))
            using (SqlCommand cmd = new SqlCommand("UPDATE Users SET PasswordResetToken = @Token, PasswordResetExpiry = @Expiry WHERE Email = @Email; SELECT UserID FROM Users WHERE Email = @Email", conn))
            {
                cmd.Parameters.AddWithValue("@Email", email);
                cmd.Parameters.AddWithValue("@Token", token);
                cmd.Parameters.AddWithValue("@Expiry", expiry);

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
                    litMessage.Text = "<div class='alert alert-danger'>A database error occurred.</div>";
                    LogManager.LogEvent(null, null, "DB_PASS_RESET_FAIL", ex.Message, "ForgotPassword.aspx");
                    return;
                }
            }

            // 2. If a user was found (userID is not null), send the email
            if (userID != null)
            {
                try
                {
                    // Construct the reset link
                    string resetUrl = $"{Request.Url.Scheme}://{Request.Url.Authority}{ResolveUrl("~/ResetPassword.aspx")}?token={token}";

                    // Get email settings from Web.config
                    string fromEmail = ConfigurationManager.AppSettings["ContactFormFromEmail"];
                    string appPassword = ConfigurationManager.AppSettings["ContactFormAppPassword"];

                    MailMessage msg = new MailMessage();
                    msg.From = new MailAddress(fromEmail, "WuGee Math Support");
                    msg.To.Add(new MailAddress(email));
                    msg.Subject = "Your WuGee Math Password Reset Link";
                    msg.Body = $"You requested a password reset. Click the link below to create a new password.\n\n" +
                               $"{resetUrl}\n\n" +
                               $"This link will expire in 20 minutes.";

                    SmtpClient client = new SmtpClient("smtp.gmail.com", 587);
                    client.EnableSsl = true;
                    client.Credentials = new System.Net.NetworkCredential(fromEmail, appPassword);
                    client.Send(msg);
                }
                catch (Exception ex)
                {
                    LogManager.LogEvent(email, userID, "MAIL_SEND_FAIL", "Forgot password email failed: " + ex.Message, "ForgotPassword.aspx");
                    // Don't show the error to the user, just log it
                }
            }

            // 3. Show a generic message (for security, don't confirm if the email exists)
            litMessage.Text = "<div class='alert alert-success'>If an account with that email exists, a password reset link has been sent to it.</div>";
            btnSendLink.Enabled = false;
        }
    }
}