using OfficeOpenXml;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using System.Diagnostics;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;


namespace webassign1
{
    public partial class ProgressDetails : System.Web.UI.Page
    {
        private string connStr = ConfigurationManager.ConnectionStrings["ConnectionString"].ConnectionString;
        private string targetUserID = null;
        private string currentUserRole = null;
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
        private string GetUserRoleFromDatabase(string username)
        {
            string role = null;
            string connStr = ConfigurationManager.ConnectionStrings["ConnectionString"].ConnectionString;

            using (SqlConnection conn = new SqlConnection(connStr))
            {
                string query = "SELECT Role FROM Users WHERE Username = @Username";
                SqlCommand cmd = new SqlCommand(query, conn);
                cmd.Parameters.AddWithValue("@Username", username);

                try
                {
                    conn.Open();
                    object result = cmd.ExecuteScalar();
                    if (result != null)
                    {
                        role = result.ToString();
                    }
                }
                catch (Exception ex)
                {
                  
                    System.Diagnostics.Debug.WriteLine("DB Error retrieving admin role: " + ex.Message);
                }
            }
            return role;
        }
        protected void Page_Load(object sender, EventArgs e)
        {

            if (!User.Identity.IsAuthenticated)
            {
                Response.Redirect("~/Login.aspx");
                return;
            }
            this.targetUserID = GetTargetUserID();
            if (!IsPostBack)
            {

                if (this.targetUserID != null)
                {
                    LoadStudentName(this.targetUserID);
                    BindProgressGrid(this.targetUserID);
                    SetBackButtonUrl();
                }
                else
                {
                    litMessage.Text = "<div class='alert alert-danger'>Access Denied. You are not authorized to view this student's report.</div>";
                    gvModuleProgress.Visible = false;
                }
            }
        }
        private bool IsTutorAuthorized(string tutorID, string studentID)
        {
            string query = @"
                SELECT COUNT(1)
                FROM StudentProgress SP
                JOIN Courses C ON SP.CourseID = C.CourseID
                WHERE SP.UserID = @StudentID AND C.TutorID = @TutorID";

            using (SqlConnection conn = new SqlConnection(connStr))
            using (SqlCommand cmd = new SqlCommand(query, conn))
            {
                cmd.Parameters.AddWithValue("@StudentID", studentID);
                cmd.Parameters.AddWithValue("@TutorID", tutorID);
                try
                {
                    conn.Open();
                    int count = (int)cmd.ExecuteScalar();
                    return (count > 0); 
                }
                catch (Exception ex)
                {
                    LogManager.LogEvent(User.Identity.Name, tutorID, "AUTH_CHECK_FAILED", 
                        "SQL error checking tutor link: " + ex.Message, "ProgressDetails.aspx");
                    return false;
                }
            }
        }

        // --- FINALIZED IsParentAuthorized Method ---
        private bool IsParentAuthorized(string parentUsername, string parentUserID, string childUserID)
        {
            bool isAuthorized = false;

            // Query the linking table to see if this specific relationship exists
            string query = @"
            SELECT COUNT(1) 
            FROM ParentStudentLinks 
            WHERE ParentUserID = @ParentID AND StudentUserID = @ChildID";

            using (SqlConnection conn = new SqlConnection(connStr))
            using (SqlCommand cmd = new SqlCommand(query, conn))
            {
                cmd.Parameters.AddWithValue("@ParentID", parentUserID);
                cmd.Parameters.AddWithValue("@ChildID", childUserID);

                try
                {
                    conn.Open();
                    int count = (int)cmd.ExecuteScalar();

                    if (count > 0)
                    {
                        isAuthorized = true;
                    }
                }
                catch (Exception ex)
                {
                    LogManager.LogEvent(parentUsername, parentUserID, "AUTH_CHECK_FAILED", "SQL error checking parent link: " + ex.Message, "ProgressDetails.aspx");
                }
            }

            return isAuthorized;
        }
        // --- Final Check on GetTargetUserID (The Router) ---
        private string GetTargetUserID()
        {
            string currentUsername = User.Identity.Name;
            string currentUserID = GetUserIDString(currentUsername);
            string childID = Request.QueryString["childId"]?.Trim();
           

            this.currentUserRole = GetUserRoleFromDatabase(currentUsername)?.ToLower();
            // If no childId is in the URL, show the user's own report
            if (string.IsNullOrEmpty(childID))
            {
                return currentUserID;
            }

            // A childId IS in the URL. Now we check permissions.

            // 1. Is the user the student (owner)?
            if (currentUserID.Equals(childID, StringComparison.OrdinalIgnoreCase))
            {
                return currentUserID;
            }

            // 2. Is the user an authorized Parent?
            if (this.currentUserRole == "parent")
            {
                if (IsParentAuthorized(currentUsername, currentUserID, childID))
                {
                    return childID;
                }
            }

            // 3. (NEW) Is the user an authorized Tutor?
            if (this.currentUserRole == "tutor")
            {
                if (IsTutorAuthorized(currentUserID, childID))
                {
                    return childID;
                }
            }

            // 4. If none of the above, access is denied.
            return null;
        }

        private void LoadStudentName(string userID)
        {
            string query = "SELECT FirstName + ' ' + LastName FROM Users WHERE UserID = @ID";
            using (SqlConnection conn = new SqlConnection(connStr))
            using (SqlCommand cmd = new SqlCommand(query, conn))
            {
                cmd.Parameters.AddWithValue("@ID", userID);
                try
                {
                    conn.Open();
                    object result = cmd.ExecuteScalar();
                    if (result != null)
                    {
                        lblStudentName.Text = result.ToString();
                    }
                }
                catch { lblStudentName.Text = "Unknown Student"; }
            }
        }

        private void BindProgressGrid(string userID)
        {
            DataTable dt = new DataTable();

            string query = @"
            ;WITH RankedProgress AS (
                SELECT 
                    M.ModuleName, 
                    M.TargetAudience, 
                    SP.ProgressPercent, 
                    C.CourseName,
            

                    (SELECT S.Score FROM Scores AS S 
                     WHERE S.ModuleID = M.ModuleID 
                       AND S.UserID = @UserID 
                       AND (S.CourseID = SP.CourseID OR (S.CourseID IS NULL AND SP.CourseID IS NULL))) 
                    AS Score,
            
  
                    (SELECT S.TimeSpent FROM Scores AS S 
                     WHERE S.ModuleID = M.ModuleID 
                       AND S.UserID = @UserID 
                       AND (S.CourseID = SP.CourseID OR (S.CourseID IS NULL AND SP.CourseID IS NULL))) 
                    AS TimeSpentMinutes,

   
                    ROW_NUMBER() OVER(
                        PARTITION BY SP.ModuleID 
                        ORDER BY SP.ProgressPercent DESC
                    ) as rn

                FROM StudentProgress AS SP
                JOIN Modules AS M ON SP.ModuleID = M.ModuleID
                LEFT JOIN Courses AS C ON SP.CourseID = C.CourseID 
                WHERE SP.UserID = @UserID
            )
           
            SELECT ModuleName, TargetAudience, ProgressPercent, CourseName, Score, TimeSpentMinutes
            FROM RankedProgress
            WHERE rn = 1
            ORDER BY ModuleName";

            using (SqlConnection conn = new SqlConnection(connStr))
            using (SqlCommand cmd = new SqlCommand(query, conn))
            {
                cmd.Parameters.AddWithValue("@UserID", userID);
                try
                {
                    conn.Open();
                    SqlDataAdapter da = new SqlDataAdapter(cmd);
                    da.Fill(dt);
                }
                catch (Exception ex)
                {
                    litMessage.Text = "<div class='alert alert-danger'>Data retrieval error: " + ex.Message + "</div>";
                    return;
                }
            }
            gvModuleProgress.DataSource = dt;
            gvModuleProgress.DataBind();
        }

        // --- Helper Methods for GridView Styling (UX Requirements) ---
        public string GetStatusClass(object progressObj)
        {
            if (progressObj == DBNull.Value) return "bg-secondary";
            int progress = Convert.ToInt32(progressObj);
            if (progress == 100) return "bg-success"; 
            if (progress > 50) return "bg-primary";
            return "bg-warning"; // 
        }

        public string GetStatusText(object progressObj)
        {
            if (progressObj == DBNull.Value) return "Not Started";
            int progress = Convert.ToInt32(progressObj);
            if (progress == 100) return "Completed";
            return "In Progress";
        }

        // Placeholder Security Check: Parent-Student Link Verification
        private DataTable GetProgressData(string userID)
        {
            DataTable dt = new DataTable();
            // This is your existing query from BindProgressGrid
            string query = @"
            SELECT 
                M.ModuleName, 
                M.TargetAudience, 
                SP.ProgressPercent, 
                C.CourseName,
                (SELECT AVG(S.Score) FROM Scores AS S WHERE S.ModuleID = M.ModuleID AND S.UserID = @UserID AND S.CourseID = SP.CourseID) AS AverageScore,
                (SELECT SUM(S.TimeSpent) FROM Scores AS S WHERE S.ModuleID = M.ModuleID AND S.UserID = @UserID AND S.CourseID = SP.CourseID) AS TimeSpentMinutes
            FROM StudentProgress AS SP
            JOIN Modules AS M ON SP.ModuleID = M.ModuleID
            LEFT JOIN Courses AS C ON SP.CourseID = C.CourseID
            WHERE SP.UserID = @UserID
            ORDER BY M.ModuleName";

            using (SqlConnection conn = new SqlConnection(connStr))
            using (SqlCommand cmd = new SqlCommand(query, conn))
            {
                cmd.Parameters.AddWithValue("@UserID", userID);
                try
                {
                    conn.Open();
                    SqlDataAdapter da = new SqlDataAdapter(cmd);
                    da.Fill(dt);
                }
                catch (Exception ex)
                {
                    litMessage.Text = "<div class='alert alert-danger'>Data retrieval error: " + ex.Message + "</div>";
                }
            }
            return dt;
        }
        protected void btnExportExcel_Click(object sender, EventArgs e)
        {
            Debug.WriteLine(this.targetUserID + "test");
            // Get the data again using our helper
            DataTable dt = GetProgressData(this.targetUserID);
            if (dt.Rows.Count == 0)
            {
                litMessage.Text = "<div class='alert alert-warning'>No data to export.</div>";
                return;
            }

            // Set the package license (required for EPPlus 8+)
            OfficeOpenXml.ExcelPackage.License.SetNonCommercialPersonal(User.Identity.Name);

            using (ExcelPackage pck = new ExcelPackage())
            {
                // Create the worksheet
                ExcelWorksheet ws = pck.Workbook.Worksheets.Add("Progress Report");

                // Load the data from the DataTable into the worksheet
                ws.Cells["A1"].LoadFromDataTable(dt, true);

                // Auto-fit columns for better readability
                ws.Cells[ws.Dimension.Address].AutoFitColumns();

                // Stream the file to the browser
                Response.ContentType = "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet";
                Response.AddHeader("content-disposition", $"attachment;  filename=ProgressReport_{this.targetUserID}.xlsx");
                Response.BinaryWrite(pck.GetAsByteArray());
                Response.Flush();
                Response.End();
            }
        }
        private void SetBackButtonUrl()
        {
            if (this.currentUserRole == "tutor")
            {
                lnkBack.NavigateUrl = "~/TutorStudentProgress.aspx";
            }
            else if (this.currentUserRole == "parent")
            {
                lnkBack.NavigateUrl = "~/ParentDashboard.aspx";
            }
            else
            {
                lnkBack.NavigateUrl = "~/DashboardRouter.aspx";
            }
        }
    }
}