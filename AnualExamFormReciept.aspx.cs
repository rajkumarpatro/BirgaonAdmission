using System;
using System.Data;
using System.Data.SqlClient;

public partial class AnualExamFormReciept : System.Web.UI.Page
{
    SqlParameter[] sp = null;
    public string orderId = "";
    public string mothername = "";
    public string registrationid = "";
    public string studentStatus = "";
    public string registration_type = "";
    public string practical = "";
    public string practicalRegistration = "";
    public string studentName = "";
    public string dob = "";
    public string gender = "";
    public string fathersName = "";
    public string category = "";
    public string mobileNumber = "";
    public string emailId = "";
    public string studentClass = "";
    public string studentPart = "";
    public string feesPaidStatus = "";
    public string paidDate = "";
    public string paidAmt = "";
    public string feesTobePaid = "";
    public string merchant_order_id = "";
    public string registrationYear = "";
    public string universityApplicationNo = "";
    public string paymentDate = "";
    public string formattedDate = "";
    public string subject1 = "";
    public string subject2 = "";
    public string subject3 = "";
    public string subject4 = "";
    public string subject5 = "";
    public string subject6 = "";
    public string EVS = "";
    public string VACSUBJECT = "";
    public string GECSUBJECT = "";
    public string photopath = "";
    public string razorPaymentId = "";

    protected void Page_Load(object sender, EventArgs e)
    {
        if (!IsPostBack)
        {
            try
            {
                if (Request.QueryString["rid"] == null)
                {
                    lbl_msg.Visible = true;
                    lbl_msg.Text = "Receipt registration details are missing.";
                    btn_print.Visible = false;
                    return;
                }

                string encryptedId = Request.QueryString["rid"];
                string decryptedId = new UIHelper().Decrypt(encryptedId);
                int regId;
                if (!int.TryParse(decryptedId, out regId) || regId <= 0)
                {
                    lbl_msg.Visible = true;
                    lbl_msg.Text = "Invalid Registration ID.";
                    btn_print.Visible = false;
                    return;
                }

                LoadReceiptDetails(regId);
            }
            catch (Exception ex)
            {
                lbl_msg.Visible = true;
                lbl_msg.Text = "Receipt error: " + ex.Message;
                btn_print.Visible = false;
            }
        }
    }

    private void LoadReceiptDetails(int regId)
    {
        sp = new SqlParameter[1];
        sp[0] = new SqlParameter("@REGISTRATION_ID", SqlDbType.Int);
        sp[0].Value = regId;

        DataTable dt = SqlHelper.ExecuteDataTable(
            Connection.My_Connection(),
            CommandType.StoredProcedure,
            "ANUAL_EXAM_DETAILS_BY_REGISTRATION",
            sp
        );

        if (dt == null || dt.Rows.Count == 0)
        {
            lbl_msg.Visible = true;
            lbl_msg.Text = "Application details not found.";
            btn_print.Visible = false;
            return;
        }

        DataRow dr = dt.Rows[0];
        registrationid = GetValue(dr, "REGISTRATION_ID");
        universityApplicationNo = GetValue(dr, "UNIVERSITY_APPILICATION_NO");
        studentName = GetValue(dr, "STUDENT_NAME");
        studentStatus = GetValue(dr, "STUDENT_TYPE");
        registration_type = GetValue(dr, "REGISTRATION_TYPE");
        studentClass = GetValue(dr, "COURSE_NAME");
        studentPart = GetValue(dr, "YEAR");
        gender = GetValue(dr, "GENDER");
        fathersName = GetValue(dr, "FATHERNAME");
        mothername = GetValue(dr, "MOTHERNAME");
        category = GetValue(dr, "CATEGORY");
        mobileNumber = GetValue(dr, "MOBILENO");
        emailId = GetValue(dr, "EMAIL");
        dob = GetValue(dr, "DOB");
        practical = GetValue(dr, "PRACTICAL");
        practicalRegistration = GetValue(dr, "PRACTICAL_REGISTRATION_NO");
        merchant_order_id = GetValue(dr, "TRANSACTIONID");
        feesPaidStatus = GetValue(dr, "FEES_PAID").ToUpper();
        feesTobePaid = GetValue(dr, "TOTAL_FEES");
        paidAmt = GetValue(dr, "PAID_AMT");
        paidDate = GetValue(dr, "FEES_DATE");
        paymentDate = paidDate;

        DateTime dtPayment;
        if (!string.IsNullOrEmpty(paidDate) && DateTime.TryParse(paidDate, out dtPayment))
            formattedDate = dtPayment.ToString("dd-MM-yyyy HH:mm:ss");

        if (feesPaidStatus == "YES")
        {
            feesPaidStatus = "CAPTURED";
            lbl_feespaidornot.Text = "Fees Paid";
            lbl_feespaidornot1.Text = "Fees Paid";
            lbl_note.Text = "Your payment is successful. Please take a print of your receipt for future reference.";
            lbl_note1.Text = "Your payment is successful. Please take a print of your receipt for future reference.";
            btn_print.Visible = true;
        }
        else
        {
            lbl_feespaidornot.Text = "Payment Not Completed";
            lbl_feespaidornot1.Text = "Payment Not Completed";
            lbl_note.Text = "Payment has not been confirmed as successful.";
            lbl_note1.Text = "Payment has not been confirmed as successful.";
            btn_print.Visible = false;
        }
    }

    private string GetValue(DataRow dr, string columnName)
    {
        if (dr.Table.Columns.Contains(columnName) && dr[columnName] != DBNull.Value)
            return dr[columnName].ToString();
        return "";
    }
}
