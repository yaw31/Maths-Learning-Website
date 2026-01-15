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
    public partial class Modules : System.Web.UI.Page
    {
        private string connStr = ConfigurationManager.ConnectionStrings["ConnectionString"].ConnectionString;
        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                string studentType = null;
                if (User.Identity.IsAuthenticated)
                {
                    studentType = GetStudentTypeFromDatabase(User.Identity.Name);
                }

                if (studentType != null)
                {
                    divAudience.Visible = false;
                    divSearch.Attributes["class"] = "col-md-12";
                }
                else
                {
                    divAudience.Visible = true;
                    divSearch.Attributes["class"] = "col-md-9";
                }
                LoadModules();
            }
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
                    // Log failure
                    LogManager.LogEvent(username, null, "DB_HELPER_FAIL", "GetStudentType failed: " + ex.Message, "Modules.aspx");
                }
            }
            return studentType;
        }

        private void LoadModules()
        {
            string studentTypeFilter = null;
            string filterAudience = ddlAudience.SelectedValue;
            string searchTerm = txtSearch.Text.Trim();

            if (User.Identity.IsAuthenticated)
            {
                studentTypeFilter = GetStudentTypeFromDatabase(User.Identity.Name);
            }

            DataTable dt = new DataTable();
          
            string query = "SELECT ModuleID, ModuleName, Description, TargetAudience, DifficultyLevel FROM Modules WHERE 1=1";

            using (SqlConnection conn = new SqlConnection(connStr))
            {
                // 1. ENFORCE ROLE-BASED FILTERING
                if (studentTypeFilter?.Equals("Primary", StringComparison.OrdinalIgnoreCase) == true)
                {
                    query += " AND TargetAudience = 'Primary'";
                }
                else if (studentTypeFilter?.Equals("Secondary", StringComparison.OrdinalIgnoreCase) == true)
                {
                    query += " AND TargetAudience = 'Secondary'";
                }

                // 2. APPLY USER-SELECTED FILTERS
                // Only apply DDL filter if the user is NOT a student (Admins, Tutors, Guests)
                if (filterAudience != "All" && studentTypeFilter == null)
                {
                    query += " AND TargetAudience = @AudienceFilter";
                }
                // Filter by Search Text
                if (!string.IsNullOrEmpty(searchTerm))
                {
                    query += " AND (ModuleName LIKE '%' + @SearchTerm + '%' OR Description LIKE '%' + @SearchTerm + '%')";
                }

                // 3. Define Command and Parameters
                SqlCommand cmd = new SqlCommand(query, conn);

                if (filterAudience != "All" && studentTypeFilter == null)
                {
                    cmd.Parameters.AddWithValue("@AudienceFilter", filterAudience);
                }
                if (!string.IsNullOrEmpty(searchTerm))
                {
                    cmd.Parameters.AddWithValue("@SearchTerm", searchTerm);
                }
                // 4. Execute Query
                try
                {
                    conn.Open();
                    SqlDataAdapter da = new SqlDataAdapter(cmd);
                    da.Fill(dt);
                }
                catch (Exception ex)
                {
                    // Handle or log error
                    System.Diagnostics.Debug.WriteLine("Course Load Error: " + ex.Message);
                    // Log failure (assuming LogManager is accessible)
                    LogManager.LogEvent(User.Identity.Name, null, "DB_LOAD_FAIL", "Course catalog load error: " + ex.Message, "Modules.aspx");
                }
            } 

            // --- BINDING DATA (Outside of the connection block) ---
            if (dt.Rows.Count > 0)
            {
                rptCourses.DataSource = dt;
                rptCourses.DataBind();
                divNoCourses.Visible = false;
            }
            else
            {
                rptCourses.DataSource = null;
                rptCourses.DataBind();
                divNoCourses.Visible = true;
            }
        }


        // Add event handlers if you want immediate filtering on button click or ddl change
        protected void btnSearch_Click(object sender, EventArgs e)
        {
            LoadModules();
        }

        protected void ddlAudience_SelectedIndexChanged(object sender, EventArgs e)
        {
            LoadModules();
        }
    }
}