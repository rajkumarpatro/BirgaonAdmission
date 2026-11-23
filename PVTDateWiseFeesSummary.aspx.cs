using System;
using System.Data;
using System.Data.SqlClient;
using System.IO;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

public partial class PVTDateWiseFeesSummary : System.Web.UI.Page
{
    SqlParameter[] sp = null;

    protected void Page_Load(object sender, EventArgs e)
    {
        if (!IsPostBack)
        {
            GetYear();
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
    protected void grid_product_RowDataBound(object sender, GridViewRowEventArgs e)
    {
        if (e.Row.RowType == DataControlRowType.Footer)
        {
            e.Row.CssClass = "total-footer-row";
        }
    }

    protected void GetData()
    {
        try
        {

            sp = new SqlParameter[1];

            sp[0] = new SqlParameter("@REGISTRATION_YEAR", SqlDbType.Int);
            sp[0].Value = Convert.ToInt32(ddl_year.SelectedValue);

            DataTable dt_data = SqlHelper.ExecuteDataTable(Connection.My_Connection(), CommandType.StoredProcedure, "DATE_WISE_PVT_FEES_SUMMARY", sp);
            grid_product.DataSource = dt_data;
            grid_product.DataBind();

            if (dt_data.Rows.Count > 0)
            {
                grid_product.FooterRow.Cells[2].Text = dt_data.Compute("Sum(STUDENT)", "").ToString();
                grid_product.FooterRow.Cells[4].Text = dt_data.Compute("SUM(PDF)", "").ToString();
                grid_product.FooterRow.Cells[5].Text = dt_data.Compute("SUM(IE)", "").ToString();                      
                grid_product.FooterRow.Cells[6].Text = dt_data.Compute("SUM(TOTAL_PD)", "").ToString();
                grid_product.FooterRow.Cells[7].Text = dt_data.Compute("SUM(JBS)", "").ToString();
                grid_product.FooterRow.Cells[8].Text = dt_data.Compute("SUM(TOTAL)", "").ToString();
                grid_product.FooterRow.Cells[9].Text = dt_data.Compute("SUM(PAID_AMT)", "").ToString();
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
        string FileName = "DateWiseFeesSummary-" + DateTime.Now.ToString("dd-MM-yyyy") + ".xls";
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