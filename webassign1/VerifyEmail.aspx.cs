using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data.SqlClient;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace webassign1
{
    public partial class VerifyEmail : System.Web.UI.Page
    {
        private string connStr = ConfigurationManager.ConnectionStrings["ConnectionString"].ConnectionString;
        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                string token = Request.QueryString["token"];

                if (string.IsNullOrEmpty(token))
                {
                    litMessage.Text = "<div class='alert alert-danger'>Invalid verification link. No token was provided.</div>";
                    return;
                }

                string userID = null;

                // 1. Find the user with this token
                string queryFind = "SELECT UserID FROM Users WHERE EmailVerificationToken = @Token";

                using (SqlConnection conn = new SqlConnection(connStr))
                using (SqlCommand cmdFind = new SqlCommand(queryFind, conn))
                {
                    cmdFind.Parameters.AddWithValue("@Token", token);
                    try
                    {
                        conn.Open();
                        object result = cmdFind.ExecuteScalar();
                        if (result != null)
                        {
                            userID = result.ToString().Trim();
                        }
                    }
                    catch (Exception ex)
                    {
                        litMessage.Text = "<div class='alert alert-danger'>A database error occurred.</div>";
                        LogManager.LogEvent(null, null, "DB_TOKEN_VALIDATE_FAIL", ex.Message, "VerifyEmail.aspx");
                        return;
                    }
                }

                // 2. If a user was found, activate them
                if (userID != null)
                {
                    // Update the user: set as verified and clear the token
                    string queryUpdate = "UPDATE Users SET IsEmailVerified = 1, EmailVerificationToken = NULL WHERE UserID = @UserID";

                    using (SqlConnection conn = new SqlConnection(connStr))
                    using (SqlCommand cmdUpdate = new SqlCommand(queryUpdate, conn))
                    {
                        cmdUpdate.Parameters.AddWithValue("@UserID", userID);
                        conn.Open();
                        cmdUpdate.ExecuteNonQuery();
                    }

                    litMessage.Text = "<div class='alert alert-success'>Thank you! Your email has been verified. You can now <a href='Login.aspx'>log in</a>.</div>";
                    LogManager.LogEvent(null, userID, "EMAIL_VERIFIED", "User successfully verified email.", "VerifyEmail.aspx");
                }
                else
                {
                    // No user found, token is invalid or already used
                    litMessage.Text = "<div class='alert alert-danger'>This verification link is invalid or has already been used.</div>";
                }
            }
        }
    }
}