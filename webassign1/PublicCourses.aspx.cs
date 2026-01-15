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
    public partial class PublicCourses : System.Web.UI.Page
    {
        private string connStr = ConfigurationManager.ConnectionStrings["ConnectionString"].ConnectionString;
        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                BindPublicCourses();
            }
        }
        private void BindPublicCourses()
        {
            DataTable dt = new DataTable();

            // This query selects public courses and joins with the Users table to get the tutor's name
            string query = @"
                SELECT 
                    C.CourseName, 
                    C.CourseCode, 
                    (U.FirstName + ' ' + U.LastName) AS TutorName
                FROM Courses C
                JOIN Users U ON C.TutorID = U.UserID
                WHERE C.IsPublic = 1
                ORDER BY C.CourseName";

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
                    litMessage.Text = "<div class='alert alert-danger'>Error loading courses: " + ex.Message + "</div>";
                    // Use your LogManager to log the error
                    LogManager.LogEvent(null, null, "DB_LOAD_FAIL", ex.Message, "PublicCourses.aspx");
                    return;
                }
            }

            if (dt.Rows.Count > 0)
            {
                rptPublicCourses.DataSource = dt;
                rptPublicCourses.DataBind();
                pnlNoCourses.Visible = false;
            }
            else
            {
                pnlNoCourses.Visible = true;
            }
        }
    }
}