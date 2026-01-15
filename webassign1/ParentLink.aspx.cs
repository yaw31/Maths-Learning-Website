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
    public partial class ParentLink : System.Web.UI.Page
    {
        private string connStr = ConfigurationManager.ConnectionStrings["ConnectionString"].ConnectionString;

        protected void Page_Load(object sender, EventArgs e)
        {
            if (!User.Identity.IsAuthenticated)
            {
                Response.Redirect("~/Login.aspx");
            }
        }

        protected void btnLinkAccount_Click(object sender, EventArgs e)
        {
            if (!User.Identity.IsAuthenticated) return;

            string parentUsername = User.Identity.Name;
            string linkCode = txtLinkCode.Text.Trim().ToUpper();

            if (string.IsNullOrEmpty(linkCode))
            {
                litMessage.Text = "<div class='alert alert-danger mt-3'>Please enter a link code.</div>";
                return;
            }

            string parentID = GetUserIDString(parentUsername, "Parent");
            if (string.IsNullOrEmpty(parentID))
            {
                litMessage.Text = "<div class='alert alert-danger mt-3'>Error: Your parent account could not be verified.</div>";
                return;
            }

            string studentID = null;

            using (SqlConnection conn = new SqlConnection(connStr))
            {
                conn.Open();
                SqlTransaction transaction = conn.BeginTransaction();
                try
                {
         
                    string findQuery = @"SELECT UserID FROM Users 
                                         WHERE ParentLinkCode = @Code 
                                           AND ParentLinkCodeExpiry > GETDATE() 
                                           AND Role = 'Student'";

                    using (SqlCommand findCmd = new SqlCommand(findQuery, conn, transaction))
                    {
                        findCmd.Parameters.AddWithValue("@Code", linkCode);
                        object result = findCmd.ExecuteScalar();
                        if (result != null)
                        {
                            studentID = result.ToString().Trim();
                        }
                    }
                    if (string.IsNullOrEmpty(studentID))
                    {
                        litMessage.Text = "<div class='alert alert-danger mt-3'>This code is invalid, expired, or does not belong to a student.</div>";
                        transaction.Rollback();
                        return;
                    }            
                    string insertQuery = "INSERT INTO ParentStudentLinks (ParentUserID, StudentUserID) VALUES (@ParentID, @StudentID)";
                    using (SqlCommand insertCmd = new SqlCommand(insertQuery, conn, transaction))
                    {
                        insertCmd.Parameters.AddWithValue("@ParentID", parentID);
                        insertCmd.Parameters.AddWithValue("@StudentID", studentID);
                        insertCmd.ExecuteNonQuery();
                    }
                    string clearQuery = "UPDATE Users SET ParentLinkCode = NULL, ParentLinkCodeExpiry = NULL WHERE UserID = @StudentID";
                    using (SqlCommand clearCmd = new SqlCommand(clearQuery, conn, transaction))
                    {
                        clearCmd.Parameters.AddWithValue("@StudentID", studentID);
                        clearCmd.ExecuteNonQuery();
                    }
                    transaction.Commit();
                    litMessage.Text = "<div class='alert alert-success mt-3'>Account linked successfully!</div>";
                    txtLinkCode.Text = ""; 
                }
                catch (SqlException ex)
                {
                    transaction.Rollback();
                    if (ex.Number == 2627) // Unique key violation
                    {
                        litMessage.Text = "<div class='alert alert-warning mt-3'>This student is already linked to your account.</div>";
                    }
                    else
                    {
                        litMessage.Text = "<div class='alert alert-danger mt-3'>Database Error: " + ex.Message + "</div>";
                    }
                }
            }
        }

        // Helper to get the UserID and verify the role
        private string GetUserIDString(string username, string requiredRole)
        {
            string userID = null;
            string query = "SELECT UserID FROM Users WHERE Username = @Username AND Role = @Role";

            using (SqlConnection conn = new SqlConnection(connStr))
            using (SqlCommand cmd = new SqlCommand(query, conn))
            {
                cmd.Parameters.AddWithValue("@Username", username);
                cmd.Parameters.AddWithValue("@Role", requiredRole);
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
                    System.Diagnostics.Debug.WriteLine("GetUserIDString Error: " + ex.Message);
                }
            }
            return userID;
        }
    }
}