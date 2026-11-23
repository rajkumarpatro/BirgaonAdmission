using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

public partial class AddSubject : System.Web.UI.Page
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
            string str_query = "SELECT [PRESUBJECT_ID],[PRESUBJECT_NAME],[COURSE_TYPE] FROM [dbo].[tbl_pre_subject] order by PRESUBJECT_ID";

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
        ddl_coursetype.SelectedValue = "0";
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

                string str_insert = "INSERT INTO [dbo].[tbl_pre_subject] ([PRESUBJECT_ID] ,[PRESUBJECT_NAME],[COURSE_TYPE]) VALUES (@PRESUBJECT_ID ,@PRESUBJECT_NAME,@COURSE_TYPE)";
                sp = new SqlParameter[3];
                sp[0] = new SqlParameter("@PRESUBJECT_ID", SqlDbType.Int);
                sp[0].Value = Convert.ToInt32(SqlHelper.ExecuteScalar(Connection.My_Connection(),CommandType.Text,"SELECT (ISNULL(MAX(PRESUBJECT_ID),0)+1) AS ID FROM tbl_pre_subject"));

                sp[1] = new SqlParameter("@PRESUBJECT_NAME", SqlDbType.NVarChar, 20);
                sp[1].Value = Server.HtmlEncode(txt_name.Text);

                sp[2] = new SqlParameter("@COURSE_TYPE", SqlDbType.VarChar, 10);
                sp[2].Value = Server.HtmlEncode(ddl_coursetype.SelectedValue);

                SqlHelper.ExecuteNonQuery(Connection.My_Connection(), CommandType.Text, str_insert,sp);
                ClearMyPage();
                ScriptManager.RegisterClientScriptBlock(this, this.GetType(), "", "alert('Record Added Successfully')", true);
            }
            else
            {
                //Update Process

                string str_update = "UPDATE [dbo].[tbl_pre_subject] SET [PRESUBJECT_NAME] = @PRESUBJECT_NAME,[COURSE_TYPE]=@COURSE_TYPE  WHERE [PRESUBJECT_ID] = @PRESUBJECT_ID";
                sp = new SqlParameter[3];

                sp[0] = new SqlParameter("@PRESUBJECT_NAME", SqlDbType.NVarChar, 20);
                sp[0].Value = Server.HtmlEncode(txt_name.Text);

                sp[1] = new SqlParameter("@COURSE_TYPE", SqlDbType.VarChar, 10);
                sp[1].Value = Server.HtmlEncode(ddl_coursetype.SelectedValue);

                sp[2] = new SqlParameter("@PRESUBJECT_ID", SqlDbType.Int);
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

            lbl_id.Text = grid_product.DataKeys[gvrow.RowIndex].Values["PRESUBJECT_ID"].ToString();
            txt_name.Text = gvrow.Cells[2].Text;
            ddl_coursetype.Text = gvrow.Cells[3].Text;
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