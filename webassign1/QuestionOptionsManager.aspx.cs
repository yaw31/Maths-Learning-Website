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
    public partial class QuestionOptionsManager : System.Web.UI.Page
    {
        private string connStr = ConfigurationManager.ConnectionStrings["ConnectionString"].ConnectionString;
        private int currentQuestionID;
        protected void Page_Load(object sender, EventArgs e)
        {
            // Get QuestionID from URL
            if (!int.TryParse(Request.QueryString["QuestionID"], out currentQuestionID))
            {
                Response.Redirect("~/QuestionManager.aspx");
                return;
            }

            if (!IsPostBack)
            {
                LoadQuestionText();
                BindOptionsGrid();
            }
        }
        // Load the question text at the top of the page
        private void LoadQuestionText()
        {
            string query = "SELECT QuestionText FROM Questions WHERE QuestionID = @QID";
            using (SqlConnection conn = new SqlConnection(connStr))
            using (SqlCommand cmd = new SqlCommand(query, conn))
            {
                cmd.Parameters.AddWithValue("@QID", currentQuestionID);
                conn.Open();
                object result = cmd.ExecuteScalar();
                if (result != null)
                {
                    lblQuestionText.Text = "Options for: " + result.ToString();
                }
            }
        }
        // Bind the GridView with existing options
        private void BindOptionsGrid()
        {
            DataTable dt = new DataTable();
            string query = "SELECT OptionID, OptionText, IsCorrect FROM QuestionOptions WHERE QuestionID = @QID";
            using (SqlConnection conn = new SqlConnection(connStr))
            using (SqlCommand cmd = new SqlCommand(query, conn))
            {
                cmd.Parameters.AddWithValue("@QID", currentQuestionID);
                conn.Open();
                SqlDataAdapter da = new SqlDataAdapter(cmd);
                da.Fill(dt);
            }
            gvOptions.DataSource = dt;
            gvOptions.DataBind();
        }

        // C: Create
        protected void btnInsertOption_Click(object sender, EventArgs e)
        {
            string optionText = txtOptionText.Text;
            bool isCorrect = chkIsCorrect.Checked;

            string query = "INSERT INTO QuestionOptions (QuestionID, OptionText, IsCorrect) VALUES (@QID, @Text, @Correct)";
            using (SqlConnection conn = new SqlConnection(connStr))
            using (SqlCommand cmd = new SqlCommand(query, conn))
            {
                cmd.Parameters.AddWithValue("@QID", currentQuestionID);
                cmd.Parameters.AddWithValue("@Text", optionText);
                cmd.Parameters.AddWithValue("@Correct", isCorrect);
                conn.Open();
                cmd.ExecuteNonQuery();
            }
            BindOptionsGrid();
            txtOptionText.Text = string.Empty;
            chkIsCorrect.Checked = false;
        }

        // U: Update
        protected void gvOptions_RowEditing(object sender, GridViewEditEventArgs e)
        {
            gvOptions.EditIndex = e.NewEditIndex;
            BindOptionsGrid();
        }

        protected void gvOptions_RowUpdating(object sender, GridViewUpdateEventArgs e)
        {
            GridViewRow row = gvOptions.Rows[e.RowIndex];
            int optionID = Convert.ToInt32(gvOptions.DataKeys[e.RowIndex].Value);

            string optionText = ((TextBox)row.FindControl("txtOptionTextEdit")).Text;
            bool isCorrect = ((CheckBox)row.FindControl("chkIsCorrectEdit")).Checked;

            string query = "UPDATE QuestionOptions SET OptionText = @Text, IsCorrect = @Correct WHERE OptionID = @OID";
            using (SqlConnection conn = new SqlConnection(connStr))
            using (SqlCommand cmd = new SqlCommand(query, conn))
            {
                cmd.Parameters.AddWithValue("@Text", optionText);
                cmd.Parameters.AddWithValue("@Correct", isCorrect);
                cmd.Parameters.AddWithValue("@OID", optionID);
                conn.Open();
                cmd.ExecuteNonQuery();
            }
            gvOptions.EditIndex = -1;
            BindOptionsGrid();
        }

        protected void gvOptions_RowCancelingEdit(object sender, GridViewCancelEditEventArgs e)
        {
            gvOptions.EditIndex = -1;
            BindOptionsGrid();
        }

        // D: Delete
        protected void gvOptions_RowDeleting(object sender, GridViewDeleteEventArgs e)
        {
            int optionID = Convert.ToInt32(gvOptions.DataKeys[e.RowIndex].Value);
            string query = "DELETE FROM QuestionOptions WHERE OptionID = @OID";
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