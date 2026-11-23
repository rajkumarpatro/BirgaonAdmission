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

public partial class PVTDownloadMeritList : System.Web.UI.Page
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
            ddl_admissionclass.Items.RemoveAt(0);
            ddl_admissionclass.Items.Insert(0, new ListItem("All", "0"));

            ddl_religion.Items.Insert(0, new ListItem("All", "0"));
            ddl_category.Items.Insert(0, new ListItem("All", "0"));
            ddl_ph.Items.Insert(0, new ListItem("All", "0"));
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

    //protected void getDetails()
    //{
    //    try
    //    {

    //        string str_where = " and REGISTRATION_YEAR=" + ddl_year.SelectedValue + "";
    //        if (ddl_admissionclass.SelectedValue != "0")
    //        {
    //            str_where += " and dbo.TBL_REGISTRATION.COURSE=" + ddl_admissionclass.SelectedValue + "";
    //        }
    //        if (ddl_part.SelectedValue != "0")
    //        {
    //            str_where += " and dbo.TBL_REGISTRATION.PART=" + ddl_part.SelectedValue;
    //        }
    //        if (ddl_studymedium.SelectedValue != "0")
    //        {
    //            str_where += " and dbo.TBL_REGISTRATION.STUDY_MEDIUM='" + ddl_studymedium.SelectedValue + "'";
    //        }

    //        if (ddl_category.SelectedValue != "0")
    //        {
    //            str_where += " and dbo.TBL_REGISTRATION.CATEGORY=N'" + ddl_category.SelectedValue + "'";
    //        }

    //        if (ddl_ph.SelectedValue != "0")
    //        {
    //            str_where += " and dbo.TBL_REGISTRATION.PHYSICALLY=N'" + ddl_ph.SelectedValue + "'";
    //        }

    //        if (ddl_religion.SelectedValue != "0")
    //        {
    //            str_where += " and dbo.TBL_REGISTRATION.MINORITY=N'" + ddl_religion.SelectedValue + "'";
    //        }

    //        string str_query = "";

    //        //Extra Columns
    //        //dbo.TBL_REGISTRATION.PASSING_EXAM, dbo.TBL_REGISTRATION.PASSING_YEAR, dbo.TBL_REGISTRATION.PERCENTAGE, dbo.TBL_REGISTRATION.MARKS, 
    //        //dbo.TBL_REGISTRATION.TOTALMARKS, dbo.TBL_REGISTRATION.BOARD_UNIVERSITY, dbo.TBL_REGISTRATION.SCHOOL_COLLEGE, dbo.TBL_REGISTRATION.ROLLNO,

    //        str_query = @"SELECT ROW_NUMBER() OVER (ORDER BY dbo.TBL_REGISTRATION.PERCENTAGE desc) AS SN, dbo.TBL_REGISTRATION.REGISTRATION_ID,dbo.TBL_REGISTRATION.ENROLLMENT_NUMBER, dbo.TBL_REGISTRATION.STUDENT_NAME,  dbo.TBL_REGISTRATION.FATHERNAME, dbo.TBL_REGISTRATION.MOTHERNAME,  CONVERT(varchar(10), 
    //                     dbo.TBL_REGISTRATION.DOB, 105) AS DOB, dbo.TBL_REGISTRATION.MOBILENO, dbo.tbl_Course.CourseName,dbo.TBL_REGISTRATION.PART, dbo.TBL_REGISTRATION.RELIGION, dbo.TBL_REGISTRATION.CATEGORY, 
    //                     dbo.TBL_REGISTRATION.PHYSICALLY, dbo.TBL_REGISTRATION.BPL, dbo.TBL_REGISTRATION.BLOOD_GROUP, dbo.TBL_REGISTRATION.MARITAL_STATUS, 
    //                     dbo.TBL_REGISTRATION.ADDRESS, dbo.TBL_REGISTRATION.PINCODE, dbo.TBL_REGISTRATION.RURAL, 
    //                     dbo.TBL_REGISTRATION.E_MAIL,  dbo.TBL_REGISTRATION.OCCUPATION, dbo.TBL_REGISTRATION.ADHARNUMBER, dbo.TBL_REGISTRATION.PERMANENT_REGISTRATION_NO,STUDY_MEDIUM, dbo.TBL_REGISTRATION.BANK_NAME, 
    //                     dbo.TBL_REGISTRATION.BANK_BRANCH, dbo.TBL_REGISTRATION.BANK_ACCOUNT, dbo.TBL_REGISTRATION.BANK_IFSC, 
    //                     dbo.TBL_REGISTRATION.GENDER ,CONVERT(varchar(10), dbo.TBL_REGISTRATION.REGISTRATION_DATE, 105) AS REGDATE
    //                        FROM dbo.TBL_REGISTRATION INNER JOIN
    //                     dbo.tbl_Course ON dbo.TBL_REGISTRATION.COURSE = dbo.tbl_Course.CourseId 
    //                        WHERE (dbo.TBL_REGISTRATION.REGISTRATION_STATUS = 'C') " + str_where + @" ORDER BY dbo.TBL_REGISTRATION.PERCENTAGE DESC";


    //        DataTable dt_admission = SqlHelper.ExecuteDataTable(Connection.My_Connection(), CommandType.Text, str_query);
    //        gv_admission.DataSource = dt_admission;
    //        gv_admission.DataBind();
    //    }
    //    catch (Exception ee)
    //    {
    //        ScriptManager.RegisterClientScriptBlock(this, this.GetType(), "", "alert(Error in Search)", true);
    //    }
    //}

    protected void getDetails()
    {
        try
        {
            string str_where = " and REGISTRATION_YEAR=" + ddl_year.SelectedValue + "";
            if (ddl_admissionclass.SelectedValue != "0")
            {
                str_where += " and dbo.TBL_PVT_REGISTRATION.COURSE=" + ddl_admissionclass.SelectedValue + "";
            }
            if (ddl_part.SelectedValue != "0")
            {
                str_where += " and dbo.TBL_PVT_REGISTRATION.PART=" + ddl_part.SelectedValue;
            }
            if (ddl_studymedium.SelectedValue != "0")
            {
                str_where += " and dbo.TBL_PVT_REGISTRATION.STUDY_MEDIUM='" + ddl_studymedium.SelectedValue + "'";
            }

            if (ddl_category.SelectedValue != "0")
            {
                str_where += " and dbo.TBL_PVT_REGISTRATION.CATEGORY=N'" + ddl_category.SelectedValue + "'";
            }

            if (ddl_ph.SelectedValue != "0")
            {
                str_where += " and dbo.TBL_PVT_REGISTRATION.PHYSICALLY=N'" + ddl_ph.SelectedValue + "'";
            }

            if (ddl_religion.SelectedValue != "0")
            {
                str_where += " and dbo.TBL_PVT_REGISTRATION.MINORITY=N'" + ddl_religion.SelectedValue + "'";
            }

            string str_query = "";

            //Extra Columns
            //dbo.TBL_PVT_REGISTRATION.PASSING_EXAM, dbo.TBL_PVT_REGISTRATION.PASSING_YEAR, dbo.TBL_PVT_REGISTRATION.PERCENTAGE, dbo.TBL_PVT_REGISTRATION.MARKS, 
            //dbo.TBL_PVT_REGISTRATION.TOTALMARKS, dbo.TBL_PVT_REGISTRATION.BOARD_UNIVERSITY, dbo.TBL_PVT_REGISTRATION.SCHOOL_COLLEGE, dbo.TBL_PVT_REGISTRATION.ROLLNO,

            str_query = @"SELECT ROW_NUMBER() OVER (ORDER BY dbo.TBL_PVT_REGISTRATION.PERCENTAGE desc) AS SN, dbo.TBL_PVT_REGISTRATION.REGISTRATION_ID,dbo.TBL_PVT_REGISTRATION.ENROLLMENT_NUMBER, dbo.TBL_PVT_REGISTRATION.STUDENT_NAME,  dbo.TBL_PVT_REGISTRATION.FATHERNAME, dbo.TBL_PVT_REGISTRATION.MOTHERNAME,  CONVERT(varchar(10),                      dbo.TBL_PVT_REGISTRATION.DOB, 105) AS DOB, dbo.TBL_PVT_REGISTRATION.MOBILENO, dbo.tbl_Course.CourseName,dbo.TBL_PVT_REGISTRATION.PART, dbo.TBL_PVT_REGISTRATION.RELIGION, dbo.TBL_PVT_REGISTRATION.CATEGORY,                      dbo.TBL_PVT_REGISTRATION.PHYSICALLY, dbo.TBL_PVT_REGISTRATION.BPL, dbo.TBL_PVT_REGISTRATION.BLOOD_GROUP, dbo.TBL_PVT_REGISTRATION.MARITAL_STATUS,                      dbo.TBL_PVT_REGISTRATION.ADDRESS, dbo.TBL_PVT_REGISTRATION.PINCODE, dbo.TBL_PVT_REGISTRATION.RURAL,                      dbo.TBL_PVT_REGISTRATION.E_MAIL,  dbo.TBL_PVT_REGISTRATION.OCCUPATION, dbo.TBL_PVT_REGISTRATION.ADHARNUMBER, dbo.TBL_PVT_REGISTRATION.PERMANENT_REGISTRATION_NO,STUDY_MEDIUM, dbo.TBL_PVT_REGISTRATION.BANK_NAME,                      dbo.TBL_PVT_REGISTRATION.BANK_BRANCH, dbo.TBL_PVT_REGISTRATION.BANK_ACCOUNT, dbo.TBL_PVT_REGISTRATION.BANK_IFSC,                      dbo.TBL_PVT_REGISTRATION.GENDER ,CONVERT(varchar(10), dbo.TBL_PVT_REGISTRATION.REGISTRATION_DATE, 105) AS REGDATE                        FROM dbo.TBL_PVT_REGISTRATION INNER JOIN                     dbo.tbl_Course ON dbo.TBL_PVT_REGISTRATION.COURSE = dbo.tbl_Course.CourseId                         WHERE (dbo.TBL_PVT_REGISTRATION.REGISTRATION_STATUS = 'C') " + str_where + @" ORDER BY dbo.TBL_PVT_REGISTRATION.PERCENTAGE DESC";


            DataTable dt_admission = SqlHelper.ExecuteDataTable(Connection.My_Connection(), CommandType.Text, str_query);
            gv_admission.DataSource = dt_admission;
            gv_admission.DataBind();
        }
        catch (Exception ee)
        {
            ScriptManager.RegisterClientScriptBlock(this, this.GetType(), "", "alert('Error in Search')", true);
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
            Response.AddHeader("content-disposition", "attachment;filename=MeritList.xls");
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