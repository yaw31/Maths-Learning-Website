using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using System.IO;
using System.Linq;
using System.Web;
using System.Web.Security;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace webassign1
{
    public partial class CourseManager : System.Web.UI.Page
    {
        private string connStr = ConfigurationManager.ConnectionStrings["ConnectionString"].ConnectionString;
        private int currentCourseID; // Stores the CourseID from the URL
        private string currentTutorID; // Stores the logged-in Tutor's ID

        protected void Page_Load(object sender, EventArgs e)
        {
            // --- Security Checks ---
            if (!User.Identity.IsAuthenticated)
            {
                Response.Redirect("~/Login.aspx");
                return;
            }

            // Get TutorID for security
            currentTutorID = GetUserIDString(User.Identity.Name);

            // Get CourseID from URL
            if (!int.TryParse(Request.QueryString["CourseID"], out currentCourseID))
            {
                litMessage.Text = "<div class='alert alert-danger'>Invalid Course ID.</div>";
                return;
            }

            if (!IsPostBack)
            {
                // Verify this tutor owns this course
                if (!VerifyCourseOwnership())
                {
                    LogManager.LogEvent(User.Identity.Name, currentTutorID, "ACCESS_DENIED", $"Tutor attempted to access CourseID {currentCourseID}.", "CourseManager.aspx");
                    Response.Redirect("~/AccessDenied.aspx");
                    return;
                }

                LoadCourseDetails();
                BindCourseModulesGrid();
                BindEnrolledStudentsGrid();
                LoadAvailableModulesDropdown();
                LoadAvailableStudentsDropdown();
                BindAssignmentsGrid();
            }
        }

        // --- Data Loading and Binding ---

        // Loads Course Name and Code at top of page
        private void LoadCourseDetails()
        {
            string query = "SELECT CourseName, CourseCode FROM Courses WHERE CourseID = @CourseID AND TutorID = @TutorID";
            using (SqlConnection conn = new SqlConnection(connStr))
            using (SqlCommand cmd = new SqlCommand(query, conn))
            {
                cmd.Parameters.AddWithValue("@CourseID", currentCourseID);
                cmd.Parameters.AddWithValue("@TutorID", currentTutorID);
                conn.Open();
                SqlDataReader reader = cmd.ExecuteReader();
                if (reader.Read())
                {
                    lblCourseName.Text = reader["CourseName"].ToString();
                    lblCourseCode.Text = reader["CourseCode"].ToString();
                }
            }
        }
        private void LoadAvailableStudentsDropdown()
        {
            DataTable dt = new DataTable();
            // This query selects all students who are NOT already in this specific course
            string query = @"
            SELECT UserID, (FirstName + ' ' + LastName + ' (' + Username + ')') AS StudentName 
            FROM Users
            WHERE Role = 'Student' 
            AND UserID NOT IN (
                SELECT UserID FROM StudentProgress WHERE CourseID = @CourseID
            )";

            using (SqlConnection conn = new SqlConnection(connStr))
            using (SqlCommand cmd = new SqlCommand(query, conn))
            {
                cmd.Parameters.AddWithValue("@CourseID", currentCourseID);
                SqlDataAdapter da = new SqlDataAdapter(cmd);
                da.Fill(dt);
            }

            ddlAvailableStudents.DataSource = dt;
            ddlAvailableStudents.DataBind();
            ddlAvailableStudents.Items.Insert(0, new ListItem("-- Select a Student --", ""));
        }
        // Binds the "Modules Already in this Course" grid
        private void BindCourseModulesGrid()
        {
            DataTable dt = new DataTable();
            string query = @"
                SELECT M.ModuleID, M.ModuleName, M.TargetAudience 
                FROM Modules M
                JOIN CourseModules CM ON M.ModuleID = CM.ModuleID
                WHERE CM.CourseID = @CourseID";

            using (SqlConnection conn = new SqlConnection(connStr))
            using (SqlCommand cmd = new SqlCommand(query, conn))
            {
                cmd.Parameters.AddWithValue("@CourseID", currentCourseID);
                SqlDataAdapter da = new SqlDataAdapter(cmd);
                da.Fill(dt);
            }
            gvCourseModules.DataSource = dt;
            gvCourseModules.DataBind();
        }

        // Binds the "Currently Enrolled Students" grid
        private void BindEnrolledStudentsGrid()
        {

            DataTable dt = new DataTable();
            // We get a DISTINCT list of students enrolled in this CourseID
            string query = @"
                SELECT DISTINCT
                    U.UserID, U.Username, U.FirstName, U.LastName 
                FROM Users U
                JOIN StudentProgress SP ON U.UserID = SP.UserID
                WHERE SP.CourseID = @CourseID AND U.Role = 'Student'";

            using (SqlConnection conn = new SqlConnection(connStr))
            using (SqlCommand cmd = new SqlCommand(query, conn))
            {
                cmd.Parameters.AddWithValue("@CourseID", currentCourseID);
                SqlDataAdapter da = new SqlDataAdapter(cmd);
                da.Fill(dt);
            }
            gvEnrolledStudents.DataSource = dt;
            gvEnrolledStudents.DataBind();
        }

        private void BindAssignmentsGrid()
        {
            DataTable dt = new DataTable();
            string query = "SELECT AssignmentID, Title, AssignmentType, DueDate FROM Assignments WHERE CourseID = @CourseID ORDER BY DueDate";

            using (SqlConnection conn = new SqlConnection(connStr))
            using (SqlCommand cmd = new SqlCommand(query, conn))
            {
                cmd.Parameters.AddWithValue("@CourseID", currentCourseID);
                SqlDataAdapter da = new SqlDataAdapter(cmd);
                da.Fill(dt);
            }
            gvAssignments.DataSource = dt;
            gvAssignments.DataBind();
        }

        // Fills the "Add Modules" dropdown with modules NOT already in this course
        private void LoadAvailableModulesDropdown()
        {
            DataTable dt = new DataTable();
            string query = @"
            SELECT ModuleID, ModuleName 
            FROM Modules
            WHERE ModuleID NOT IN (
                SELECT ModuleID FROM CourseModules WHERE CourseID = @CourseID
            )";

            using (SqlConnection conn = new SqlConnection(connStr))
            using (SqlCommand cmd = new SqlCommand(query, conn))
            {
                cmd.Parameters.AddWithValue("@CourseID", currentCourseID);
                SqlDataAdapter da = new SqlDataAdapter(cmd);
                da.Fill(dt);
            }
            ddlAvailableModules.DataSource = dt;
            ddlAvailableModules.DataBind();
        }

        // --- Button Click Handlers ---

        // "Add Module" button
        protected void btnAddModule_Click(object sender, EventArgs e)
        {
            string moduleID = ddlAvailableModules.SelectedValue;

            string query = "INSERT INTO CourseModules (CourseID, ModuleID) VALUES (@CourseID, @ModuleID)";
            using (SqlConnection conn = new SqlConnection(connStr))
            using (SqlCommand cmd = new SqlCommand(query, conn))
            {
                cmd.Parameters.AddWithValue("@CourseID", currentCourseID);
                cmd.Parameters.AddWithValue("@ModuleID", moduleID);
                try
                {
                    conn.Open();
                    cmd.ExecuteNonQuery();
                    litMessage.Text = "<div class='alert alert-success'>Module added to course.</div>";
                }
                catch (Exception ex)
                {
                    litMessage.Text = "<div class='alert alert-danger'>Error adding module: " + ex.Message + "</div>";
                }
            }
            BindCourseModulesGrid();
            LoadAvailableModulesDropdown(); // Refresh dropdown
        }

        // "Enroll Student" button
        protected void btnEnrollStudent_Click(object sender, EventArgs e)
        {
            // Read from the DropDownList
            string studentID = ddlAvailableStudents.SelectedValue;

            if (string.IsNullOrEmpty(studentID))
            {
                litMessage.Text = "<div class='alert alert-warning'>Please select a student to enroll.</div>";
                return;
            }

            // 1. Get a list of all ModuleIDs in this tutor's course
            DataTable dtModules = new DataTable();
            string modulesQuery = "SELECT ModuleID FROM CourseModules WHERE CourseID = @CourseID";

            using (SqlConnection conn = new SqlConnection(connStr))
            using (SqlCommand cmd = new SqlCommand(modulesQuery, conn))
            {
                cmd.Parameters.AddWithValue("@CourseID", currentCourseID);
                conn.Open();
                SqlDataAdapter da = new SqlDataAdapter(cmd);
                da.Fill(dtModules);
            }

            if (dtModules.Rows.Count == 0)
            {
                litMessage.Text = "<div class='alert alert-warning'>This course has no modules. Add modules before enrolling students.</div>";
                return;
            }

            // 2. Loop through each module and create a tutor-led progress record
            using (SqlConnection conn = new SqlConnection(connStr))
            {
                conn.Open();
                // Use a transaction to enroll the student in ALL modules at once
                SqlTransaction transaction = conn.BeginTransaction();

                try
                {
                    foreach (DataRow row in dtModules.Rows)
                    {
                        string moduleID = row["ModuleID"].ToString().Trim();
                        int progressToInsert = 0;

                        // 3. Check for existing 100% self-study progress
                        string checkQuery = "SELECT ProgressPercent FROM StudentProgress WHERE UserID = @UserID AND " +
                            "ModuleID = @ModuleID AND CourseID IS NULL";
                        using (SqlCommand checkCmd = new SqlCommand(checkQuery, conn, transaction))
                        {
                            checkCmd.Parameters.AddWithValue("@UserID", studentID);
                            checkCmd.Parameters.AddWithValue("@ModuleID", moduleID);
                            object result = checkCmd.ExecuteScalar();

                            if (result != null && Convert.ToInt32(result) == 100)
                            {
                                progressToInsert = 100; // "Smart Copy" the 100%
                            }
                        }

                        // 4. Insert the new TUTOR-LED record
                        string insertQuery = @"
                        INSERT INTO StudentProgress (UserID, ModuleID, ProgressPercent, CourseID) 
                        VALUES (@UserID, @ModuleID, @Progress, @CourseID)";
                        using (SqlCommand insertCmd = new SqlCommand(insertQuery, conn, transaction))
                        {
                            insertCmd.Parameters.AddWithValue("@UserID", studentID);
                            insertCmd.Parameters.AddWithValue("@ModuleID", moduleID);
                            insertCmd.Parameters.AddWithValue("@Progress", progressToInsert);
                            insertCmd.Parameters.AddWithValue("@CourseID", currentCourseID);
                            insertCmd.ExecuteNonQuery();
                        }
                    }

                    transaction.Commit(); // Commit all insertions
                    litMessage.Text = "<div class='alert alert-success'>Student enrolled successfully in all course modules.</div>";
                }
                catch (SqlException ex)
                {
                    transaction.Rollback(); // Undo all changes if one fails
                    if (ex.Number == 2627) // Unique key violation
                    {
                        litMessage.Text = "<div class='alert alert-danger'>Error: This student is already enrolled in this course.</div>";
                    }
                    else
                    {
                        litMessage.Text = "<div class='alert alert-danger'>SQL Error: " + ex.Message + "</div>";
                    }
                }
                catch (Exception ex)
                {
                    transaction.Rollback();
                    litMessage.Text = "<div class='alert alert-danger'>Error: " + ex.Message + "</div>";
                }
            }

            BindEnrolledStudentsGrid(); 
            LoadAvailableStudentsDropdown();
        }
        // Save Assignment
        protected void btnSaveAssignment_Click(object sender, EventArgs e)
        {
            if (!Page.IsValid)
            {
                return;
            }
            string title = txtAssignTitle.Text.Trim();
            string type = ddlAssignType.SelectedValue;
            string notes = txtAssignNotes.Text.Trim();
        
            if (type == "CustomQuiz")
            {
 
                // 1. Create the 'Assignment' stub to get a new ID
                int newAssignmentID = 0;
                string query = @"INSERT INTO Assignments (CourseID, Title, AssignmentType) 
                         VALUES (@CourseID, @Title, @Type);
                         SELECT SCOPE_IDENTITY();"; 

                using (SqlConnection conn = new SqlConnection(connStr))
                using (SqlCommand cmd = new SqlCommand(query, conn))
                {
                    cmd.Parameters.AddWithValue("@CourseID", currentCourseID);
                    cmd.Parameters.AddWithValue("@Title", title);
                    cmd.Parameters.AddWithValue("@Type", "CustomQuiz");
                    try
                    {
                        conn.Open();
                        
                        newAssignmentID = Convert.ToInt32(cmd.ExecuteScalar());
                    }
                    catch (Exception ex)
                    {
                        litMessage.Text = "<div class='alert alert-danger'>Error creating quiz: " + ex.Message + "</div>";
                        LogManager.LogEvent(User.Identity.Name, currentTutorID, "DB_INSERT_FAIL", 
                            "Failed to create custom quiz stub: " + ex.Message, "CourseManager.aspx");
                        return; 
                    }
                }

                // 2. Redirect to the quiz builder page
                if (newAssignmentID > 0)
                {
                    Response.Redirect($"~/ManageTutorQuiz.aspx?AssignmentID={newAssignmentID}");
                }
            }
            else
            {
                string tutorFileName = null;
                string tutorFilePath = null;

                FileUpload fuAssignmentFile = (FileUpload)upnlAssignmentType.FindControl("fuAssignmentFile");
                if (type == "Assignment" && fuAssignmentFile != null && fuAssignmentFile.HasFile)
                {
                    try
                    {
                        tutorFileName = Path.GetFileName(fuAssignmentFile.FileName);
                        // Create a path like: ~/Assignments/10/
                        string virtualDir = $"~/Assignments/{currentCourseID}/";
                        string physicalDir = Server.MapPath(virtualDir);
                        Directory.CreateDirectory(physicalDir); 

                        string uniqueFileName = $"{Guid.NewGuid().ToString().Substring(0, 8)}_{tutorFileName}";
                        tutorFilePath = virtualDir + uniqueFileName;
                        fuAssignmentFile.SaveAs(Path.Combine(physicalDir, uniqueFileName));
                    }
                    catch (Exception ex)
                    {
                        litMessage.Text = "<div class='alert alert-danger'>File upload failed: " + ex.Message + "</div>";
                        return;
                    }
                }

                // 2. Save to the database (with new columns)
                string query = @"INSERT INTO Assignments (CourseID, Title, Notes, DueDate, AssignmentType, TutorFileName, TutorFilePath) 
                         VALUES (@CourseID, @Title, @Notes, @DueDate, @Type, @TutorFileName, @TutorFilePath)";

                using (SqlConnection conn = new SqlConnection(connStr))
                using (SqlCommand cmd = new SqlCommand(query, conn))
                {
                    cmd.Parameters.AddWithValue("@CourseID", currentCourseID);
                    cmd.Parameters.AddWithValue("@Title", title);
                    cmd.Parameters.AddWithValue("@Notes", notes);
                    cmd.Parameters.AddWithValue("@Type", type);

                    // Add new file parameters
                    cmd.Parameters.AddWithValue("@TutorFileName", (object)tutorFileName ?? DBNull.Value);
                    cmd.Parameters.AddWithValue("@TutorFilePath", (object)tutorFilePath ?? DBNull.Value);

                    if (type == "Notes" || string.IsNullOrEmpty(txtAssignDueDate.Text))
                    {
                        cmd.Parameters.AddWithValue("@DueDate", DBNull.Value);
                    }
                    else
                    {
                        cmd.Parameters.AddWithValue("@DueDate", Convert.ToDateTime(txtAssignDueDate.Text));
                    }
                    try
                    {
                        conn.Open();
                        cmd.ExecuteNonQuery();
                        litMessage.Text = "<div class='alert alert-success'>Assignment/Notes saved.</div>";
                        LogManager.LogEvent(User.Identity.Name, currentTutorID, "ASSIGNMENT_CREATED", $"New assignment/note created: {title}", "CourseManager.aspx");
                    }
                    catch (Exception ex)
                    {
                        litMessage.Text = "<div class='alert alert-danger'>Error saving: " + ex.Message + "</div>";
                        LogManager.LogEvent(User.Identity.Name, currentTutorID, "DB_INSERT_FAIL", "Failed to save assignment/note: " + ex.Message, "CourseManager.aspx");
                    }
                }

                BindAssignmentsGrid();       
                txtAssignTitle.Text = "";
                txtAssignNotes.Text = "";
                txtAssignDueDate.Text = "";
            }
        }
        // Delete Assignment ---
        protected void gvAssignments_RowDeleting(object sender, GridViewDeleteEventArgs e)
        {
            int assignmentID = Convert.ToInt32(gvAssignments.DataKeys[e.RowIndex].Value);

            string query = "DELETE FROM Assignments WHERE AssignmentID = @ID";
            using (SqlConnection conn = new SqlConnection(connStr))
            using (SqlCommand cmd = new SqlCommand(query, conn))
            {
                cmd.Parameters.AddWithValue("@ID", assignmentID);
                conn.Open();
                cmd.ExecuteNonQuery();
            }
            BindAssignmentsGrid(); // Refresh the grid
        }

        // --- GridView Delete Handlers ---

        // "Remove" module from course
        protected void gvCourseModules_RowDeleting(object sender, GridViewDeleteEventArgs e)
        {
            string moduleID = gvCourseModules.DataKeys[e.RowIndex].Value.ToString().Trim();

            string query = "DELETE FROM CourseModules WHERE CourseID = @CourseID AND ModuleID = @ModuleID";
            using (SqlConnection conn = new SqlConnection(connStr))
            using (SqlCommand cmd = new SqlCommand(query, conn))
            {
                cmd.Parameters.AddWithValue("@CourseID", currentCourseID);
                cmd.Parameters.AddWithValue("@ModuleID", moduleID);
                conn.Open();
                cmd.ExecuteNonQuery();
            }
            BindCourseModulesGrid();
            LoadAvailableModulesDropdown(); 

        }

        // "Un-enroll" student from course
        protected void gvEnrolledStudents_RowDeleting(object sender, GridViewDeleteEventArgs e)
        {
            string studentID = gvEnrolledStudents.DataKeys[e.RowIndex].Value.ToString().Trim();

            // Delete all StudentProgress records matching this student AND this course
            string query = "DELETE FROM StudentProgress WHERE CourseID = @CourseID AND UserID = @UserID";

            using (SqlConnection conn = new SqlConnection(connStr))
            using (SqlCommand cmd = new SqlCommand(query, conn))
            {
                cmd.Parameters.AddWithValue("@CourseID", currentCourseID);
                cmd.Parameters.AddWithValue("@UserID", studentID);
                conn.Open();
                cmd.ExecuteNonQuery();
            }
            BindEnrolledStudentsGrid();
        }
        protected void ddlAssignType_SelectedIndexChanged(object sender, EventArgs e)
        {
            string type = ddlAssignType.SelectedValue;

            // "Notes" only needs Title and Notes
            if (type == "Notes")
            {
                pnlAssignmentFields.Visible = false; 
                pnlNotesField.Visible = true;
                pnlAssignmentFile.Visible = false;
                btnSaveAssignment.Text = "Save Notes";

                // --- VALIDATOR LOGIC ---
                rfvAssignTitle.Enabled = true;
                rfvAssignNotes.Enabled = true; 
            }
            // "CustomQuiz" only needs a Title
            else if (type == "CustomQuiz")
            {
                pnlAssignmentFields.Visible = false; 
                pnlNotesField.Visible = false; 
                btnSaveAssignment.Text = "Create Quiz";
                pnlAssignmentFile.Visible = false;
                // --- VALIDATOR LOGIC ---
                rfvAssignTitle.Enabled = true;
                rfvAssignNotes.Enabled = false; 
            }
         
            else 
            {
                pnlAssignmentFields.Visible = true;
                pnlNotesField.Visible = true;
                btnSaveAssignment.Text = "Save Assignment";
                pnlAssignmentFile.Visible = true;
                
                rfvAssignTitle.Enabled = true;
                rfvAssignNotes.Enabled = true; 
            }
        }

        // --- Security Helper ---

        // Verifies that the logged-in tutor is the owner of the course
        private bool VerifyCourseOwnership()
        {
            string query = "SELECT COUNT(1) FROM Courses WHERE CourseID = @CourseID AND TutorID = @TutorID";
            using (SqlConnection conn = new SqlConnection(connStr))
            using (SqlCommand cmd = new SqlCommand(query, conn))
            {
                cmd.Parameters.AddWithValue("@CourseID", currentCourseID);
                cmd.Parameters.AddWithValue("@TutorID", currentTutorID);
                conn.Open();
                int count = (int)cmd.ExecuteScalar();
                return (count > 0);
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
                try { conn.Open(); object result = cmd.ExecuteScalar(); if (result != null) { userID = result.ToString().Trim(); } }
                catch (Exception ex) { System.Diagnostics.Debug.WriteLine(ex.Message); }
            }
            return userID;
        }
    }
}