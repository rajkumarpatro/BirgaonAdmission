using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

public partial class ExamInstruction : System.Web.UI.Page
{
    SqlParameter[] sp = null;

    protected void Page_Load(object sender, EventArgs e)
    {
        if (!IsPostBack)
        {
            Clear();
        }
    }

    protected void Clear()
    {
        DataTable dt_ins = SqlHelper.ExecuteDataTable(Connection.My_Connection(), CommandType.Text, "SELECT INSTRUCTION FROM TBL_EXAM_INSTRUCTIONS");
        span_ins.InnerHtml = dt_ins.Rows[0]["INSTRUCTION"].ToString();
        txt_ins.Content = dt_ins.Rows[0]["INSTRUCTION"].ToString();
        btn_update.Visible = true;
        btn_done.Visible = false;
        span_ins.Visible = true;
        txt_ins.Visible = false;
    }
    protected void btn_update_Click(object sender, EventArgs e)
    {
        btn_update.Visible = false;
        btn_done.Visible = true;
        span_ins.Visible = false;
        txt_ins.Visible = true;
    }
    protected void btn_done_Click(object sender, EventArgs e)
    {
        try
        {
            sp = new SqlParameter[1];
            sp[0] = new SqlParameter("@INSTRUCTION", SqlDbType.NVarChar, -1);
            sp[0].Value = txt_ins.Content;

            SqlHelper.ExecuteNonQuery(Connection.My_Connection(), CommandType.Text, "UPDATE [dbo].[TBL_EXAM_INSTRUCTIONS] SET [INSTRUCTION] = @INSTRUCTION",sp);

            ScriptManager.RegisterClientScriptBlock(this, this.GetType(), "", "alert('Instructions Updated Successfully')", true);
            Clear();
        }
        catch (Exception ee)
        {
 
        }
    }
}