using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

public partial class ExtraActivityCategory : System.Web.UI.Page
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
            string str_query = "SELECT [EA_CAT_ID],[EA_CAT_NAME] FROM [dbo].[TBL_EXTRA_ACTIVITY_CATEGORY] order by EA_CAT_ID";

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
        txt_name.Text = "";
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

                string str_insert = "INSERT INTO [dbo].[TBL_EXTRA_ACTIVITY_CATEGORY] ([EA_CAT_ID] ,[EA_CAT_NAME]) VALUES (@EA_CAT_ID ,@EA_CAT_NAME)";
                sp = new SqlParameter[2];
                sp[0] = new SqlParameter("@EA_CAT_ID", SqlDbType.Int);
                sp[0].Value = Convert.ToInt32(SqlHelper.ExecuteScalar(Connection.My_Connection(),CommandType.Text,"SELECT (ISNULL(MAX(EA_CAT_ID),0)+1) AS ID FROM TBL_EXTRA_ACTIVITY_CATEGORY"));

                sp[1] = new SqlParameter("@EA_CAT_NAME", SqlDbType.NVarChar, 500);
                sp[1].Value = Server.HtmlEncode(txt_name.Text);

                SqlHelper.ExecuteNonQuery(Connection.My_Connection(), CommandType.Text, str_insert,sp);
                ClearMyPage();
                ScriptManager.RegisterClientScriptBlock(this, this.GetType(), "", "alert('Record Added Successfully')", true);
            }
            else
            {
                //Update Process

                string str_update = "UPDATE [dbo].[TBL_EXTRA_ACTIVITY_CATEGORY] SET [EA_CAT_NAME] = @EA_CAT_NAME  WHERE [EA_CAT_ID] = @EA_CAT_ID";
                sp = new SqlParameter[2];

                sp[0] = new SqlParameter("@EA_CAT_NAME", SqlDbType.NVarChar, 500);
                sp[0].Value = Server.HtmlEncode(txt_name.Text);

                sp[1] = new SqlParameter("@EA_CAT_ID", SqlDbType.Int);
                sp[1].Value = Convert.ToInt32(lbl_id.Text);

               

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

            lbl_id.Text = grid_product.DataKeys[gvrow.RowIndex].Values["EA_CAT_ID"].ToString();
            txt_name.Text = gvrow.Cells[2].Text;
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