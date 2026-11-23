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

public partial class StudentLoginPart1 : System.Web.UI.Page
{
    SqlParameter[] sp = null;
    UIHelper uiHelper = new UIHelper();
    sql_operations op = new sql_operations();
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
            string str_query = "SELECT REGISTRATION_ID,MOBILENO,STUDENT_NAME,PASSWORD,REGISTRATION_STATUS,UNIVERSITY_APPLICATION_NO,REGISTRATION_STATUS FROM TBL_REGISTRATION WHERE UNIVERSITY_APPLICATION_NO=@UNIVERSITY_APPLICATION_NO AND MOBILENO=@MOBILENO AND REGISTRATION_YEAR=" + sql_operations.EnabledYear().ToString() + "";

            sp = new SqlParameter[2];

            sp[0] = new SqlParameter("@UNIVERSITY_APPLICATION_NO", SqlDbType.NVarChar, 100);
            sp[0].Value = Server.HtmlEncode(txt_password.Text);

            sp[1] = new SqlParameter("@MOBILENO", SqlDbType.VarChar,10);
            sp[1].Value = Server.HtmlEncode(txt_mobile.Text);

            DataTable dt_details = SqlHelper.ExecuteDataTable(Connection.My_Connection(), CommandType.Text, str_query, sp);

            if (dt_details.Rows.Count > 0)
            {
                Session.Add("StudentDetails", dt_details);
                Response.Redirect("Student.aspx?rid=" + (uiHelper.encrypt(dt_details.Rows[0]["REGISTRATION_ID"].ToString())));
                //Response.Redirect("Student.aspx");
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

    
}