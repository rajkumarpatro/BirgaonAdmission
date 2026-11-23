using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;

public partial class Dashboard : System.Web.UI.Page
{
    SqlParameter[] sp = null;

    protected void Page_Load(object sender, EventArgs e)
    {
        if (!IsPostBack)
        {
            GetYear();
            getClassWiseAdmited();
        }
    }
    protected void getClassWiseAdmited()
    {
        try
        {
            sp = new SqlParameter[1];

            sp[0] = new SqlParameter("@REGISTRATION_YEAR", SqlDbType.Int);
            sp[0].Value = Convert.ToInt32(ddl_session.SelectedValue);


            string spName = (ddl_StudentType.SelectedValue == "Private") ? "SP_PVT_VERIFIED_PAID" : "SP_VERIFIED_PAID";

            DataTable dt_admission = SqlHelper.ExecuteDataTable(Connection.My_Connection(), CommandType.StoredProcedure, spName, sp);

            gv_classwiseadmited.DataSource = dt_admission;
            gv_classwiseadmited.DataBind();

            if (dt_admission.Rows.Count > 0 && gv_classwiseadmited.FooterRow != null)
            {
                gv_classwiseadmited.FooterRow.Cells[2].Text = "Total";
                gv_classwiseadmited.FooterRow.Cells[3].Text = dt_admission.Compute("Sum(REG)", "").ToString();
                gv_classwiseadmited.FooterRow.Cells[4].Text = dt_admission.Compute("Sum(VERIFIED)", "").ToString();
                gv_classwiseadmited.FooterRow.Cells[5].Text = dt_admission.Compute("Sum(ADMITTED)", "").ToString();
                gv_classwiseadmited.FooterRow.Cells[6].Text = dt_admission.Compute("Sum(NOTPAID)", "").ToString();
            }
        }
        catch (Exception ee)
        {
            // Handle exception if needed
        }
    }

    protected void ddl_session_SelectedIndexChanged(object sender, EventArgs e)
    {
        getClassWiseAdmited();
    }

    protected void ddl_StudentType_SelectedIndexChanged(object sender, EventArgs e)
    {
        getClassWiseAdmited();
    }

    protected void GetYear()
    {
        try
        {
            string str_query = "SELECT [YEAR_ID],[YEAR_VALUE],[YEAR_ENABLE] FROM [dbo].[TBL_YEAR] order by YEAR_ID DESC";

            DataTable dt_data = SqlHelper.ExecuteDataTable(Connection.My_Connection(), CommandType.Text, str_query);

            ddl_session.DataSource = dt_data;
            ddl_session.DataTextField = "YEAR_VALUE";
            ddl_session.DataValueField = "YEAR_VALUE";
            ddl_session.DataBind();
        }
        catch (Exception ee)
        {

        }
    }
}