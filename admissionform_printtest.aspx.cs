using Razorpay.Api;
using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;

public partial class admissionform_printtest : System.Web.UI.Page
{
    SqlParameter[] sp = null;
    UIHelper uiHelper = new UIHelper();
    sql_operations op = new sql_operations();
    SendMsg msg = new SendMsg();

    protected void Page_Load(object sender, EventArgs e)
    {
        if (!IsPostBack)
        {
            if (Request.QueryString["rid"] != null)
            {
                string rid = uiHelper.Decrypt(Request.QueryString["rid"]);
                //lbl_id.Text = rid;
            }
            else
            {
                Response.Redirect("admissionindex.aspx");
            }
        }
    }

    protected void btn_back_Click(object sender, EventArgs e)
    {        
        Response.Redirect("admissionindex.aspx");
    }
}