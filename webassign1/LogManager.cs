using System;
using System.Configuration;
using System.Data.SqlClient;
using System.Web.Security;

public static class LogManager
{
    private static string ConnectionString = ConfigurationManager.ConnectionStrings["ConnectionString"].ConnectionString;

    //Core Auditing Method ---
    public static void LogEvent(string username, string userId, string eventType, string message, string sourcePage)
    {

        string logUserId = userId?.Trim();


        string logUsername = username?.Trim() ?? "N/A";

        message = message?.Trim();
        sourcePage = sourcePage?.Trim();

        string query = @"
            INSERT INTO ErrorLog (EventTimestamp, UserID, Username, EventType, Message, SourcePage)
            VALUES (GETDATE(), @UserID, @Username, @EventType, @Message, @SourcePage)";

        using (SqlConnection conn = new SqlConnection(ConnectionString))
        using (SqlCommand cmd = new SqlCommand(query, conn))
        {

            cmd.Parameters.AddWithValue("@UserID", string.IsNullOrEmpty(logUserId) ? (object)DBNull.Value : logUserId);
            cmd.Parameters.AddWithValue("@Username", logUsername);

            cmd.Parameters.AddWithValue("@EventType", eventType ?? "GENERAL_ERROR");
            cmd.Parameters.AddWithValue("@Message", message ?? "No detailed message provided.");
            cmd.Parameters.AddWithValue("@SourcePage", sourcePage ?? "Unknown");

            try
            {
                conn.Open();
                cmd.ExecuteNonQuery();
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"CRITICAL LOGGING FAILURE: {ex.Message}");
            }
        }
    }
}