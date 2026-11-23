using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

public partial class Admissiondischargereport : System.Web.UI.Page
{
    SqlParameter[] sp = null;
    UIHelper uiHelper = new UIHelper();
    sql_operations op = new sql_operations();
    SendMsg msg = new SendMsg();

    protected void Page_Load(object sender, EventArgs e)
    {
        if (!IsPostBack)
        {
            //Response.Redirect("admissionphoto.aspx?rid="+(uiHelper.encrypt("11001")));
            
            uiHelper.setAdmissionAllClass(ddl_admissionclass);
            ddl_admissionclass.Items.RemoveAt(0);
            ddl_admissionclass.Items.Insert(0, new ListItem("All", "0"));

            
            ddl_part.Items.Insert(0, new ListItem("All", "0"));

            GetYear();

            if(Request.QueryString["c"]!=null)
            {
                ddl_admissionclass.SelectedValue = Request.QueryString["c"].ToString();
                ddl_part.SelectedValue = Request.QueryString["p"].ToString();
                ddl_year.SelectedValue = Request.QueryString["y"].ToString();
                getDetails();

            }
        }
    }

    protected void ddl_admissionclass_SelectedIndexChanged(object sender, EventArgs e)
    {
        uiHelper.setEnabledAdmissionPart(ddl_part, ddl_admissionclass.SelectedItem.Text.Trim(),false);
    }

    protected void GetYear()
    {
        try
        {
            string str_query = "SELECT [YEAR_ID],[YEAR_VALUE],[YEAR_ENABLE] FROM [dbo].[TBL_YEAR] order by YEAR_VALUE DESC";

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
    protected void btn_submit_Click(object sender, EventArgs e)
    {
        getDetails();

    }

    protected void gv_admission_RowDataBound(object sender, GridViewRowEventArgs e)
    {
        if (e.Row.RowType == DataControlRowType.DataRow)
        {
            ////Find the TextBox in the Row
            //TextBox txtdate = (e.Row.FindControl("txt_admission_date") as TextBox);
            ////txtdate.Text = DateTime.Now.ToString("dd-MM-yyyy");
            //txtdate.Font.Size = 10;
            //txtdate.Width = 80;

            //TextBox txtenrollment = e.Row.FindControl("txt_enrollment") as TextBox;
            //txtenrollment.Font.Size = 10;
            //txtenrollment.Width = 80;

            //TextBox txtlibrary = e.Row.FindControl("txt_library") as TextBox;
            //txtlibrary.Font.Size = 10;
            //txtlibrary.Width = 80;

            //Label lblverify = (e.Row.FindControl("lbl_admission") as Label);

            //if (lblverify.Text != "")
            //{
            //    DropDownList ddlverify = e.Row.FindControl("ddl_admission") as DropDownList;
            //    ddlverify.SelectedValue = lblverify.Text;
            //}
        }
    }

    protected void getDetails()
    {
        try
        {

            string str_where = " and REGISTRATION_YEAR=" + ddl_year.SelectedValue + "";
            if (ddl_admissionclass.SelectedValue != "0")
            {
                str_where += " and dbo.TBL_REGISTRATION.COURSE=" + ddl_admissionclass.SelectedValue + "";
            }
            if (ddl_part.SelectedValue != "0")
            {
                str_where += " and dbo.TBL_REGISTRATION.PART=" + ddl_part.SelectedValue;
            }
            
            string str_query = "";

            //Extra Columns
            //dbo.TBL_REGISTRATION.PASSING_EXAM, dbo.TBL_REGISTRATION.PASSING_YEAR, dbo.TBL_REGISTRATION.PERCENTAGE, dbo.TBL_REGISTRATION.MARKS, 
            //dbo.TBL_REGISTRATION.TOTALMARKS, dbo.TBL_REGISTRATION.BOARD_UNIVERSITY, dbo.TBL_REGISTRATION.SCHOOL_COLLEGE, dbo.TBL_REGISTRATION.ROLLNO,

            str_query = @"SELECT 
            ROW_NUMBER() OVER (ORDER BY dbo.TBL_REGISTRATION.PERCENTAGE DESC) AS SN,
            dbo.TBL_REGISTRATION.REGISTRATION_ID,dbo.TBL_REGISTRATION.ABC_ID,
            dbo.TBL_REGISTRATION.BOARD12TH,
            dbo.TBL_REGISTRATION.STUDENT_NAME,
            dbo.TBL_REGISTRATION.CATEGORY,
            dbo.TBL_REGISTRATION.FATHERNAME,
            dbo.TBL_REGISTRATION.MOTHERNAME,dbo.TBL_REGISTRATION.ADDRESS,
            dbo.TBL_REGISTRATION.PERMANENT_REGISTRATION_NO,
            dbo.TBL_REGISTRATION.UNIVERSITY_APPLICATION_NO,
            CONVERT(VARCHAR(10), dbo.TBL_REGISTRATION.DOB, 105) AS DOB,
            dbo.TBL_REGISTRATION.PART,
            dbo.TBL_REGISTRATION.PAYMENT_RECIEPT_NUMBER,dbo.TBL_REGISTRATION.PASSING_YEAR,             
            CONVERT(VARCHAR(10), dbo.TBL_REGISTRATION.REGISTRATION_DATE, 105) AS REGDATE, dbo.TBL_COURSE.CourseName
        FROM dbo.TBL_REGISTRATION
        INNER JOIN dbo.tbl_Course
            ON dbo.TBL_REGISTRATION.COURSE = dbo.tbl_Course.CourseId
        WHERE dbo.TBL_REGISTRATION.REGISTRATION_STATUS = 'C'
        " + str_where + @"
        ORDER BY dbo.TBL_REGISTRATION.PERCENTAGE DESC;";


            DataTable dt_admission = SqlHelper.ExecuteDataTable(Connection.My_Connection(), CommandType.Text, str_query);
            gv_admission.DataSource = dt_admission;
            gv_admission.DataBind();
        }
        catch (Exception ee)
        {
            ScriptManager.RegisterClientScriptBlock(this, this.GetType(), "", "alert(Error in Search)", true);
        }
    }
    public override void VerifyRenderingInServerForm(Control control)
    {
        /* Verifies that the control is rendered */
    }
    protected void btn_download_Click(object sender, EventArgs e)
    {
        if (gv_admission.Rows.Count > 0)
        {
            Response.Clear();
            Response.Buffer = true;
            Response.AddHeader("content-disposition", "attachment;filename=AdmissiondischargeReport\r\n.xls");
            Response.Charset = "";
            Response.ContentType = "application/vnd.ms-excel";
            using (StringWriter sw = new StringWriter())
            {
                HtmlTextWriter hw = new HtmlTextWriter(sw);

                //To Export all pages
                gv_admission.AllowPaging = false;
                //this.BindGrid();

                gv_admission.HeaderRow.BackColor = Color.White;
                foreach (TableCell cell in gv_admission.HeaderRow.Cells)
                {
                    cell.BackColor = gv_admission.HeaderStyle.BackColor;
                }
                foreach (GridViewRow row in gv_admission.Rows)
                {
                    row.BackColor = Color.White;
                    foreach (TableCell cell in row.Cells)
                    {
                        if (row.RowIndex % 2 == 0)
                        {
                            cell.BackColor = gv_admission.AlternatingRowStyle.BackColor;
                        }
                        else
                        {
                            cell.BackColor = gv_admission.RowStyle.BackColor;
                        }
                        cell.CssClass = "textmode";
                    }
                }

                gv_admission.RenderControl(hw);

                //style to format numbers to string
                string style = @"<style> .textmode { } </style>";
                Response.Write(style);
                Response.Output.Write(sw.ToString());
                Response.Flush();
                Response.End();
            }
        }
    }
}