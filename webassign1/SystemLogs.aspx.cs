using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using OfficeOpenXml;

namespace webassign1
{
    public partial class SystemLogs : System.Web.UI.Page
    {
        private string connStr = ConfigurationManager.ConnectionStrings["ConnectionString"].ConnectionString;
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
        protected void Page_Load(object sender, EventArgs e)
        {
            
            if (!User.Identity.IsAuthenticated)
            {
                Response.Redirect("~/Login.aspx");
                return;
            }

            string userRole = GetUserRoleFromDatabase(User.Identity.Name); 

            if (userRole?.ToLower() != "systemadmin")
            {
                Response.Redirect("~/AccessDenied.aspx");
                return;
            }

            if (!IsPostBack)
            {
                BindSystemLogs();
            }

        }
        private DataTable GetLogData()
        {
            DataTable dt = new DataTable();
     
            string query = "SELECT EventTimestamp, Username, EventType, Message, SourcePage FROM ErrorLog ORDER BY EventTimestamp DESC";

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
                    litMessage.Text = $"<div class='alert alert-danger'>Could not load logs: {ex.Message}</div>";
                }
            }
            return dt;
        }
        protected void gvSystemLogs_PageIndexChanging(object sender, GridViewPageEventArgs e)
        {

            gvSystemLogs.PageIndex = e.NewPageIndex;
            BindSystemLogs();
        }
        private void BindSystemLogs()
        {
            DataTable dt = GetLogData();
            gvSystemLogs.DataSource = dt;
            gvSystemLogs.DataBind();
        }
        protected void btnExportExcel_Click(object sender, EventArgs e)
        {
            DataTable dt = GetLogData(); // Get ALL logs

            if (dt.Rows.Count == 0)
            {
                litMessage.Text = "<div class='alert alert-warning'>No data to export.</div>";
                return;
            }

         
            OfficeOpenXml.ExcelPackage.License.SetNonCommercialPersonal(User.Identity.Name);

            using (ExcelPackage pck = new ExcelPackage())
            {
                ExcelWorksheet ws = pck.Workbook.Worksheets.Add("SystemLogs");

                // Load the data from the DataTable
                ws.Cells["A1"].LoadFromDataTable(dt, true);

                // Auto-fit columns for readability
                ws.Cells[ws.Dimension.Address].AutoFitColumns();

                // Stream the file to the browser
                Response.ContentType = "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet";
                Response.AddHeader("content-disposition", $"attachment;  filename=SystemLogs_{DateTime.Now:yyyy-MM-dd}.xlsx");
                Response.BinaryWrite(pck.GetAsByteArray());
                Response.Flush();
                Response.End();
            }
        }


    }
}