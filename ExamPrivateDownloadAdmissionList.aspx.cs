using System;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.IO;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

public partial class ExamPrivateDownloadAdmissionList : System.Web.UI.Page
{
    SqlParameter[] sp = null;
    UIHelper uiHelper = new UIHelper();
    sql_operations op = new sql_operations();
    SendMsg msg = new SendMsg();

    protected void Page_Load(object sender, EventArgs e)
    {
        if (!IsPostBack)
        {
            uiHelper.setPrivateExamAdmissionAllClass(ddl_admissionclass);
            ddl_part.Items.Insert(0, new ListItem("All", "0"));
            GetYear();           

            SearchList();
        }
    }

    protected void ddl_admissionclass_SelectedIndexChanged(object sender, EventArgs e)
    {
        uiHelper.setEnabledPrivateAdmissionPart(ddl_part, ddl_admissionclass.SelectedItem.Text.Trim());
    }

    protected void btn_submit_Click(object sender, EventArgs e)
    {
        SearchList();
    }
    protected void SearchList()
    {
        try
        {
            string str_where = " and REGISTRATION_YEAR=" + ddl_session.SelectedValue + "";
            if (ddl_admissionclass.SelectedValue != "0")
            {
                str_where += " and TBL_EXAM_FEES.EXAM_COURSE_ID=" + ddl_admissionclass.SelectedValue + "";
            }

            if (ddl_part.SelectedValue != "0")
            {
                str_where += " and TBL_EXAM_REGISTRATION.PART=" + ddl_part.SelectedValue + "";
            }

            string str_query = @"SELECT        dbo.TBL_EXAM_REGISTRATION.REGISTRATION_ID, dbo.TBL_EXAM_REGISTRATION.EXAM_COURSE_ID, dbo.TBL_EXAM_REGISTRATION.UNIVERSITY_APPILICATION_NO, dbo.TBL_EXAM_REGISTRATION.STUDENT_STATUS, 
                         dbo.TBL_EXAM_REGISTRATION.REGISTRATION_TYPE,dbo.TBL_EXAM_REGISTRATION.GEC_SUBJECT_ID,dbo.TBL_EXAM_REGISTRATION.VAC_SUBJECT_ID, dbo.TBL_EXAM_REGISTRATION.CATEGORY, dbo.TBL_EXAM_REGISTRATION.GENDER, dbo.TBL_EXAM_REGISTRATION.COURSE, dbo.TBL_EXAM_REGISTRATION.PART, 
                         dbo.TBL_EXAM_REGISTRATION.STUDENT_NAME, dbo.TBL_EXAM_REGISTRATION.FATHERNAME, dbo.TBL_EXAM_REGISTRATION.MOBILENO, dbo.TBL_EXAM_REGISTRATION.PAID_AMT, 
                         dbo.TBL_EXAM_FEES.COURSE_NAME
FROM            dbo.TBL_EXAM_REGISTRATION INNER JOIN
                         dbo.TBL_EXAM_FEES ON dbo.TBL_EXAM_REGISTRATION.EXAM_COURSE_ID = dbo.TBL_EXAM_FEES.EXAM_COURSE_ID 
						 AND dbo.TBL_EXAM_REGISTRATION.COURSE = dbo.TBL_EXAM_FEES.COURSE_ID
						 WHERE dbo.TBL_EXAM_REGISTRATION.FEES_PAID='Yes' " + str_where + " ORDER BY STUDENT_NAME";
            DataTable dt_admission = SqlHelper.ExecuteDataTable(Connection.My_Connection(), CommandType.Text, str_query);
            gv_admission.DataSource = dt_admission;
            gv_admission.DataBind();
        }
        catch (Exception ee)
        {
            ScriptManager.RegisterClientScriptBlock(this, this.GetType(), "", "alert(Error in Search)", true);
        }
    }
    protected void GetYear()
    {
        try
        {
            string str_query = "SELECT [YEAR_ID],[YEAR_VALUE],[YEAR_ENABLE] FROM [dbo].[TBL_YEAR] order by YEAR_ID DESC";

            DataTable dt_data = SqlHelper.ExecuteDataTable(Connection.My_Connection(), CommandType.Text, str_query);

            ddl_session.DataSource = dt_data;
            ddl_session.DataTextField = "YEAR_VALUE";
            ddl_session.DataValueField = "YEAR_VALUE";
            ddl_session.DataBind();
        }
        catch (Exception ee)
        {

        }
    }
    public override void VerifyRenderingInServerForm(Control control)
    {
        //required to avoid the runtime error "  
        //Control 'GridView1' of type 'GridView' must be placed inside a form tag with runat=server."  
    }

    protected void btn_download_Click(object sender, EventArgs e)
    {        
        if (gv_admission.Rows.Count > 0)
        {
            Response.Clear();
            Response.Buffer = true;
            Response.AddHeader("content-disposition", "attachment;filename=PrivateExamineeList.xls");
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