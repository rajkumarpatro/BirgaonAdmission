using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.IO;
using System.Linq;
using System.Security.Cryptography;
using System.Text;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

public partial class AnualExamStudentLogin : System.Web.UI.Page
{
    SqlParameter[] sp = null;
    UIHelper uiHelper = new UIHelper();
    sql_operations op = new sql_operations();
    SendMsg msg = new SendMsg();

    protected void Page_Load(object sender, EventArgs e)
    {
        if (!IsPostBack)
        {
            dv_forgot.Visible = false;
        }
    }
    protected void btn_login_Click(object sender, EventArgs e)
    {
        try
        {
            string str_query = "SELECT REGISTRATION_ID,MOBILENO,STUDENT_NAME,PASSWORD FROM TBL_ANUAL_EXAM_REGISTRATION WHERE UNIVERSITY_APPILICATION_NO=@UNIVERSITY_APPILICATION_NO AND REGISTRATION_YEAR=" + sql_operations.EnabledYear().ToString() + "";

            sp = new SqlParameter[1];
            sp[0] = new SqlParameter("@UNIVERSITY_APPILICATION_NO", SqlDbType.VarChar,50);
            sp[0].Value = Server.HtmlEncode(txt_mobile.Text);

            DataTable dt_details = SqlHelper.ExecuteDataTable(Connection.My_Connection(), CommandType.Text, str_query, sp);

            if (dt_details.Rows.Count > 0)
            {
                if (dt_details.Rows[0]["PASSWORD"].ToString() == txt_password.Text)
                {
                    Session.Add("StudentDetails", dt_details);
                    Response.Redirect("AnualExamStudent.aspx?rid=" + (uiHelper.encrypt(dt_details.Rows[0]["REGISTRATION_ID"].ToString())));
                }
                else
                {
                    ScriptManager.RegisterClientScriptBlock(this, this.GetType(), "", "alert('Incorrect Password Entered')", true);
                }
            }
            else
            {
                ScriptManager.RegisterClientScriptBlock(this, this.GetType(), "", "alert('Incorrect Registration Number')", true);
            }
        }
        catch (Exception ee)
        {
            ScriptManager.RegisterClientScriptBlock(this, this.GetType(), "", "alert('Error in login process, contact to college office " + ee.Message + "')", true);
        }
    }

    protected void lnk_forgot_Click(object sender, EventArgs e)
    {
        dv_forgot.Visible = true;
    }

    protected void btn_send_Click(object sender, EventArgs e)
    {
        try
        {
            string str_query = "SELECT REGISTRATION_ID,MOBILENO,STUDENT_NAME,PASSWORD FROM TBL_ANUAL_EXAM_REGISTRATION WHERE UNIVERSITY_APPILICATION_NO=@UNIVERSITY_APPILICATION_NO AND REGISTRATION_YEAR=" + sql_operations.EnabledYear().ToString() + "";

            sp = new SqlParameter[1];
            sp[0] = new SqlParameter("@UNIVERSITY_APPILICATION_NO", SqlDbType.VarChar, 10);
            sp[0].Value = Server.HtmlEncode(txt_forgot.Text);

            DataTable dt_details = SqlHelper.ExecuteDataTable(Connection.My_Connection(), CommandType.Text, str_query, sp);

            if (dt_details.Rows.Count > 0)
            {
                string str_msg = "Your Login Id : "+ txt_forgot.Text + " and Password : " + dt_details.Rows[0]["PASSWORD"].ToString() + ". Now you can login in to your application. Shaheed Nandkumar Patel Shaskiya Mahavidyalaya Birgaon, Raipur Chhattisgarh. TTCODE";
                msg.Send(dt_details.Rows[0]["MOBILENO"].ToString(), str_msg, "1507165208196339984");

                lbl_msg.ForeColor = System.Drawing.Color.Green;
                lbl_msg.Text = "Password sent to your registered mobile no " + dt_details.Rows[0]["MOBILENO"].ToString() + " , please check and login now";
                dv_forgot.Visible = false;
            }
            else
            {
                //ScriptManager.RegisterClientScriptBlock(this, this.GetType(), "", "alert('')", true);
                lbl_msg.Text = "Your mobile No. is not registered";
            }
        }
        catch (Exception ee)
        {
            //ScriptManager.RegisterClientScriptBlock(this, this.GetType(), "", "alert('')", true);
            lbl_msg.Text = "Error in Forgot Password <br />" + ee.Message + "";
        }
    }
}