using Razorpay.Api;
using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

public partial class PaymentRecieptold : System.Web.UI.Page
{
    UIHelper uiHelper = new UIHelper();
    SqlParameter[] sp = null;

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
    public string photopath;
    public string formattedDate;

    public string paymentDate;

    public string razorPaymentId;

    protected void Page_Load(object sender, EventArgs e)
    {
        if(!IsPostBack)
        {
            if(Request.QueryString["rid"]==null)
            {
                string paymentId = Request.Form["razorpay_payment_id"];
                string orderId = Request.Form["razorpay_order_id"];
                //Key and Secret from web.config file
                string key = Connection.paymentKey();
                string secret = Connection.paymentSecret();

                RazorpayClient client = new RazorpayClient(key, secret);
                Payment payment = client.Payment.Fetch(paymentId);
                Order orderdata = client.Order.Fetch(orderId);
                var a = orderdata.Payments();

                razorPaymentId = payment.Attributes["id"].ToString();
                feesPaidStatus = payment.Attributes["status"].ToString();
                gender = payment.Attributes["notes"]["gender"].ToString();
                merchant_order_id = payment.Attributes["notes"]["merchant_order_id"].ToString();
                studentClass = payment.Attributes["notes"]["student_class"].ToString();
                studentPart = payment.Attributes["notes"]["student_part"].ToString();
                category = payment.Attributes["notes"]["category"].ToString();
                feesTobePaid = payment.Attributes["notes"]["fees_tobe_paid"].ToString();
                paymentDate = payment.Attributes["notes"]["payment_date"].ToString();
                paidAmt = payment.Attributes["amount"].ToString();
                studentName = payment.Attributes["notes"]["student_name"].ToString();
                fathersName = payment.Attributes["notes"]["father_name"].ToString();
                mobileNumber = payment.Attributes["notes"]["mobile_number"].ToString();
                universityApplicationNo = payment.Attributes["notes"]["university_application"].ToString();
                permanentregistrationNumber = payment.Attributes["notes"]["permanent_registration_number"].ToString();
                registrationid = payment.Attributes["notes"]["registration_id"].ToString();
                photopath = GetPhotoPath(Convert.ToInt32(registrationid));

                try
                {
                    DateTime dt = DateTime.Parse(paymentDate); // or DateTime.TryParse if unsure of format
                    formattedDate = dt.ToString("dd-MM-yyyy");
                }
                catch
                {
                    formattedDate = DateTime.Now.ToString("dd-MM-yyyy");
                }
                
                

                if (universityApplicationNo == "") 
                {
                    dv_app.Visible = false;
                    dv_app1.Visible = false;
                }
                else
                {
                    dv_app.Visible = true;
                    dv_app1.Visible = true;
                }

                Dictionary<string, object> input = new Dictionary<string, object>();
                input.Add("amount", paidAmt); // this amount should be same as transaction amount



                Dictionary<string, string> attributes = new Dictionary<string, string>();

                attributes.Add("razorpay_payment_id", paymentId);
                attributes.Add("razorpay_order_id", Request.Form["razorpay_order_id"]);
                attributes.Add("razorpay_signature", Request.Form["razorpay_signature"]);

                Utils.verifyPaymentSignature(attributes);

                //          Please use below code to refund the payment   
                //          Refund refund = new Razorpay.Api.Payment((string) paymentId).Refund();


                Console.WriteLine(paymentId);
                lbl_msg.Text = paymentId;

                int actualpaidamt = Convert.ToInt32(paidAmt) / 100;

                if (feesPaidStatus == "captured")
                {
                    //Update Registraion Table
                    string str_update = @"UPDATE TBL_REGISTRATION SET FEES_PAID='YES', FEES_DATE=GETDATE(), TRANSACTIONID='" + merchant_order_id + "',PAID_AMT=" + actualpaidamt + ", BALANCE_AMT=0 WHERE REGISTRATION_ID=" + registrationid + "";
                    SqlHelper.ExecuteNonQuery(Connection.My_Connection(), CommandType.Text, str_update);

                    //Update Transaction Table
                    string str_update_transaction = @"UPDATE TBL_ADMISSION_TRANSACTION SET TRANSACTION_CHECK=1,TRANSACTION_STATUS='" + feesPaidStatus + "',TRANSACTION_END=GETDATE(),TRANSACTION_IN_PROCESS=1, RAZOR_PAYMENT_ID='" + paymentId + "' WHERE REGISTRATION_ID=" + registrationid + " and TRANSACTIONID='" + merchant_order_id + "'";
                    SqlHelper.ExecuteNonQuery(Connection.My_Connection(), CommandType.Text, str_update_transaction);

                    lbl_feespaidornot.Text = "Fees Paid";
                    lbl_note.Text = "Your Payment is successfull, take a print of your reciept for future reference";

                    lbl_feespaidornot1.Text = "Fees Paid";
                    lbl_note1.Text = "Your Payment is successfull, take a print of your reciept for future reference";
                }
                else if (feesPaidStatus == "authorized")
                {
                    //Update Transaction Table
                    int transcationcheck = 0;

                    string str_update_transaction = @"UPDATE TBL_ADMISSION_TRANSACTION SET TRANSACTION_CHECK=" + transcationcheck + ",TRANSACTION_STATUS='" + feesPaidStatus + "' WHERE REGISTRATION_ID=" + registrationid + " and TRANSACTIONID='" + merchant_order_id + "'";
                    SqlHelper.ExecuteNonQuery(Connection.My_Connection(), CommandType.Text, str_update_transaction);

                    lbl_feespaidornot.Text = "Fees Paid & on hold";
                    lbl_feespaidornot.ForeColor = System.Drawing.Color.Red;
                    lbl_note.ForeColor = System.Drawing.Color.Red;
                    lbl_note.Text = "If your money is deducted, it will be auto-refunded to your account if not successfull within 5 days of payment. Please wait for 5 working days to check your status again";

                    lbl_feespaidornot1.Text = "Fees Paid & on hold";
                    lbl_feespaidornot1.ForeColor = System.Drawing.Color.Red;
                    lbl_note1.ForeColor = System.Drawing.Color.Red;
                    lbl_note1.Text = "If your money is deducted, it will be auto-refunded to your account if not successfull within 5 days of payment. Please wait for 5 working days to check your status again";
                    dv_icard.Visible = false;
                }
                else if (feesPaidStatus == "failed")
                {
                    //Update Transaction Table
                    string str_update_transaction = @"UPDATE TBL_ADMISSION_TRANSACTION SET TRANSACTION_CHECK=1,TRANSACTION_STATUS='" + feesPaidStatus + "',TRANSACTION_END=GETDATE(),TRANSACTION_IN_PROCESS=1, RAZOR_PAYMENT_ID='" + paymentId + "' WHERE REGISTRATION_ID=" + registrationid + " and TRANSACTIONID='" + merchant_order_id + "'";
                    SqlHelper.ExecuteNonQuery(Connection.My_Connection(), CommandType.Text, str_update_transaction);

                    lbl_feespaidornot.Text = "Payment Failed";
                    lbl_feespaidornot.ForeColor = System.Drawing.Color.Red;
                    lbl_note.ForeColor = System.Drawing.Color.Red;
                    lbl_note.Text = "Your Payment is failed, please login again to make your payments";

                    lbl_feespaidornot1.Text = "Payment Failed";
                    lbl_feespaidornot1.ForeColor = System.Drawing.Color.Red;
                    lbl_note1.ForeColor = System.Drawing.Color.Red;
                    lbl_note1.Text = "Your Payment is failed, please login again to make your payments";
                    dv_icard.Visible = false;
                }
            }
            else
            {
                registrationid = uiHelper.Decrypt(Request.QueryString["rid"].ToString());

                sp = new SqlParameter[1];

                sp[0] = new SqlParameter("@REGISTRATION_ID", SqlDbType.Int);
                sp[0].Value = Convert.ToInt32(registrationid);

                DataTable dt_details = SqlHelper.ExecuteDataTable(Connection.My_Connection(), CommandType.StoredProcedure, "ADMISSION_DETAILS_BY_REGISTRATION_ID", sp);

                //razorPaymentId = payment.Attributes["id"].ToString();
                feesPaidStatus = "CAPTURED";
                gender = dt_details.Rows[0]["GENDER"].ToString();
                merchant_order_id = dt_details.Rows[0]["TRANSACTIONID"].ToString();
                studentClass = dt_details.Rows[0]["COURSE_NAME"].ToString();
                studentPart = dt_details.Rows[0]["PART"].ToString();
                category = dt_details.Rows[0]["CATEGORY"].ToString();
                feesTobePaid = dt_details.Rows[0]["PAID_AMT"].ToString();
                paymentDate = dt_details.Rows[0]["FEES_DATE"].ToString();
                paidAmt = dt_details.Rows[0]["PAID_AMT"].ToString();
                studentName = dt_details.Rows[0]["STUDENT_NAME"].ToString();
                fathersName = dt_details.Rows[0]["FATHERNAME"].ToString();
                mobileNumber = dt_details.Rows[0]["MOBILENO"].ToString();
                universityApplicationNo = dt_details.Rows[0]["UNIVERSITY_APPLICATION_NO"].ToString();
                permanentregistrationNumber = dt_details.Rows[0]["PERMANENT_REGISTRATION_NO"].ToString();
                photopath = dt_details.Rows[0]["PHOTOPATH"].ToString();
                //registrationid = dt_details.Rows[0]["registration_id"].ToString();

                DateTime dt = DateTime.Parse(paymentDate); // or DateTime.TryParse if unsure of format
                formattedDate = dt.ToString("dd-MM-yyyy");

                if (universityApplicationNo == "")
                {
                    dv_app.Visible = false;
                }
                else
                {
                    dv_app.Visible = true;
                }

                if (feesPaidStatus == "CAPTURED")
                {
                    lbl_feespaidornot.Text = "Fees Paid";
                    lbl_note.Text = "Your Payment is successfull, take a print of your reciept for future reference";

                    lbl_feespaidornot1.Text = "Fees Paid";
                    lbl_note1.Text = "Your Payment is successfull, take a print of your reciept for future reference";
                }
                else if (feesPaidStatus == "authorized")
                {
                    
                    lbl_feespaidornot.Text = "Fees Paid & on hold";
                    lbl_feespaidornot.ForeColor = System.Drawing.Color.Red;
                    lbl_note.ForeColor = System.Drawing.Color.Red;
                    lbl_note.Text = "If your money is deducted, it will be auto-refunded to your account if not successfull within 5 days of payment. Please wait for 5 working days to check your status again";

                    lbl_feespaidornot1.Text = "Fees Paid & on hold";
                    lbl_feespaidornot1.ForeColor = System.Drawing.Color.Red;
                    lbl_note1.ForeColor = System.Drawing.Color.Red;
                    lbl_note1.Text = "If your money is deducted, it will be auto-refunded to your account if not successfull within 5 days of payment. Please wait for 5 working days to check your status again";
                    dv_icard.Visible = false;
                }
                else if (feesPaidStatus == "failed")
                {                  
                    lbl_feespaidornot.Text = "Payment Failed";
                    lbl_feespaidornot.ForeColor = System.Drawing.Color.Red;
                    lbl_note.ForeColor = System.Drawing.Color.Red;
                    lbl_note.Text = "Your Payment is failed, please login again to make your payments";

                    lbl_feespaidornot1.Text = "Payment Failed";
                    lbl_feespaidornot1.ForeColor = System.Drawing.Color.Red;
                    lbl_note1.ForeColor = System.Drawing.Color.Red;
                    lbl_note1.Text = "Your Payment is failed, please login again to make your payments";
                    dv_icard.Visible = false;
                }
            }
        }
    }

    private string GetPhotoPath(int regid)
    {
        return SqlHelper.ExecuteScalar(Connection.My_Connection(), CommandType.Text, "SELECT PHOTOPATH FROM TBL_REGISTRATION WHERE REGISTRATION_ID="+ regid).ToString();
    }
}