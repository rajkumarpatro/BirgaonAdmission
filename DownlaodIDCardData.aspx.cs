using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.IO;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.IO.Compression;

public partial class DownlaodIDCardData : System.Web.UI.Page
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

            str_where += " AND R.FEES_PAID='YES'";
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
                R.BLOOD_GROUP,
                R.MOBILENO,
                R.ADDRESS,
                R.PERMANENT_REGISTRATION_NO,
                R.UNIVERSITY_APPLICATION_NO,
                CONVERT(VARCHAR(10),R.DOB,105) AS DOB,
                R.PART,
                R.PAYMENT_RECIEPT_NUMBER,
                R.PASSING_YEAR,R.PHOTOPATH,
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
                END AS CourseName,

                C.CourseShortname AS CourseShortname,

                CAST(R.REGISTRATION_YEAR AS VARCHAR(4))
                + '-'
                + RIGHT(CAST(R.REGISTRATION_YEAR + 1 AS VARCHAR(4)), 2) AS SESSION

            FROM dbo.TBL_REGISTRATION R
            INNER JOIN dbo.tbl_Course C ON R.COURSE = C.CourseId
            WHERE R.REGISTRATION_STATUS='C' " + str_where; // <-- यहाँ फ़िल्टर जोड़ा गया

            DataTable dt_admission = SqlHelper.ExecuteDataTable(Connection.My_Connection(), CommandType.Text, str_query);
            gv_id_card_details.DataSource = dt_admission;
            gv_id_card_details.DataBind();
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
        /* Verifies that the control is rendered */
    }

    protected void btn_print_Click(object sender, EventArgs e)
    {
        if (gv_id_card_details.Rows.Count > 0)
        {
            Response.Clear();
            Response.Buffer = true;
            Response.AddHeader("content-disposition", "attachment;filename=IDCardDetails.xls");
            Response.Charset = "";
            Response.ContentType = "application/vnd.ms-excel";
            using (StringWriter sw = new StringWriter())
            {
                HtmlTextWriter hw = new HtmlTextWriter(sw);

                //To Export all pages
                gv_id_card_details.AllowPaging = false;
                //this.BindGrid();

                gv_id_card_details.HeaderRow.BackColor = Color.White;
                foreach (TableCell cell in gv_id_card_details.HeaderRow.Cells)
                {
                    cell.BackColor = gv_id_card_details.HeaderStyle.BackColor;
                }
                foreach (GridViewRow row in gv_id_card_details.Rows)
                {
                    row.BackColor = Color.White;
                    foreach (TableCell cell in row.Cells)
                    {
                        if (row.RowIndex % 2 == 0)
                        {
                            cell.BackColor = gv_id_card_details.AlternatingRowStyle.BackColor;
                        }
                        else
                        {
                            cell.BackColor = gv_id_card_details.RowStyle.BackColor;
                        }
                        cell.CssClass = "textmode";
                    }
                }

                gv_id_card_details.RenderControl(hw);

                //style to format numbers to string
                string style = @"<style> .textmode { } </style>";
                Response.Write(style);
                Response.Output.Write(sw.ToString());
                Response.Flush();
                Response.End();
            }
        }
    }

    protected void btnDownloadPhoto_Click(object sender, EventArgs e)
    {
        try
        {
            var photoFullPaths = new List<string>();

            // Collect photo paths from GridView using a Label (safer than cell index)
            foreach (GridViewRow row in gv_id_card_details.Rows)
            {
                var lblPath = row.FindControl("lblPhotoPath") as Label;
                if (lblPath == null) continue;

                string photoPath = lblPath.Text.Trim();
                if (string.IsNullOrEmpty(photoPath)) continue;

                // Map virtual path to physical path
                string physPath = Server.MapPath(photoPath);
                if (File.Exists(physPath))
                {
                    photoFullPaths.Add(physPath);
                }
            }

            if (photoFullPaths.Count == 0)
            {
                ScriptManager.RegisterClientScriptBlock(this, this.GetType(), "nopics", "alert('No valid photos found to download.');", true);
                return;
            }

            // Create zip in memory (no server temp files)
            using (var zipStream = new MemoryStream())
            {
                using (var archive = new ZipArchive(zipStream, ZipArchiveMode.Create, true))
                {
                    foreach (var fullPath in photoFullPaths)
                    {
                        string fileName = Path.GetFileName(fullPath);

                        // Remove leading 'P' if filename starts with P (case-insensitive)
                        if (!string.IsNullOrEmpty(fileName) && fileName.StartsWith("P", StringComparison.OrdinalIgnoreCase))
                        {
                            fileName = fileName.Substring(1);  // Remove first character
                        }

                        string entryName = fileName;

                        // Create entry and copy file bytes into it
                        var entry = archive.CreateEntry(entryName, CompressionLevel.Optimal);
                        using (var entryStream = entry.Open())
                        using (var fileStream = File.OpenRead(fullPath))
                        {
                            fileStream.CopyTo(entryStream);
                        }
                    }
                }

                // Prepare response
                zipStream.Seek(0, SeekOrigin.Begin);

                string zipFileName = "StudentPhotos_" + DateTime.Now.ToString("yyyyMMdd") + ".zip";

                Response.Clear();
                Response.BufferOutput = true;
                Response.ContentType = "application/zip";
                Response.AddHeader("Content-Disposition", "attachment; filename=" + zipFileName);
                Response.AddHeader("Content-Length", zipStream.Length.ToString());

                // Write to response
                zipStream.CopyTo(Response.OutputStream);
                Response.Flush();

                // End the response (use CompleteRequest when possible)
                HttpContext.Current.ApplicationInstance.CompleteRequest();
                // If you prefer Response.End (can throw ThreadAbortException), uncomment:
                // Response.End();
            }
        }
        catch (Exception ex)
        {
            string msg = ex.Message.Replace("'", "\\'").Replace("\r", "").Replace("\n", " ");
            ScriptManager.RegisterClientScriptBlock(this, this.GetType(), "zipErr", "alert('Error while preparing ZIP: " + msg + "');", true);
        }
    }

}