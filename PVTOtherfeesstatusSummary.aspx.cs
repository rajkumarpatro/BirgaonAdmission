using System;
using System.Data;
using System.Data.SqlClient;
using System.IO;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

public partial class PVTOtherfeesstatusSummary : System.Web.UI.Page
{
    protected void Page_Load(object sender, EventArgs e)
    {
        if (!IsPostBack)
        {
            BindDropdowns();
            BindGridData();
        }
    }

    private void BindDropdowns()
    {
        using (SqlConnection conn = new SqlConnection(Connection.My_Connection()))
        {
            if (conn.State != ConnectionState.Open)
                conn.Open();

            // Bind Courses
            using (SqlCommand cmd = new SqlCommand("SELECT CourseId, CourseName FROM TBL_COURSE", conn))
            {
                using (SqlDataAdapter da = new SqlDataAdapter(cmd))
                {
                    DataTable dt = new DataTable();
                    da.Fill(dt);
                    ddl_course.DataSource = dt;
                    ddl_course.DataTextField = "CourseName";
                    ddl_course.DataValueField = "CourseId";
                    ddl_course.DataBind();
                    ddl_course.Items.Insert(0, new ListItem("-- Select Course --", "0"));
                }
            }

            // Bind Parts for Private Registrations
            using (SqlCommand cmd = new SqlCommand("SELECT DISTINCT PART FROM TBL_PVT_REGISTRATION WHERE PART IS NOT NULL ORDER BY PART", conn))
            {
                using (SqlDataAdapter da = new SqlDataAdapter(cmd))
                {
                    DataTable dt = new DataTable();
                    da.Fill(dt);
                    ddl_Part.DataSource = dt;
                    ddl_Part.DataTextField = "PART";
                    ddl_Part.DataValueField = "PART";
                    ddl_Part.DataBind();
                    ddl_Part.Items.Insert(0, new ListItem("-- Select Part --", "0"));
                }
            }
        }
    }

    protected void btnsearch_Click(object sender, EventArgs e)
    {
        BindGridData();
    }

    protected void BindGridData()
    {
        using (SqlConnection conn = new SqlConnection(Connection.My_Connection()))
        {
            if (conn.State != ConnectionState.Open)
                conn.Open();
             
            string query = @"SELECT TR.REGISTRATION_ID, TR.STUDENT_NAME, TR.MOBILENO, TR.PART, TR.COURSE, TC.CourseName,
                             TCOF.FEES_PAID, TCOF.FEES_DATE, TCOF.PAID_AMT, TCOF.STUDENT_TYPE
                             FROM TBL_COLLEGE_OTHER_FEES TCOF
                             INNER JOIN TBL_PVT_REGISTRATION TR ON TCOF.REGISTRATION_ID = TR.REGISTRATION_ID
                             INNER JOIN TBL_COURSE TC ON TR.COURSE = TC.CourseId
                             WHERE TCOF.STUDENT_TYPE = 'Private' AND TCOF.FEES_PAID = 'YES'";
             
            if (ddl_course.SelectedValue != "0")
            {
                query += " AND TR.COURSE = @Course";
            }
            if (ddl_Part.SelectedValue != "0")
            {
                query += " AND TR.PART = @Part";
            }

            using (SqlCommand cmd = new SqlCommand(query, conn))
            {
                if (ddl_course.SelectedValue != "0")
                {
                    cmd.Parameters.AddWithValue("@Course", ddl_course.SelectedValue);
                }
                if (ddl_Part.SelectedValue != "0")
                {
                    cmd.Parameters.AddWithValue("@Part", ddl_Part.SelectedValue);
                }

                using (SqlDataAdapter da = new SqlDataAdapter(cmd))
                {
                    DataTable dt = new DataTable();
                    da.Fill(dt);
                    grid_product.DataSource = dt;
                    grid_product.DataBind();
                }
            }
        }
    }

    decimal totalPaidAmount = 0;

    protected void grid_product_RowDataBound(object sender, GridViewRowEventArgs e)
    {
        if (e.Row.RowType == DataControlRowType.DataRow)
        {
            decimal paidAmt = 0;
            if (decimal.TryParse(DataBinder.Eval(e.Row.DataItem, "PAID_AMT").ToString(), out paidAmt))
            {
                totalPaidAmount += paidAmt;
            }
        }
        else if (e.Row.RowType == DataControlRowType.Footer)
        {
            e.Row.Cells[0].Text = "Total";
            e.Row.Cells[0].Font.Bold = true;

            for (int i = 0; i < e.Row.Cells.Count; i++)
            {
                if (e.Row.Cells[i].Text == "" && i == e.Row.Cells.Count - 1)
                {
                    e.Row.Cells[i].Text = totalPaidAmount.ToString("N2");
                    e.Row.Cells[i].Font.Bold = true;
                }
            }
        }
    }

    protected void btn_download_Click(object sender, EventArgs e)
    {
        Response.Clear();
        Response.Buffer = true;
        Response.AddHeader("content-disposition", "attachment;filename=PVTOtherFeesStatusSummary.xls");
        Response.Charset = "";
        Response.ContentType = "application/vnd.ms-excel";

        using (StringWriter sw = new StringWriter())
        {
            using (HtmlTextWriter hw = new HtmlTextWriter(sw))
            {
                grid_product.AllowPaging = false;
                BindGridData();

                if (grid_product.HeaderRow != null)
                {
                    grid_product.HeaderRow.Style.Add("background-color", "#337ab7");
                    grid_product.HeaderRow.Style.Add("color", "#FFFFFF");
                }

                grid_product.RenderControl(hw);

                Response.Output.Write(sw.ToString());
                Response.Flush();
                Response.End();
            }
        }
    }

    public override void VerifyRenderingInServerForm(Control control)
    {
        // Required for Excel export in ASP.NET WebForms
    }
}