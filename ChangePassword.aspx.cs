using System;
using System.Collections.Generic;
using System.Data;
using System.Data.OleDb;
using System.Data.SqlClient;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

public partial class ChangePassword : System.Web.UI.Page
{
    SqlParameter[] parameter;
    SqlConnection conn = new SqlConnection(Connection.My_Connection());
  

    protected void Page_Load(object sender, EventArgs e)
    {
        if (!IsPostBack)
        {
            if (Session["UserDetails"] == null)
            {
                Response.Redirect("Login.aspx");
            }
        }
    }
    protected void btnSave_Click(object sender, EventArgs e)
    {
        try
        {
            if (Session["UserDetails"] != null)
            {
                DataTable userdetails = Session["UserDetails"] as DataTable;

                if (userdetails == null || userdetails.Rows.Count == 0)
                {
                    Utilities.ShowMessage("Session Expired. Please Login Again!!", msg, MessageType.Danger);
                    return;
                }

                string mobile = userdetails.Rows[0]["User_mobile"].ToString();

                SqlParameter[] spSelect = new SqlParameter[1];
                spSelect[0] = new SqlParameter("@User_mobile", SqlDbType.VarChar, 50);
                spSelect[0].Value = mobile;

                DataTable dt_old = SqlHelper.ExecuteDataTable(
                    Connection.My_Connection(),
                    CommandType.Text,
                    "SELECT User_password FROM tbl_User_login WHERE User_mobile=@User_mobile",
                    spSelect);

                if (dt_old.Rows.Count == 0)
                {
                    Utilities.ShowMessage("User Not Found!!", msg, MessageType.Danger);
                    return;
                }

                string dbPassword = dt_old.Rows[0]["User_password"].ToString().Trim();
                string oldPassword = txtoldpwd.Text.Trim();

                if (dbPassword != oldPassword)
                {
                    Utilities.ShowMessage("Old Password is Wrong!!", msg, MessageType.Danger);
                    return;
                }

                if (txtnewpwd.Text.Trim() != txtoldpwd.Text.Trim())
                {
                    Utilities.ShowMessage("Both New Password Not Matched, Try Again!!", msg, MessageType.Danger);
                    return;
                }

                SqlParameter[] parameter = new SqlParameter[2];

                string query = @"UPDATE tbl_User_login
                             SET User_password = @User_password
                             WHERE User_mobile = @User_mobile";

                parameter[0] = new SqlParameter("@User_password", SqlDbType.VarChar, 50);
                parameter[0].Value = txtnewpwd.Text.Trim();

                parameter[1] = new SqlParameter("@User_mobile", SqlDbType.VarChar, 50);
                parameter[1].Value = mobile;

                int result = SqlHelper.ExecuteNonQuery(
                    Connection.My_Connection(),
                    CommandType.Text,
                    query,
                    parameter);

                if (result > 0)
                {
                    Utilities.ShowMessage("Password Changed Successfully!!", msg, MessageType.Success);

                    txtoldpwd.Text = "";
                    txtnewpwd.Text = "";
                    txtrepwd.Text = "";
                }
                else
                {
                    Utilities.ShowMessage("Password Not Updated!!", msg, MessageType.Danger);
                }
            }
            else
            {
                Response.Redirect(ResolveUrl("~/Login.aspx"));
            }
        }
        catch (Exception ex)
        {
            Utilities.ShowMessage(ex.Message, msg, MessageType.Danger);
        }
    }


}