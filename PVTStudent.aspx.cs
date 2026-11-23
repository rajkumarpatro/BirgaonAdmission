using Razorpay.Api;
using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Web;
using System.Web.UI;

public partial class PVTStudent : System.Web.UI.Page
{
    SqlParameter[] sp = null;
    SqlParameter[] regsemester = null;
    FeesHelper feeshelper = new FeesHelper();
    UIHelper uiHelper = new UIHelper();
    sql_operations op = new sql_operations();
    SendMsg msg = new SendMsg();

    public string orderId;

    public string registrationStatus;
    public string documentAccepted;
    public string permanentregistrationNumber;
    public string registrationid;
    public string studentName;
    public string dob;
    public string gender;
    public string fathersName;
    public string category;
    public string mobileNumber;
    public string emailId;
    public string studentClass;
    public string studentPart;
    public string feesPaidStatus;
    public string paidDate;
    public string paidAmt;
    public string feesTobePaid;
    public string merchant_order_id;
    public string registrationYear;
    public string universityApplicationNo;
    public string RollNo;

    public string paymentDate;
    public string key;
    string finalRollNo;

    //  other fees 
    public int baseFeesAmount = 40; // Base other fees
    public int calculatedAmount; // Base other fees
    public string otherFeesOrderId;
    public string otherFeesKey;
    public string other_merchant_order_id;

    protected void Page_Load(object sender, EventArgs e)
    {
        if (!IsPostBack)
        {
            if (Session["StudentDetails"] == null)
            {
                Response.Redirect("PVTStudentLogin.aspx");
                
            }
            else
            {
                Getdetails();
                CheckOtherFeesSection(Convert.ToInt32(lbl_regid.Text));
            }
        }
    }

    protected void Getdetails()
    {
        try
        {
            lbl_regid.Text = uiHelper.Decrypt(Request.QueryString["rid"].ToString());
            registrationid = lbl_regid.Text;
            merchant_order_id = lbl_regid.Text + DateTime.Now.ToString("ddMMhhmmssfff");

            sp = new SqlParameter[1];

            sp[0] = new SqlParameter("@REGISTRATION_ID", SqlDbType.Int);
            sp[0].Value = Convert.ToInt32(lbl_regid.Text);

            DataTable dt_details = SqlHelper.ExecuteDataTable(Connection.My_Connection(), CommandType.StoredProcedure, "ADMISSION_DETAILS_BY_PVT_REGISTRATION_ID", sp);

            string reg_status = dt_details.Rows[0]["REGISTRATION_STATUS"].ToString();

            if (reg_status == "N")
            {
                btn_print.Visible = false;
            }
            else
            {
                btn_print.Visible = true;
            }

            emailId = "govt.college.birgaon@gmail.com";

            permanentregistrationNumber = dt_details.Rows[0]["PERMANENT_REGISTRATION_NO"].ToString();
            studentName = dt_details.Rows[0]["STUDENT_NAME"].ToString(); 
            gender = dt_details.Rows[0]["GENDER"].ToString();
            fathersName = dt_details.Rows[0]["FATHERNAME"].ToString();
            category = dt_details.Rows[0]["CATEGORY"].ToString();
            mobileNumber = dt_details.Rows[0]["MOBILENO"].ToString();
            studentClass = dt_details.Rows[0]["COURSE_NAME"].ToString();
            studentPart = dt_details.Rows[0]["PART"].ToString();




            RollNo = dt_details.Rows[0]["ROLLNO"].ToString();
            feesTobePaid = dt_details.Rows[0]["TOTAL_FEES"].ToString();
            registrationYear = dt_details.Rows[0]["REGISTRATION_YEAR"].ToString();
            universityApplicationNo = dt_details.Rows[0]["UNIVERSITY_APPLICATION_NO"].ToString();
            feesPaidStatus = dt_details.Rows[0]["FEES_PAID"].ToString();
            paidDate = dt_details.Rows[0]["FEES_DATE"].ToString();
            paidAmt = dt_details.Rows[0]["PAID_AMT"].ToString();
            paymentDate = DateTime.Now.ToString("dd-MM-yyyy").ToString();



            if (universityApplicationNo == "")
            {
                dv_applicationnumber.Visible = false;
            }
            else
            {
                dv_applicationnumber.Visible = true;
            }



            if (feesPaidStatus != "YES")
            {
                dv_fees.Visible = true;
                dv_reciept.Visible = false;
                int amt = Convert.ToInt32(feesTobePaid) * 100;

                //Code for Payment Gateway
                Dictionary<string, object> input = new Dictionary<string, object>();
                input.Add("amount", amt); // this amount should be same as transaction amount
                input.Add("currency", "INR");
                input.Add("receipt", merchant_order_id);
                input.Add("payment_capture", 1);

                //Key and Secret from web.config file
                key = Connection.paymentKey();
                string secret = Connection.paymentSecret();

                System.Net.ServicePointManager.SecurityProtocol = System.Net.SecurityProtocolType.Tls12;
                RazorpayClient client = new RazorpayClient(key, secret);

                Razorpay.Api.Order order = client.Order.Create(input);
                orderId = order["id"].ToString();

                string str_transaction = @"INSERT INTO [dbo].[TBL_PVT_ADMISSION_TRANSACTION] ([REGISTRATION_ID] ,[TRANSACTIONID],[AMT] ,[TRANSACTION_CHECK],[TRANSACTION_ATTEMPT] ,[REFUND],TRANSACTION_IN_PROCESS,RAZOR_ORDER_ID)
                                                VALUES (" + registrationid + " ,'" + merchant_order_id + "'," + feesTobePaid + ",0 ,GETDATE(),'No',0,'" + orderId + "')";
                SqlHelper.ExecuteNonQuery(Connection.My_Connection(), CommandType.Text, str_transaction);
            }
            else
            {
                dv_fees.Visible = false;
                dv_reciept.Visible = true;

            }

            documentAccepted = dt_details.Rows[0]["DOCUMENT_ACCEPT"].ToString();
            if (documentAccepted == "Yes")
            {
                registrationStatus = "Verified";
                btn_edit.Visible = false;
            }
            else
            {
                registrationStatus = "Not Verified";
                btn_edit.Visible = true;
                dv_fees.Visible = false;
            }
        }
        catch (Exception ee)
        {
            ScriptManager.RegisterClientScriptBlock(this, this.GetType(), "", "alert('Error in Load Student Details<br>" + ee.Message + "')", true);
        }
    }
    protected void lnk_logout_Click(object sender, EventArgs e)
    {
        Session.Abandon();
        Session.Clear();
        Response.Redirect("PVTadmissionindex.aspx");
    }

    protected void btn_print_Click(object sender, EventArgs e)
    {
        Response.Redirect("PVTadmissionform_print.aspx?rid=" + (uiHelper.encrypt(lbl_regid.Text)));
    }

    protected void btn_subject_Click(object sender, EventArgs e)
    {
        Response.Redirect("PVTadmissionform_print.aspx?rid=" + (uiHelper.encrypt(lbl_regid.Text)));
    }

    protected void btn_edit_Click(object sender, EventArgs e)
    {
        Response.Redirect("PVT_UG_admissionform_Details.aspx?rid=" + (uiHelper.encrypt(lbl_regid.Text)));
    }
    protected void btn_editpics_Click(object sender, EventArgs e)
    {
        Response.Redirect("PVTadmissionphoto.aspx?rid=" + uiHelper.encrypt(lbl_regid.Text));
    }

    private bool CheckOtherFees(int registrationId)
    {
        bool exists = false;
        string query = "SELECT COUNT(1) FROM TBL_COLLEGE_OTHER_FEES WHERE REGISTRATION_ID = 1015 AND STUDENT_TYPE = 'Private' AND FEES_PAID IS NOT NULL";

        using (SqlConnection con = new SqlConnection(Connection.My_Connection()))
        {
            using (SqlCommand cmd = new SqlCommand(query, con))
            {
                cmd.Parameters.AddWithValue("@REGISTRATION_ID", registrationId);
                con.Open();
                exists = Convert.ToInt32(cmd.ExecuteScalar()) > 0;
            }
        }
        return exists;
    }
    //protected void btn_OtherFeesReceipt_Click(object sender, EventArgs e)
    //{
    //    Response.Redirect("OtherFeesReceipt.aspx?rid=" + (uiHelper.encrypt(lbl_regid.Text)));
    //}

    protected void btn_OtherFeesReceipt_Click(object sender, EventArgs e)
    {
        try
        {
            string encryptedRegId = uiHelper.encrypt(lbl_regid.Text);

            string studentType = "Private";
             
            Response.Redirect("OtherFeesReceipt.aspx?rid=" + encryptedRegId + "&type=" + studentType, false);
        }
        catch (Exception ex)
        {
            ScriptManager.RegisterClientScriptBlock(this, this.GetType(), "", "alert('Error: " + ex.Message.Replace("'", "") + "')", true);
        }
    }

    private void CheckOtherFeesSection(int registrationId)
    {
        bool isFeesPaid = feeshelper.CheckOtherFees(registrationId, "Private");
        pnl_OtherFees.Visible = true;

        if (isFeesPaid)
        {
            dv_OtherFeesPending.Visible = false;
            dv_OtherFeesReceipt.Visible = true;
            div_atkt.Visible = false;
            div_atktmsg.Visible = false;
            div_ATKT_1.Visible = false;
            div_ATKT_3.Visible = false;
        }
        else
        {
            dv_OtherFeesPending.Visible = true;
            dv_OtherFeesReceipt.Visible = false;
            div_atkt.Visible = false;
            div_atktmsg.Visible = false;
            div_ATKT_1.Visible = false;
            div_ATKT_3.Visible = false;

            int semester = Convert.ToInt32(studentPart);

            if (semester >= 3)
            {
                div_atkt.Visible = true;
                div_atktmsg.Visible = true;
                div_ATKT_1.Visible = true;
            }

            if (semester >= 5)
            {
                div_atkt.Visible = true;
                div_atktmsg.Visible = true;
                div_ATKT_3.Visible = true;
            }

            // Razorpay Key
            otherFeesKey = Connection.paymentKey();

            // Initial Student Fee Record
            feeshelper.SaveInitialStudentFeeRecord(registrationId, "Private");
        }
    }
    protected void btnVerifyOtherFees_Click(object sender, EventArgs e)
    {
        string paymentId = hf_razorpay_payment_id.Value;
        string orderIdRes = hf_razorpay_order_id.Value;

        if (string.IsNullOrEmpty(paymentId) || string.IsNullOrEmpty(orderIdRes))
        {
            ScriptManager.RegisterClientScriptBlock(this, this.GetType(), "", "alert('Payment details missing. Please try again.')", true);
            return;
        }

        int regId = Convert.ToInt32(lbl_regid.Text);
         calculatedAmount = baseFeesAmount;

        if (!string.IsNullOrEmpty(hf_final_amount.Value))
        {
            int.TryParse(hf_final_amount.Value, out calculatedAmount);
        }

        string atktValue = "No";
        bool isSem1Yes = (div_ATKT_1.Visible && ddl_ATKT_1.SelectedValue == "Yes");
        bool isSem3Yes = (div_ATKT_3.Visible && ddl_ATKT_3.SelectedValue == "Yes");

        if (isSem1Yes && isSem3Yes)
        {
            calculatedAmount = 120;
            atktValue = "ATKT in 1st and 3rd";
        }
        else if (isSem1Yes)
        {
            calculatedAmount = 80;
            atktValue = "ATKT in 1st";
        }
        else if (isSem3Yes)
        {
            calculatedAmount = 80;
            atktValue = "ATKT in 3rd";
        }

        // Helper class ko call karna
        string signature = hf_razorpay_signature.Value;
        string errorMsg = "";
        bool isSuccess = FeesHelper.VerifyAndSaveOtherFees(regId, "Private", calculatedAmount, paymentId, orderIdRes, atktValue, signature, out errorMsg);

        if (isSuccess)
        {
            Response.Redirect(Request.RawUrl);
        }
        else
        {
            ScriptManager.RegisterClientScriptBlock(this, this.GetType(), "", "alert('Database Error: " + errorMsg.Replace("'", "").Replace("\r", "").Replace("\n", "") + "')", true);
        }
    }

    protected void btnCreateOtherOrder_Click(object sender, EventArgs e)
    {
        try
        {
            Getdetails();
            int semester = Convert.ToInt32(studentPart);
            int registrationId = Convert.ToInt32(lbl_regid.Text);
            int totalAmount = 40;
            string atktValue = "No";

            if (semester >= 3)
            {
                if (ddl_ATKT_1.SelectedValue != "Yes" && ddl_ATKT_1.SelectedValue != "No")
                {
                    ScriptManager.RegisterStartupScript(this, GetType(), "ATKT1", "alert('Please select ATKT Semester 1.');", true);
                    return;
                }

                if (ddl_ATKT_1.SelectedValue == "Yes")
                {
                    totalAmount += 40;
                    atktValue = "ATKT in 1st";
                }
            }

            if (semester >= 5)
            {
                if (ddl_ATKT_3.SelectedValue != "Yes" && ddl_ATKT_3.SelectedValue != "No")
                {
                    ScriptManager.RegisterStartupScript(this, GetType(), "ATKT3", "alert('Please select ATKT Semester 3.');", true);
                    return;
                }

                if (ddl_ATKT_3.SelectedValue == "Yes")
                {
                    totalAmount += 40;
                    atktValue = atktValue == "No" ? "ATKT in 3rd" : "ATKT in 1st and 3rd";
                }
            }

            int amountInPaise = totalAmount * 100;
            string key = Connection.paymentKey();
            string secret = Connection.paymentSecret();

            System.Net.ServicePointManager.SecurityProtocol = System.Net.SecurityProtocolType.Tls12;

            RazorpayClient client = new RazorpayClient(key, secret);

            Dictionary<string, object> options = new Dictionary<string, object>();
            options.Add("amount", amountInPaise);
            options.Add("currency", "INR");
            options.Add("receipt", "ROTH_" + registrationId + "_" + DateTime.Now.ToString("ddMMyyHHmmssfff"));
            options.Add("payment_capture", 1);

            // Create new Razorpay Order with calculated amount
            Razorpay.Api.Order order = client.Order.Create(options);
            string newOrderId = order["id"].ToString();

            Session["OtherFeesOrderId"] = newOrderId;
            Session["OtherFeesExpectedAmount"] = totalAmount;
            Session["OtherFeesATKT"] = atktValue;
            Session["OtherFeesRegistrationId"] = registrationId;

            otherFeesKey = key;
            otherFeesOrderId = newOrderId;
            hf_final_amount.Value = totalAmount.ToString();

            // Open Razorpay with new Order ID and exact amount
            string script = "openRazorpayPayment('" +
                HttpUtility.JavaScriptStringEncode(newOrderId) + "','" +
                HttpUtility.JavaScriptStringEncode(key) + "'," +
                amountInPaise + ");";

            ScriptManager.RegisterStartupScript(this, GetType(), "OpenRazorpay", script, true);
        }
        catch (Exception ex)
        {
            System.Diagnostics.Debug.WriteLine(ex.ToString());
            ScriptManager.RegisterStartupScript(this, GetType(), "OrderError", "alert('Unable to create payment order. Please try again.');", true);
        }
    }

}