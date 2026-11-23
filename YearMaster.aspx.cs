using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

public partial class YearMaster : System.Web.UI.Page
{
    SqlParameter[] sp = null;

    protected void Page_Load(object sender, EventArgs e)
    {
        if (!IsPostBack)
        {
            ClearMyPage();
        }
    }

    protected void GetData()
    {
        try
        {
            string str_query = "SELECT [YEAR_ID],[YEAR_VALUE],[YEAR_ENABLE] FROM [dbo].[TBL_YEAR] order by YEAR_ID DESC";

            DataTable dt_data = SqlHelper.ExecuteDataTable(Connection.My_Connection(), CommandType.Text, str_query);
            grid_product.DataSource = dt_data;
            grid_product.DataBind();
        }
        catch (Exception ee)
        {
            
        }
    }

    protected void ClearMyPage()
    {
        ddl_enable.SelectedValue = "0";
        txt_year.Text = "";
        lbl_id.Text = "";
        GetData();
    }

    protected void btn_submit_Click(object sender, EventArgs e)
    {
        try
        {
            if (lbl_id.Text == "")
            {
                //Save Process

                string str_insert = "INSERT INTO [dbo].[TBL_YEAR] ([YEAR_ID] ,[YEAR_VALUE],[YEAR_ENABLE]) VALUES (@YEAR_ID ,@YEAR_VALUE,@YEAR_ENABLE)";
                sp = new SqlParameter[3];
                sp[0] = new SqlParameter("@YEAR_ID", SqlDbType.Int);
                sp[0].Value = Convert.ToInt32(SqlHelper.ExecuteScalar(Connection.My_Connection(),CommandType.Text,"SELECT (ISNULL(MAX(YEAR_ID),0)+1) AS ID FROM TBL_YEAR"));

                sp[1] = new SqlParameter("@YEAR_VALUE", SqlDbType.Int);
                sp[1].Value = Convert.ToInt32(txt_year.Text);

                sp[2] = new SqlParameter("@YEAR_ENABLE", SqlDbType.VarChar, 10);
                sp[2].Value = Server.HtmlEncode(ddl_enable.SelectedValue);

                SqlHelper.ExecuteNonQuery(Connection.My_Connection(), CommandType.Text, str_insert,sp);
                ClearMyPage();
                ScriptManager.RegisterClientScriptBlock(this, this.GetType(), "", "alert('Record Added Successfully')", true);
            }
            else
            {
                //Update Process

                string str_update = "UPDATE [dbo].[TBL_YEAR] SET [YEAR_VALUE] = @YEAR_VALUE,[YEAR_ENABLE]=@YEAR_ENABLE  WHERE [YEAR_ID] = @YEAR_ID";
                sp = new SqlParameter[3];

                sp[0] = new SqlParameter("@YEAR_VALUE", SqlDbType.Int);
                sp[0].Value = Convert.ToInt32(txt_year.Text);

                sp[1] = new SqlParameter("@YEAR_ENABLE", SqlDbType.VarChar, 10);
                sp[1].Value = Server.HtmlEncode(ddl_enable.SelectedValue);

                sp[2] = new SqlParameter("@YEAR_ID", SqlDbType.Int);
                sp[2].Value = Convert.ToInt32(lbl_id.Text);               

                SqlHelper.ExecuteNonQuery(Connection.My_Connection(), CommandType.Text, str_update,sp);
                ClearMyPage();
                ScriptManager.RegisterClientScriptBlock(this, this.GetType(), "", "alert('Record Update Successfully')", true);
            }
        }
        catch (Exception ee)
        {
            ScriptManager.RegisterClientScriptBlock(this, this.GetType(), "", "alert('Error in Save/Update "+ee.Message+"')", true);
        }
    }
    protected void imgbtn_edit_Click(object sender, ImageClickEventArgs e)
    {
        try
        {
            ImageButton btnedit = sender as ImageButton;
            GridViewRow gvrow = (GridViewRow)btnedit.NamingContainer;

            lbl_id.Text = grid_product.DataKeys[gvrow.RowIndex].Values["YEAR_ID"].ToString();
            txt_year.Text = gvrow.Cells[2].Text;
            ddl_enable.Text = gvrow.Cells[3].Text;
        }
        catch (Exception ee)
        {
            ScriptManager.RegisterClientScriptBlock(this, this.GetType(), "", "alert('Error in Edit " + ee.Message + "')", true);
        }
    }

    protected void imgbtn_delete_Click(object sender, ImageClickEventArgs e)
    {

    }
}