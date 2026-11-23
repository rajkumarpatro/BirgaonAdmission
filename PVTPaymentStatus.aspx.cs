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

public partial class PVTPaymentStatus : System.Web.UI.Page
{
    SqlParameter[] sp = null;
    UIHelper uiHelper = new UIHelper();
    sql_operations op = new sql_operations();
  

    protected void Page_Load(object sender, EventArgs e)
    {
        if (!IsPostBack)
        {
            GetYear();
            ClearMyPage();
        }
    }

    protected void GetYear()
    {
        try
        {
            string str_query = "SELECT [YEAR_ID],[YEAR_VALUE],[YEAR_ENABLE] FROM [dbo].[TBL_YEAR] order by YEAR_VALUE DESC";

            DataTable dt_data = SqlHelper.ExecuteDataTable(Connection.My_Connection(), CommandType.Text, str_query);

            ddl_year.DataSource = dt_data;
            ddl_year.DataTextField = "YEAR_VALUE";
            ddl_year.DataValueField = "YEAR_VALUE";
            ddl_year.DataBind();
        }
        catch (Exception ee)
        {

        }
    }

    protected void ClearMyPage()
    {
        lbl_name.Text = "-";
        lbl_part.Text = "-";
        lbl_paid.Text = "-";
        lbl_course.Text = "-";
        txt_registration.Value = "";
        txt_transaction_date.Text = "";
        txt_transaction_id.Value = "";
    }

    protected void GetDetails()
    {
        try
        {
            if (txt_registration.Value == "")
            {
                ScriptManager.RegisterClientScriptBlock(this, this.GetType(), "", "alert('Please Enter Registration Number')", true);
            }
            else
            {
                string str_query = "";
                str_query = @"SELECT dbo.TBL_PVT_REGISTRATION.REGISTRATION_ID, dbo.TBL_PVT_REGISTRATION.TOTAL_FEES, dbo.TBL_PVT_REGISTRATION.STUDENT_NAME, dbo.TBL_PVT_REGISTRATION.COURSE, dbo.TBL_PVT_REGISTRATION.PART, dbo.TBL_PVT_REGISTRATION.REGISTRATION_STATUS,                         dbo.TBL_PVT_REGISTRATION.TRANSACTIONID, dbo.TBL_PVT_REGISTRATION.FEES_PAID, CONVERT(VARCHAR(10),dbo.TBL_PVT_REGISTRATION.FEES_DATE,105) AS FEES_DATE, dbo.tbl_Course.CourseName                        FROM dbo.TBL_PVT_REGISTRATION INNER JOIN                        dbo.tbl_Course ON dbo.TBL_PVT_REGISTRATION.COURSE = dbo.tbl_Course.CourseId WHERE REGISTRATION_ID=@REGISTRATION_ID";

                sp = new SqlParameter[1];
                sp[0] = new SqlParameter("@REGISTRATION_ID", SqlDbType.Int);
                sp[0].Value = Convert.ToInt32(txt_registration.Value);

                DataTable dt_data = SqlHelper.ExecuteDataTable(Connection.My_Connection(), CommandType.Text, str_query, sp);
                if (dt_data.Rows.Count > 0)
                {
                    lbl_name.Text = dt_data.Rows[0]["STUDENT_NAME"].ToString();
                    lbl_course.Text = dt_data.Rows[0]["CourseName"].ToString();
                    lbl_part.Text = dt_data.Rows[0]["PART"].ToString();
                    lbl_amt.Text = dt_data.Rows[0]["TOTAL_FEES"].ToString();

                    if (dt_data.Rows[0]["FEES_PAID"].ToString().ToUpper() == "YES")
                    {
                        lbl_paid.Text = "YES";
                        lbl_paid.ForeColor = System.Drawing.Color.Green;

                        txt_transaction_id.Value = dt_data.Rows[0]["TRANSACTIONID"].ToString();
                        txt_transaction_date.Text = dt_data.Rows[0]["FEES_DATE"].ToString();
                        ddl_feespaid.SelectedValue = "YES";
                    }
                    else
                    {
                        lbl_paid.Text = "NO";
                        lbl_paid.ForeColor = System.Drawing.Color.Red;

                        txt_transaction_id.Value = "";
                        txt_transaction_date.Text = "";
                        ddl_feespaid.SelectedValue = "NO";
                    }
                }
                else
                {
                    ScriptManager.RegisterClientScriptBlock(this, this.GetType(), "", "alert('This Registration Id is Not Exist')", true);
                    ClearMyPage();
                }
            }
        }
        catch (Exception ee)
        {
            ScriptManager.RegisterClientScriptBlock(this, this.GetType(), "", "alert('" + ee.Message + "')", true);
        }
    }

    protected void btn_submit_Click(object sender, EventArgs e)
    {
        try
        {
            if (lbl_course.Text != "-" && lbl_name.Text != "-")
            {
                int registrationId = Convert.ToInt32(txt_registration.Value);

                string registrationYear = Convert.ToString(SqlHelper.ExecuteScalar(Connection.My_Connection(), CommandType.Text, "SELECT REGISTRATION_YEAR FROM TBL_PVT_REGISTRATION WHERE REGISTRATION_ID = @REGISTRATION_ID", new SqlParameter("@REGISTRATION_ID", registrationId)));
                int receiptCount = Convert.ToInt32(SqlHelper.ExecuteScalar(Connection.My_Connection(), CommandType.Text, "SELECT COUNT(REGISTRATION_ID) FROM TBL_PVT_REGISTRATION WHERE FEES_PAID IS NOT NULL AND REGISTRATION_YEAR=" + registrationYear));
                string receiptNo = registrationYear + (receiptCount + 1).ToString("0000");

                string str_update = @"UPDATE TBL_PVT_REGISTRATION SET FEES_PAID='" + ddl_feespaid.SelectedValue + "', FEES_DATE=@FEES_DATE, TRANSACTIONID=@TRANSACTIONID, PAID_AMT=@PAID_AMT, PAYMENT_RECIEPT_NUMBER='" + receiptNo + @"' WHERE REGISTRATION_ID=@REGISTRATION_ID";

                sp = new SqlParameter[4];

                sp[0] = new SqlParameter("@FEES_DATE", SqlDbType.DateTime);
                if (ddl_feespaid.SelectedValue == "NO")
                {
                    sp[0].Value = DateTime.ParseExact("01-01-2000", "dd-MM-yyyy", System.Globalization.CultureInfo.InvariantCulture);
                }
                else
                {
                    sp[0].Value = DateTime.ParseExact(txt_transaction_date.Text, "dd-MM-yyyy", System.Globalization.CultureInfo.InvariantCulture);
                }

                sp[1] = new SqlParameter("@TRANSACTIONID", SqlDbType.VarChar, 20);
                sp[1].Value = (ddl_feespaid.SelectedValue == "NO" ? "" : Server.HtmlEncode(txt_transaction_id.Value));

                sp[2] = new SqlParameter("@PAID_AMT", SqlDbType.Int);
                sp[2].Value = Convert.ToInt32(lbl_amt.Text);

                sp[3] = new SqlParameter("@REGISTRATION_ID", SqlDbType.Int);
                sp[3].Value = Convert.ToInt32(txt_registration.Value);

                SqlHelper.ExecuteNonQuery(Connection.My_Connection(), CommandType.Text, str_update, sp);
                ScriptManager.RegisterClientScriptBlock(this, this.GetType(), "", "alert('Updated Successfully')", true);
                ClearMyPage();
            }
            else
            {
                ScriptManager.RegisterClientScriptBlock(this, this.GetType(), "", "alert('Please Enter Registration Number and Click on Check Button')", true);
            }
        }
        catch (Exception ee)
        {
            ScriptManager.RegisterClientScriptBlock(this, this.GetType(), "", "alert('" + ee.Message + "')", true);
        }
    }

    protected void btn_check_Click(object sender, EventArgs e)
    {
        GetDetails();
    }
}