using System;
using System.Data;
using System.Data.SqlClient;
using System.Configuration;

public partial class TcSummary : System.Web.UI.Page
{
    private static string connStr = ConfigurationManager.AppSettings["connect"];

    protected void Page_Load(object sender, EventArgs e)
    {
        if (!IsPostBack)
        {
            // Session Dropdown Bind Logic Here
            GetYear();
            BindSummaryReport();
        }
    }
    protected void GetYear()
    {
        try
        {
            string str_query = "SELECT [YEAR_ID],[YEAR_VALUE],[YEAR_ENABLE] FROM [dbo].[TBL_YEAR] order by YEAR_ID DESC";

            DataTable dt_data = SqlHelper.ExecuteDataTable(Connection.My_Connection(), CommandType.Text, str_query);
            ddl_year.DataSource = dt_data;
            ddl_year.DataTextField = "YEAR_VALUE";
            ddl_year.DataValueField = "YEAR_VALUE";
            ddl_year.DataBind();
        }
        catch (Exception ee)
        {

        }
    }

    protected void btnsearch_Click(object sender, EventArgs e)
    {
        BindSummaryReport();
    }

    private void BindSummaryReport()
    {
        using (SqlConnection con = new SqlConnection(connStr))
        {
            // BindTcData के अनुसार R.COURSE और R.PART का उपयोग किया गया है
            string query = @"
            SELECT 
                R.COURSE AS COURSE_ID,
                R.PART AS SEMESTER,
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
                END AS CourseName,
                COUNT(TC.REGISTRATION_ID) AS TOTAL_TC_ISSUED
            FROM dbo.Student_TC_CC_Details TC
            INNER JOIN dbo.TBL_REGISTRATION R ON TC.REGISTRATION_ID = R.REGISTRATION_ID
            INNER JOIN dbo.tbl_Course C ON R.COURSE = C.CourseId
            WHERE R.REGISTRATION_STATUS = 'C'
              AND (@Year = '' OR R.REGISTRATION_YEAR = @Year)
            GROUP BY R.COURSE, R.PART, C.CourseName
            ORDER BY C.CourseName, R.PART;";

            using (SqlCommand cmd = new SqlCommand(query, con))
            {
                cmd.Parameters.AddWithValue("@Year", ddl_year.SelectedValue);
                SqlDataAdapter da = new SqlDataAdapter(cmd);
                DataTable dt = new DataTable();
                da.Fill(dt);

                grid_tc_summary.DataSource = dt;
                grid_tc_summary.DataBind();

                if (dt.Rows.Count > 0)
                {
                    int totalTC = 0;
                    foreach (DataRow dr in dt.Rows)
                    {
                        totalTC += Convert.ToInt32(dr["TOTAL_TC_ISSUED"]);
                    }

                    // GridView Footer row Check
                    if (grid_tc_summary.FooterRow != null)
                    {
                        grid_tc_summary.FooterRow.Cells[1].Text = "TOTAL TC ISSUED:";
                        grid_tc_summary.FooterRow.Cells[2].Text = totalTC.ToString();
                    }
                }
            }
        }
    }

    protected void btn_download_Click(object sender, EventArgs e)
    {
        // Excel Download Logic Here
    }
}