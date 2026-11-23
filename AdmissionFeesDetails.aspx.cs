using System;
using System.Collections.Generic;
using System.Data;
using System.Data.OleDb;
using System.Data.SqlClient;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

public partial class AdmissionFeesDetails : System.Web.UI.Page
{
    SqlParameter[] sp = null;
    UIHelper uiHelper = new UIHelper();
    sql_operations op = new sql_operations();
    SendMsg msg = new SendMsg();

    protected void Page_Load(object sender, EventArgs e)
    {
        if (!IsPostBack)
        {
            getAdmissionFeesDetails();
        }
    }

    protected void gv_fees_RowDataBound(object sender, GridViewRowEventArgs e)
    {
        if (e.Row.RowType == DataControlRowType.Footer)
        {
            e.Row.CssClass = "total-footer-row";
        }
    }

    protected void getAdmissionFeesDetails()
    {
        try
        {
            DataTable dt_data = SqlHelper.ExecuteDataTable(Connection.My_Connection(), CommandType.StoredProcedure, "SP_ADMISSION_FEES_DETAILS");
            gv_fees.DataSource = dt_data;
            gv_fees.DataBind();
        }
        catch(Exception ee)
        {
            ScriptManager.RegisterClientScriptBlock(this, this.GetType(), "", "alert('Error on Get Data " + ee.Message + "')", true);
        }
    }

    protected void btnimport_Click(object sender, EventArgs e)
    {
        try
        {
            string path = Server.MapPath("~/App_Data/") + fileuploadExcel.FileName;
            fileuploadExcel.SaveAs(path);
            string a = fileuploadExcel.PostedFile.FileName;

            OleDbConnection con_excel = new OleDbConnection("Provider=Microsoft.ACE.OLEDB.12.0;Data Source=" + path + ";Extended Properties=Excel 8.0");

            con_excel.Open();
            DataTable dtExcelSchema;
            dtExcelSchema = con_excel.GetOleDbSchemaTable(OleDbSchemaGuid.Tables, null);
            string SheetName = dtExcelSchema.Rows[0]["TABLE_NAME"].ToString();
            con_excel.Close();

            OleDbDataAdapter adpt = new OleDbDataAdapter("SELECT * FROM [" + SheetName + "]", con_excel);
            DataSet ds = new DataSet();
            adpt.Fill(ds, "tbl_temp");

            grid_record.DataSource = ds.Tables["tbl_temp"];
            grid_record.DataBind();
        }
        catch (Exception ee)
        {
            ScriptManager.RegisterClientScriptBlock(this, this.GetType(), "", "alert('Error while update " + ee.Message + "')", true);
        }

    }
    protected void btnsubmit_Click(object sender, EventArgs e)
    {
        try
        {
            int record = 0;
             
            if (grid_record.Rows.Count == 0)
            {
                ScriptManager.RegisterClientScriptBlock(this, this.GetType(), "", "alert('No Data Found to Submit. Please import Excel first.');", true);
                return;
            }
             
            foreach (GridViewRow row in grid_record.Rows)
            { 
                int ADMISSION_COURSE_ID = GetCellInt(row, 0);
                 
                if (ADMISSION_COURSE_ID == 0)
                    continue;
                 
                string query = @"
                UPDATE TBL_ADMISSION_FEES
                SET
                    TF=@TF, LAB=@LAB, AD=@AD, ST=@ST,
                    CS=@CS, CM=@CM, LIB=@LIB, PW=@PW, BS=@BS, DEV=@DEV,
                    ID=@ID, RC=@RC, MAG=@MAG, IE=@IE, ENROLL=@ENROLL, USPS=@USPS, OP=@OP,
                    INFRA=@INFRA, SU=@SU, SHS=@SHS, PD=@PD, SS=@SS,
                    MIGRATION=@MIGRATION, DCF=@DCF, FORWARDINGFEES=@FORWARDINGFEES,
                    PDF=@PDF, JBS=@JBS
                WHERE ADMISSION_COURSE_ID=@ADMISSION_COURSE_ID";
                 
                SqlParameter[] sp =
                {
                new SqlParameter("@TF", GetCellInt(row, 4)),
                new SqlParameter("@LAB", GetCellInt(row, 5)),
                new SqlParameter("@AD", GetCellInt(row, 6)),
                new SqlParameter("@ST", GetCellInt(row, 7)),

                new SqlParameter("@CS", GetCellInt(row, 8)),
                new SqlParameter("@CM", GetCellInt(row, 9)),
                new SqlParameter("@LIB", GetCellInt(row, 10)),
                new SqlParameter("@PW", GetCellInt(row, 11)),  
                new SqlParameter("@BS", GetCellInt(row, 12)),  
                new SqlParameter("@DEV", GetCellInt(row, 13)),

                new SqlParameter("@ID", GetCellInt(row, 14)),
                new SqlParameter("@RC", GetCellInt(row, 15)),
                new SqlParameter("@MAG", GetCellInt(row, 16)),
                new SqlParameter("@IE", GetCellInt(row, 17)),
                new SqlParameter("@ENROLL", GetCellInt(row, 18)),
                new SqlParameter("@USPS", GetCellInt(row, 19)),
                new SqlParameter("@OP", GetCellInt(row, 20)),

                new SqlParameter("@INFRA", GetCellInt(row, 21)),
                new SqlParameter("@SU", GetCellInt(row, 22)),
                new SqlParameter("@SHS", GetCellInt(row, 23)),
                new SqlParameter("@PD", GetCellInt(row, 24)),
                new SqlParameter("@SS", GetCellInt(row, 25)),

                new SqlParameter("@MIGRATION", GetCellInt(row, 26)),
                new SqlParameter("@DCF", GetCellInt(row, 27)),
                new SqlParameter("@FORWARDINGFEES", GetCellInt(row, 28)),
                new SqlParameter("@PDF", GetCellInt(row, 29)),        
                new SqlParameter("@JBS", GetCellInt(row, 30)),         

                new SqlParameter("@ADMISSION_COURSE_ID", ADMISSION_COURSE_ID)
            };
                 
                int result = SqlHelper.ExecuteNonQuery(
                    Connection.My_Connection(),
                    CommandType.Text,
                    query,
                    sp);

                if (result > 0)
                    record++;
            }
             
            ScriptManager.RegisterClientScriptBlock(this, this.GetType(), "",
                "alert('" + record + " Records Updated & Submitted Successfully');", true);
             
            grid_record.DataSource = null;
            grid_record.DataBind();

            getAdmissionFeesDetails();
        }
        catch (Exception ex)
        { 
            ScriptManager.RegisterClientScriptBlock(this, this.GetType(), "",
                "alert('Submission Error: " + ex.Message.Replace("'", "") + "');", true);
        }
    }

    // SAFE HELPER METHOD: GridView ke cells se data safely integer mein parse karne ke liye
    private int GetCellInt(GridViewRow row, int cellIndex)
    {
        try
        {
            if (row.Cells.Count > cellIndex && !string.IsNullOrEmpty(row.Cells[cellIndex].Text.Trim()))
            { 
                string cellValue = HttpUtility.HtmlDecode(row.Cells[cellIndex].Text).Trim();

                int value;
                if (int.TryParse(cellValue, out value))
                {
                    return value;
                }
            }
        }
        catch
        { 
            return 0;
        }
        return 0;
    }

    public override void VerifyRenderingInServerForm(Control control)
    {

    }
    protected void btn_download_Click(object sender, EventArgs e)
    {
        if (gv_fees.Rows.Count > 0)
        {
            Response.Clear();
            Response.Buffer = true;
            Response.AddHeader("content-disposition", "attachment;filename=FeesDetails.xls");
            Response.Charset = "";
            Response.ContentType = "application/vnd.ms-excel";
            using (StringWriter sw = new StringWriter())
            {
                HtmlTextWriter hw = new HtmlTextWriter(sw);

                //To Export all pages
                gv_fees.AllowPaging = false;
                //this.BindGrid();

                gv_fees.HeaderRow.BackColor = Color.White;
                foreach (TableCell cell in gv_fees.HeaderRow.Cells)
                {
                    cell.BackColor = gv_fees.HeaderStyle.BackColor;
                }
                foreach (GridViewRow row in gv_fees.Rows)
                {
                    row.BackColor = Color.White;
                    foreach (TableCell cell in row.Cells)
                    {
                        if (row.RowIndex % 2 == 0)
                        {
                            cell.BackColor = gv_fees.AlternatingRowStyle.BackColor;
                        }
                        else
                        {
                            cell.BackColor = gv_fees.RowStyle.BackColor;
                        }
                        cell.CssClass = "textmode";
                    }
                }

                gv_fees.RenderControl(hw);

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