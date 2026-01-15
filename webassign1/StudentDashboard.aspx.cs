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
    public partial class StudentDashboard : System.Web.UI.Page
    {
        private string connStr = ConfigurationManager.ConnectionStrings["ConnectionString"].ConnectionString;
        protected void Page_Load(object sender, EventArgs e)
        {
            if (!User.Identity.IsAuthenticated)
            {
                Response.Redirect("~/Login.aspx");
                return;
            }

            // --- We need the UserID early ---
            string username = User.Identity.Name;
            string userID = GetUserIDString(username);
            if (userID == null)
            {
                litDashboardMessage.Text = "<div class='alert alert-danger'>User ID not found. Login error.</div>";
                return;
            }

            if (!IsPostBack)
            {
                // This checks for breaks/freezes *before* loading stats
                StreakManager.CheckStreakOnLogin(userID);

                lblUserName.Text = username;

                string studentType = GetStudentTypeFromDatabase(username);
                if (studentType == null)
                {
                    litDashboardMessage.Text = "<div class='alert alert-warning'>Your account type is not correctly set.</div>";
                    return;
                }

                LoadDashboardStats(userID, studentType);
                LoadUserAchievements(userID);

                if (studentType.ToLower() == "secondary")
                {
                    lnkCompetitions.Visible = true;
                }
            }
        }

        // --- Loads the top stat cards ---
        private void LoadDashboardStats(string userID, string studentType)
        {
            // 1. Get ALL Streak Data (for all students)
            string streakQuery = "SELECT * FROM StudentStreaks WHERE UserID = @UserID";
            using (SqlConnection conn = new SqlConnection(connStr))
            using (SqlCommand cmd = new SqlCommand(streakQuery, conn))
            {
                cmd.Parameters.AddWithValue("@UserID", userID);
                try
                {
                    conn.Open();
                    SqlDataReader reader = cmd.ExecuteReader();
                    if (reader.Read())
                    {
                        // A. Load the basic streak
                        lblStreak.Text = reader["CurrentStreak"].ToString();

                        // B. Check if need to show the failure message
                        bool showMessage = (bool)reader["ShowStreakBreakMessage"];
                        if (showMessage)
                        {
                            pnlStreakBroken.Visible = true;
                            lblPreviousStreak.Text = reader["PreviousStreak"].ToString();
                            lblLongestStreak.Text = reader["HighestStreak"].ToString();
                            lblTotalLearningDays.Text = reader["TotalLearningDays"].ToString();

                            // C. Reset the flag so it only shows once
                            reader.Close(); 
                            ResetStreakBreakMessageFlag(userID);
                        }
                        // === C. FREEZE LOGIC ===
                        // 1. Read the freeze data from the database
                        bool hasFreeze = (bool)reader["HasWeeklyFreeze"];
                        DateTime? freezeUsedDate = reader["LastFreezeUsedDate"] as DateTime?;
                        // 2. Set panel visibility based on the data
                        if (hasFreeze)
                        {
                            pnlFreezeAvailable.Visible = true;
                            pnlFreezeUsed.Visible = false;
                        }
                        else
                        {
                            pnlFreezeAvailable.Visible = false;
                            pnlFreezeUsed.Visible = true;

                            // 3. Calculate and show the cooldown
                            if (freezeUsedDate.HasValue)
                            {
                                int daysSinceUsed = (DateTime.Now.Date - freezeUsedDate.Value.Date).Days;
                                int daysRemaining = 7 - daysSinceUsed; 

                                if (daysRemaining > 0)
                                {
                                    lblFreezeCooldown.Text = $"Refreshes in {daysRemaining} day(s)";
                                }
                                else
                                {
                                    lblFreezeCooldown.Text = "Refreshes tomorrow!";
                                }
                            }
                            else
                            {
                                
                                lblFreezeCooldown.Text = "On cooldown";
                            }
                        }
                        
                        reader.Close();
                    }
                    else
                    {
                        lblStreak.Text = "0"; // No streak record found
                        pnlFreezeAvailable.Visible = true; // New users get a freeze
                        pnlFreezeUsed.Visible = false;
                    }
                }
                catch (Exception ex)
                {
                    System.Diagnostics.Debug.WriteLine("Streak Load Error: " + ex.Message);
                    lblStreak.Text = "0";
                }
            }

            // --- 2. Load Secondary Stats (if applicable) ---
            if (studentType?.ToLower() == "secondary")
            {
                using (SqlConnection conn = new SqlConnection(connStr))
                {
                    conn.Open();
                    // Get Avg Accuracy
                    string scoreQuery = "SELECT AVG(Score) FROM Scores WHERE UserID = @UserID";
                    using (SqlCommand cmdScore = new SqlCommand(scoreQuery, conn))
                    {
                        cmdScore.Parameters.AddWithValue("@UserID", userID);
                        object scoreResult = cmdScore.ExecuteScalar();
                        if (scoreResult != null && scoreResult != DBNull.Value)
                        {
                            lblAvgAccuracy.Text = Convert.ToDecimal(scoreResult).ToString("F0") + "%";
                        }
                    }

                    string rankQuery = @"
                    WITH StudentPoints AS (
                        SELECT 
                            U.UserID,
                            (COALESCE(S.CurrentStreak, 0) * 10) + (COUNT(UA.AchievementID) * 50) AS TotalPoints
                        FROM Users U
                        LEFT JOIN StudentStreaks S ON U.UserID = S.UserID
                        LEFT JOIN UserAchievements UA ON U.UserID = UA.UserID
                        WHERE U.Role = 'Student' AND U.StudentType = 'Secondary'
                        GROUP BY U.UserID, S.CurrentStreak
                    ),
                    RankedStudents AS (
                        SELECT 
                            UserID,
                            RANK() OVER (ORDER BY TotalPoints DESC) AS UserRank
                        FROM StudentPoints
                    )
                    SELECT UserRank FROM RankedStudents WHERE UserID = @UserID";

                    using (SqlCommand cmdRank = new SqlCommand(rankQuery, conn))
                    {
                        cmdRank.Parameters.AddWithValue("@UserID", userID);
                        object rankResult = cmdRank.ExecuteScalar();
                        if (rankResult != null && rankResult != DBNull.Value)
                        {
                            lblCurrentRank.Text = "#" + rankResult.ToString();
                        }
                        else
                        {
                            lblCurrentRank.Text = "--"; // Show default if not ranked
                        }
                    }
                }
                pnlSecondaryStats.Visible = true;
            }


        }

        // --- Binds the rptAchievements repeater ---
        private void LoadUserAchievements(string userID)
        {
            DataTable dtAchievements = new DataTable();
            string query = @"
            SELECT 
                A.AchievementName, 
                A.BadgeURL, 
                A.Description,
                UA.DateEarned 
            FROM UserAchievements AS UA
            JOIN Achievements AS A ON UA.AchievementID = A.AchievementID
            WHERE UA.UserID = @UserID
            ORDER BY UA.DateEarned DESC";

            using (SqlConnection conn = new SqlConnection(connStr))
            using (SqlCommand cmd = new SqlCommand(query, conn))
            {
                cmd.Parameters.AddWithValue("@UserID", userID);
                try
                {
                    conn.Open();
                    SqlDataAdapter da = new SqlDataAdapter(cmd);
                    da.Fill(dtAchievements);
                }
                catch (Exception ex)
                {
                    System.Diagnostics.Debug.WriteLine("Achievement Load Error: " + ex.Message);
                }
            }
            rptAchievements.DataSource = dtAchievements;
            rptAchievements.DataBind();
            pnlNoAchievements.Visible = (dtAchievements.Rows.Count == 0);
        }
        private void ResetStreakBreakMessageFlag(string userID)
        {
            string query = "UPDATE StudentStreaks SET ShowStreakBreakMessage = 0 WHERE UserID = @UserID";
            try
            {
                using (SqlConnection conn = new SqlConnection(connStr))
                using (SqlCommand cmd = new SqlCommand(query, conn))
                {
                    cmd.Parameters.AddWithValue("@UserID", userID);
                    conn.Open();
                    cmd.ExecuteNonQuery();
                }
            }
            catch (Exception ex)
            {
                LogManager.LogEvent(null, userID, "STREAK_FLAG_RESET_FAIL", ex.Message, "StudentDashboard.aspx");
            }
        }

        // --- Helper Methods (Copied from other pages) ---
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

        private string GetStudentTypeFromDatabase(string username)
        {
            string studentType = null;
            string query = "SELECT StudentType FROM Users WHERE Username = @Username";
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
                        studentType = result.ToString().Trim();
                    }
                }
                catch (Exception ex)
                {
                    System.Diagnostics.Debug.WriteLine("Student Type Load Error: " + ex.Message);
                }
            }
            return studentType;
        }
    }
}