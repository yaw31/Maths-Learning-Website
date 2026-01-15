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
    public partial class Leaderboard : System.Web.UI.Page
    {
        private string connStr = ConfigurationManager.ConnectionStrings["ConnectionString"].ConnectionString;
        protected void Page_Load(object sender, EventArgs e)
        {
            // --- Security Check ---
            if (!User.Identity.IsAuthenticated)
            {
                Response.Redirect("~/Login.aspx");
                return;
            }

            string studentType = GetStudentTypeFromDatabase(User.Identity.Name);
            if (studentType?.ToLower() != "secondary")
            {
                // Only secondary students can see this
                Response.Redirect("~/AccessDenied.aspx");
                return;
            }

            if (!IsPostBack)
            {
                BindLeaderboard();
            }
        }
        private void BindLeaderboard()
        {
            DataTable dt = new DataTable();

            // This query calculates rank based on a point system
            string query = @"
                WITH StudentPoints AS (
                    SELECT 
                        U.UserID,
                        U.FirstName + ' ' + U.LastName AS StudentName,
                        COALESCE(S.CurrentStreak, 0) AS CurrentStreak,
                        COUNT(UA.AchievementID) AS AchievementCount,
                        
                        -- This is the new ranking formula:
                        -- (Streak * 10 points) + (Achievements * 50 points)
                        (COALESCE(S.CurrentStreak, 0) * 10) + (COUNT(UA.AchievementID) * 50) AS TotalPoints
                    
                    FROM Users U
                    
                    -- Get streak (or 0 if no record)
                    LEFT JOIN StudentStreaks S ON U.UserID = S.UserID
                    
                    -- Get achievement count (or 0 if no record)
                    LEFT JOIN UserAchievements UA ON U.UserID = UA.UserID
                    
                    WHERE U.Role = 'Student' AND U.StudentType = 'Secondary'
                    
                    GROUP BY U.UserID, U.FirstName, U.LastName, S.CurrentStreak
                )
                SELECT 
                    -- Use ROW_NUMBER() to create the Rank column
                    ROW_NUMBER() OVER (ORDER BY TotalPoints DESC) AS Rank,
                    StudentName,
                    CurrentStreak,
                    AchievementCount,
                    TotalPoints
                FROM StudentPoints
                ORDER BY Rank ASC;
            ";

            using (SqlConnection conn = new SqlConnection(connStr))
            using (SqlCommand cmd = new SqlCommand(query, conn))
            {
                try
                {
                    conn.Open();
                    SqlDataAdapter da = new SqlDataAdapter(cmd);
                    da.Fill(dt);
                }
                catch (Exception ex)
                {
                    litMessage.Text = "<div class='alert alert-danger'>Error loading leaderboard: " + ex.Message + "</div>";
                }
            }

            gvLeaderboard.DataSource = dt;
            gvLeaderboard.DataBind();
        }
        private string GetUserRoleFromDatabase(string username)
        {
            
            string role = null;
            string query = "SELECT Role FROM Users WHERE Username = @Username";
            using (SqlConnection conn = new SqlConnection(connStr))
            using (SqlCommand cmd = new SqlCommand(query, conn))
            {
                cmd.Parameters.AddWithValue("@Username", username);
                try { conn.Open(); object result = cmd.ExecuteScalar(); if (result != null) { role = result.ToString().Trim(); } }
                catch (Exception ex) { System.Diagnostics.Debug.WriteLine(ex.Message); }
            }
            return role;
        }
        private string GetStudentTypeFromDatabase(string username)
        {
            
            string studentType = null;
            string query = "SELECT StudentType FROM Users WHERE Username = @Username";
            using (SqlConnection conn = new SqlConnection(connStr))
            using (SqlCommand cmd = new SqlCommand(query, conn))
            {
                cmd.Parameters.AddWithValue("@Username", username);
                try { conn.Open(); object result = cmd.ExecuteScalar(); if (result != null) { studentType = result.ToString().Trim(); } }
                catch (Exception ex) { System.Diagnostics.Debug.WriteLine(ex.Message); }
            }
            return studentType;
        }
    }
}