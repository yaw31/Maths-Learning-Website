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
    public partial class ManageCompetitionOptions : System.Web.UI.Page
    {
        private string connStr = ConfigurationManager.ConnectionStrings["ConnectionString"].ConnectionString;
        private int currentCompetitionQuestionID;
        private int parentCompetitionID;

        protected void Page_Load(object sender, EventArgs e)
        {
            if (!int.TryParse(Request.QueryString["CompQID"], out currentCompetitionQuestionID))
            {
                Response.Redirect("~/CompetitionManager.aspx");
                return;
            }

            // (You can add Admin security checks here if needed)

            if (!IsPostBack)
            {
                LoadQuestionText();
                BindOptionsGrid();
            }
        }

        private void LoadQuestionText()
        {
            string query = "SELECT QuestionText, CompetitionID FROM CompetitionQuestions WHERE CompetitionQuestionID = @QID";
            using (SqlConnection conn = new SqlConnection(connStr))
            using (SqlCommand cmd = new SqlCommand(query, conn))
            {
                cmd.Parameters.AddWithValue("@QID", currentCompetitionQuestionID);
                conn.Open();
                SqlDataReader reader = cmd.ExecuteReader();
                if (reader.Read())
                {
                    lblQuestionText.Text = "Options for: " + reader["QuestionText"].ToString();

                    // Store the parent CompetitionID
                    parentCompetitionID = Convert.ToInt32(reader["CompetitionID"]);

                    // Set the "Back" link to point to the correct Question Manager page
                    lnkBackToQuiz.NavigateUrl = $"~/CompetitionQuestionManager.aspx?CompetitionID={parentCompetitionID}";
                }
            }
        }

        private void BindOptionsGrid()
        {
            DataTable dt = new DataTable();
            string query = "SELECT CompetitionOptionID, OptionText, IsCorrect FROM CompetitionQuestionOptions WHERE CompetitionQuestionID = @QID";
            using (SqlConnection conn = new SqlConnection(connStr))
            using (SqlCommand cmd = new SqlCommand(query, conn))
            {
                cmd.Parameters.AddWithValue("@QID", currentCompetitionQuestionID);
                conn.Open();
                SqlDataAdapter da = new SqlDataAdapter(cmd);
                da.Fill(dt);
            }
            gvCompetitionOptions.DataSource = dt;
            gvCompetitionOptions.DataBind();
        }

        protected void btnInsertOption_Click(object sender, EventArgs e)
        {
            if (!Page.IsValid)
            {
                return;
            }
            string optionText = txtOptionText.Text;
            bool isCorrect = chkIsCorrect.Checked;

            string query = "INSERT INTO CompetitionQuestionOptions (CompetitionQuestionID, OptionText, IsCorrect) VALUES (@QID, @Text, @Correct)";
            using (SqlConnection conn = new SqlConnection(connStr))
            using (SqlCommand cmd = new SqlCommand(query, conn))
            {
                cmd.Parameters.AddWithValue("@QID", currentCompetitionQuestionID);
                cmd.Parameters.AddWithValue("@Text", optionText);
                cmd.Parameters.AddWithValue("@Correct", isCorrect);
                conn.Open();
                cmd.ExecuteNonQuery();
            }
            BindOptionsGrid();
            txtOptionText.Text = string.Empty;
            chkIsCorrect.Checked = false;
        }

        protected void gvCompetitionOptions_RowEditing(object sender, GridViewEditEventArgs e)
        {
            gvCompetitionOptions.EditIndex = e.NewEditIndex;
            BindOptionsGrid();
        }

        protected void gvCompetitionOptions_RowUpdating(object sender, GridViewUpdateEventArgs e)
        {
            GridViewRow row = gvCompetitionOptions.Rows[e.RowIndex];
            int optionID = Convert.ToInt32(gvCompetitionOptions.DataKeys[e.RowIndex].Value);
            string optionText = ((TextBox)row.FindControl("txtOptionTextEdit")).Text;
            bool isCorrect = ((CheckBox)row.FindControl("chkIsCorrectEdit")).Checked;

            string query = "UPDATE CompetitionQuestionOptions SET OptionText = @Text, IsCorrect = @Correct WHERE CompetitionOptionID = @OID";
            using (SqlConnection conn = new SqlConnection(connStr))
            using (SqlCommand cmd = new SqlCommand(query, conn))
            {
                cmd.Parameters.AddWithValue("@Text", optionText);
                cmd.Parameters.AddWithValue("@Correct", isCorrect);
                cmd.Parameters.AddWithValue("@OID", optionID);
                conn.Open();
                cmd.ExecuteNonQuery();
            }
            gvCompetitionOptions.EditIndex = -1;
            BindOptionsGrid();
        }

        protected void gvCompetitionOptions_RowCancelingEdit(object sender, GridViewCancelEditEventArgs e)
        {
            gvCompetitionOptions.EditIndex = -1;
            BindOptionsGrid();
        }

        protected void gvCompetitionOptions_RowDeleting(object sender, GridViewDeleteEventArgs e)
        {
            int optionID = Convert.ToInt32(gvCompetitionOptions.DataKeys[e.RowIndex].Value);
            string query = "DELETE FROM CompetitionQuestionOptions WHERE CompetitionOptionID = @OID";
            using (SqlConnection conn = new SqlConnection(connStr))
            using (SqlCommand cmd = new SqlCommand(query, conn))
            {
                cmd.Parameters.AddWithValue("@OID", optionID);
                conn.Open();
                cmd.ExecuteNonQuery();
            }
            BindOptionsGrid();
        }
    }
}
