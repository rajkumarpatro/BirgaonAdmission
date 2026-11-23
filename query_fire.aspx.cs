using System;
using System.Collections;
using System.Configuration;
using System.Data;
using System.Linq;
using System.Web;
using System.Web.Security;
using System.Web.UI;
using System.Web.UI.HtmlControls;
using System.Web.UI.WebControls;
using System.Web.UI.WebControls.WebParts;
using System.Xml.Linq;
using System.Data.SqlClient;
using System.IO;
using System.Drawing;

public partial class query_fire : System.Web.UI.Page
{
    SqlConnection conn = new SqlConnection(ConfigurationManager.AppSettings["connect"]);

    protected void Page_Load(object sender, EventArgs e)
    {

    }
    protected void Button1_Click(object sender, EventArgs e)
    {
        try
        {
            SqlDataAdapter adpt_get = new SqlDataAdapter(txt_query.Text, conn);
            DataSet ds_get = new DataSet();
            adpt_get.Fill(ds_get, "tbl_get");

            gv_admission.DataSource = ds_get.Tables["tbl_get"];
            gv_admission.DataBind();

            lbl_count.Text = ds_get.Tables["tbl_get"].Rows.Count.ToString();

            lbl_info.Text = "Success";
        }
        catch (Exception ee)
        {
            lbl_info.Text = "Problem <br>" + ee.Message;
        }
    }

    public override void VerifyRenderingInServerForm(Control control)
    {
        /* Verifies that the control is rendered */
    }

    protected void Button2_Click(object sender, EventArgs e)
    {
        try
        {
            SqlDataAdapter adpt_get = new SqlDataAdapter(txt_query.Text, conn);
            DataSet ds_get = new DataSet();
            adpt_get.Fill(ds_get, "tbl_get");

            
            lbl_info.Text = "Success action";
        }
        catch (Exception ee)
        {
            lbl_info.Text = "Problem <br>" + ee.Message;
        }
    }



    protected void btn_export_Click(object sender, EventArgs e)
    {
        Response.Clear();
        Response.Buffer = true;
        Response.AddHeader("content-disposition", "attachment;filename=GridViewExport.xls");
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
