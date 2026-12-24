
using System;
using System.Data;
using System.Data.SqlClient;
using System.Web.UI;

public partial class AnualExamform_print : System.Web.UI.Page
{
    SqlParameter[] sp = null;
    UIHelper uiHelper = new UIHelper();
    sql_operations op = new sql_operations();
    SendMsg msg = new SendMsg();

    protected DataTable dt_details = new DataTable();
    protected string str_partsem = "Semester";

    protected void Page_Load(object sender, EventArgs e)
    {
        if (!IsPostBack)
        {
            GetRegistrationDetails();
        }
    }

    private void GetRegistrationDetails()
    {
        try
        {
            if (Request.QueryString["rid"] == null)
            {
                RedirectToHome();
                return;
            }

            string rid = uiHelper.Decrypt(Request.QueryString["rid"]);

            int registrationId;
            if (!int.TryParse(rid, out registrationId) || registrationId <= 0)
            {
                RedirectToHome();
                return;
            }

            lbl_id.Text = registrationId.ToString();

            sp = new SqlParameter[1];
            sp[0] = new SqlParameter("@REGISTRATION_ID", SqlDbType.Int);
            sp[0].Value = registrationId;

            dt_details = SqlHelper.ExecuteDataTable(
                Connection.My_Connection(),
                CommandType.StoredProcedure,
                "ANUAL_EXAM_DETAILS_BY_REGISTRATION",
                sp
            );

            if (dt_details == null || dt_details.Rows.Count == 0)
            {
                RedirectToHome();
                return;
            }

            if (dt_details.Rows[0]["REGISTRATION_TYPE"].ToString() == "UG")
            {
                str_partsem = "Year";
            }
        }
        catch (Exception ex)
        {
            ScriptManager.RegisterStartupScript(
                this,
                this.GetType(),
                "Error",
                "alert('Error while loading application details.');",
                true
            );
        }
    }

    private void RedirectToHome()
    {
        Response.Redirect("Anualexamindex.aspx", false);
        Context.ApplicationInstance.CompleteRequest();
    }
}
