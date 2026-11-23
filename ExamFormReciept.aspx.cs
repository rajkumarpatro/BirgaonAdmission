using Razorpay.Api;
using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;

public partial class ExamFormReciept : System.Web.UI.Page
{
    UIHelper uiHelper = new UIHelper();
    SqlParameter[] sp = null;

    public string orderId;

    public string mothername;
    public string registrationid;
    public string studentStatus;
    public string registration_type;
    public string practical;
    public string practicalRegistration;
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

    public string paymentDate;
    public string formattedDate;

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
                merchant_order_id = payment.Attributes["notes"]["merchant_order_id"].ToString();

                studentName = payment.Attributes["notes"]["student_name"].ToString();
                registrationid = payment.Attributes["notes"]["registration_id"].ToString();
                registration_type = payment.Attributes["notes"]["registration_type"].ToString();
                studentStatus = payment.Attributes["notes"]["student_type"].ToString();
                fathersName = payment.Attributes["notes"]["father_name"].ToString();
                gender = payment.Attributes["notes"]["gender"].ToString();
                category = payment.Attributes["notes"]["category"].ToString();
                mobileNumber = payment.Attributes["notes"]["mobile_number"].ToString();
                studentClass = payment.Attributes["notes"]["student_class"].ToString();
                studentPart = payment.Attributes["notes"]["student_part"].ToString();
                feesTobePaid = payment.Attributes["notes"]["fees_tobe_paid"].ToString();
                paymentDate = payment.Attributes["notes"]["payment_date"].ToString();
                paidAmt = payment.Attributes["amount"].ToString();
                universityApplicationNo = payment.Attributes["notes"]["university_application"].ToString();
                

                sp = new SqlParameter[1];

                sp[0] = new SqlParameter("@REGISTRATION_ID", SqlDbType.Int);
                sp[0].Value = Convert.ToInt32(registrationid);

                DataTable dt_details = SqlHelper.ExecuteDataTable(Connection.My_Connection(), CommandType.StoredProcedure, "PRIVATE_EXAM_DETAILS_BY_REGISTRATION", sp);

                
                GECSUBJECT = dt_details.Rows[0]["GEC_SUBJECT_ID"].ToString();
                VACSUBJECT = dt_details.Rows[0]["VAC_SUBJECT_ID"].ToString();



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
                    string str_update = @"UPDATE TBL_EXAM_REGISTRATION SET FEES_PAID='YES', FEES_DATE=GETDATE(), TRANSACTIONID='" + merchant_order_id + "',PAID_AMT=" + actualpaidamt + " WHERE REGISTRATION_ID=" + registrationid + "";
                    SqlHelper.ExecuteNonQuery(Connection.My_Connection(), CommandType.Text, str_update);

                    //Update Transaction Table
                    string str_update_transaction = @"UPDATE TBL_EXAM_TRANSACTION SET TRANSACTION_CHECK=1,TRANSACTION_STATUS='" + feesPaidStatus + "',TRANSACTION_END=GETDATE(),TRANSACTION_IN_PROCESS=1, RAZOR_PAYMENT_ID='" + paymentId + "' WHERE REGISTRATION_ID=" + registrationid + " and TRANSACTIONID='" + merchant_order_id + "'";
                    SqlHelper.ExecuteNonQuery(Connection.My_Connection(), CommandType.Text, str_update_transaction);

                    lbl_feespaidornot.Text = "Fees Paid";
                    lbl_feespaidornot1.Text = "Fees Paid";
                    lbl_note.Text = "Your Payment is successfull, take a print of your reciept for future reference";
                    lbl_note1.Text = "Your Payment is successfull, take a print of your reciept for future reference";
                }
                else if (feesPaidStatus == "authorized")
                {
                    //Update Transaction Table
                    int transcationcheck = 0;

                    string str_update_transaction = @"UPDATE TBL_EXAM_TRANSACTION SET TRANSACTION_CHECK=" + transcationcheck + ",TRANSACTION_STATUS='" + feesPaidStatus + "' WHERE REGISTRATION_ID=" + registrationid + " and TRANSACTIONID='" + merchant_order_id + "'";
                    SqlHelper.ExecuteNonQuery(Connection.My_Connection(), CommandType.Text, str_update_transaction);

                    lbl_feespaidornot.Text = "Fees Paid & on hold";
                    lbl_feespaidornot.ForeColor = System.Drawing.Color.Red;

                    lbl_feespaidornot1.Text = "Fees Paid & on hold";
                    lbl_feespaidornot1.ForeColor = System.Drawing.Color.Red;

                    lbl_note.ForeColor = System.Drawing.Color.Red;
                    lbl_note.Text = "If your money is deducted, it will be auto-refunded to your account if not successfull within 5 days of payment. Please wait for 5 working days to check your status again";

                    lbl_note1.ForeColor = System.Drawing.Color.Red;
                    lbl_note1.Text = "If your money is deducted, it will be auto-refunded to your account if not successfull within 5 days of payment. Please wait for 5 working days to check your status again";
                }
                else if (feesPaidStatus == "failed")
                {
                    //Update Transaction Table
                    string str_update_transaction = @"UPDATE TBL_EXAM_TRANSACTION SET TRANSACTION_CHECK=1,TRANSACTION_STATUS='" + feesPaidStatus + "',TRANSACTION_END=GETDATE(),TRANSACTION_IN_PROCESS=1, RAZOR_PAYMENT_ID='" + paymentId + "' WHERE REGISTRATION_ID=" + registrationid + " and TRANSACTIONID='" + merchant_order_id + "'";
                    SqlHelper.ExecuteNonQuery(Connection.My_Connection(), CommandType.Text, str_update_transaction);

                    lbl_feespaidornot.Text = "Payment Failed";
                    lbl_feespaidornot.ForeColor = System.Drawing.Color.Red;

                    lbl_feespaidornot1.Text = "Payment Failed";
                    lbl_feespaidornot1.ForeColor = System.Drawing.Color.Red;

                    lbl_note.ForeColor = System.Drawing.Color.Red;
                    lbl_note.Text = "Your Payment is failed, please login again to make your payments";

                    lbl_note1.ForeColor = System.Drawing.Color.Red;
                    lbl_note1.Text = "Your Payment is failed, please login again to make your payments";
                }
            }
            else
            {
                registrationid = uiHelper.Decrypt(Request.QueryString["rid"].ToString());

                sp = new SqlParameter[1];

                sp[0] = new SqlParameter("@REGISTRATION_ID", SqlDbType.Int);
                sp[0].Value = Convert.ToInt32(registrationid);

                DataTable dt_details = SqlHelper.ExecuteDataTable(Connection.My_Connection(), CommandType.StoredProcedure, "PRIVATE_EXAM_DETAILS_BY_REGISTRATION", sp);
                GECSUBJECT = dt_details.Rows[0]["GEC_SUBJECT_ID"].ToString();
                VACSUBJECT = dt_details.Rows[0]["VAC_SUBJECT_ID"].ToString();
                //razorPaymentId = payment.Attributes["id"].ToString();
                string feespaid = dt_details.Rows[0]["FEES_PAID"].ToString().ToUpper();
                if (feespaid=="YES")
                {
                    feesPaidStatus = "CAPTURED";
                    btn_print.Visible = true;
                }
                else
                {
                    feesPaidStatus = "failed";
                    btn_print.Visible = false;
                }
                
                gender = dt_details.Rows[0]["GENDER"].ToString();
                merchant_order_id = dt_details.Rows[0]["TRANSACTIONID"].ToString();
                studentClass = dt_details.Rows[0]["COURSE_NAME"].ToString();
                universityApplicationNo = dt_details.Rows[0]["UNIVERSITY_APPILICATION_NO"].ToString();
                studentStatus = dt_details.Rows[0]["STUDENT_STATUS"].ToString();
                practical = dt_details.Rows[0]["PRACTICAL"].ToString();
                practicalRegistration = dt_details.Rows[0]["PRACTICAL_REGISTRATION_NO"].ToString();
                registration_type = dt_details.Rows[0]["REGISTRATION_TYPE"].ToString();
                studentPart = dt_details.Rows[0]["PART"].ToString();
                category = dt_details.Rows[0]["CATEGORY"].ToString();
                feesTobePaid = dt_details.Rows[0]["PAID_AMT"].ToString();
                paymentDate = dt_details.Rows[0]["FEES_DATE"].ToString();
                paidAmt = dt_details.Rows[0]["PAID_AMT"].ToString();
                studentName = dt_details.Rows[0]["STUDENT_NAME"].ToString();
                fathersName = dt_details.Rows[0]["FATHERNAME"].ToString();
                mothername = dt_details.Rows[0]["MOTHERNAME"].ToString();
                mobileNumber = dt_details.Rows[0]["MOBILENO"].ToString();
                dob = dt_details.Rows[0]["DOB"].ToString();


                try
                {
                    DateTime dt = DateTime.Parse(paymentDate); // or DateTime.TryParse if unsure of format
                    formattedDate = dt.ToString("dd-MM-yyyy HH:mm:ss");
                }
                catch
                {
                    formattedDate = DateTime.Now.ToString("dd-MM-yyyy HH:mm:ss");
                }



                if (feesPaidStatus == "CAPTURED")
                {
                    lbl_feespaidornot.Text = "Fees Paid";
                    lbl_feespaidornot1.Text = "Fees Paid";
                    lbl_note.Text = "Your Payment is successfull, take a print of your reciept for future reference";
                    lbl_note1.Text = "Your Payment is successfull, take a print of your reciept for future reference";
                }
                else if (feesPaidStatus == "authorized")
                {
                    
                    lbl_feespaidornot.Text = "Fees Paid & on hold";
                    lbl_feespaidornot.ForeColor = System.Drawing.Color.Red;

                    lbl_feespaidornot1.Text = "Fees Paid & on hold";
                    lbl_feespaidornot1.ForeColor = System.Drawing.Color.Red;

                    lbl_note.ForeColor = System.Drawing.Color.Red;
                    lbl_note.Text = "If your money is deducted, it will be auto-refunded to your account if not successfull within 5 days of payment. Please wait for 5 working days to check your status again";

                    lbl_note1.ForeColor = System.Drawing.Color.Red;
                    lbl_note1.Text = "If your money is deducted, it will be auto-refunded to your account if not successfull within 5 days of payment. Please wait for 5 working days to check your status again";
                }
                else if (feesPaidStatus == "failed")
                {
                    

                    lbl_feespaidornot.Text = "Payment Failed";
                    lbl_feespaidornot.ForeColor = System.Drawing.Color.Red;

                    lbl_feespaidornot1.Text = "Payment Failed";
                    lbl_feespaidornot1.ForeColor = System.Drawing.Color.Red;

                    lbl_note.ForeColor = System.Drawing.Color.Red;
                    lbl_note.Text = "Your Payment is failed, please login again to make your payments";

                    lbl_note1.ForeColor = System.Drawing.Color.Red;
                    lbl_note1.Text = "Your Payment is failed, please login again to make your payments";
                }
            }
        }
    }
}