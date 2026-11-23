using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.IO;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

public partial class ExamPrivateDateWiseFeesDetails : System.Web.UI.Page
{
    SqlParameter[] sp = null;

    protected void Page_Load(object sender, EventArgs e)
    {
        if (!IsPostBack)
        {
            if (Request.QueryString["dt"] != null)
            {
                GetData();
            }
            else
            {
                Response.Redirect("dashboard.aspx");
            }
        }
    }

    protected void GetData()
    {
        try
        {
            string feesdate = Request.QueryString["dt"].ToString();
            sp = new SqlParameter[1];
            sp[0] = new SqlParameter("@FEES_DATE", SqlDbType.VarChar, 10);
            sp[0].Value = Server.HtmlEncode(feesdate);

            DataTable dt_data = SqlHelper.ExecuteDataTable(Connection.My_Connection(), CommandType.StoredProcedure, "PRIVATE_EXAM_DATE_WISE_FEES_DETAILS", sp);
            grid_product.DataSource = dt_data;
            grid_product.DataBind();

            if (dt_data.Rows.Count > 0)
            {
                grid_product.FooterRow.Cells[10].Text = dt_data.Compute("Sum(JBS_CYL)", "").ToString();
                grid_product.FooterRow.Cells[11].Text = dt_data.Compute("Sum(PRACTICAL_FEES)", "").ToString(); 

                grid_product.FooterRow.Cells[12].Text = dt_data.Compute("Sum(TOTAL_FEES)", "").ToString();

                //grid_product.Columns[37].Visible = false;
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
        string FileName = "PrivateExamineeDateWiseFeesDetails-" + Request.QueryString["dt"].ToString() + ".xls";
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