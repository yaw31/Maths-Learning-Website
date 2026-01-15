using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data.SqlClient;
using System.Linq;
using System.Reflection;
using System.Web;
using System.Web.UI;
using System.Web.UI.HtmlControls;
using System.Web.UI.WebControls;

namespace webassign1
{
    public partial class ModulesDetails : System.Web.UI.Page
    {
        private string connStr = ConfigurationManager.ConnectionStrings["ConnectionString"].ConnectionString;

        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                // CRITICAL FIX: Read the ID directly as a string (AGB01)
                string moduleIdString = Request.QueryString["id"]?.Trim();

                if (!string.IsNullOrEmpty(moduleIdString))
                {
                    // Call the loading methods with the string ID
                    LoadModuleData(moduleIdString);

                    if (User.Identity.IsAuthenticated)
                    {
                        // You will need to modify this method call too
                        LoadUserEnrollmentStatus(moduleIdString, User.Identity.Name);
                    }
                    else
                    {
                        btnEnroll.Visible = true;
                    }
                }
                else
                {
                    // This block catches the 'Invalid module requested' error
                    litMessage.Text = "<div class='alert alert-danger'>Invalid module requested.</div>";
                    pnlModuleDetails.Visible = false;
                }
            }
        }
        private void LoadModuleData(string moduleID)
        {
            string query = "SELECT ModuleName, Description, TargetAudience, LessonContent FROM Modules WHERE ModuleID = @ID";

            using (SqlConnection conn = new SqlConnection(connStr))
            using (SqlCommand cmd = new SqlCommand(query, conn))
            {
                cmd.Parameters.AddWithValue("@ID", moduleID);
                try
                {
                    conn.Open();
                    SqlDataReader reader = cmd.ExecuteReader();
                    if (reader.Read())
                    {
                        lblModuleName.Text = reader["ModuleName"].ToString();

                        lblTargetAudience.Text = reader["TargetAudience"].ToString() + " Level";
                        pnlModuleDetails.Visible = true;
                        litDescription.Text = reader["Description"].ToString();
                    }
                    else
                    {
                        litMessage.Text = "<div class='alert alert-warning'>Module not found.</div>";
                    }
                }
                catch (Exception ex)
                {
                    litMessage.Text = "<div class='alert alert-danger'>Database error: " + ex.Message + "</div>";
                }
            }
        }

        private void LoadUserEnrollmentStatus(string moduleID, string username)
        {
            // A complex query would join Users, StudentModules, and Modules tables
            // For simplicity, we'll assume a helper function gets the progress.

            int progress = GetProgressFromDB(moduleID, username);

            if (progress >= 0) // Meaning user is enrolled
            {
                btnEnroll.Visible = false;
                pnlProgress.Visible = true;
                lblEnrollStatus.Text = "Enrolled";
                lblProgressPercent.Text = progress + "%";

                // Set the progress bar width dynamically using C#
                HtmlGenericControl progressBarDiv = (HtmlGenericControl)pnlProgress.FindControl("progressBar");
                if (progressBarDiv != null)
                {
                    progressBarDiv.Style["width"] = progress + "%";
                }
            }
            else
            {
                btnEnroll.Visible = true;
                pnlProgress.Visible = false;
                lblEnrollStatus.Text = "Not Enrolled";
            }
        }

        // PLACEHOLDER: Function to retrieve progress (0 to 100) or -1 if not enrolled
        private int GetProgressFromDB(string moduleID, string username)
        {
            int progress = -1; // Default to not enrolled
            string userID = GetUserIDString(username);
            if (userID == null) return -1;

            string query = @"
                SELECT ProgressPercent 
                FROM StudentProgress 
                WHERE UserID = @UserID AND ModuleID = @ModuleID AND CourseID IS NULL";

            using (SqlConnection conn = new SqlConnection(connStr))
            using (SqlCommand cmd = new SqlCommand(query, conn))
            {
                cmd.Parameters.AddWithValue("@UserID", userID);
                cmd.Parameters.AddWithValue("@ModuleID", moduleID);
                try
                {
                    conn.Open();
                    object result = cmd.ExecuteScalar();
                    if (result != null && result != DBNull.Value)
                    {
                        progress = Convert.ToInt32(result);
                    }
                }
                catch (Exception ex)
                {
                    System.Diagnostics.Debug.WriteLine("GetProgressFromDB Error: " + ex.Message);
                }
            }
            return progress;
        }

        protected void btnEnroll_Click(object sender, EventArgs e)
        {
            if (!User.Identity.IsAuthenticated)
            {
                Response.Redirect("~/Login.aspx?returnUrl=" + Request.RawUrl);
                return;
            }

            string currentUsername = User.Identity.Name;
            string currentUserID = GetUserIDString(currentUsername);
            string moduleID = Request.QueryString["id"]?.Trim();

            if (string.IsNullOrEmpty(currentUserID) || string.IsNullOrEmpty(moduleID))
            {
                litMessage.Text = "<div class='alert alert-danger'>Error: Could not identify user or module.</div>";
                return;
            }

            // REVISED QUERY: Inserts into the new table with CourseID as NULL
            string query = @"
                INSERT INTO StudentProgress 
                (UserID, ModuleID, ProgressPercent, CourseID) 
                VALUES 
                (@UserID, @ModuleID, 0, NULL)";

            using (SqlConnection conn = new SqlConnection(connStr))
            using (SqlCommand cmd = new SqlCommand(query, conn))
            {
                cmd.Parameters.AddWithValue("@UserID", currentUserID);
                cmd.Parameters.AddWithValue("@ModuleID", moduleID);
                try
                {
                    conn.Open();
                    cmd.ExecuteNonQuery();
                    litMessage.Text = "<div class='alert alert-success mt-2'>You are now enrolled!</div>";
                    LogManager.LogEvent(currentUsername, currentUserID, "ENROLL_SUCCESS", $"User self-enrolled in Module {moduleID}.", "ModulesDetails.aspx");
                    Response.Redirect(Request.RawUrl);
                }
                catch (SqlException ex)
                {
                    if (ex.Number == 2627) // Unique constraint violation
                    {
                        litMessage.Text = "<div class='alert alert-warning mt-2'>You are already enrolled in this module.</div>";
                    }
                    else
                    {
                        litMessage.Text = "<div class='alert alert-danger mt-2'>Enrollment Failed.</div>";
                        LogManager.LogEvent(currentUsername, currentUserID, "ENROLL_FAILED_SQL", ex.Message, "ModulesDetails.aspx");
                    }
                }
            }
        }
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

        protected void btnContinue_Click(object sender, EventArgs e)
        {
            // Get the ModuleID from the URL
            string moduleID = Request.QueryString["id"]?.Trim();

            if (!string.IsNullOrEmpty(moduleID))
            {
                // Redirect the student to the actual quiz page
                Response.Redirect($"~/TakeQuiz.aspx?ModuleID={moduleID}");
            }
            else
            {
                // This should not happen if the page loaded correctly
                litMessage.Text = "<div class='alert alert-danger'>Could not determine the module ID.</div>";
            }
        }
    }
}