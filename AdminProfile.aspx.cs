using System;
using System.Data;
using System.Data.SqlClient;
using System.Web.UI;
using System.Web.UI.WebControls;

public partial class AdminProfile : System.Web.UI.Page
{
    SqlParameter[] sp = null;
    UIHelper uiHelper = new UIHelper();
    sql_operations op = new sql_operations();
    protected void Page_Load(object sender, EventArgs e)
    {
        if (!IsPostBack)
        {
            DataTable dt_admin = new DataTable();
            if (Session["admin"] != null)
            {
                dt_admin = Session["admin"] as DataTable;
                SqlParameter[] sp = new SqlParameter[1];
                sp[0] = new SqlParameter("@User_id", SqlDbType.Int);
                sp[0].Value = Convert.ToInt32(dt_admin.Rows[0]["User_id"].ToString());

                string str_query = "SELECT [User_name],[User_password],[User_fullname],[User_mobile],[User_email],[User_type],[User_status] FROM [dbo].[tbl_User_login] where User_id=@User_id";
                DataTable dt_data = SqlHelper.ExecuteDataTable(Connection.My_Connection(), CommandType.Text, str_query,sp);
                
                txt_full_name.Text = dt_data.Rows[0]["User_fullname"].ToString();
                txt_mobile_number.Text = dt_data.Rows[0]["User_mobile"].ToString();
                txt_emailid.Text = dt_data.Rows[0]["User_email"].ToString();
                
            }
            else
            {
                Response.Redirect("login.aspx");
            }            
        }
    }

   
  

    protected void btn_edit_Click(object sender, EventArgs e)
    {
        try
        {
            DataTable dt_admin = new DataTable();
            dt_admin = Session["admin"] as DataTable;
            string str_update = @"UPDATE [dbo].[tbl_User_login] SET  [User_name]=@User_name,[User_fullname]=@User_fullname,[User_mobile]=@User_mobile,[User_email]=@User_email WHERE [User_id] = @User_id";
            
            sp = new SqlParameter[5];

            sp[0] = new SqlParameter("@User_name", SqlDbType.VarChar, 50);
            sp[0].Value = "";            

            sp[1] = new SqlParameter("@User_fullname", SqlDbType.VarChar, 100);
            sp[1].Value = Server.HtmlEncode(txt_full_name.Text);

            sp[2] = new SqlParameter("@User_mobile", SqlDbType.VarChar, 50);
            sp[2].Value = Server.HtmlEncode(txt_mobile_number.Text);

            sp[3] = new SqlParameter("@User_email", SqlDbType.VarChar, 200);
            sp[3].Value = Server.HtmlEncode(txt_emailid.Text);            

            sp[4] = new SqlParameter("@User_id", SqlDbType.Int);
            sp[4].Value = Convert.ToInt32(dt_admin.Rows[0]["User_id"].ToString());

            SqlHelper.ExecuteNonQuery(Connection.My_Connection(), CommandType.Text, str_update, sp);            
            ScriptManager.RegisterClientScriptBlock(this, this.GetType(), "", "alert('User Details Updated Successfully')", true);            
        }
        catch (Exception ee)
        {

        }
    }  
}