using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Web;

namespace webassign1
{
    public static class AchievementHandler
    {
        private static string connStr = ConfigurationManager.ConnectionStrings["ConnectionString"].ConnectionString;

        /// <summary>
        /// Checks all achievement rules for a specific category against a student's new value.
        /// </summary>
        /// <param name="userID">The student's UserID (e.g., "S001")</param>
        /// <param name="triggerType">The category to check (e.g., "StreakDay", "ModuleCompleted")</param>
        /// <param name="currentValue">The student's new value (e.g., 10 for 10-day streak)</param>
        public static void CheckAndAwardAchievements(string userID, string triggerType, int currentValue)
        {
            try
            {
                // 1. Get all achievements for this category that the user does NOT have yet
                DataTable dtRules = GetUngainedAchievements(userID, triggerType);

                foreach (DataRow row in dtRules.Rows)
                {
                    int achievementID = (int)row["AchievementID"];
                    int requiredValue = (int)row["TriggerValue"];

                    // 2. Check if the student's value meets the requirement
                    if (currentValue >= requiredValue)
                    {
                        // 3. Award it!
                        AwardAchievement(userID, achievementID);
                    }
                }
            }
            catch (Exception ex)
            {
                LogManager.LogEvent(null, userID, "ACHIEVEMENT_CHECK_FAIL", $"Error checking {triggerType}: {ex.Message}", "AchievementHandler.cs");
            }
        }

        // Private helper to get all rules the user is eligible for
        private static DataTable GetUngainedAchievements(string userID, string triggerType)
        {
            DataTable dt = new DataTable();
            // This query finds all achievements of a type that are NOT in the UserAchievements table for this user
            string query = @"
            SELECT AchievementID, TriggerValue 
            FROM Achievements
            WHERE TriggerType = @TriggerType 
              AND AchievementID NOT IN 
                (SELECT AchievementID FROM UserAchievements WHERE UserID = @UserID)";

            using (SqlConnection conn = new SqlConnection(connStr))
            using (SqlCommand cmd = new SqlCommand(query, conn))
            {
                cmd.Parameters.AddWithValue("@UserID", userID);
                cmd.Parameters.AddWithValue("@TriggerType", triggerType);
                conn.Open();
                SqlDataAdapter da = new SqlDataAdapter(cmd);
                da.Fill(dt);
            }
            return dt;
        }

        // Private helper to give the achievement
        private static void AwardAchievement(string userID, int achievementID)
        {
         
            string query = @"
            INSERT INTO UserAchievements (UserID, AchievementID, DateEarned) 
            VALUES (@UserID, @AchievementID, @DateEarned)";

            using (SqlConnection conn = new SqlConnection(connStr))
            using (SqlCommand cmd = new SqlCommand(query, conn))
            {
                cmd.Parameters.AddWithValue("@UserID", userID);
                cmd.Parameters.AddWithValue("@AchievementID", achievementID);
                cmd.Parameters.AddWithValue("@DateEarned", DateTime.Now);

                conn.Open();
                try
                {
                    cmd.ExecuteNonQuery(); 
                }
                catch (SqlException ex)
                {
                    if (ex.Number == 2627) { /* Ignore duplicate key error */ }
                    else { throw; }
                }
            }
        }
    }
}