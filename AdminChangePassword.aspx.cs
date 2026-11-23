using System;
using System.Data;
using System.Data.SqlClient;

public partial class AdminChangePassword : System.Web.UI.Page
{
    SqlParameter[] parameter;
    SqlConnection conn = new SqlConnection(Connection.My_Connection());
  

    protected void Page_Load(object sender, EventArgs e)
    {
        if (!IsPostBack)
        {
            btnSave.Visible = true;
        }
    }
    protected void btnSave_Click(object sender, EventArgs e)
    {
        if (Session["admin"] != null)
        {
            DataTable userdetails = Session["admin"] as DataTable;
            object DataBy = userdetails.Rows[0]["User_id"];

            DataTable dt_old = SqlHelper.ExecuteDataTable(Connection.My_Connection(), CommandType.Text, "select User_password from [dbo].[tbl_User_login] WHERE [User_id] = '" + DataBy.ToString() + "'");
            if (dt_old.Rows[0]["User_password"].ToString() == Server.HtmlEncode(txtoldpwd.Text))
            {
                if (txtnewpwd.Text == txtrepwd.Text)
                {
                    try
                    {
                        parameter = new SqlParameter[2];
                        string query = @"UPDATE [dbo].[tbl_User_login] SET [User_password] = @User_password WHERE [User_id] = @User_id";

                        parameter[0] = new SqlParameter("@User_password", System.Data.SqlDbType.VarChar, 50);
                        parameter[0].Value = Server.HtmlEncode(txtnewpwd.Text);

                        parameter[1] = new SqlParameter("@User_id", System.Data.SqlDbType.VarChar, 50);
                        parameter[1].Value = Server.HtmlEncode(DataBy.ToString());

                        SqlHelper.ExecuteNonQuery(Connection.My_Connection(), CommandType.Text, query, parameter);
                        Utilities.ShowMessage("Password Changed Successfully!!", msg, MessageType.Success);
                        txtoldpwd.Text = "";                        
                    }
                    catch (Exception ex)
                    {
                        Utilities.ShowMessage(ex.Message + "!!", msg, MessageType.Danger);
                    }
                    finally
                    {
                        conn.Close();
                    }
                }
                else
                {
                    Utilities.ShowMessage("Both New Password Not Matched, Try Again!!", msg, MessageType.Danger);
                }
            }
            else
            {
                Utilities.ShowMessage("Old Password is Wrong!!", msg, MessageType.Danger);
            }
        }
        else
        {
            Response.Redirect(ResolveUrl("~/login.aspx"));
        }
    }

   
}