using System;
using System.Data;
using System.Data.SqlClient;
using System.Web.UI;
public partial class LoginOld : System.Web.UI.Page
{
    
    sql_operations sql_op = new sql_operations();

    SqlParameter[] sp;
    SendMsg msg = new SendMsg();

    protected void Page_Load(object sender, EventArgs e)
    {
        if (!IsPostBack)
        {
            
        }
    }
    protected void btn_login_Click(object sender, EventArgs e)
    {
        try
        {
            string str_query = "select User_id,User_name,User_fullname,User_type,User_status from tbl_User_login where User_name=@User_name and User_password=@User_password";

            sp = new SqlParameter[2];

            sp[0] = new SqlParameter("@User_name", SqlDbType.VarChar, 50);
            sp[0].Value = Server.HtmlEncode(txt_user.Text);

            sp[1] = new SqlParameter("@User_password", SqlDbType.VarChar, 50);
            sp[1].Value = Server.HtmlEncode(txt_password.Text);

            DataTable dt_data = SqlHelper.ExecuteDataTable(Connection.My_Connection(), CommandType.Text, str_query, sp);
            if (dt_data.Rows.Count > 0 && dt_data.Rows[0]["User_id"].ToString() != "")
            {
                if (dt_data.Rows[0]["User_status"].ToString() != "Block")
                {
                    

                    if (dt_data.Rows[0]["User_status"].ToString() == "Active")
                    {
                        if(txt_user.Text== "lib")
                        {
                            Session.Add("UserDetails", dt_data);
                            Response.Redirect("Lib_Dashboard.aspx");
                        }
                        else
                        {
                            Session.Add("UserDetails", dt_data);
                            Response.Redirect("Dashboard.aspx");
                        }
                        
                    }
                    else
                    {
                        ScriptManager.RegisterClientScriptBlock(this, this.GetType(), "", "alert('You are Blocked by Admin')", true);
                    }
                }
            }
            else
            {
                //lbl_info.Text = "No such user or password";
                ScriptManager.RegisterClientScriptBlock(this, this.GetType(), "", "alert('No such user or password')", true);
            }
        }
        catch (Exception ee)
        {
            ScriptManager.RegisterClientScriptBlock(this, this.GetType(), "", "alert('No such user or password " + ee.Message + "')", true);
        }
    }


}