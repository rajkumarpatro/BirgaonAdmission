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


public partial class DownlaodTC : System.Web.UI.Page
{
    SqlParameter[] sp = null;
    SqlParameter[] sp1 = null;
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
            GetYear();
        }
    }



    protected void btn_submit_Click(object sender, EventArgs e)
    {
        SearchList();
    }

    protected void SearchList()
    {
        try
        {
            string str_where = "";

            if (ddl_admissionclass.SelectedValue != "0")
            {
                str_where += " AND R.COURSE = " + ddl_admissionclass.SelectedValue;
            }

            if (ddl_part.SelectedValue != "0")
            {
                str_where += " AND R.PART = " + ddl_part.SelectedValue;
            }

            if (ddl_session.SelectedValue != "0")
            {
                str_where += " AND R.REGISTRATION_YEAR = " + ddl_session.SelectedValue;
            }

            if (!string.IsNullOrWhiteSpace(txt_searchname.Text))
            {
                // डुप्लिकेट कंडीशन हटा दी गई है और SQL Injection से बचने के लिए Replace किया गया है
                str_where += " AND R.STUDENT_NAME LIKE '%" + txt_searchname.Text.Trim().Replace("'", "''") + "%'";
            }

            // SQL Query में आखिरी में str_where को जोड़ा गया है
            string str_query = @"
        SELECT
            ROW_NUMBER() OVER (ORDER BY R.PERCENTAGE DESC) AS SN,
            R.REGISTRATION_ID,
            R.ABC_ID,
            R.BOARD12TH,
            R.STUDENT_NAME,
            R.CATEGORY,
            R.FATHERNAME,
            R.MOTHERNAME,
            R.ADDRESS,
            R.PERMANENT_REGISTRATION_NO,
            R.UNIVERSITY_APPLICATION_NO,
            CONVERT(VARCHAR(10),R.DOB,105) AS DOB,
            R.PART,
            R.PAYMENT_RECIEPT_NUMBER,
            R.PASSING_YEAR,
            CONVERT(VARCHAR(10),R.REGISTRATION_DATE,105) AS REGDATE,
            C.CourseName + ' ' +
            CASE R.PART
                WHEN 1 THEN '1st Sem'
                WHEN 2 THEN '2nd Sem'
                WHEN 3 THEN '3rd Sem'
                WHEN 4 THEN '4th Sem'
                WHEN 5 THEN '5th Sem'
                WHEN 6 THEN '6th Sem'
                WHEN 7 THEN '7th Sem'
                ELSE CAST(R.PART AS VARCHAR(5)) + 'th Sem'
            END + ' ' +
            CAST(R.REGISTRATION_YEAR AS VARCHAR(4))
            + '-'
            + RIGHT(CAST(R.REGISTRATION_YEAR+1 AS VARCHAR(4)),2) AS CourseName
        FROM dbo.TBL_REGISTRATION R
        INNER JOIN dbo.tbl_Course C ON R.COURSE=C.CourseId
        WHERE R.REGISTRATION_STATUS='C' " + str_where; // <-- यहाँ फ़िल्टर जोड़ा गया

            DataTable dt_admission = SqlHelper.ExecuteDataTable(Connection.My_Connection(), CommandType.Text, str_query);
            gv_tc.DataSource = dt_admission;
            gv_tc.DataBind();
        }
        catch (Exception ee)
        {
            ScriptManager.RegisterClientScriptBlock(this, this.GetType(), "error", "alert('Error in Search');", true);
        }
    }
    protected void ddl_admissionclass_SelectedIndexChanged(object sender, EventArgs e)
    {
        uiHelper.setEnabledAdmissionPart(ddl_part, ddl_admissionclass.SelectedItem.Text.Trim(), false);
    }

    protected void gv_tc_RowDataBound(object sender, GridViewRowEventArgs e)
    {
        // जब भी ग्रिड में नया डेटा बाइंड होगा (चाहे पहली बार हो या सर्च बटन दबाने पर), यह सबको टिक कर देगा
        if (e.Row.RowType == DataControlRowType.DataRow)
        {
            CheckBox chk = (CheckBox)e.Row.FindControl("chkSelect");
            if (chk != null)
            {
                chk.Checked = true;
            }
        }

        // हेडर वाले 'Select All' चेकबॉक्स को भी टिक करने के लिए
        if (e.Row.RowType == DataControlRowType.Header)
        {
            CheckBox chkAll = (CheckBox)e.Row.FindControl("chkAll");
            if (chkAll != null)
            {
                chkAll.Checked = true;
            }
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

    protected void btn_print_Click(object sender, EventArgs e)
    {
        List<string> ids = new List<string>();

        foreach (GridViewRow row in gv_tc.Rows)
        {
            CheckBox chk = (CheckBox)row.FindControl("chkSelect");

            if (chk != null && chk.Checked)
            {
                ids.Add(gv_tc.DataKeys[row.RowIndex].Values["REGISTRATION_ID"].ToString());
            }
        }

        if (ids.Count == 0)
        {
            ScriptManager.RegisterStartupScript(this, GetType(),
                "msg", "alert('Please select at least one student.');", true);
            return;
        }

        string regIds = string.Join(",", ids);
        string url = "PrintTc.aspx?ids=" + Server.UrlEncode(regIds);
        ScriptManager.RegisterStartupScript(this, GetType(), "OpenPrint", "window.open('" + url + "','_blank');", true);
    }

}