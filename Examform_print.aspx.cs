using System;
using System.Data.SqlClient;

public partial class Examform_print : System.Web.UI.Page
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
                lbl_id.Text = rid;
            }
            else
            {
                Response.Redirect("admissionindex.aspx");
            }
        }
    }

    
}
