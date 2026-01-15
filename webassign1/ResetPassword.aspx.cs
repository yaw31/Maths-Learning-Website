using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data.SqlClient;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using BCrypt.Net;

namespace webassign1
{
    public partial class ResetPassword : System.Web.UI.Page
    {
        private string connStr = ConfigurationManager.ConnectionStrings["ConnectionString"].ConnectionString;
        private string userID = null;
        protected void Page_Load(object sender, EventArgs e)
        {
            
            if (!IsPostBack)
            {
                string token = Request.QueryString["token"];

                if (string.IsNullOrEmpty(token))
                {
                    ShowError("Invalid link. No token was provided.");
                    return;
                }

                // 1. Validate the token
                if (ValidateToken(token))
                {
                    // Token is valid! Show the form.
                    pnlReset.Visible = true;
                    hfToken.Value = token; 
                }
                else
                {
                    // Token is invalid or expired
                    ShowError("This password reset link is invalid or has expired. Please request a new one.");
                }
            }
        }
        private bool ValidateToken(string token)
        {
            // Checks if a user exists with this token AND the token has not expired
            string query = "SELECT UserID FROM Users WHERE PasswordResetToken = @Token AND PasswordResetExpiry > GETDATE()";

            using (SqlConnection conn = new SqlConnection(connStr))
            using (SqlCommand cmd = new SqlCommand(query, conn))
            {
                cmd.Parameters.AddWithValue("@Token", token);
                try
                {
                    conn.Open();
                    object result = cmd.ExecuteScalar();
                    if (result != null)
                    {
                        this.userID = result.ToString().Trim(); 
                        return true;
                    }
                }
                catch (Exception ex)
                {
                    LogManager.LogEvent(null, null, "DB_TOKEN_VALIDATE_FAIL", ex.Message, "ResetPassword.aspx");
                }
            }
            return false;
        }
        protected void btnResetPassword_Click(object sender, EventArgs e)
        {
            if (!Page.IsValid) return;

            string token = hfToken.Value;

            // Re-validate the token on postback to be safe
            if (!ValidateToken(token))
            {
                ShowError("Your session has expired. Please request a new reset link.");
                return;
            }

            // 1. Hash the new password
            string newHashedPassword = BCrypt.Net.BCrypt.HashPassword(txtNewPassword.Text);

            // 2. Update the password and clear the token (so it can't be reused)
            string query = @"UPDATE Users SET 
                                Password = @HashedPassword, 
                                PasswordResetToken = NULL, 
                                PasswordResetExpiry = NULL 
                             WHERE UserID = @UserID";

            using (SqlConnection conn = new SqlConnection(connStr))
            using (SqlCommand cmd = new SqlCommand(query, conn))
            {
                cmd.Parameters.AddWithValue("@HashedPassword", newHashedPassword);
                cmd.Parameters.AddWithValue("@UserID", this.userID);

                try
                {
                    conn.Open();
                    cmd.ExecuteNonQuery();

                    // 3. Success!
                    pnlReset.Visible = false;
                    litMessage.Text = "<div class='alert alert-success'>Your password has been reset successfully. You can now <a href='Login.aspx'>log in</a>.</div>";
                    LogManager.LogEvent(null, this.userID, "PASSWORD_RESET", "User reset their password via token.", "ResetPassword.aspx");
                }
                catch (Exception ex)
                {
                    ShowError("A database error occurred. Please try again.");
                    LogManager.LogEvent(null, this.userID, "DB_PASS_UPDATE_FAIL", ex.Message, "ResetPassword.aspx");
                }
            }
        }

        private void ShowError(string message)
        {
            pnlReset.Visible = false;
            litMessage.Text = $"<div class='alert alert-danger'>{message}</div>";
        }
    }
}