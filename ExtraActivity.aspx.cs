using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

public partial class ExtraActivity : System.Web.UI.Page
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
            string str_query = @"SELECT dbo.TBL_EXTRA_ACTIVITY.EA_ID, dbo.TBL_EXTRA_ACTIVITY.EA_CAT_ID, dbo.TBL_EXTRA_ACTIVITY_CATEGORY.EA_CAT_NAME,dbo.TBL_EXTRA_ACTIVITY.EA_NAME,
                                dbo.TBL_EXTRA_ACTIVITY.EA_MARKS FROM  dbo.TBL_EXTRA_ACTIVITY INNER JOIN  dbo.TBL_EXTRA_ACTIVITY_CATEGORY ON dbo.TBL_EXTRA_ACTIVITY.EA_CAT_ID = dbo.TBL_EXTRA_ACTIVITY_CATEGORY.EA_CAT_ID order by EA_ID";

            DataTable dt_data = SqlHelper.ExecuteDataTable(Connection.My_Connection(), CommandType.Text, str_query);
            grid_product.DataSource = dt_data;
            grid_product.DataBind();
        }
        catch (Exception ee)
        {
            
        }
    }

    protected void getcategory()
    {
        string str_query = @"SELECT [EA_CAT_ID],[EA_CAT_NAME] FROM [dbo].[TBL_EXTRA_ACTIVITY_CATEGORY]";
        DataTable dt_category = SqlHelper.ExecuteDataTable(Connection.My_Connection(), CommandType.Text, str_query);

        ddl_category.DataSource = dt_category;
        ddl_category.DataTextField = "EA_CAT_NAME";
        ddl_category.DataValueField = "EA_CAT_ID";
        ddl_category.DataBind();
        ddl_category.Items.Insert(0, new ListItem("Select", "0"));
    }


    protected void ClearMyPage()
    {
        txt_name.Text = "";
        txt_mark.Text = "";
        lbl_id.Text = "";
        getcategory();
        GetData();

    }

    protected void btn_submit_Click(object sender, EventArgs e)
    {
        try
        {
            if (lbl_id.Text == "")
            {
                //Save Process

                string str_insert = @"INSERT INTO [dbo].[TBL_EXTRA_ACTIVITY]([EA_ID],[EA_CAT_ID],[EA_NAME],[EA_MARKS]) VALUES (@EA_ID,@EA_CAT_ID,@EA_NAME,@EA_MARKS)";
                sp = new SqlParameter[4];
                sp[0] = new SqlParameter("@EA_ID", SqlDbType.Int);
                sp[0].Value = Convert.ToInt32(SqlHelper.ExecuteScalar(Connection.My_Connection(), CommandType.Text, "SELECT (ISNULL(MAX(EA_ID),0)+1) AS ID FROM TBL_EXTRA_ACTIVITY"));

                sp[1] = new SqlParameter("@EA_CAT_ID", SqlDbType.Int);
                sp[1].Value = Convert.ToInt32(ddl_category.SelectedValue);

                sp[2] = new SqlParameter("@EA_NAME", SqlDbType.NVarChar, 500);
                sp[2].Value = Server.HtmlEncode(txt_name.Text);

                sp[3] = new SqlParameter("@EA_MARKS", SqlDbType.Decimal);
                sp[3].Value = Convert.ToDouble(txt_mark.Text);

                SqlHelper.ExecuteNonQuery(Connection.My_Connection(), CommandType.Text, str_insert,sp);
                ClearMyPage();
                ScriptManager.RegisterClientScriptBlock(this, this.GetType(), "", "alert('Record Added Successfully')", true);
            }
            else
            {
                //Update Process

                string str_update = @"UPDATE [dbo].[TBL_EXTRA_ACTIVITY] SET [EA_CAT_ID] = @EA_CAT_ID,[EA_NAME] = @EA_NAME,[EA_MARKS] = @EA_MARKS WHERE [EA_ID] = @EA_ID";
                sp = new SqlParameter[4];

                sp[0] = new SqlParameter("@EA_CAT_ID", SqlDbType.Int);
                sp[0].Value = Convert.ToInt32(ddl_category.SelectedValue);

                sp[1] = new SqlParameter("@EA_NAME", SqlDbType.NVarChar, 500);
                sp[1].Value = Server.HtmlEncode(txt_name.Text);

                sp[2] = new SqlParameter("@EA_MARKS", SqlDbType.Decimal);
                sp[2].Value = Convert.ToDouble(txt_mark.Text);

                sp[3] = new SqlParameter("@EA_ID", SqlDbType.Int);
                sp[3].Value = Convert.ToInt32(lbl_id.Text);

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

            lbl_id.Text = grid_product.DataKeys[gvrow.RowIndex].Values["EA_ID"].ToString();
            ddl_category.SelectedValue = grid_product.DataKeys[gvrow.RowIndex].Values["EA_CAT_ID"].ToString();
            txt_name.Text = gvrow.Cells[4].Text;
            txt_mark.Text = gvrow.Cells[5].Text;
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