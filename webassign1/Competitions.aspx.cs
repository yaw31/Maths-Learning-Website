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
    public partial class Competitions : System.Web.UI.Page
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
            // --- End Security Check ---

            if (!IsPostBack)
            {
                BindCompetitions();
            }
        }
        private void BindCompetitions()
        {
            DataTable dt = new DataTable();
            // This query selects competitions that are currently active
            string query = @"SELECT CompetitionID, Title, Description, StartDate, EndDate 
                             FROM Competitions
                             WHERE TargetAudience = 'Secondary'
                               AND EndDate >= DATEADD(day, -30, GETDATE())
                             ORDER BY EndDate DESC";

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
                    litMessage.Text = "<div class='alert alert-danger'>Error loading competitions: " + ex.Message + "</div>";
                }
            }

            if (dt.Rows.Count > 0)
            {
                rptCompetitions.DataSource = dt;
                rptCompetitions.DataBind();
                pnlNoCompetitions.Visible = false;
            }
            else
            {
                pnlNoCompetitions.Visible = true;
            }
        }

        // Helper function 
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