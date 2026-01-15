using System;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using System.Threading.Tasks;
using webassign1;
public static class StreakManager
{
    // Fetches the connection string from your Web.config
    private static string connStr = ConfigurationManager.ConnectionStrings["ConnectionString"].ConnectionString;

    /// <summary>
    /// This is the only method you need to call.
    /// It handles all streak logic when a student completes an activity.
    /// </summary>
    public static int? UpdateStudentStreak(string userID)
    {
        // Use a transaction for safety
        using (SqlConnection conn = new SqlConnection(connStr))
        {
            conn.Open();
            SqlTransaction transaction = conn.BeginTransaction();

            try
            {
                // 1. Get the student's current streak data
                StreakData data = GetStreakData(userID, conn, transaction);
                DateTime today = DateTime.Now.Date;

                // 2. Handle first-time user activity
                if (data == null)
                {
                    CreateNewStreakRecord(userID, conn, transaction);
                    transaction.Commit();
                    return 1; // Job done
                }

                // 3. Calculate time differences
                int dayDiff = (today - data.LastActiveDate.Date).Days;


                // 5. Apply new activity logic
                if (dayDiff == 0)
                {
                    // User already completed an activity today. Do nothing.
                    transaction.Commit();

                    // *** FIX 2: Return the current streak (no change) ***
                    return data.CurrentStreak;
                }
                else if (dayDiff == 1)
                {
                    // PERFECT! Consecutive day.
                    data.CurrentStreak++;
                    data.TotalLearningDays++;
                    data.HighestStreak = Math.Max(data.HighestStreak, data.CurrentStreak);
                    data.LastActiveDate = today;
                    data.ShowStreakBreakMessage = false; // Not broken
                }
                else if (dayDiff == 2)
                {
                    // MISSED ONE DAY. Check for freeze.
                    if (data.HasWeeklyFreeze)
                    {
                        // USE THE FREEZE!
                        data.TotalLearningDays++;
                        data.HasWeeklyFreeze = false;
                        data.LastFreezeUsedDate = today;
                        data.LastActiveDate = today;
                        data.ShowStreakBreakMessage = false; // Not broken, but freeze used
                    }
                    else
                    {
                        // Streak is BROKEN. No freeze available.
                        data.PreviousStreak = data.CurrentStreak;
                        data.CurrentStreak = 1; // Streak resets to 1
                        data.TotalLearningDays++;
                        data.LastActiveDate = today;
                        data.ShowStreakBreakMessage = true; // Flag for dashboard
                    }
                }
                else if (dayDiff > 2)
                {
                    // MISSED MULTIPLE DAYS. Freeze cannot save this.
                    data.PreviousStreak = data.CurrentStreak;
                    data.CurrentStreak = 1; // Streak resets to 1
                    data.TotalLearningDays++;
                    data.LastActiveDate = today;
                    data.ShowStreakBreakMessage = true; // Flag for dashboard
                }

                // 6. Save all changes back to the database
                SaveStreakData(data, conn, transaction);
                transaction.Commit();

                // *** FIX 3: Return the final, updated streak value ***
                return data.CurrentStreak;
            }
            catch (Exception ex)
            {
                // If anything fails, roll back
                transaction.Rollback();
                // Log the error
                LogManager.LogEvent(null, userID, "STREAK_FAIL", "StreakManager failed: " + ex.Message, "StreakManager.cs");

                // *** FIX 4: Return null to signal an error occurred ***
                return null;
            }
        }
    }

    // This is a private helper class to hold the data
    private class StreakData
    {
        public string UserID { get; set; }
        public int CurrentStreak { get; set; }
        public DateTime LastActiveDate { get; set; }
        public int HighestStreak { get; set; }
        public int TotalLearningDays { get; set; }
        public bool HasWeeklyFreeze { get; set; }
        public DateTime? LastFreezeUsedDate { get; set; }
        public int PreviousStreak { get; set; }
        public bool ShowStreakBreakMessage { get; set; }
    }

    // --- Database Helper Methods ---

    private static StreakData GetStreakData(string userID, SqlConnection conn, SqlTransaction trans)
    {
        string query = "SELECT * FROM StudentStreaks WHERE UserID = @UserID";
        using (SqlCommand cmd = new SqlCommand(query, conn, trans))
        {
            cmd.Parameters.AddWithValue("@UserID", userID);
            using (SqlDataReader reader = cmd.ExecuteReader())
            {
                if (reader.Read())
                {
                    return new StreakData
                    {
                        UserID = reader["UserID"].ToString().Trim(),
                        CurrentStreak = (int)reader["CurrentStreak"],
                        LastActiveDate = (DateTime)reader["LastActiveDate"],
                        HighestStreak = (int)reader["HighestStreak"],
                        TotalLearningDays = (int)reader["TotalLearningDays"],
                        HasWeeklyFreeze = (bool)reader["HasWeeklyFreeze"],
                        LastFreezeUsedDate = reader["LastFreezeUsedDate"] as DateTime?,
                        PreviousStreak = (int)reader["PreviousStreak"],
                        ShowStreakBreakMessage = (bool)reader["ShowStreakBreakMessage"]
                    };
                }
            }
        }
        return null; 
    }
    /// <summary>
    /// Checks a student's streak on login to see if it should be broken or frozen.
    /// This method does NOT increment the streak.
    /// </summary>
    public static void CheckStreakOnLogin(string userID)
    {
        using (SqlConnection conn = new SqlConnection(connStr))
        {
            conn.Open();
            SqlTransaction transaction = conn.BeginTransaction();
            try
            {
                StreakData data = GetStreakData(userID, conn, transaction);
                if (data == null)
                {
                    transaction.Commit();
                    return; // No streak to check
                }

                DateTime today = DateTime.Now.Date;
                int dayDiff = (today - data.LastActiveDate.Date).Days;

                // --- 1. Refresh Freeze (This logic is now in the right place) ---
                int daysSinceFreezeUsed = (data.LastFreezeUsedDate == null) ? 99 : (today - data.LastFreezeUsedDate.Value.Date).Days;
                bool needsSave = false; // Flag to see if we need to update the DB

                if (data.HasWeeklyFreeze == false && daysSinceFreezeUsed >= 7)
                {
                    data.HasWeeklyFreeze = true;
                    data.LastFreezeUsedDate = null;
                    needsSave = true; // Mark for saving
                }

                // --- 2. Check if streak should break ---
                if (dayDiff == 1)
                {
                    // Streak is safe for today. Do nothing.
                }
                else if (dayDiff == 2)
                {
                    // MISSED ONE DAY. Check for freeze.
                    if (data.HasWeeklyFreeze)
                    {
                        // USE THE FREEZE!
                        data.HasWeeklyFreeze = false;
                        data.LastFreezeUsedDate = today;
                        data.LastActiveDate = today.AddDays(-1);
                        data.ShowStreakBreakMessage = false;
                        needsSave = true; // Mark for saving
                    }
                    else
                    {
                        // Streak is BROKEN. No freeze available.
                        data.PreviousStreak = data.CurrentStreak;
                        data.CurrentStreak = 0; // Set to 0
                        data.ShowStreakBreakMessage = true;
                        needsSave = true; // Mark for saving
                    }
                }
                else if (dayDiff > 2)
                {
                    // MISSED MULTIPLE DAYS. Freeze cannot save this.
                    data.PreviousStreak = data.CurrentStreak;
                    data.CurrentStreak = 0; // Set to 0
                    data.ShowStreakBreakMessage = true;
                    needsSave = true; // Mark for saving
                }

                if (needsSave)
                {
                    SaveStreakData(data, conn, transaction); 
                }

                transaction.Commit();
            }
            catch (Exception ex)
            {
                transaction.Rollback();
                LogManager.LogEvent(null, userID, "STREAK_CHECK_FAIL", "CheckStreakOnLogin failed: " + ex.Message, "StreakManager.cs");
            }
        }
    }

    private static void CreateNewStreakRecord(string userID, SqlConnection conn, SqlTransaction trans)
    {
        string query = @"
            INSERT INTO StudentStreaks 
            (UserID, CurrentStreak, LastActiveDate, HighestStreak, TotalLearningDays, HasWeeklyFreeze, ShowStreakBreakMessage) 
            VALUES 
            (@UserID, 1, @Today, 1, 1, 1, 0)";

        using (SqlCommand cmd = new SqlCommand(query, conn, trans))
        {
            cmd.Parameters.AddWithValue("@UserID", userID);
            cmd.Parameters.AddWithValue("@Today", DateTime.Now.Date);
            cmd.ExecuteNonQuery();
        }
    }

    private static void SaveStreakData(StreakData data, SqlConnection conn, SqlTransaction trans)
    {
        string query = @"
            UPDATE StudentStreaks SET
                CurrentStreak = @CurrentStreak,
                LastActiveDate = @LastActiveDate,
                HighestStreak = @HighestStreak,
                TotalLearningDays = @TotalLearningDays,
                HasWeeklyFreeze = @HasWeeklyFreeze,
                LastFreezeUsedDate = @LastFreezeUsedDate,
                PreviousStreak = @PreviousStreak,
                ShowStreakBreakMessage = @ShowStreakBreakMessage
            WHERE UserID = @UserID";

        using (SqlCommand cmd = new SqlCommand(query, conn, trans))
        {
            cmd.Parameters.AddWithValue("@UserID", data.UserID);
            cmd.Parameters.AddWithValue("@CurrentStreak", data.CurrentStreak);
            cmd.Parameters.AddWithValue("@LastActiveDate", data.LastActiveDate);
            cmd.Parameters.AddWithValue("@HighestStreak", data.HighestStreak);
            cmd.Parameters.AddWithValue("@TotalLearningDays", data.TotalLearningDays);
            cmd.Parameters.AddWithValue("@HasWeeklyFreeze", data.HasWeeklyFreeze);
            cmd.Parameters.AddWithValue("@LastFreezeUsedDate", (object)data.LastFreezeUsedDate ?? DBNull.Value);
            cmd.Parameters.AddWithValue("@PreviousStreak", data.PreviousStreak);
            cmd.Parameters.AddWithValue("@ShowStreakBreakMessage", data.ShowStreakBreakMessage);
            cmd.ExecuteNonQuery();

        }
    }

}