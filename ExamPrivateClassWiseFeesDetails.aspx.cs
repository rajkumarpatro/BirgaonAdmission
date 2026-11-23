using System;
using System.Data;
using System.Data.SqlClient;
using System.IO;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

public partial class ExamPrivateClassWiseFeesDetails : System.Web.UI.Page
{
    SqlParameter[] sp = null;

    protected void Page_Load(object sender, EventArgs e)
    {
        if (!IsPostBack)
        {
            if (Request.QueryString["cl"] != null)
            {
                lbl_class.Text = Request.QueryString["cl"].ToString() + " year-" + Request.QueryString["year"].ToString() + " Part-" + Request.QueryString["part"].ToString();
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
            string cls = Request.QueryString["cl"].ToString();
            int clsyear = Convert.ToInt32(Request.QueryString["year"].ToString());

            int clsPart = Convert.ToInt32(Request.QueryString["part"].ToString());

            sp = new SqlParameter[3];
            sp[0] = new SqlParameter("@EXAM_COURSE_ID", SqlDbType.Int);
            sp[0].Value = Convert.ToInt32(cls);

            sp[1] = new SqlParameter("@REGISTRATION_YEAR", SqlDbType.Int);
            sp[1].Value = clsyear;

            sp[2] = new SqlParameter("@part", SqlDbType.Int);
            sp[2].Value = Convert.ToInt32(clsPart);

            DataTable dt_data = SqlHelper.ExecuteDataTable(Connection.My_Connection(), CommandType.StoredProcedure, "PRIVATE_EXAM_CLASS_WISE_FEES_DETAILS", sp);
            grid_product.DataSource = dt_data;
            grid_product.DataBind();

            if (dt_data.Rows.Count > 0)
            {
                grid_product.FooterRow.Cells[8].Text = dt_data.Compute("Sum(JBS_CYL)", "").ToString();
                grid_product.FooterRow.Cells[9].Text = dt_data.Compute("Sum(PRACTICAL_FEES)", "").ToString();
                grid_product.FooterRow.Cells[10].Text = dt_data.Compute("Sum(TOTAL_FEES)", "").ToString();

                lbl_class.Text = dt_data.Rows[0]["COURSE_NAME"].ToString() + " Part-" + dt_data.Rows[0]["PART"].ToString();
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
        string FileName = "PrivateExamineeClassWiseFeesDetails-" + lbl_class.Text + ".xls";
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