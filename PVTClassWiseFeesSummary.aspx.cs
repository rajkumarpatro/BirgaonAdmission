using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.IO;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

public partial class PVTClassWiseFeesSummary : System.Web.UI.Page
{
    SqlParameter[] sp = null;
    protected void Page_Load(object sender, EventArgs e)
    {
        if (!IsPostBack)
        {
            GetYear();
        }
    }

    protected void grid_product_RowDataBound(object sender, GridViewRowEventArgs e)
    {
        if (e.Row.RowType == DataControlRowType.Footer)
        {
            e.Row.CssClass = "total-footer-row";
        }
    }
    protected void GetYear()
    {
        try
        {
            string str_query = "SELECT [YEAR_ID],[YEAR_VALUE],[YEAR_ENABLE] FROM [dbo].[TBL_YEAR] order by YEAR_ID DESC";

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
    protected void btnsearch_Click(object sender, EventArgs e)
    {
        GetData();
    }
    protected void GetData()
    {
        try
        {
            sp = new SqlParameter[1];

            sp[0] = new SqlParameter("@REGISTRATION_YEAR", SqlDbType.Int);
            sp[0].Value = Convert.ToInt32(ddl_year.SelectedValue);

            DataTable dt_data = SqlHelper.ExecuteDataTable(Connection.My_Connection(), CommandType.StoredProcedure, "PRIVATE_CLASS_WISE_FEES_SUMMARY", sp);
            grid_product.DataSource = dt_data;
            grid_product.DataBind();

            if (dt_data.Rows.Count > 0)
            {
                grid_product.FooterRow.Cells[0].Text = "TOTAL";
                grid_product.FooterRow.Cells[1].Text = "";
                grid_product.FooterRow.Cells[2].Text = dt_data.Compute("SUM(STUDENT)", "").ToString();

                grid_product.FooterRow.Cells[3].Text = dt_data.Compute("SUM(TF)", "").ToString();
                grid_product.FooterRow.Cells[4].Text = dt_data.Compute("SUM(LAB)", "").ToString();
                grid_product.FooterRow.Cells[5].Text = dt_data.Compute("SUM(AD)", "").ToString();
                grid_product.FooterRow.Cells[6].Text = dt_data.Compute("SUM(ST)", "").ToString();
                grid_product.FooterRow.Cells[7].Text = dt_data.Compute("SUM(GOVT)", "").ToString();

                grid_product.FooterRow.Cells[8].Text = dt_data.Compute("SUM(CS)", "").ToString();
                grid_product.FooterRow.Cells[9].Text = dt_data.Compute("SUM(CM)", "").ToString();
                grid_product.FooterRow.Cells[10].Text = dt_data.Compute("SUM(LIB)", "").ToString();
                grid_product.FooterRow.Cells[11].Text = dt_data.Compute("SUM(PW)", "").ToString();
                grid_product.FooterRow.Cells[12].Text = dt_data.Compute("SUM(BS)", "").ToString();
                grid_product.FooterRow.Cells[13].Text = dt_data.Compute("SUM(DEV)", "").ToString();
                grid_product.FooterRow.Cells[14].Text = dt_data.Compute("SUM(ID)", "").ToString();
                grid_product.FooterRow.Cells[15].Text = dt_data.Compute("SUM(RC)", "").ToString();
                grid_product.FooterRow.Cells[16].Text = dt_data.Compute("SUM(MAG)", "").ToString();
                grid_product.FooterRow.Cells[17].Text = dt_data.Compute("SUM(IE)", "").ToString();
                grid_product.FooterRow.Cells[18].Text = dt_data.Compute("SUM(ENROLL)", "").ToString();
                grid_product.FooterRow.Cells[19].Text = dt_data.Compute("SUM(USPS)", "").ToString();
                grid_product.FooterRow.Cells[20].Text = dt_data.Compute("SUM(OP)", "").ToString();
                grid_product.FooterRow.Cells[21].Text = dt_data.Compute("SUM(TOTAL_PD)", "").ToString();

                grid_product.FooterRow.Cells[22].Text = dt_data.Compute("SUM(INFRA)", "").ToString();
                grid_product.FooterRow.Cells[23].Text = dt_data.Compute("SUM(SU)", "").ToString();
                grid_product.FooterRow.Cells[24].Text = dt_data.Compute("SUM(SHS)", "").ToString();
                grid_product.FooterRow.Cells[25].Text = dt_data.Compute("SUM(PD)", "").ToString();
                grid_product.FooterRow.Cells[26].Text = dt_data.Compute("SUM(SS)", "").ToString();
                grid_product.FooterRow.Cells[27].Text = dt_data.Compute("SUM(TOTAL_AF)", "").ToString();

                grid_product.FooterRow.Cells[28].Text = dt_data.Compute("SUM(TOTAL_NON_GOVT)", "").ToString();

                grid_product.FooterRow.Cells[29].Text = dt_data.Compute("SUM(MIGRATION)", "").ToString();
                grid_product.FooterRow.Cells[30].Text = dt_data.Compute("SUM(DCF)", "").ToString();
                grid_product.FooterRow.Cells[31].Text = dt_data.Compute("SUM(FORWARDINGFEES)", "").ToString();
                grid_product.FooterRow.Cells[32].Text = dt_data.Compute("SUM(PDF)", "").ToString();
                grid_product.FooterRow.Cells[33].Text = dt_data.Compute("SUM(JBS)", "").ToString();

                grid_product.FooterRow.Cells[34].Text = dt_data.Compute("SUM(TOTAL)", "").ToString();
            }
        }
        catch (Exception ee)
        {
            ScriptManager.RegisterClientScriptBlock(this, this.GetType(), "", "alert('Error in Load " + ee.Message + "')", true);
        }
    }

    public override void VerifyRenderingInServerForm(Control control)
    {
        //required to avoid the runtime error "  
        //Control 'GridView1' of type 'GridView' must be placed inside a form tag with runat=server."  
    } 

    protected void btn_download_Click(object sender, EventArgs e)
    {
        Response.Clear();
        Response.Buffer = true;
        Response.ClearContent();
        Response.ClearHeaders();
        Response.Charset = "";
        string FileName = "ClassWiseFeesSummary-" + DateTime.Now.ToString("dd-MM-yyyy") + ".xls";
        StringWriter strwritter = new StringWriter();
        HtmlTextWriter htmltextwrtter = new HtmlTextWriter(strwritter);
        Response.Cache.SetCacheability(HttpCacheability.NoCache);
        Response.ContentType = "application/vnd.ms-excel";
        Response.AddHeader("Content-Disposition", "attachment;filename=" + FileName);
        grid_product.GridLines = GridLines.Both;
        grid_product.HeaderStyle.Font.Bold = true;
        grid_product.RenderControl(htmltextwrtter);
        Response.Write(strwritter.ToString());
        Response.End();  
    }
}