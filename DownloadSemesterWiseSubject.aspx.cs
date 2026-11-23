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

public partial class DownloadSemesterWiseSubject : System.Web.UI.Page
{
    SqlParameter[] sp = null;
    UIHelper uiHelper = new UIHelper();
    sql_operations op = new sql_operations();
    SendMsg msg = new SendMsg();

    protected void Page_Load(object sender, EventArgs e)
    {
        if (!IsPostBack)
        {
            uiHelper.setAdmissionAllClass(ddl_admissionclass);
            ddl_admissionclass.Items.RemoveAt(0);
            ddl_admissionclass.Items.Insert(0, new ListItem("All", "0"));
            ddl_part.Items.Insert(0, new ListItem("All", "0"));
            getDetails();
        }
    }

    protected void ddl_admissionclass_SelectedIndexChanged(object sender, EventArgs e)
    {
        uiHelper.setEnabledAdmissionPart(ddl_part, ddl_admissionclass.SelectedItem.Text.Trim(),false);
    }

    protected void ddl_admissionclassshortname_SelectedIndexChanged(object sender, EventArgs e)
    {
        getDetails();
    }

    protected void btn_submit_Click(object sender, EventArgs e)
    {
        getDetails();

    }

    protected void getDetails()
    {
        try
        {

            string str_where = "";
            if (ddl_admissionclassshortname.SelectedValue != "0")
            {
                str_where += " and dbo.tbl_Course.CourseShortname='" + ddl_admissionclassshortname.SelectedValue + "'";
            }

            if (ddl_admissionclass.SelectedValue != "0")
            {
                str_where += " and dbo.TBL_REGISTRATION.COURSE='" + ddl_admissionclassshortname.SelectedValue + "'";
            }

            if (ddl_part.SelectedValue != "0")
            {
                str_where += " and dbo.TBL_REGISTRATION.PART='" + ddl_part.SelectedValue + "'";
            }

           

            string str_query = "";

            //Extra Columns
            //dbo.TBL_REGISTRATION.PASSING_EXAM, dbo.TBL_REGISTRATION.PASSING_YEAR, dbo.TBL_REGISTRATION.PERCENTAGE, dbo.TBL_REGISTRATION.MARKS, 
            //dbo.TBL_REGISTRATION.TOTALMARKS, dbo.TBL_REGISTRATION.BOARD_UNIVERSITY, dbo.TBL_REGISTRATION.SCHOOL_COLLEGE, dbo.TBL_REGISTRATION.ROLLNO,

            //str_query = @"SELECT  ROW_NUMBER() OVER (ORDER BY R.PERCENTAGE DESC) AS SN,
            //              R.REGISTRATION_ID,R.ENROLLMENT_NUMBER,R.STUDENT_NAME,R.FATHERNAME,
            //              R.MOTHERNAME,CONVERT(varchar(10), R.DOB, 105) AS DOB,R.MOBILENO,
            //              C.CourseName,R.PART,C.CourseShortname,
            //              COALESCE(NULLIF(LTRIM(RTRIM(RS.GEC_SUBJECT_NAME)), ''), '-') AS GEC_SUBJECT_NAME,
	           //           COALESCE(NULLIF(LTRIM(RTRIM(RS.VAC_SUBJECT_NAME)), ''), '-') AS VAC_SUBJECT_NAME,
	           //           COALESCE(NULLIF(LTRIM(RTRIM(RS.SEC_SUBJECT_NAME)), ''), '-') AS SEC_SUBJECT_NAME,
	           //           COALESCE(NULLIF(LTRIM(RTRIM(RS.DSE_SUBJECT_NAME)), ''), '-') AS DSE_SUBJECT_NAME,
	           //           COALESCE(NULLIF(LTRIM(RTRIM(RS.AEC_SUBJECT_NAME)), ''), '-') AS AEC_SUBJECT_NAME,
            //              RS.VAC_SUBJECT_NAME,RS.SEC_SUBJECT_NAME,RS.DSE_SUBJECT_NAME,RS.AEC_SUBJECT_NAME,
            //              R.RELIGION,R.CATEGORY,R.PHYSICALLY,R.BPL,R.BLOOD_GROUP,R.MARITAL_STATUS,R.ADDRESS,
            //              R.PINCODE,R.RURAL,R.E_MAIL,R.OCCUPATION,R.ADHARNUMBER,R.PERMANENT_REGISTRATION_NO,
            //              R.STUDY_MEDIUM,R.BANK_NAME,R.BANK_BRANCH,R.BANK_ACCOUNT,R.BANK_IFSC,R.GENDER,
            //              CONVERT(varchar(10), R.REGISTRATION_DATE, 105) AS REGDATE,RS.DATETIMESTAMP
            //                FROM TBL_REGISTRATION R
            //                JOIN tbl_Course C 
            //                    ON R.COURSE = C.CourseId
            //                JOIN TBL_REGISTRATIONSEMESTER RS 
            //                    ON R.REGISTRATION_ID = RS.REGISTRATION_ID
            //                WHERE R.REGISTRATION_STATUS = 'C' " + str_where + " ORDER BY R.PERCENTAGE DESC";

            str_query = @"SELECT  ROW_NUMBER() OVER (ORDER BY R.PERCENTAGE DESC) AS SN,
                          R.REGISTRATION_ID,R.ENROLLMENT_NUMBER,R.STUDENT_NAME,R.FATHERNAME,
                          R.MOTHERNAME,CONVERT(varchar(10), R.DOB, 105) AS DOB,R.MOBILENO,
                          C.CourseName,R.PART,C.CourseShortname,
                          R.RELIGION,R.CATEGORY,R.PHYSICALLY,R.BPL,R.BLOOD_GROUP,R.MARITAL_STATUS,R.ADDRESS,
                          R.PINCODE,R.RURAL,R.E_MAIL,R.OCCUPATION,R.ADHARNUMBER,R.PERMANENT_REGISTRATION_NO,
                          R.STUDY_MEDIUM,R.BANK_NAME,R.BANK_BRANCH,R.BANK_ACCOUNT,R.BANK_IFSC,R.GENDER,
                          CONVERT(varchar(10), R.REGISTRATION_DATE, 105) AS REGDATE,RS.DATETIMESTAMP
                            FROM TBL_REGISTRATION R
                            JOIN tbl_Course C 
                                ON R.COURSE = C.CourseId
                            JOIN TBL_REGISTRATIONSEMESTER RS 
                                ON R.REGISTRATION_ID = RS.REGISTRATION_ID
                            WHERE R.REGISTRATION_STATUS = 'C' " + str_where + " ORDER BY R.PERCENTAGE DESC";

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
            Response.AddHeader("content-disposition", "attachment;filename=Semester Wise Subject Report.xls");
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