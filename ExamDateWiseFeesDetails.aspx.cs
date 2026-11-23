using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.IO;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

public partial class ExamDateWiseFeesDetails : System.Web.UI.Page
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

            DataTable dt_data = SqlHelper.ExecuteDataTable(Connection.My_Connection(), CommandType.StoredProcedure, "EXAMDATE_WISE_FEES_DETAILS", sp);
            grid_product.DataSource = dt_data;
            grid_product.DataBind();

            if (dt_data.Rows.Count > 0)
            {


                grid_product.FooterRow.Cells[7].Text = dt_data.Compute("Sum(TOTAL_FEES)", "").ToString();

                //grid_product.Columns[37].Visible = false;
            }


        }
        catch (Exception ee)
        {
            ScriptManager.RegisterClientScriptBlock(this, this.GetType(), "", "alert('Error in Load " + ee.Message + "')", true);
        }
    }

    protected void btn_all_Click(object sender, EventArgs e)
    {
        int columncount = grid_product.Columns.Count;
        for (int i = 0; i < columncount; i++)
        {
            grid_product.Columns[i].Visible = true;
        }

        grid_product.Columns[37].Visible = false;
    }
    protected void btn_govt_Click(object sender, EventArgs e)
    {
        int columncount = grid_product.Columns.Count;
        for (int i = 0; i < columncount; i++)
        {
            grid_product.Columns[i].Visible = true;
        }
        grid_product.Columns[5].Visible = false;
        grid_product.Columns[6].Visible = false;

        
        for (int i = 14; i < columncount; i++)
        {
            grid_product.Columns[i].Visible = false;
        }
    }

    protected void btn_ngovt_Click(object sender, EventArgs e)
    {
        int columncount = grid_product.Columns.Count;
        for (int i = 0; i < columncount; i++)
        {
            grid_product.Columns[i].Visible = true;
        }

        grid_product.Columns[4].Visible = false;
        grid_product.Columns[6].Visible = false;

        grid_product.Columns[9].Visible = false;
        grid_product.Columns[10].Visible = false;
        grid_product.Columns[11].Visible = false;
        grid_product.Columns[12].Visible = false;
        grid_product.Columns[13].Visible = false;

        for (int i = 32; i < columncount; i++)
        {
            grid_product.Columns[i].Visible = false;
        }


    }

    protected void btn_jbs_Click(object sender, EventArgs e)
    {
        int columncount = grid_product.Columns.Count;
        for (int i = 0; i < columncount; i++)
        {
            grid_product.Columns[i].Visible = true;
        }

        grid_product.Columns[4].Visible = false;
        grid_product.Columns[5].Visible = false;

        grid_product.Columns[9].Visible = false;
        grid_product.Columns[10].Visible = false;
        grid_product.Columns[11].Visible = false;
        grid_product.Columns[12].Visible = false;
        grid_product.Columns[13].Visible = false;

        for (int i = 14; i < columncount-7; i++)
        {
            grid_product.Columns[i].Visible = false;
        }

        grid_product.Columns[columncount-1].Visible = false;

        grid_product.Columns[37].Visible = true;
        grid_product.Columns[33].Visible = false;
        grid_product.Columns[34].Visible = false;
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
        string FileName = "DateWiseFeesDetails-" + Request.QueryString["dt"].ToString() + ".xls";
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

    

    protected void lnk_delete_Click1(object sender, EventArgs e)
    {
        try
        {
            LinkButton lnkdelete = sender as LinkButton;
            GridViewRow gvrow = (GridViewRow)lnkdelete.NamingContainer;

            SqlParameter[] sp = new SqlParameter[1];

            sp[0] = new SqlParameter("@REGISTRATION_ID", SqlDbType.Int);
            sp[0].Value = Convert.ToInt32(grid_product.DataKeys[gvrow.RowIndex].Values["REGISTRATION_ID"].ToString()); ;

            SqlHelper.ExecuteNonQuery(Connection.My_Connection(), CommandType.Text, "DELETE FROM TBL_ADMISSION WHERE REGISTRATION_ID=@REGISTRATION_ID",sp);

            ScriptManager.RegisterClientScriptBlock(this, this.GetType(), "", "alert('Data Deleted Successfully')", true);

            GetData();
        }
        catch (Exception ee)
        {
            ScriptManager.RegisterClientScriptBlock(this, this.GetType(), "", "alert('Error While Deleting Data " + ee.Message + "')", true);
        }
    }
}