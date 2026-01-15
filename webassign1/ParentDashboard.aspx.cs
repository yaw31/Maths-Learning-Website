using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace webassign1
{
    public partial class ParentDashboard : System.Web.UI.Page
    {
        private string connStr = ConfigurationManager.ConnectionStrings["ConnectionString"].ConnectionString;

        protected void Page_Load(object sender, EventArgs e)
        {
            if (!User.Identity.IsAuthenticated)
            {
                Response.Redirect("~/Login.aspx");
                return;
            }

            if (!IsPostBack)
            {
                string parentUsername = User.Identity.Name;
                lblParentName.Text = parentUsername;

                LoadChildrenProgress(parentUsername);
            }
        }

        // Helper function to get the UserID as a string (NCHAR handling)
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
                        // CRITICAL: Trim the NCHAR result to remove trailing spaces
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
        protected void rptChildren_ItemDataBound(object sender, RepeaterItemEventArgs e)
        {
            // This method is required by the compiler because you have OnItemDataBound declared 
            // in the ASPX markup. You can leave the body empty for now.
            if (e.Item.ItemType == ListItemType.Item || e.Item.ItemType == ListItemType.AlternatingItem)
            {
                // Add any necessary conditional styling or logic here later
            }
        }

        private void LoadChildrenProgress(string parentUsername)
        {
            // 1. Get the Parent's UserID (as a string)
            string parentID = GetUserIDString(parentUsername);
            if (parentID == null)
            {
                divNoChildren.Visible = true;
                return;
            }

            DataTable dt = new DataTable();

            // 2. Complex Query to join links, student users, and aggregated data
            // NOTE: This query joins all necessary tables to pull summary data for the Parent Repeater.
            string query = @"
        SELECT 
            S.UserID AS StudentUserID, 
            S.FirstName + ' ' + S.LastName AS StudentName,
            
            -- Get total modules (from StudentProgress)
            COUNT(SP.ModuleID) AS TotalModules,
            
            -- Get completed modules (from StudentProgress)
            SUM(CASE WHEN SP.ProgressPercent = 100 THEN 1 ELSE 0 END) AS ModulesCompleted,
            
            -- Get Avg Score (from Scores table)
            (SELECT CAST(AVG(Score) AS DECIMAL(5,1)) FROM Scores WHERE UserID = S.UserID) AS AverageScore,

            COALESCE((SELECT SUM(TimeSpent) FROM Scores WHERE UserID = S.UserID), 0) AS TotalTimeSpent,
            
            -- Get Streak Data
            COALESCE(ST.CurrentStreak, 0) AS StreakDays,
            COALESCE(ST.LastActiveDate, 'N/A') AS LastActiveDate, 
            CASE 
               WHEN COALESCE(ST.CurrentStreak, 0) > 0 THEN 'Streak is active.' 
               ELSE 'Streak is broken.' 
            END AS StreakMessage
            
        FROM Users AS P 
        JOIN ParentStudentLinks AS L ON P.UserID = L.ParentUserID
        JOIN Users AS S ON L.StudentUserID = S.UserID
        
        -- Join progress and streaks
        LEFT JOIN StudentProgress AS SP ON S.UserID = SP.UserID
        LEFT JOIN StudentStreaks AS ST ON S.UserID = ST.UserID
        
        WHERE P.UserID = @ParentID AND P.Role = 'Parent'
        
        -- Group by student to aggregate their module counts
        GROUP BY 
            S.UserID, S.FirstName, S.LastName, 
            ST.CurrentStreak, ST.LastActiveDate";

            using (SqlConnection conn = new SqlConnection(connStr))
            using (SqlCommand cmd = new SqlCommand(query, conn))
            {
                cmd.Parameters.AddWithValue("@ParentID", parentID);
                try
                {
                    conn.Open();
                    SqlDataAdapter da = new SqlDataAdapter(cmd);
                    da.Fill(dt);
                }
                catch (Exception ex)
                {
                    System.Diagnostics.Debug.WriteLine("Parent Dashboard Load Error: " + ex.Message);
                }
            }

            if (dt.Rows.Count > 0)
            {
                rptChildren.DataSource = dt;
                rptChildren.DataBind();
                divNoChildren.Visible = false;
            }
            else
            {
                rptChildren.DataSource = null;
                rptChildren.DataBind();
                divNoChildren.Visible = true;
            }
        }

        // Helper method for visual indicators
        public string GetStreakClass(object streakDaysObj)
        {
            if (streakDaysObj == DBNull.Value || streakDaysObj == null) return "text-danger";

            int streakDays = Convert.ToInt32(streakDaysObj);
            if (streakDays >= 5)
                return "text-success display-3";
            else if (streakDays >= 1)
                return "text-warning display-3";
            else
                return "text-danger display-3";
        }
        protected void rptChildren_ItemCommand(object source, RepeaterCommandEventArgs e)
        {
            if (e.CommandName == "Unlink")
            {
                // Get the StudentID from the button's CommandArgument
                string studentID = e.CommandArgument.ToString();

                // Get the Parent's ID from the logged-in user
                string parentID = GetUserIDString(User.Identity.Name);

                if (string.IsNullOrEmpty(parentID) || string.IsNullOrEmpty(studentID))
                {
                    // This should not happen, but good to check
                    return;
                }

                // Execute the DELETE query
                string query = "DELETE FROM ParentStudentLinks WHERE ParentUserID = @ParentID AND StudentUserID = @StudentID";

                using (SqlConnection conn = new SqlConnection(connStr))
                using (SqlCommand cmd = new SqlCommand(query, conn))
                {
                    cmd.Parameters.AddWithValue("@ParentID", parentID);
                    cmd.Parameters.AddWithValue("@StudentID", studentID);

                    try
                    {
                        conn.Open();
                        cmd.ExecuteNonQuery();
                    }
                    catch (Exception ex)
                    {
                        // Log this error
                        System.Diagnostics.Debug.WriteLine("Unlink Failed: " + ex.Message);
                    }
                }

                // Refresh the list of children
                LoadChildrenProgress(User.Identity.Name);
            }
        }
    }
}
