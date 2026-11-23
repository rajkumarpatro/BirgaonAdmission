using Ionic.Zip;
using System;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.IO;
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
            ddl_admissionclass.Items.RemoveAt(0);
            ddl_admissionclass.Items.Insert(0, new ListItem("All", "0"));

            ddl_religion.Items.Insert(0, new ListItem("All", "0"));
            ddl_category.Items.Insert(0, new ListItem("All", "0"));
            ddl_ph.Items.Insert(0, new ListItem("All", "0"));

            ddl_part.Items.Insert(0, new ListItem("All", "0"));

            GetYear();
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
        try
        {

            string str_where = " and REGISTRATION_YEAR=" + ddl_year.SelectedValue + "";
            if (ddl_admissionclass.SelectedValue != "0")
            {
                str_where += " and dbo.TBL_REGISTRATION.COURSE=" + ddl_admissionclass.SelectedValue + "";
            }

            if (ddl_category.SelectedValue != "0")
            {
                str_where += " and dbo.TBL_REGISTRATION.CATEGORY=N'" + ddl_category.SelectedValue + "'";
            }

            if (ddl_part.SelectedValue != "0")
            {
                str_where += " and dbo.TBL_REGISTRATION.PART=" + ddl_part.SelectedValue;
            }

            if (ddl_ph.SelectedValue != "0")
            {
                str_where += " and dbo.TBL_REGISTRATION.PHYSICALLY=N'" + ddl_ph.SelectedValue + "'";
            }

            if (ddl_religion.SelectedValue != "0")
            {
                str_where += " and dbo.TBL_REGISTRATION.MINORITY=N'" + ddl_religion.SelectedValue + "'";
            }

            str_where += " AND FEES_PAID='YES'";

            string str_query = @"SELECT  R.REGISTRATION_ID,
                    R.UNIVERSITY_APPLICATION_NO,
                    R.PERMANENT_REGISTRATION_NO,R.ENROLLMENT_NUMBER,
                    F.COURSE_NAME,
                    F.COURSE_SHORT_NAME,
                    R.MOBILENO,
                    R.PASSWORD,
                    R.PART,
                    R.REGISTRATION_YEAR,
                    R.BOARD12TH,
                    R.STUDY_MEDIUM,
                    R.COLLEGE,
                    R.UNIVERSITY_NAME,
                    R.STUDENT_NAME,
                    CONVERT(VARCHAR(10), R.DOB, 105) AS DOB,
                    R.GENDER,
                    R.FATHERNAME,
                    R.MOTHERNAME,
                    R.OCCUPATION,
                    R.RELIGION,
                    R.MINORITY,
                    R.CATEGORY,
                    R.NATIONALITY,
                    R.PHYSICALLY,
                    R.BLOOD_GROUP,
                    R.MARITAL_STATUS,
                    R.PARENT_IN_GOVT_JOB,
                    R.BPL AS EWS,
                    R.BPL_NUMBER AS EWS_NUMBER,
                    R.SPORTS,
                    R.NSS,
                    R.REDRIBBON,
                    R.ADDRESS,
                    D.DIST_NAME,
                    R.PINCODE,
                    R.E_MAIL,
                    R.ALTERNATE_NO,
                    R.ADHARNUMBER,
                    R.LOCAL_ADDRESS AS ParentsMobile,
                    R.GAP,
                    R.BANK_NAME,
                    R.BANK_BRANCH,
                    R.BANK_ACCOUNT,
                    R.BANK_IFSC,
                    R.PHOTOPATH,
                    R.SIGNPATH,
                    R.ROLLNO,
                    CONVERT(VARCHAR(10), R.REGISTRATION_DATE, 105) AS REGISTRATION_DATE,
                    R.DOCUMENT_ACCEPT,
                    R.TRANSACTIONID,
                    R.FEES_PAID,
                    CONVERT(VARCHAR(10), R.FEES_DATE, 105) AS FEES_DATE,
                    R.PAID_AMT,
                    R.PASSING_EXAM,
                    R.PASSING_YEAR,
                    R.BOARD_UNIVERSITY,
                    R.SCHOOL_COLLEGE,
                    R.MARKS,
                    R.TOTALMARKS,
                    R.PERCENTAGE
                FROM 
                    TBL_REGISTRATION R
                    INNER JOIN TBL_DISTRICT D ON R.DIST_ID = D.DIST_ID
                    INNER JOIN TBL_ADMISSION_FEES F ON R.ADMISSION_COURSE_ID = F.ADMISSION_COURSE_ID 
                                                    AND R.COURSE = F.COURSE_ID
                WHERE 
                    R.REGISTRATION_STATUS = 'C' " + str_where + @" ORDER BY R.STUDENT_NAME, R.FATHERNAME";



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
    protected void btnDownloadPhotos_Click(object sender, EventArgs e)
    {
        if (ddl_admissionclass.SelectedValue != "0")
        {
            try
            {
                // Build the SQL query to get registration_id and photopath
                string str_where = " AND REGISTRATION_YEAR = " + ddl_year.SelectedValue;

                if (ddl_category.SelectedValue != "0")
                    str_where += " AND CATEGORY = N'" + ddl_category.SelectedValue + "'";

                if (ddl_ph.SelectedValue != "0")
                    str_where += " AND PHYSICALLY = N'" + ddl_ph.SelectedValue + "'";

                if (ddl_religion.SelectedValue != "0")
                    str_where += " AND MINORITY = N'" + ddl_religion.SelectedValue + "'";

                str_where += " AND FEES_PAID = 'YES' AND PHOTOPATH IS NOT NULL AND PHOTOPATH <> ''";

                string str_query = @"SELECT REGISTRATION_ID, PHOTOPATH 
                             FROM TBL_REGISTRATION 
                             WHERE REGISTRATION_STATUS = 'C' 
                             AND COURSE=" + ddl_admissionclass.SelectedValue + " AND PART = " + ddl_part.SelectedValue + str_where +
                                     " ORDER BY STUDENT_NAME, FATHERNAME";

                DataTable dt = SqlHelper.ExecuteDataTable(Connection.My_Connection(), CommandType.Text, str_query);

                if (dt.Rows.Count == 0)
                {
                    ScriptManager.RegisterClientScriptBlock(this, this.GetType(), "", "alert('No records found')", true);
                    return;
                }

                // Create the ZIP archive in memory
                using (MemoryStream zipStream = new MemoryStream())
                {
                    using (ZipFile zip = new ZipFile())
                    {
                        foreach (DataRow row in dt.Rows)
                        {
                            string photoPath = row["PHOTOPATH"].ToString();
                            string regId = row["REGISTRATION_ID"].ToString();

                            if (!string.IsNullOrWhiteSpace(photoPath))
                            {
                                string absolutePath = Server.MapPath(photoPath);
                                if (File.Exists(absolutePath))
                                {
                                    string fileName = Path.GetFileName(absolutePath);
                                    zip.AddFile(absolutePath).FileName = fileName;
                                }
                            }
                        }

                        zip.Save(zipStream);
                    }

                    // Return the ZIP file to the browser
                    Response.Clear();
                    Response.Buffer = true;
                    Response.ContentType = "application/zip";
                    Response.AddHeader("content-disposition", "attachment; filename="+ddl_admissionclass.SelectedItem.Text+"_" + DateTime.Now.ToString("yyyyMMddHHmmss") + ".zip");
                    Response.BinaryWrite(zipStream.ToArray());
                    Response.End();
                }
            }
            catch (Exception ex)
            {
                ScriptManager.RegisterClientScriptBlock(this, this.GetType(), "", "alert('Error occurred: " + ex.Message.Replace("'", "") + "')", true);
            }
        }
        else
        {
            ScriptManager.RegisterClientScriptBlock(this, this.GetType(), "", "alert('Select class then proceed')", true);
        }

    }

}