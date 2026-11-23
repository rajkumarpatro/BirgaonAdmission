using System;
using System.Data;
using System.Data.SqlClient;
using System.Configuration;

public partial class DateWiseTcDetails : System.Web.UI.Page
{
    private static string connStr = ConfigurationManager.AppSettings["connect"];

    protected void Page_Load(object sender, EventArgs e)
    {
        if (!IsPostBack)
        {
            BindStudentDetails();
        }
    }

    private void BindStudentDetails()
    {
        string courseId = Request.QueryString["cid"];
        string sem = Request.QueryString["sem"];
        string year = Request.QueryString["year"];

        if (!string.IsNullOrEmpty(courseId) && !string.IsNullOrEmpty(sem))
        {
            using (SqlConnection con = new SqlConnection(connStr))
            {
                // BindTcData और BindSummaryReport के साथ columns और table joins sync किए गए हैं
                string query = @"
                SELECT 
                    R.REGISTRATION_ID,
                    R.STUDENT_NAME,
                    R.FATHERNAME,
                    C.CourseName + ' ' + 
                    CASE R.PART 
                        WHEN 1 THEN '1st Sem' 
                        WHEN 2 THEN '2nd Sem' 
                        WHEN 3 THEN '3rd Sem' 
                        WHEN 4 THEN '4th Sem' 
                        WHEN 5 THEN '5th Sem' 
                        WHEN 6 THEN '6th Sem' 
                        WHEN 7 THEN '7th Sem' 
                        WHEN 8 THEN '8th Sem' 
                        ELSE CAST(R.PART AS VARCHAR(5)) + 'th Sem' 
                    END + ' (' + CAST(R.REGISTRATION_YEAR AS VARCHAR(4)) + '-' + RIGHT(CAST(R.REGISTRATION_YEAR + 1 AS VARCHAR(4)), 2) + ')' AS CLASS_WITH_SEM,
                    CONVERT(VARCHAR(10), R.DOB, 105) AS DOB
                FROM dbo.Student_TC_CC_Details TC
                INNER JOIN dbo.TBL_REGISTRATION R ON TC.REGISTRATION_ID = R.REGISTRATION_ID
                INNER JOIN dbo.tbl_Course C ON R.COURSE = C.CourseId
                WHERE R.REGISTRATION_STATUS = 'C'
                  AND R.COURSE = @CourseId
                  AND R.PART = @Semester
                  AND (@Year = '' OR R.REGISTRATION_YEAR = @Year)
                ORDER BY R.REGISTRATION_ID;";

                using (SqlCommand cmd = new SqlCommand(query, con))
                {
                    cmd.Parameters.AddWithValue("@CourseId", courseId);
                    cmd.Parameters.AddWithValue("@Semester", sem);
                    cmd.Parameters.AddWithValue("@Year", year ?? "");

                    SqlDataAdapter da = new SqlDataAdapter(cmd);
                    DataTable dt = new DataTable();
                    da.Fill(dt);

                    grid_tc_details.DataSource = dt;
                    grid_tc_details.DataBind();
                }
            }
        }
    }

}