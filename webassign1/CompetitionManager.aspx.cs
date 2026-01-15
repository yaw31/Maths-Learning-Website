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
    public partial class CompetitionManager : System.Web.UI.Page
    {
        private string connStr = ConfigurationManager.ConnectionStrings["ConnectionString"].ConnectionString;

        protected void Page_Load(object sender, EventArgs e)
        {
            // (Security Check is unchanged)
            if (!User.Identity.IsAuthenticated) { Response.Redirect("~/Login.aspx"); return; }
            string userRole = GetUserRoleFromDatabase(User.Identity.Name);
            if (userRole?.ToLower() != "contentadmin" && userRole?.ToLower() != "systemadmin")
            {
                Response.Redirect("~/AccessDenied.aspx");
                return;
            }

            if (!IsPostBack)
            {
                BindCompetitionsGrid();
            }
        }

        private void BindCompetitionsGrid()
        {
            DataTable dtComps = new DataTable();

            string query = @"SELECT C.CompetitionID, C.Title, C.StartDate, C.EndDate, C.DurationMinutes 
                     FROM Competitions C
                     ORDER BY C.StartDate DESC";

            using (SqlConnection conn = new SqlConnection(connStr))
            using (SqlCommand cmd = new SqlCommand(query, conn))
            {
                conn.Open();
                SqlDataAdapter da = new SqlDataAdapter(cmd);
                da.Fill(dtComps);
            }
            gvCompetitions.DataSource = dtComps;
            gvCompetitions.DataBind();
        }

    
        protected void btnCreateCompetition_Click(object sender, EventArgs e)
        {
            if (!Page.IsValid) return;

            int newCompetitionID = 0;
            string competitionTitle = txtTitle.Text;

            using (SqlConnection conn = new SqlConnection(connStr))
            {
                conn.Open();

                string query = @"INSERT INTO Competitions 
                             (Title, Description, StartDate, EndDate, DurationMinutes, TargetAudience)
                             VALUES 
                             (@Title, @Desc, @Start, @End, @Duration, 'Secondary');
                             SELECT SCOPE_IDENTITY();"; // Get the new ID

                using (SqlCommand cmd = new SqlCommand(query, conn))
                {
                    cmd.Parameters.AddWithValue("@Title", competitionTitle);
                    cmd.Parameters.AddWithValue("@Desc", txtDescription.Text);
                    cmd.Parameters.AddWithValue("@Start", Convert.ToDateTime(txtStartDate.Text));
                    cmd.Parameters.AddWithValue("@End", Convert.ToDateTime(txtEndDate.Text));
                    cmd.Parameters.AddWithValue("@Duration", Convert.ToInt32(txtDuration.Text));

                    try
                    {
                        // Get the new CompetitionID back from the database
                        newCompetitionID = Convert.ToInt32(cmd.ExecuteScalar());
                    }
                    catch (Exception ex)
                    {
                        litMessage.Text = "<div class='alert alert-danger'>Error creating competition: " + ex.Message + "</div>";
                        LogManager.LogEvent(User.Identity.Name, null, "DB_INSERT_FAIL", ex.Message, "CompetitionManager.aspx");
                        return; 
                    }
                }
            } 
            // passing the NEW CompetitionID
            Response.Redirect($"~/CompetitionQuestionManager.aspx?CompetitionID={newCompetitionID}");
        }

        protected void gvCompetitions_RowDeleting(object sender, GridViewDeleteEventArgs e)
        {
            int compID = Convert.ToInt32(gvCompetitions.DataKeys[e.RowIndex].Value);
            string query = "DELETE FROM Competitions WHERE CompetitionID = @ID";

            using (SqlConnection conn = new SqlConnection(connStr))
            using (SqlCommand cmd = new SqlCommand(query, conn))
            {
                cmd.Parameters.AddWithValue("@ID", compID);
                conn.Open();
                cmd.ExecuteNonQuery();
            }
            BindCompetitionsGrid(); // Refresh grid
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
    }
}