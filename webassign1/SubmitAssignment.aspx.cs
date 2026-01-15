using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data.SqlClient;
using System.IO;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace webassign1
{
    public partial class SubmitAssignment : System.Web.UI.Page
    {
        private string connStr = ConfigurationManager.ConnectionStrings["ConnectionString"].ConnectionString;
        private int currentAssignmentID;
        private int currentCourseID; 
        private string currentUserID;
        private string currentUsername;
        protected void Page_Load(object sender, EventArgs e)
        {
            // --- 1. Security & Setup ---
            if (!User.Identity.IsAuthenticated)
            {
                Response.Redirect("~/Login.aspx");
                return;
            }

            currentUsername = User.Identity.Name;
            currentUserID = GetUserIDString(currentUsername);

            if (!int.TryParse(Request.QueryString["AssignmentID"], out currentAssignmentID))
            {
                litMessage.Text = "<div class='alert alert-danger'>Invalid Assignment ID.</div>";
                btnSubmitAssignment.Enabled = false;
                return;
            }

            // --- 2. Load Assignment Details & Perform Security Check ---
            if (!IsPostBack)
            {
                if (!LoadAssignmentDetails())
                {
                    // If details fail to load (e.g., bad ID), stop.
                    btnSubmitAssignment.Enabled = false;
                    return;
                }

                // SECURITY CHECK: Is this student enrolled in the course this assignment belongs to?
                if (!IsStudentEnrolled(currentUserID, currentCourseID))
                {
                    LogManager.LogEvent(currentUsername, currentUserID, "ACCESS_DENIED", $"Student attempted to access AssignmentID {currentAssignmentID} (not enrolled).", "SubmitAssignment.aspx");
                    Response.Redirect("~/AccessDenied.aspx");
                    return;
                }
            }
        }
        // --- 3. Data Loading Method ---
        // Loads assignment details and returns 'true' if successful
        private bool LoadAssignmentDetails()
        {
            string query = "SELECT Title, Notes, CourseID, TutorFileName, TutorFilePath FROM Assignments WHERE AssignmentID = @ID";
            using (SqlConnection conn = new SqlConnection(connStr))
            using (SqlCommand cmd = new SqlCommand(query, conn))
            {
                cmd.Parameters.AddWithValue("@ID", currentAssignmentID);
                conn.Open();
                SqlDataReader reader = cmd.ExecuteReader();
                if (reader.Read())
                {
                    lblAssignmentTitle.Text = reader["Title"].ToString();
                    litTutorNotes.Text = reader["Notes"].ToString();
                    currentCourseID = Convert.ToInt32(reader["CourseID"]);
                    LoadExistingSubmission();
                    lnkBackToCourse.NavigateUrl = $"~/ViewCourse.aspx?CourseID={currentCourseID}";

                   
                    string fileName = reader["TutorFileName"].ToString();
                    string filePath = reader["TutorFilePath"].ToString();

                    if (!string.IsNullOrEmpty(fileName))
                    {
                        pnlTutorFile.Visible = true;
                        lnkTutorFile.Text = fileName;
                        lnkTutorFile.NavigateUrl = ResolveUrl(filePath);
                    }                

                    return true;
                }
                else
                {
                    litMessage.Text = "<div class='alert alert-danger'>Assignment not found.</div>";
                    return false;
                }
            }
        }
        // --- 4. Submit Button Click Handler ---
        protected void btnSubmitAssignment_Click(object sender, EventArgs e)
        {
            if (!Page.IsValid) return;

            if (!fileUploadSubmission.HasFile)
            {
                litMessage.Text = "<div class='alert alert-warning'>Please select a file to upload.</div>";
                return;
            }

            string studentComments = txtStudentComments.Text;
            string fileName = Path.GetFileName(fileUploadSubmission.FileName);
            string fileExt = Path.GetExtension(fileName).ToLower();

            // 1. Validate file type
            if (fileExt != ".pdf" && fileExt != ".docx")
            {
                litMessage.Text = "<div class='alert alert-danger'>Invalid file type. Only .pdf and .docx files are allowed.</div>";
                return;
            }

            // 2. Create a secure path and file name
            // e.g., ~/Submissions/101/S001/
            string virtualDirectory = $"~/Submissions/{currentAssignmentID}/{currentUserID}/";
            string physicalDirectory = Server.MapPath(virtualDirectory);

            // Create the directory if it doesn't exist
            Directory.CreateDirectory(physicalDirectory);

            // Create a unique file path to prevent overwrites
            string uniqueFileName = $"{DateTime.Now:yyyyMMddHHmmss}_{fileName}";
            string physicalPath = Path.Combine(physicalDirectory, uniqueFileName);
            string virtualPath = virtualDirectory + uniqueFileName;

            // 3. Save the file
            try
            {
                fileUploadSubmission.SaveAs(physicalPath);
            }
            catch (Exception ex)
            {
                litMessage.Text = "<div class='alert alert-danger'>File save error: " + ex.Message + "</div>";
                LogManager.LogEvent(currentUsername, currentUserID, "FILE_SAVE_FAIL", ex.Message, "SubmitAssignment.aspx");
                return;
            }

            // 4. Save the file info to the database (this is your old "UPDATE" logic)
            //
            string query = @"
            IF EXISTS (SELECT 1 FROM AssignmentSubmissions WHERE AssignmentID = @AssignmentID AND UserID = @UserID)
                UPDATE AssignmentSubmissions 
                SET SubmissionText = @SubmissionText, FileName = @FileName, FilePath = @FilePath, SubmissionDate = GETDATE()
                WHERE AssignmentID = @AssignmentID AND UserID = @UserID
            ELSE
                INSERT INTO AssignmentSubmissions (AssignmentID, UserID, SubmissionText, FileName, FilePath, SubmissionDate) 
                VALUES (@AssignmentID, @UserID, @SubmissionText, @FileName, @FilePath, GETDATE())";

            using (SqlConnection conn = new SqlConnection(connStr))
            using (SqlCommand cmd = new SqlCommand(query, conn))
            {
                cmd.Parameters.AddWithValue("@AssignmentID", currentAssignmentID);
                cmd.Parameters.AddWithValue("@UserID", currentUserID);
                cmd.Parameters.AddWithValue("@SubmissionText", studentComments); // Use this for comments
                cmd.Parameters.AddWithValue("@FileName", fileName); // The original file name
                cmd.Parameters.AddWithValue("@FilePath", virtualPath); // The server path
                try
                {
                    conn.Open();
                    cmd.ExecuteNonQuery();
                    litMessage.Text = "<div class='alert alert-success'>Your assignment has been submitted successfully!</div>";
                    LoadExistingSubmission();
                }
                catch (Exception ex)
                {
                    litMessage.Text = "<div class='alert alert-danger'>Error submitting: " + ex.Message + "</div>";
                    LogManager.LogEvent(currentUsername, currentUserID, "DB_INSERT_FAIL", "Assignment submission failed: " + ex.Message, "SubmitAssignment.aspx");
                }
            }
            StreakManager.UpdateStudentStreak(currentUserID);
        }
        private void LoadExistingSubmission()
        {
            // 1. Query for the new file columns
            string query = "SELECT SubmissionText, TutorGrade, TutorFeedback, FileName, FilePath FROM AssignmentSubmissions WHERE AssignmentID = @AssignmentID AND UserID = @UserID";

            using (SqlConnection conn = new SqlConnection(connStr))
            using (SqlCommand cmd = new SqlCommand(query, conn))
            {
                cmd.Parameters.AddWithValue("@AssignmentID", currentAssignmentID);
                cmd.Parameters.AddWithValue("@UserID", currentUserID);

                try
                {
                    conn.Open();
                    SqlDataReader reader = cmd.ExecuteReader();
                    if (reader.Read())
                    {
                        // --- A submission exists! ---
                        string submissionText = reader["SubmissionText"].ToString(); // This is the student's comment
                        string grade = reader["TutorGrade"].ToString();
                        string feedback = reader["TutorFeedback"].ToString();
                        string fileName = reader["FileName"].ToString();
                        string filePath = reader["FilePath"].ToString();

                        // 1. Fill the *new* comment box
                        txtStudentComments.Text = submissionText;

                        // 2. Show the existing file panel
                        if (!string.IsNullOrEmpty(fileName))
                        {
                            pnlExistingFile.Visible = true;
                            lnkExistingFile.Text = fileName;
                            lnkExistingFile.NavigateUrl = ResolveUrl(filePath);
                        }

                        if (!string.IsNullOrEmpty(grade))
                        {
                            // 3. If it's GRADED:
                            txtStudentComments.ReadOnly = true;
                            fileUploadSubmission.Enabled = false; // Disable file upload
                            btnSubmitAssignment.Visible = false; // Hide submit button

                            pnlFeedback.Visible = true;
                            lblGrade.Text = grade;
                            litTutorFeedback.Text = feedback;
                            litMessage.Text = "<div class='alert alert-success'>This assignment has been graded.</div>";
                        }
                        else
                        {
                            // 4. If SUBMITTED but NOT GRADED:
                            litMessage.Text = "<div class='alert alert-info'>You have already submitted. You can upload a new file or update your comments.</div>";
                            btnSubmitAssignment.Text = "Update Submission";

                            // CRITICAL: Disable the validator. The user doesn't *have* to upload a new file to update comments.
                            rfvFile.Enabled = false;
                        }
                    }
                    else
                    {
                        // 5. No submission yet
                        // Ensure the validator is enabled for the first submission
                        rfvFile.Enabled = true;
                    }
                }
                catch (Exception ex)
                {
                    litMessage.Text = "<div class='alert alert-danger'>Error loading submission: " + ex.Message + "</div>";
                }
            }
        }
        // Checks if this student is enrolled in the course
        private bool IsStudentEnrolled(string userID, int courseID)
        {
            // This check ensures the student is part of the course, 
            // which gives them permission to see the assignment.
            string query = "SELECT COUNT(1) FROM StudentProgress WHERE UserID = @UserID AND CourseID = @CourseID";
            using (SqlConnection conn = new SqlConnection(connStr))
            using (SqlCommand cmd = new SqlCommand(query, conn))
            {
                cmd.Parameters.AddWithValue("@UserID", userID);
                cmd.Parameters.AddWithValue("@CourseID", courseID);
                conn.Open();
                int count = (int)cmd.ExecuteScalar();
                return (count > 0);
            }
        }
        // Add this helper method to SubmitAssignment.aspx.cs
        private int GetTotalAssignmentsSubmitted(string userID)
        {
            int count = 0;
            // This query counts all submissions by this user.
            string query = @"SELECT COUNT(SubmissionID) 
                     FROM AssignmentSubmissions 
                     WHERE UserID = @UserID";

            using (SqlConnection conn = new SqlConnection(connStr))
            using (SqlCommand cmd = new SqlCommand(query, conn))
            {
                cmd.Parameters.AddWithValue("@UserID", userID);
                try
                {
                    conn.Open();
                    object result = cmd.ExecuteScalar();
                    if (result != null && result != DBNull.Value)
                    {
                        count = Convert.ToInt32(result);
                    }
                }
                catch (Exception ex)
                {
                    LogManager.LogEvent(currentUsername, currentUserID, "HELPER_FAIL", "GetTotalAssignmentsSubmitted failed: " + ex.Message, "SubmitAssignment.aspx");
                }
            }
            return count;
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
    }
}