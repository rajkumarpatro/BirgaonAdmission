using System;
using System.Data;
using System.Data.SqlClient;
using System.IO;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

public partial class DateWiseFeesDetails : System.Web.UI.Page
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
            string feesdate = Request.QueryString["dt"].ToString();
            sp = new SqlParameter[1];
            sp[0] = new SqlParameter("@FEES_DATE", SqlDbType.VarChar, 10);
            sp[0].Value = Server.HtmlEncode(feesdate);

            DataTable dt_data = SqlHelper.ExecuteDataTable(Connection.My_Connection(), CommandType.StoredProcedure, "DATE_WISE_FEES_DETAILS", sp);
            grid_product.DataSource = dt_data;
            grid_product.DataBind();

            if (dt_data.Rows.Count > 0)
            {
                grid_product.FooterRow.Cells[10].Text = dt_data.Compute("SUM(TF)", "").ToString();
                grid_product.FooterRow.Cells[11].Text = dt_data.Compute("SUM(LAB)", "").ToString();
                grid_product.FooterRow.Cells[12].Text = dt_data.Compute("SUM(AD)", "").ToString();
                grid_product.FooterRow.Cells[13].Text = dt_data.Compute("SUM(ST)", "").ToString();
                grid_product.FooterRow.Cells[14].Text = dt_data.Compute("SUM(GOVT)", "").ToString();

                grid_product.FooterRow.Cells[15].Text = dt_data.Compute("SUM(CS)", "").ToString();
                grid_product.FooterRow.Cells[16].Text = dt_data.Compute("SUM(CM)", "").ToString();
                grid_product.FooterRow.Cells[17].Text = dt_data.Compute("SUM(LIB)", "").ToString();
                grid_product.FooterRow.Cells[18].Text = dt_data.Compute("SUM(PW)", "").ToString();
                grid_product.FooterRow.Cells[19].Text = dt_data.Compute("SUM(BS)", "").ToString();
                grid_product.FooterRow.Cells[20].Text = dt_data.Compute("SUM(DEV)", "").ToString();
                grid_product.FooterRow.Cells[21].Text = dt_data.Compute("SUM(ID)", "").ToString();
                grid_product.FooterRow.Cells[22].Text = dt_data.Compute("SUM(RC)", "").ToString();
                grid_product.FooterRow.Cells[23].Text = dt_data.Compute("SUM(MAG)", "").ToString();
                grid_product.FooterRow.Cells[24].Text = dt_data.Compute("SUM(IE)", "").ToString();
                grid_product.FooterRow.Cells[25].Text = dt_data.Compute("SUM(ENROLL)", "").ToString();
                grid_product.FooterRow.Cells[26].Text = dt_data.Compute("SUM(USPS)", "").ToString();
                grid_product.FooterRow.Cells[27].Text = dt_data.Compute("SUM(OP)", "").ToString();
                grid_product.FooterRow.Cells[28].Text = dt_data.Compute("SUM(TOTAL_PD)", "").ToString();

                grid_product.FooterRow.Cells[29].Text = dt_data.Compute("SUM(INFRA)", "").ToString();
                grid_product.FooterRow.Cells[30].Text = dt_data.Compute("SUM(SU)", "").ToString();
                grid_product.FooterRow.Cells[31].Text = dt_data.Compute("SUM(SHS)", "").ToString();
                grid_product.FooterRow.Cells[32].Text = dt_data.Compute("SUM(PD)", "").ToString();
                grid_product.FooterRow.Cells[33].Text = dt_data.Compute("SUM(SS)", "").ToString();
                grid_product.FooterRow.Cells[34].Text = dt_data.Compute("SUM(TOTAL_AF)", "").ToString();

                grid_product.FooterRow.Cells[35].Text = dt_data.Compute("SUM(TOTAL_NON_GOVT)", "").ToString();

                grid_product.FooterRow.Cells[36].Text = dt_data.Compute("SUM(MIGRATION)", "").ToString();
                grid_product.FooterRow.Cells[37].Text = dt_data.Compute("SUM(DCF)", "").ToString();
                grid_product.FooterRow.Cells[38].Text = dt_data.Compute("SUM(FORWARDINGFEES)", "").ToString();
                grid_product.FooterRow.Cells[39].Text = dt_data.Compute("SUM(PDF)", "").ToString();
                grid_product.FooterRow.Cells[40].Text = dt_data.Compute("SUM(JBS)", "").ToString();

                grid_product.FooterRow.Cells[41].Text = dt_data.Compute("SUM(TOTAL)", "").ToString();

                //grid_product.Columns[37].Visible = false;

                int TF, LAB, AD, ST;
                TF = Convert.ToInt32(dt_data.Compute("Sum(TF)", "").ToString());
                LAB = Convert.ToInt32(dt_data.Compute("Sum(LAB)", "").ToString());
                AD = Convert.ToInt32(dt_data.Compute("Sum(AD)", "").ToString());
                ST = Convert.ToInt32(dt_data.Compute("Sum(ST)", "").ToString());
                lblGovt.Text = (TF + LAB + AD + ST).ToString();

                int CS, CM, LIB, PW, BS, DEV, ID, RC, MAG, IE, ENROLL, USPS, OP;
                CS = Convert.ToInt32(dt_data.Compute("Sum(CS)", "").ToString());
                CM = Convert.ToInt32(dt_data.Compute("Sum(CM)", "").ToString());
                LIB = Convert.ToInt32(dt_data.Compute("Sum(LIB)", "").ToString());
                DEV = Convert.ToInt32(dt_data.Compute("Sum(DEV)", "").ToString());
                PW = Convert.ToInt32(dt_data.Compute("Sum(PW)", "").ToString());
                BS = Convert.ToInt32(dt_data.Compute("Sum(BS)", "").ToString());
                ID = Convert.ToInt32(dt_data.Compute("Sum(ID)", "").ToString());
                RC = Convert.ToInt32(dt_data.Compute("Sum(RC)", "").ToString());
                MAG = Convert.ToInt32(dt_data.Compute("Sum(MAG)", "").ToString());
                IE = Convert.ToInt32(dt_data.Compute("Sum(IE)", "").ToString());
                ENROLL = Convert.ToInt32(dt_data.Compute("Sum(ENROLL)", "").ToString());
                USPS = Convert.ToInt32(dt_data.Compute("Sum(USPS)", "").ToString());
                OP = Convert.ToInt32(dt_data.Compute("Sum(OP)", "").ToString());
                
                lblPd.Text = (CS + CM + LIB + PW +BS + DEV + ID + RC + MAG + IE + ENROLL + USPS +OP).ToString();


                int INFRA, SU, SHS, PD, SS;
                INFRA = Convert.ToInt32(dt_data.Compute("Sum(INFRA)", "").ToString());
                SU = Convert.ToInt32(dt_data.Compute("Sum(SU)", "").ToString());
                SHS = Convert.ToInt32(dt_data.Compute("Sum(SHS)", "").ToString());
                PD = Convert.ToInt32(dt_data.Compute("Sum(PD)", "").ToString());
                SS = Convert.ToInt32(dt_data.Compute("Sum(SS)", "").ToString());
                lblAf.Text = (INFRA + SU + SHS + PD + SS).ToString();                


                lblUniversity.Text = (CS + CM + LIB + PW + BS + DEV + ID + RC + MAG + IE + ENROLL + USPS + OP + INFRA + SU + SHS + PD + SS).ToString();

                lblTotal.Text = dt_data.Compute("Sum(TOTAL)", "").ToString();
                lblJanbhagidari.Text = dt_data.Compute("Sum(JBS)", "").ToString();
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

        // ==== यहाँ Header टेक्स्ट ऐड करें ====
        string headerText = @"
            <div style='text-align:center; font-family:Arial; font-size:14pt; font-weight:bold;'>
                Shaheed Nandkumar Patel Shaskiya Mahavidyalaya Birgaon, <br/>District : Raipur Chhattisgarh 492003<br/>
                <span style='font-size:12pt;'>Fee Collection Details Date: " + Request.QueryString["dt"].ToString() + @"</span><br/>
                Fund : Non-Govt. (P.D.)
            </div>
            <br/>
            ";

        // Header को पहले लिखें
        htmltextwrtter.Write(headerText);

        grid_product.GridLines = GridLines.Both;
        grid_product.HeaderStyle.Font.Bold = true;
        grid_product.RenderControl(htmltextwrtter);
        Response.Write(strwritter.ToString());
        Response.End();
    }

    protected void btn_nongovtpd_Click(object sender, EventArgs e)
    {
        string feesdate = Request.QueryString["dt"].ToString();
        Response.Redirect("NonGovtPD.aspx?dt=" + feesdate);
    }

    protected void btn_nongovt_Click(object sender, EventArgs e)
    {
        string feesdate = Request.QueryString["dt"].ToString();
        Response.Redirect("NonGovt.aspx?dt=" + feesdate);
    }

    protected void btn_govt_on_Click(object sender, EventArgs e)
    {
        string feesdate = Request.QueryString["dt"].ToString();
        Response.Redirect("Govt.aspx?dt=" + feesdate);
    }

    protected void btn_jbs_on_Click(object sender, EventArgs e)
    {
        string feesdate = Request.QueryString["dt"].ToString();
        Response.Redirect("JBS.aspx?dt=" + feesdate);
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