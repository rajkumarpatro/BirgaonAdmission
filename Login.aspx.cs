using System;
using System.Data;
using System.Data.SqlClient;
using System.Web.UI;

public partial class Login : System.Web.UI.Page
{
    SqlParameter[] sp;
    SendMsg msg = new SendMsg();

    protected void Page_Load(object sender, EventArgs e)
    {
        if (!IsPostBack)
        {
            //dv_forgot.Visible = false;
        }
    }
    protected void btn_login_Click(object sender, EventArgs e)
    {
        try
        {
            string str_query = "select ul.User_id,User_mobile,User_fullname,User_type,User_status,uc.CourseId from tbl_User_login ul inner join tbl_User_Course uc on ul.user_id=uc.user_id where ul.User_mobile=@User_mobile and ul.User_password=@User_password";

            sp = new SqlParameter[2];

            sp[0] = new SqlParameter("@User_mobile", SqlDbType.VarChar, 50);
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
                        Session.Add("UserDetails", dt_data);
                        Response.Redirect("Dashboard.aspx");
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


    protected void lnk_forgot_Click(object sender, EventArgs e)
    {
        //dv_forgot.Visible = true;
    }

    protected void btn_send_Click(object sender, EventArgs e)
    {
        try
        {
            //string str_query = "SELECT REGISTRATION_ID,STUDENT_NAME,PASSWORD FROM TBL_REGISTRATION WHERE MOBILENO=@MOBILENO";

            //sp = new SqlParameter[1];
            //sp[0] = new SqlParameter("@MOBILENO", SqlDbType.VarChar, 10);
            //sp[0].Value = Server.HtmlEncode(txt_forgot.Text);

            //DataTable dt_details = SqlHelper.ExecuteDataTable(Connection.My_Connection(), CommandType.Text, str_query, sp);

            //if (dt_details.Rows.Count > 0)
            //{
            //    msg.Send(txt_forgot.Text, "" + dt_details.Rows[0]["STUDENT_NAME"].ToString() + ", Your password is: " + dt_details.Rows[0]["PASSWORD"].ToString() + " Now you can login and edit or print your details");
            //    lbl_msg.ForeColor = System.Drawing.Color.Green;
            //    lbl_msg.Text = "Password sent to your registered mobile no., please check and login now";
            //    dv_forgot.Visible = false;
            //}
            //else
            //{
            //    //ScriptManager.RegisterClientScriptBlock(this, this.GetType(), "", "alert('')", true);
            //    lbl_msg.Text = "Your mobile No. is not registered";
            //}
        }
        catch (Exception ee)
        {
            //ScriptManager.RegisterClientScriptBlock(this, this.GetType(), "", "alert('')", true);
            //lbl_msg.Text = "Error in Forgot Password <br />" + ee.Message + "";
        }
    }
}