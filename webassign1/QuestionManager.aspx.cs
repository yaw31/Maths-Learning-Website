using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Reflection;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace webassign1
{
    public partial class QuestionManager : System.Web.UI.Page
    {
        private string connStr = ConfigurationManager.ConnectionStrings["ConnectionString"].ConnectionString;
        protected void Page_Load(object sender, EventArgs e)
        {
            if (!User.Identity.IsAuthenticated)
            {
                Response.Redirect("~/Login.aspx");
                return;
            }

            string userRole = GetUserRoleFromDatabase(User.Identity.Name);

            if (userRole?.ToLower() != "contentadmin")
            {
                Response.Redirect("~/AccessDenied.aspx");
                return;
            }
            if (!IsPostBack)
            {

                LoadModulesForDropdown();               
                LoadModulesForFilterDropdown();
                BindQuestionGrid("0");
                pnlOptionsMCQ.Visible = true;
                pnlOptionsMS.Visible = false;
                pnlOptionsTF.Visible = false;
            }
        }
        // ---  Handle Panel Visibility ---
        protected void ddlType_SelectedIndexChanged(object sender, EventArgs e)
        {
            string type = ddlType.SelectedValue;
            pnlOptionsMCQ.Visible = (type == "MCQ");
            pnlOptionsMS.Visible = (type == "MS");
            pnlOptionsTF.Visible = (type == "TF");

            rfvOptionA_MCQ.Enabled = (type == "MCQ");
            rfvOptionB_MCQ.Enabled = (type == "MCQ");
            rfvOptionC_MCQ.Enabled = (type == "MCQ");
            rfvOptionD_MCQ.Enabled = (type == "MCQ");

            rfvOptionA_MS.Enabled = (type == "MS");
            rfvOptionB_MS.Enabled = (type == "MS");
            rfvOptionC_MS.Enabled = (type == "MS");
            rfvOptionD_MS.Enabled = (type == "MS");
        }
        // --- Helper: Load Module List for Dropdown ---
        private void LoadModulesForFilterDropdown()
        {
            DataTable dt = new DataTable();
            string query = "SELECT ModuleID, ModuleName FROM Modules ORDER BY ModuleName";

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
                    litInsertMessage.Text = "<div class='alert alert-danger'>Error loading modules: " + ex.Message + "</div>";
                    return;
                }
            }

            ddlFilterModule.DataSource = dt;
            ddlFilterModule.DataBind();
           
            ddlFilterModule.Items.Insert(0, new ListItem("-- All Modules --", "0"));
        }
        private void LoadModulesForDropdown()
        {
            DataTable dt = new DataTable();
            string query = "SELECT ModuleID, ModuleName FROM Modules ORDER BY ModuleName";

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
                    litInsertMessage.Text = "<div class='alert alert-danger'>Error loading modules: " + ex.Message + "</div>";
                    return;
                }
            }

            // Bind the data to the DropDownList
            ddlModules.DataSource = dt;
            ddlModules.DataBind();
            ddlModules.Items.Insert(0, new ListItem("-- Select Module --", "0")); // Add a default prompt
        }

        // --- R: READ (Data Binding) ---
        private void BindQuestionGrid(string moduleID)
        {
            DataTable dt = new DataTable();
            string query = @"
            SELECT Q.QuestionID, Q.ModuleID, M.ModuleName, Q.QuestionType, Q.QuestionText, Q.Marks 
            FROM Questions AS Q
            JOIN Modules AS M ON Q.ModuleID = M.ModuleID";
            if (moduleID != "0" && !string.IsNullOrEmpty(moduleID))
            {
                query += " WHERE Q.ModuleID = @ModuleID";
            }
            query += " ORDER BY Q.QuestionID DESC";
            using (SqlConnection conn = new SqlConnection(connStr))
            using (SqlCommand cmd = new SqlCommand(query, conn))
            {
                if (moduleID != "0" && !string.IsNullOrEmpty(moduleID))
                {
                    cmd.Parameters.AddWithValue("@ModuleID", moduleID);
                }
                try
                {
                    conn.Open();
                    SqlDataAdapter da = new SqlDataAdapter(cmd);
                    da.Fill(dt);
                }
                catch (Exception ex)
                {
                    litInsertMessage.Text = "<div class='alert alert-danger'>Database Error on Load: " + ex.Message + "</div>";
                    return;
                }
            }
            gvQuestions.DataSource = dt;
            gvQuestions.DataBind();
        }

        // --- C: CREATE (Insert Button Click) ---
        protected void btnInsertQuestion_Click(object sender, EventArgs e)
        {
            if (!Page.IsValid)
            {
                return;
            }
            if (ddlModules.SelectedValue == "0")
            {
                litInsertMessage.Text = "<div class='alert alert-warning'>Please select a valid module.</div>";
                return;
            }
            string moduleID = ddlModules.SelectedValue.Trim();
            string type = ddlType.SelectedValue;
            string difficulty = ddlDifficulty.SelectedValue;
            string questionText = txtQuestionText.Text.Trim();
            int marks = 1; 
            int.TryParse(txtMarks.Text, out marks);

            using (SqlConnection conn = new SqlConnection(connStr))
            {
                conn.Open();
                SqlTransaction transaction = conn.BeginTransaction();
                try
                {
                    // Insert the Question and get its new ID
                    string queryQuestion = @"
                        INSERT INTO Questions (ModuleID, QuestionType, DifficultyTag, QuestionText, Marks) 
                        VALUES (@ModID, @Type, @Diff, @Text, @Marks);
                        SELECT SCOPE_IDENTITY();";

                    int newQuestionID;
                    using (SqlCommand cmdQuestion = new SqlCommand(queryQuestion, conn, transaction))
                    {
                        cmdQuestion.Parameters.AddWithValue("@ModID", moduleID);
                        cmdQuestion.Parameters.AddWithValue("@Type", type);
                        cmdQuestion.Parameters.AddWithValue("@Diff", difficulty);
                        cmdQuestion.Parameters.AddWithValue("@Text", questionText);
                        cmdQuestion.Parameters.AddWithValue("@Marks", marks);

                        newQuestionID = Convert.ToInt32(cmdQuestion.ExecuteScalar());
                    }
                    if (type == "MCQ")
                    {
                        InsertOption(conn, transaction, newQuestionID, txtOptionA_MCQ.Text, rbCorrectMCQ.Checked);
                        InsertOption(conn, transaction, newQuestionID, txtOptionB_MCQ.Text, rbCorrectMCQ_B.Checked);
                        InsertOption(conn, transaction, newQuestionID, txtOptionC_MCQ.Text, rbCorrectMCQ_C.Checked);
                        InsertOption(conn, transaction, newQuestionID, txtOptionD_MCQ.Text, rbCorrectMCQ_D.Checked);
                    }
                    else if (type == "MS")
                    {
                        InsertOption(conn, transaction, newQuestionID, txtOptionA_MS.Text, chkCorrectMS_A.Checked);
                        InsertOption(conn, transaction, newQuestionID, txtOptionB_MS.Text, chkCorrectMS_B.Checked);
                        InsertOption(conn, transaction, newQuestionID, txtOptionC_MS.Text, chkCorrectMS_C.Checked);
                        InsertOption(conn, transaction, newQuestionID, txtOptionD_MS.Text, chkCorrectMS_D.Checked);
                    }
                    else if (type == "TF")
                    {
                        InsertOption(conn, transaction, newQuestionID, "True", rblCorrectTF.SelectedValue == "True");
                        InsertOption(conn, transaction, newQuestionID, "False", rblCorrectTF.SelectedValue == "False");
                    }  
                    transaction.Commit();

                    BindQuestionGrid(ddlFilterModule.SelectedValue); 
                    upnlQuestionList.Update();
                    litInsertMessage.Text = "<div class='alert alert-success mt-2'>Question and options added successfully!</div>";
           
                    txtQuestionText.Text = string.Empty;
                    txtMarks.Text = "1";
                    ddlModules.SelectedIndex = 0;
                    ddlType.SelectedIndex = 0;
                    ddlDifficulty.SelectedIndex = 0;

                    // Clear MCQ fields
                    txtOptionA_MCQ.Text = string.Empty;
                    txtOptionB_MCQ.Text = string.Empty;
                    txtOptionC_MCQ.Text = string.Empty;
                    txtOptionD_MCQ.Text = string.Empty;
                    rbCorrectMCQ.Checked = true;

                    // Clear MS fields
                    txtOptionA_MS.Text = string.Empty;
                    txtOptionB_MS.Text = string.Empty;
                    txtOptionC_MS.Text = string.Empty;
                    txtOptionD_MS.Text = string.Empty;
                    chkCorrectMS_A.Checked = false;
                    chkCorrectMS_B.Checked = false;
                    chkCorrectMS_C.Checked = false;
                    chkCorrectMS_D.Checked = false;

                    // Reset TF field
                    rblCorrectTF.SelectedValue = "True";

                    // Reset panel visibility
                    pnlOptionsMCQ.Visible = true;
                    pnlOptionsMS.Visible = false;
                    pnlOptionsTF.Visible = false;

                }
                catch (Exception ex)
                {
                    transaction.Rollback();
                    litInsertMessage.Text = "<div class='alert alert-danger mt-2'>Insert Failed: " + ex.Message + "</div>";
                    LogManager.LogEvent(User.Identity.Name, GetUserIDString(User.Identity.Name), "DB_INSERT_FAIL", ex.Message, "QuestionManager.aspx");
                }
            }
        }
        // --- HELPER: To insert into QuestionOptions ---
        private void InsertOption(SqlConnection conn, SqlTransaction trans, int qID, string text, bool isCorrect)
        {
            // Only insert if text is provided (for A, B, C, D)
            if (string.IsNullOrEmpty(text.Trim())) return;

            string query = "INSERT INTO QuestionOptions (QuestionID, OptionText, IsCorrect) VALUES (@QID, @Text, @Correct)";
            using (SqlCommand cmd = new SqlCommand(query, conn, trans))
            {
                cmd.Parameters.AddWithValue("@QID", qID);
                cmd.Parameters.AddWithValue("@Text", text);
                cmd.Parameters.AddWithValue("@Correct", isCorrect);
                cmd.ExecuteNonQuery();
            }
        }
        // --- U: UPDATE (Row Editing/Updating) ---
        protected void gvQuestions_RowEditing(object sender, GridViewEditEventArgs e)
        {
            gvQuestions.EditIndex = e.NewEditIndex;
            BindQuestionGrid(ddlFilterModule.SelectedValue);

            // Manually bind the dropdown in the edit row
            GridViewRow row = gvQuestions.Rows[e.NewEditIndex];
            DropDownList ddlModulesEdit = (DropDownList)row.FindControl("ddlModulesEdit");
            if (ddlModulesEdit != null)
            {
                // Load ALL modules into the edit dropdown
                DataTable dtModules = new DataTable();
                string query = "SELECT ModuleID, ModuleName FROM Modules ORDER BY ModuleName";
                using (SqlConnection conn = new SqlConnection(connStr))
                using (SqlCommand cmd = new SqlCommand(query, conn))
                {
                    conn.Open();
                    SqlDataAdapter da = new SqlDataAdapter(cmd);
                    da.Fill(dtModules);
                }
                ddlModulesEdit.DataSource = dtModules;
                ddlModulesEdit.DataBind();

                ddlModulesEdit.Items.Insert(0, new ListItem("-- Select Module --", "0"));


                string currentModuleID = (gvQuestions.DataKeys[e.NewEditIndex].Values["ModuleID"] ?? string.Empty).ToString().Trim();

              
                if (!string.IsNullOrEmpty(currentModuleID) && ddlModulesEdit.Items.FindByValue(currentModuleID) != null)
                {
                    ddlModulesEdit.SelectedValue = currentModuleID;
                }
            }
        }

        protected void gvQuestions_RowUpdating(object sender, GridViewUpdateEventArgs e)
        {
            GridViewRow row = gvQuestions.Rows[e.RowIndex];
            int questionID = Convert.ToInt32(gvQuestions.DataKeys[e.RowIndex].Value);

            // Retrieve values from TemplateFields
            string moduleID = ((DropDownList)row.FindControl("ddlModulesEdit")).SelectedValue;
            string type = ((DropDownList)row.FindControl("ddlTypeEdit")).SelectedValue;
            string questionText = ((TextBox)row.FindControl("txtQuestionTextEdit")).Text.Trim();
            string marksText = ((TextBox)row.FindControl("txtMarksEdit")).Text.Trim();

            if (moduleID == "0")
            {
           
                litInsertMessage.Text = "<div class='alert alert-danger mt-2'>You must select a valid module.</div>";
                e.Cancel = true; 
                return;
            }    
            int.TryParse(marksText, out int marks);
            if (marks == 0) marks = 1;

            string query = @"UPDATE Questions SET 
                         ModuleID = @ModID, 
                         QuestionType = @Type, 
                         QuestionText = @Text,
                         Marks = @Marks
                       WHERE QuestionID = @ID";

            using (SqlConnection conn = new SqlConnection(connStr))
            using (SqlCommand cmd = new SqlCommand(query, conn))
            {
                cmd.Parameters.AddWithValue("@ModID", moduleID);
                cmd.Parameters.AddWithValue("@Type", type);
                cmd.Parameters.AddWithValue("@Text", questionText);
                cmd.Parameters.AddWithValue("@Marks", marks);
                cmd.Parameters.AddWithValue("@ID", questionID);

                try
                {
                    conn.Open();
                    cmd.ExecuteNonQuery();
                    LogManager.LogEvent(User.Identity.Name, GetUserIDString(User.Identity.Name),
                        "QUESTION_UPDATED", $"Question {questionID} updated.", "QuestionManager.aspx");
                }
                catch (Exception ex)
                {
                    litInsertMessage.Text = "<div class='alert alert-danger mt-2'>Update Failed: " + ex.Message + "</div>";
                    LogManager.LogEvent(User.Identity.Name, GetUserIDString(User.Identity.Name),
                        "DB_UPDATE_FAIL", "Question update failed: " + ex.Message, "QuestionManager.aspx");
                }
            }
            gvQuestions.EditIndex = -1;
            BindQuestionGrid(ddlFilterModule.SelectedValue);
        }
        protected void gvQuestions_RowDeleting(object sender, GridViewDeleteEventArgs e)
        {
            int questionID = Convert.ToInt32(gvQuestions.DataKeys[e.RowIndex].Value);
            string query = "DELETE FROM Questions WHERE QuestionID = @ID";

            using (SqlConnection conn = new SqlConnection(connStr))
            using (SqlCommand cmd = new SqlCommand(query, conn))
            {
                cmd.Parameters.AddWithValue("@ID", questionID);
                try
                {
                    conn.Open();
                    cmd.ExecuteNonQuery();
                    BindQuestionGrid(ddlFilterModule.SelectedValue);
                }
                catch (Exception ex)
                {
                    litInsertMessage.Text = "<div class='alert alert-danger mt-2'>Delete Failed: " + ex.Message + "</div>";
                }
            }
        }

        // 3. ADD THIS METHOD (Handles pressing the 'Cancel' button)
        protected void gvQuestions_RowCancelingEdit(object sender, GridViewCancelEditEventArgs e)
        {
            gvQuestions.EditIndex = -1;
            BindQuestionGrid(ddlFilterModule.SelectedValue);
        }
        protected void btnFilter_Click(object sender, EventArgs e)
        {
            // Re-bind the grid using the selected filter value
            BindQuestionGrid(ddlFilterModule.SelectedValue);
        }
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
        private string GetUserRoleFromDatabase(string username)
        {
            string studentType = null;
            string query = "SELECT Role FROM Users WHERE Username = @Username";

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