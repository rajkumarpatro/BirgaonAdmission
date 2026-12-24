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

public partial class Anualexamindex : System.Web.UI.Page
{
    SqlParameter[] sp = null;
    UIHelper uiHelper = new UIHelper();
    sql_operations op = new sql_operations();
    SendMsg msg = new SendMsg();

    protected void Page_Load(object sender, EventArgs e)
    {
        if (!IsPostBack)
        {
            DataTable dt_instruction = SqlHelper.ExecuteDataTable(Connection.My_Connection(), CommandType.Text, "select INSTRUCTION from TBL_EXAM_INSTRUCTIONS");
            span_instruction.InnerHtml = dt_instruction.Rows[0][0].ToString();
        }
    }
}