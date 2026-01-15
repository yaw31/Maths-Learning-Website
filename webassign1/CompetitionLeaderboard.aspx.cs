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
    public partial class CompetitionLeaderboard : System.Web.UI.Page
    {
        private string connStr = ConfigurationManager.ConnectionStrings["ConnectionString"].ConnectionString;
        private int currentCompetitionID;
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
        protected void Page_Load(object sender, EventArgs e)
        {
            if (!User.Identity.IsAuthenticated)
            {
                Response.Redirect("~/Login.aspx");
                return;
            }


            string studentType = GetStudentTypeFromDatabase(User.Identity.Name);
            if (studentType?.ToLower() != "secondary")
            {
                Response.Redirect("~/AccessDenied.aspx");
                return;
            }

            if (!int.TryParse(Request.QueryString["CompID"], out currentCompetitionID))
            {
                litMessage.Text = "<div class='alert alert-danger'>Invalid Competition ID.</div>";
                return;
            }

            if (!IsPostBack)
            {
                LoadCompetitionTitle();
                BindLeaderboard();
            }
        }
        private void LoadCompetitionTitle()
        {
            string query = "SELECT Title FROM Competitions WHERE CompetitionID = @CompID";
            using (SqlConnection conn = new SqlConnection(connStr))
            using (SqlCommand cmd = new SqlCommand(query, conn))
            {
                cmd.Parameters.AddWithValue("@CompID", currentCompetitionID);
                conn.Open();
                object result = cmd.ExecuteScalar();
                if (result != null)
                {
                    lblCompetitionTitle.Text = result.ToString();
                }
            }
        }

        private void BindLeaderboard()
        {
            DataTable dt = new DataTable();
            // This query ranks by Score DESC (highest first), then Time ASC (fastest first)
            string query = @"
                SELECT 
                    (U.FirstName + ' ' + U.LastName) AS StudentName,
                    R.Score,
                    -- This formats seconds (e.g., 90) into a 'mm:ss' string (e.g., '01:30')
                    RIGHT('0' + CAST(R.TimeTakenSeconds / 60 AS VARCHAR), 2) + ':' + 
                    RIGHT('0' + CAST(R.TimeTakenSeconds % 60 AS VARCHAR), 2) AS FormattedTime,
                    R.DateCompleted
                FROM CompetitionResults R
                JOIN Users U ON R.UserID = U.UserID
                WHERE R.CompetitionID = @CompID
                ORDER BY R.Score DESC, R.TimeTakenSeconds ASC";

            using (SqlConnection conn = new SqlConnection(connStr))
            using (SqlCommand cmd = new SqlCommand(query, conn))
            {
                cmd.Parameters.AddWithValue("@CompID", currentCompetitionID);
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
    }
}
