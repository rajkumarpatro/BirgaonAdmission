using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

public partial class SubjectMaster : System.Web.UI.Page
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
            string str_query = "SELECT [SUBJECTID],[SUBJECTNAME] FROM [dbo].[TBL_SUBJECT] order by SUBJECTNAME";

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

                string str_insert = "INSERT INTO [dbo].[TBL_SUBJECT] ([SUBJECTID] ,[SUBJECTNAME]) VALUES (@SUBJECTID ,@SUBJECTNAME)";
                sp = new SqlParameter[2];
                sp[0] = new SqlParameter("@SUBJECTID", SqlDbType.Int);
                sp[0].Value = Convert.ToInt32(SqlHelper.ExecuteScalar(Connection.My_Connection(),CommandType.Text,"SELECT (ISNULL(MAX(SUBJECTID),0)+1) AS ID FROM TBL_SUBJECT"));

                sp[1] = new SqlParameter("@SUBJECTNAME", SqlDbType.NVarChar, 150);
                sp[1].Value = Server.HtmlDecode(txt_name.Text.Trim());

                SqlHelper.ExecuteNonQuery(Connection.My_Connection(), CommandType.Text, str_insert,sp);
                ClearMyPage();
                ScriptManager.RegisterClientScriptBlock(this, this.GetType(), "", "alert('Record Added Successfully')", true);
            }
            else
            {
                //Update Process

                string str_update = "UPDATE [dbo].[TBL_SUBJECT] SET [SUBJECTNAME] = @SUBJECTNAME WHERE [SUBJECTID] = @SUBJECTID";
                sp = new SqlParameter[2];

                sp[0] = new SqlParameter("@SUBJECTNAME", SqlDbType.NVarChar, 150);
                sp[0].Value = Server.HtmlDecode(txt_name.Text.Trim());

                sp[1] = new SqlParameter("@SUBJECTID", SqlDbType.Int);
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

            lbl_id.Text = grid_product.DataKeys[gvrow.RowIndex].Values["SUBJECTID"].ToString();
            txt_name.Text = gvrow.Cells[2].Text;
        }
        catch (Exception ee)
        {
            ScriptManager.RegisterClientScriptBlock(this, this.GetType(), "", "alert('Error in Edit " + ee.Message + "')", true);
        }
    }

    protected void imgbtn_delete_Click(object sender, ImageClickEventArgs e)
    {
        try
        {

            ImageButton btnedit = sender as ImageButton;
            GridViewRow gvrow = (GridViewRow)btnedit.NamingContainer;

            string newsid = grid_product.DataKeys[gvrow.RowIndex].Values["SUBJECTID"].ToString();

            sp = new SqlParameter[1];

            sp[0] = new SqlParameter("@SUBJECTID", SqlDbType.Int);
            sp[0].Value = Convert.ToInt32(newsid);

            string str_delete_news = "DELETE FROM TBL_SUBJECT WHERE SUBJECTID=@SUBJECTID";
            SqlHelper.ExecuteNonQuery(Connection.My_Connection(), CommandType.Text, str_delete_news, sp);
            ScriptManager.RegisterClientScriptBlock(this, this.GetType(), "", "alert('Subject  Delete Successfully')", true);

            ClearMyPage();
        }
        catch (Exception ee)
        {
            ScriptManager.RegisterClientScriptBlock(this, this.GetType(), "", "alert('Error in Delete " + ee.Message + "')", true);
        }

    }
}