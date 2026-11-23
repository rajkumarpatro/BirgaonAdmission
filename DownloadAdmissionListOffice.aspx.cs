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

public partial class DownloadMeritList : System.Web.UI.Page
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
            uiHelper.setReligion(ddl_religion);
            uiHelper.setCategory(ddl_category);
            uiHelper.setYesNo(ddl_ph);
            uiHelper.setAdmissionAllClass(ddl_admissionclass);

            ddl_religion.Items.Insert(0, new ListItem("All", "0"));
            ddl_category.Items.Insert(0, new ListItem("All", "0"));
            ddl_ph.Items.Insert(0, new ListItem("All", "0"));

            ddl_part.Items.Clear();
            ddl_part.Items.Insert(0, new ListItem("1", "1"));
            ddl_part.Items.Insert(1, new ListItem("2", "2"));
            ddl_part.Items.Insert(2, new ListItem("3", "3"));
        }
    }
    protected void btn_submit_Click(object sender, EventArgs e)
    {
        try
        {
            
            string str_where = "";
            if (ddl_admissionclass.SelectedValue != "0")
            {
                str_where += " and dbo.TBL_REGISTRATION.COURSE=" + ddl_admissionclass.SelectedValue + "";
            }

            if (ddl_category.SelectedValue != "0")
            {
                str_where += " and dbo.TBL_REGISTRATION.CATEGORY=N'" + ddl_category.SelectedValue + "'";
            }

            if (ddl_ph.SelectedValue != "0")
            {
                str_where += " and dbo.TBL_REGISTRATION.PHYSICALLY=N'" + ddl_ph.SelectedValue + "'";
            }

            if (ddl_religion.SelectedValue != "0")
            {
                str_where += " and dbo.TBL_REGISTRATION.MINORITY=N'" + ddl_religion.SelectedValue + "'";
            }

            str_where += " AND ADMISSION_STATUS='Yes'";

            string str_query = "";

//            if (ddl_admissionclass.SelectedValue == "6")
//            {
//                str_query = @"SELECT ROW_NUMBER() OVER (ORDER BY dbo.TBL_REGISTRATION.PERCENTAGE desc) AS SN, dbo.TBL_REGISTRATION.REGISTRATION_ID, dbo.TBL_REGISTRATION.STUDENT_NAME,  dbo.TBL_REGISTRATION.FATHERNAME, dbo.TBL_REGISTRATION.MOTHERNAME,  CONVERT(varchar(10), 
//                         dbo.TBL_REGISTRATION.DOB, 105) AS DOB, dbo.TBL_REGISTRATION.MOBILENO, dbo.tbl_Course.CourseName,dbo.TBL_REGISTRATION.PART, dbo.TBL_REGISTRATION.RELIGION, dbo.TBL_REGISTRATION.CATEGORY, 
//                         dbo.TBL_REGISTRATION.PHYSICALLY, dbo.TBL_REGISTRATION.BPL, dbo.TBL_REGISTRATION.BLOOD_GROUP, dbo.TBL_REGISTRATION.MARITAL_STATUS, 
//                         dbo.TBL_REGISTRATION.PASSING_EXAM, dbo.TBL_REGISTRATION.PASSING_YEAR, dbo.TBL_REGISTRATION.PERCENTAGE, dbo.TBL_REGISTRATION.MARKS, 
//                         dbo.TBL_REGISTRATION.TOTALMARKS, dbo.TBL_REGISTRATION.BOARD_UNIVERSITY, dbo.TBL_REGISTRATION.SCHOOL_COLLEGE, dbo.TBL_REGISTRATION.ROLLNO, dbo.TBL_REGISTRATION.ADDRESS, dbo.TBL_REGISTRATION.PINCODE, dbo.TBL_REGISTRATION.RURAL, 
//                         dbo.TBL_REGISTRATION.E_MAIL,  dbo.TBL_REGISTRATION.OCCUPATION, dbo.TBL_REGISTRATION.ADHARNUMBER, dbo.TBL_REGISTRATION.PERMANENT_REGISTRATION_NO, dbo.TBL_REGISTRATION.BANK_NAME, 
//                         dbo.TBL_REGISTRATION.BANK_BRANCH, dbo.TBL_REGISTRATION.BANK_ACCOUNT, dbo.TBL_REGISTRATION.BANK_IFSC, 
//                         dbo.TBL_REGISTRATION.GENDER,LIBRARY_NO, dbo.VIEW_PIVOTING_SUBJECT.[F.C. HINDI LANGUAGE], dbo.VIEW_PIVOTING_SUBJECT.[F.C. ENGLISH LANGUAGE], 
//                        dbo.VIEW_PIVOTING_SUBJECT.SOCIOLOGY, dbo.VIEW_PIVOTING_SUBJECT.[POLITICAL SCIENCE],dbo.VIEW_PIVOTING_SUBJECT.ECONOMICS,
//                        dbo.VIEW_PIVOTING_SUBJECT.[HINDI LITERATURE], dbo.VIEW_PIVOTING_SUBJECT.[ENGLISH LITERATURE],
//                        CONVERT(varchar(10), dbo.TBL_REGISTRATION.REGISTRATION_DATE, 105) AS REGDATE FROM dbo.TBL_REGISTRATION INNER JOIN
//                         dbo.tbl_Course ON dbo.TBL_REGISTRATION.COURSE = dbo.tbl_Course.CourseId INNER JOIN
//                         dbo.VIEW_PIVOTING_SUBJECT ON dbo.TBL_REGISTRATION.REGISTRATION_ID = dbo.VIEW_PIVOTING_SUBJECT.REGISTRATIONID
//WHERE (dbo.TBL_REGISTRATION.REGISTRATION_STATUS = 'C') AND (dbo.TBL_REGISTRATION.PART = " + ddl_part.SelectedValue+") " + str_where + " ORDER BY dbo.TBL_REGISTRATION.PERCENTAGE DESC";
//            }
//            else
//            {
                str_query = @"SELECT ROW_NUMBER() OVER (ORDER BY dbo.TBL_REGISTRATION.PERCENTAGE desc) AS SN, dbo.TBL_REGISTRATION.REGISTRATION_ID,dbo.TBL_REGISTRATION.ENROLLMENT_NUMBER, dbo.TBL_REGISTRATION.STUDENT_NAME,  dbo.TBL_REGISTRATION.FATHERNAME, dbo.TBL_REGISTRATION.MOTHERNAME,  CONVERT(varchar(10), 
                         dbo.TBL_REGISTRATION.DOB, 105) AS DOB, dbo.TBL_REGISTRATION.MOBILENO, dbo.tbl_Course.CourseName,dbo.TBL_REGISTRATION.PART, dbo.TBL_REGISTRATION.RELIGION, dbo.TBL_REGISTRATION.MINORITY, CASTE, dbo.TBL_REGISTRATION.CATEGORY, 
                         dbo.TBL_REGISTRATION.PHYSICALLY, dbo.TBL_REGISTRATION.BPL, dbo.TBL_REGISTRATION.BLOOD_GROUP, dbo.TBL_REGISTRATION.MARITAL_STATUS, 
                         dbo.TBL_REGISTRATION.PASSING_EXAM, dbo.TBL_REGISTRATION.PASSING_YEAR, dbo.TBL_REGISTRATION.PERCENTAGE, dbo.TBL_REGISTRATION.MARKS, 
                         dbo.TBL_REGISTRATION.TOTALMARKS, dbo.TBL_REGISTRATION.BOARD_UNIVERSITY, dbo.TBL_REGISTRATION.SCHOOL_COLLEGE, dbo.TBL_REGISTRATION.ROLLNO, dbo.TBL_REGISTRATION.ADDRESS, dbo.TBL_REGISTRATION.PINCODE, dbo.TBL_REGISTRATION.RURAL, 
                         dbo.TBL_REGISTRATION.E_MAIL,  dbo.TBL_REGISTRATION.OCCUPATION, dbo.TBL_REGISTRATION.ADHARNUMBER, dbo.TBL_REGISTRATION.PERMANENT_REGISTRATION_NO, dbo.TBL_REGISTRATION.BANK_NAME, 
                         dbo.TBL_REGISTRATION.BANK_BRANCH, dbo.TBL_REGISTRATION.BANK_ACCOUNT, dbo.TBL_REGISTRATION.BANK_IFSC, 
                         dbo.TBL_REGISTRATION.GENDER,LIBRARY_NO ,CONVERT(varchar(10), dbo.TBL_REGISTRATION.REGISTRATION_DATE, 105) AS REGDATE, 
dbo.TBL_REGISTRATION.ADMISSION_STATUS, CONVERT(varchar(10), ADMISSION_DATE,105) as ADMISSION_DATE,ENROLLMENT_NUMBER,GAP  
FROM dbo.TBL_REGISTRATION INNER JOIN
                         dbo.tbl_Course ON dbo.TBL_REGISTRATION.COURSE = dbo.tbl_Course.CourseId 
WHERE (dbo.TBL_REGISTRATION.REGISTRATION_STATUS = 'C') AND (dbo.TBL_REGISTRATION.PART = " + ddl_part.SelectedValue+") " + str_where + " ORDER BY dbo.TBL_REGISTRATION.PERCENTAGE DESC";
            //}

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
            Response.AddHeader("content-disposition", "attachment;filename=AdmissionList.xls");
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