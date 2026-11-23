using System;
using System.Data;
using System.Data.SqlClient;

public partial class PVTadmissionindex : System.Web.UI.Page
{
    SqlParameter[] sp = null;
    UIHelper uiHelper = new UIHelper();
    sql_operations op = new sql_operations();
    SendMsg msg = new SendMsg();

    protected void Page_Load(object sender, EventArgs e)
    {
        if (!IsPostBack)
        {
            
            DataTable dt_instruction = SqlHelper.ExecuteDataTable(Connection.My_Connection(), CommandType.Text, "select INSTRUCTION from tbl_instructions");
            span_instruction.InnerHtml = dt_instruction.Rows[0][0].ToString();
        }
    }
}