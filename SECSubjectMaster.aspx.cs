using System;
using System.Data;
using System.Data.SqlClient;
using System.Web.UI;
using System.Web.UI.WebControls;

public partial class SECSubjectMaster : System.Web.UI.Page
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
            string str_query = "SELECT [SUBJECTID],[SUBJECTNAME],[Enable],[Part] FROM [dbo].[tbl_SEC_Subject] order by SUBJECTNAME";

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

                string str_insert = "INSERT INTO [dbo].[tbl_SEC_Subject] ([SUBJECTID] ,[SUBJECTNAME],[Enable],[Part]) VALUES (@SUBJECTID ,@SUBJECTNAME, 'YES',@Part)";
                sp = new SqlParameter[3];
                sp[0] = new SqlParameter("@SUBJECTID", SqlDbType.Int);
                sp[0].Value = Convert.ToInt32(SqlHelper.ExecuteScalar(Connection.My_Connection(),CommandType.Text,"SELECT (ISNULL(MAX(SUBJECTID),0)+1) AS ID FROM tbl_SEC_Subject"));

                sp[1] = new SqlParameter("@SUBJECTNAME", SqlDbType.NVarChar, 150);
                sp[1].Value = Server.HtmlDecode(txt_name.Text.Trim());

                sp[2] = new SqlParameter("@Part", SqlDbType.Int);
                sp[2].Value = Convert.ToInt32(ddl_part.SelectedValue);

                SqlHelper.ExecuteNonQuery(Connection.My_Connection(), CommandType.Text, str_insert,sp);
                ClearMyPage();
                ScriptManager.RegisterClientScriptBlock(this, this.GetType(), "", "alert('Record Added Successfully')", true);
            }
            else
            {
                //Update Process

                string str_update = "UPDATE [dbo].[tbl_SEC_Subject] SET [SUBJECTNAME] = @SUBJECTNAME,[Part]=@Part WHERE [SUBJECTID] = @SUBJECTID";
                sp = new SqlParameter[3];

                sp[0] = new SqlParameter("@SUBJECTNAME", SqlDbType.NVarChar, 150);
                sp[0].Value = Server.HtmlDecode(txt_name.Text.Trim());

                sp[1] = new SqlParameter("@Part", SqlDbType.Int);
                sp[1].Value = Convert.ToInt32(ddl_part.SelectedValue);

                sp[2] = new SqlParameter("@SUBJECTID", SqlDbType.Int);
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

            lbl_id.Text = grid_product.DataKeys[gvrow.RowIndex].Values["SUBJECTID"].ToString();
            txt_name.Text = gvrow.Cells[2].Text;
            ddl_part.SelectedValue = grid_product.DataKeys[gvrow.RowIndex].Values["Part"].ToString();
        }
        catch (Exception ee)
        {
            ScriptManager.RegisterClientScriptBlock(this, this.GetType(), "", "alert('Error in Edit " + ee.Message + "')", true);
        }
    }

    protected void lnk_enabledisable_Click(object sender, EventArgs e)
    {
        try
        {
            LinkButton lnkupdate = sender as LinkButton;
            GridViewRow gvrow = (GridViewRow)lnkupdate.NamingContainer;
            string str_enabledisable = "";
            if (lnkupdate.Text == "YES")
            {
                str_enabledisable = "NO";
            }
            else
            {
                str_enabledisable = "YES";
            }

            string str_update = @"UPDATE tbl_SEC_Subject SET ENABLE='" + str_enabledisable + "' WHERE SubjectId=@SubjectId";
            SqlParameter[] sp = new SqlParameter[1];

            sp[0] = new SqlParameter("@SubjectId", SqlDbType.Int);
            sp[0].Value = Convert.ToInt32(grid_product.DataKeys[gvrow.RowIndex].Values["SUBJECTID"].ToString());

            SqlHelper.ExecuteNonQuery(Connection.My_Connection(), CommandType.Text, str_update, sp);

            ScriptManager.RegisterClientScriptBlock(this, this.GetType(), "", "alert('Subject details updated successfully')", true);

            GetData();
        }
        catch (Exception ee)
        {

        }
    }

    protected void imgbtn_delete_Click(object sender, ImageClickEventArgs e)
    {

    }

    protected void btn_search_Click(object sender, EventArgs e)
    {
        SearchList();
    }

    protected void SearchList()
    {
        try
        {
            
            string str_query = "";

            str_query = @"SELECT [SUBJECTID],[SUBJECTNAME],[Enable],[Part] FROM [dbo].[tbl_SEC_Subject] WHERE Part = " + ddl_search.SelectedValue + " ORDER BY SUBJECTNAME";
            DataTable dt_vacsubject = SqlHelper.ExecuteDataTable(Connection.My_Connection(), CommandType.Text, str_query);
            grid_product.DataSource = dt_vacsubject;
            grid_product.DataBind();
        }
        catch (Exception ee)
        {
            ScriptManager.RegisterClientScriptBlock(this, this.GetType(), "", "alert(Error in Search)", true);
        }
    }
}