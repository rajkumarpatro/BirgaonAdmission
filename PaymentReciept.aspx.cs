using Razorpay.Api;
using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;

public partial class PaymentReciept : System.Web.UI.Page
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
    public string JBS;
    public string GOVT;
    public string TOTAL_PD;
    public string TOTAL_AF;
    public string TOTAL_NON_GOVT;
    public string TOTAL;
    public string AmountInWords;
    public string receiptNumber;

    protected void Page_Load(object sender, EventArgs e)
    {
        if (!IsPostBack)
        {
            if (Request.QueryString["rid"] == null)
            {
                string paymentId = Request.Form["razorpay_payment_id"];
                string orderId = Request.Form["razorpay_order_id"];
                //Key and Secret from web.config file
                string key = Connection.paymentKey();
                string secret = Connection.paymentSecret(); 

                if (string.IsNullOrEmpty(paymentId))
                {
                    Response.Write("PaymentId NULL");
                    Response.End();
                }

                if (string.IsNullOrEmpty(orderId))
                {
                    Response.Write("OrderId NULL");
                    Response.End();
                }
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



                //if (universityApplicationNo == "")
                //{
                //    dv_app.Visible = false;
                //    dv_app1.Visible = false;
                //}
                //else
                //{
                //    dv_app.Visible = true;
                //    dv_app1.Visible = true;
                //}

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
                    string registrationYear = SqlHelper.ExecuteScalar(Connection.My_Connection(), CommandType.Text, "SELECT REGISTRATION_YEAR FROM TBL_REGISTRATION WHERE REGISTRATION_ID=" + registrationid).ToString();
                    int receiptCount = Convert.ToInt32(SqlHelper.ExecuteScalar(Connection.My_Connection(), CommandType.Text, "SELECT COUNT(REGISTRATION_ID) FROM TBL_REGISTRATION WHERE FEES_PAID IS NOT NULL AND REGISTRATION_YEAR=" + registrationYear));
                    string receiptNo = registrationYear + (receiptCount + 1).ToString("0000");

                    //Update Registraion Table
                    //string str_update = @"UPDATE TBL_REGISTRATION SET FEES_PAID='YES', FEES_DATE=GETDATE(), TRANSACTIONID='" + merchant_order_id + "',PAID_AMT=" + actualpaidamt + ", BALANCE_AMT=0 WHERE REGISTRATION_ID=" + registrationid + "";

                    string str_update = @"UPDATE TBL_REGISTRATION SET FEES_PAID='YES', FEES_DATE=GETDATE(), PAYMENT_RECIEPT_NUMBER='" + receiptNo + @"', TRANSACTIONID='" + merchant_order_id + @"', PAID_AMT=" + actualpaidamt + @", BALANCE_AMT=0 WHERE REGISTRATION_ID=" + registrationid;
                    SqlHelper.ExecuteNonQuery(Connection.My_Connection(), CommandType.Text, str_update);
                      
                    //Update Transaction Table
                    string str_update_transaction = @"UPDATE TBL_ADMISSION_TRANSACTION SET TRANSACTION_CHECK=1,TRANSACTION_STATUS='" + feesPaidStatus + "',TRANSACTION_END=GETDATE(),TRANSACTION_IN_PROCESS=1, RAZOR_PAYMENT_ID='" + paymentId + "' WHERE REGISTRATION_ID=" + registrationid + " and TRANSACTIONID='" + merchant_order_id + "'";
                    SqlHelper.ExecuteNonQuery(Connection.My_Connection(), CommandType.Text, str_update_transaction);

                    lbl_feespaidornot.Text = "Fees Paid";
                    lbl_note.Text = "रसीद की प्रति सम्हाल कर रखें आवश्यकता पड़ने पर रसीद  प्रस्तुत करना अनिवार्य  होगा |";

                    lbl_feespaidornot1.Text = "Fees Paid";
                    lbl_note1.Text = "रसीद की प्रति सम्हाल कर रखें आवश्यकता पड़ने पर रसीद  प्रस्तुत करना अनिवार्य  होगा |";

                    string registrationidcaptured = payment.Attributes["notes"]["registration_id"].ToString();

                    sp = new SqlParameter[1];

                    sp[0] = new SqlParameter("@REGISTRATION_ID", SqlDbType.Int);
                    sp[0].Value = Convert.ToInt32(registrationidcaptured);

                    DataTable dt_details = SqlHelper.ExecuteDataTable(Connection.My_Connection(), CommandType.StoredProcedure, "ADMISSION_DETAILS_BY_REGISTRATION_ID", sp);

                    //razorPaymentId = payment.Attributes["id"].ToString();
                    feesPaidStatus = "CAPTURED";
                    gender = dt_details.Rows[0]["GENDER"].ToString();
                    merchant_order_id = dt_details.Rows[0]["TRANSACTIONID"].ToString();
                    studentClass = dt_details.Rows[0]["COURSE_NAME"].ToString();
                    studentPart = dt_details.Rows[0]["PART"].ToString();
                    category = dt_details.Rows[0]["CATEGORY"].ToString();

                    feesTobePaid = dt_details.Rows[0]["PAID_AMT"].ToString();
                    int amount = Convert.ToInt32(feesTobePaid);
                    AmountInWords = NumberToWords(amount) + " Rupees Only";

                    paymentDate = dt_details.Rows[0]["FEES_DATE"].ToString();
                    paidAmt = dt_details.Rows[0]["PAID_AMT"].ToString();
                    studentName = dt_details.Rows[0]["STUDENT_NAME"].ToString();
                    fathersName = dt_details.Rows[0]["FATHERNAME"].ToString();
                    mobileNumber = dt_details.Rows[0]["MOBILENO"].ToString();
                    universityApplicationNo = dt_details.Rows[0]["UNIVERSITY_APPLICATION_NO"].ToString();
                    receiptNumber = dt_details.Rows[0]["PAYMENT_RECIEPT_NUMBER"].ToString();
                    permanentregistrationNumber = dt_details.Rows[0]["PERMANENT_REGISTRATION_NO"].ToString();
                    photopath = dt_details.Rows[0]["PHOTOPATH"].ToString();
                    JBS = dt_details.Rows[0]["JBS"].ToString();


                    int TF = Convert.ToInt32(dt_details.Rows[0]["TF"].ToString());
                    int LAB = Convert.ToInt32(dt_details.Rows[0]["LAB"].ToString());
                    int AD = Convert.ToInt32(dt_details.Rows[0]["AD"].ToString());
                    int ST = Convert.ToInt32(dt_details.Rows[0]["ST"].ToString());

                    //Start Govt Fees
                    int l_govt_total = TF + LAB + AD + ST;
                    GOVT = l_govt_total.ToString();

                    //Start PD Fees
                    int CS = Convert.ToInt32(dt_details.Rows[0]["CS"].ToString());
                    int CM = Convert.ToInt32(dt_details.Rows[0]["CM"].ToString());
                    int LIB = Convert.ToInt32(dt_details.Rows[0]["LIB"].ToString());
                    int PW = Convert.ToInt32(dt_details.Rows[0]["PW"].ToString());
                    int BS = Convert.ToInt32(dt_details.Rows[0]["BS"].ToString());
                    int DEV = Convert.ToInt32(dt_details.Rows[0]["DEV"].ToString());
                    int ID = Convert.ToInt32(dt_details.Rows[0]["ID"].ToString());
                    int RC = Convert.ToInt32(dt_details.Rows[0]["RC"].ToString());
                    int MAG = Convert.ToInt32(dt_details.Rows[0]["MAG"].ToString());
                    int IE = Convert.ToInt32(dt_details.Rows[0]["IE"].ToString());
                    int ENROLL = Convert.ToInt32(dt_details.Rows[0]["ENROLL"].ToString());
                    int USPS = Convert.ToInt32(dt_details.Rows[0]["USPS"].ToString());
                    int OP = Convert.ToInt32(dt_details.Rows[0]["OP"].ToString());

                    int l_total_pd = CS + CM + LIB + PW + BS + DEV + ID + RC + MAG + IE + ENROLL + USPS + OP;
                    TOTAL_PD = l_total_pd.ToString();

                    //Start AF Fees
                    int INFRA = Convert.ToInt32(dt_details.Rows[0]["INFRA"].ToString());
                    int SU = Convert.ToInt32(dt_details.Rows[0]["SU"].ToString());
                    int SHS = Convert.ToInt32(dt_details.Rows[0]["SHS"].ToString());
                    int PD = Convert.ToInt32(dt_details.Rows[0]["PD"].ToString());
                    int SS = Convert.ToInt32(dt_details.Rows[0]["SS"].ToString());
                    int DCF = Convert.ToInt32(dt_details.Rows[0]["DCF"].ToString());
                    int PDF = Convert.ToInt32(dt_details.Rows[0]["PDF"].ToString());
                    int l_AF_pd = INFRA + SU + SHS + PD + SS;
                    TOTAL_AF = l_AF_pd.ToString();

                    //Start NON GOVT Fees

                    int Migration = Convert.ToInt32(dt_details.Rows[0]["MIGRATION"].ToString());
                    int ForwdingFees = Convert.ToInt32(dt_details.Rows[0]["FORWARDINGFEES"].ToString());

                    int l_NON_GOVT = l_total_pd + l_AF_pd + Migration + ForwdingFees+ PDF+ DCF;
                    TOTAL_NON_GOVT = l_NON_GOVT.ToString();


                    //registrationid = dt_details.Rows[0]["registration_id"].ToString();

                    DateTime dt = DateTime.Parse(paymentDate); // or DateTime.TryParse if unsure of format
                    formattedDate = dt.ToString("dd-MM-yyyy");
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
                    lbl_note.Text = "ded to your account if not successfull within 5 days of payment. Please wait for 5 working days to check your status again";

                    lbl_feespaidornot1.Text = "Fees Paid & on hold";
                    lbl_feespaidornot1.ForeColor = System.Drawing.Color.Red;
                    lbl_note1.ForeColor = System.Drawing.Color.Red;
                    lbl_note1.Text = "If your money is deducted, it will be auto-refunded to your account if not successfull within 5 days of payment. Please wait for 5 working days to check your status again";
                    //dv_icard.Visible = false;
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
                    //dv_icard.Visible = false;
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
                int amount = Convert.ToInt32(feesTobePaid);
                AmountInWords = NumberToWords(amount) + " Rupees Only";

                paymentDate = dt_details.Rows[0]["FEES_DATE"].ToString();
                paidAmt = dt_details.Rows[0]["PAID_AMT"].ToString();
                studentName = dt_details.Rows[0]["STUDENT_NAME"].ToString();
                fathersName = dt_details.Rows[0]["FATHERNAME"].ToString();
                mobileNumber = dt_details.Rows[0]["MOBILENO"].ToString();
                universityApplicationNo = dt_details.Rows[0]["UNIVERSITY_APPLICATION_NO"].ToString();
                receiptNumber = dt_details.Rows[0]["PAYMENT_RECIEPT_NUMBER"].ToString();
                permanentregistrationNumber = dt_details.Rows[0]["PERMANENT_REGISTRATION_NO"].ToString();
                photopath = dt_details.Rows[0]["PHOTOPATH"].ToString();
                JBS = dt_details.Rows[0]["JBS"].ToString();
                

                int TF=Convert.ToInt32(dt_details.Rows[0]["TF"].ToString());
                int LAB = Convert.ToInt32(dt_details.Rows[0]["LAB"].ToString());
                int AD = Convert.ToInt32(dt_details.Rows[0]["AD"].ToString());
                int ST = Convert.ToInt32(dt_details.Rows[0]["ST"].ToString());

                //Start Govt Fees
                int l_govt_total = TF + LAB + AD + ST;
                GOVT = l_govt_total.ToString();

                //Start PD Fees
                int CS = Convert.ToInt32(dt_details.Rows[0]["CS"].ToString());
                int CM = Convert.ToInt32(dt_details.Rows[0]["CM"].ToString());
                int LIB = Convert.ToInt32(dt_details.Rows[0]["LIB"].ToString());
                int PW = Convert.ToInt32(dt_details.Rows[0]["PW"].ToString());
                int BS = Convert.ToInt32(dt_details.Rows[0]["BS"].ToString());
                int DEV = Convert.ToInt32(dt_details.Rows[0]["DEV"].ToString());
                int ID = Convert.ToInt32(dt_details.Rows[0]["ID"].ToString());
                int RC = Convert.ToInt32(dt_details.Rows[0]["RC"].ToString());
                int MAG = Convert.ToInt32(dt_details.Rows[0]["MAG"].ToString());
                int IE = Convert.ToInt32(dt_details.Rows[0]["IE"].ToString());
                int ENROLL = Convert.ToInt32(dt_details.Rows[0]["ENROLL"].ToString());
                int USPS = Convert.ToInt32(dt_details.Rows[0]["USPS"].ToString());
                int OP = Convert.ToInt32(dt_details.Rows[0]["OP"].ToString());

                int l_total_pd = CS + CM + LIB + PW + BS + DEV + ID + RC + MAG + IE + ENROLL + USPS + OP;
                TOTAL_PD = l_total_pd.ToString();

                //Start AF Fees
                int INFRA = Convert.ToInt32(dt_details.Rows[0]["INFRA"].ToString());
                int SU = Convert.ToInt32(dt_details.Rows[0]["SU"].ToString());
                int SHS = Convert.ToInt32(dt_details.Rows[0]["SHS"].ToString());
                int PD = Convert.ToInt32(dt_details.Rows[0]["PD"].ToString());
                int SS = Convert.ToInt32(dt_details.Rows[0]["SS"].ToString());
                int DCF = Convert.ToInt32(dt_details.Rows[0]["DCF"].ToString());
                int PDF = Convert.ToInt32(dt_details.Rows[0]["PDF"].ToString());
                int l_AF_pd = INFRA + SU + SHS + PD +SS;
                TOTAL_AF = l_AF_pd.ToString();

                //Start NON GOVT Fees
                int Migration = Convert.ToInt32(dt_details.Rows[0]["MIGRATION"].ToString());
                int ForwdingFees = Convert.ToInt32(dt_details.Rows[0]["FORWARDINGFEES"].ToString());

                int l_NON_GOVT = l_total_pd + l_AF_pd + Migration + ForwdingFees + PDF + DCF ;
                TOTAL_NON_GOVT = l_NON_GOVT.ToString();


                //registrationid = dt_details.Rows[0]["registration_id"].ToString();

                DateTime dt = DateTime.Parse(paymentDate); // or DateTime.TryParse if unsure of format
                formattedDate = dt.ToString("dd-MM-yyyy");

                //if (universityApplicationNo == "")
                //{
                //    dv_app.Visible = false;
                //}
                //else
                //{
                //    dv_app.Visible = true;
                //}

                if (feesPaidStatus == "CAPTURED")
                {
                    lbl_feespaidornot.Text = "Fees Paid";
                    lbl_note.Text = "रसीद की प्रति सम्हाल कर रखें आवश्यकता पड़ने पर रसीद  प्रस्तुत करना अनिवार्य  होगा |";

                    lbl_feespaidornot1.Text = "Fees Paid";
                    lbl_note1.Text = "रसीद की प्रति सम्हाल कर रखें आवश्यकता पड़ने पर रसीद  प्रस्तुत करना अनिवार्य  होगा |";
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
                   // dv_icard.Visible = false;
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
                   // dv_icard.Visible = false;
                }
            }
        }
    }

    private string GetPhotoPath(int regid)
    {
        return SqlHelper.ExecuteScalar(Connection.My_Connection(), CommandType.Text, "SELECT PHOTOPATH FROM TBL_REGISTRATION WHERE REGISTRATION_ID=" + regid).ToString();
    }

    public static string NumberToWords(int number)
    {
        if (number == 0)
            return "Zero";

        if (number < 0)
            return "Minus " + NumberToWords(Math.Abs(number));

        string words = "";

        if ((number / 1000000) > 0)
        {
            words += NumberToWords(number / 1000000) + " Million ";
            number %= 1000000;
        }

        if ((number / 1000) > 0)
        {
            words += NumberToWords(number / 1000) + " Thousand ";
            number %= 1000;
        }

        if ((number / 100) > 0)
        {
            words += NumberToWords(number / 100) + " Hundred ";
            number %= 100;
        }

        if (number > 0)
        {
            if (words != "")
                words += "";

            string[] unitsMap = { "", "One", "Two", "Three", "Four", "Five", "Six", "Seven", "Eight", "Nine", "Ten",
                          "Eleven", "Twelve", "Thirteen", "Fourteen", "Fifteen", "Sixteen",
                          "Seventeen", "Eighteen", "Nineteen" };

            string[] tensMap = { "", "", "Twenty", "Thirty", "Forty", "Fifty",
                         "Sixty", "Seventy", "Eighty", "Ninety" };

            if (number < 20)
                words += unitsMap[number];
            else
            {
                words += tensMap[number / 10];
                if ((number % 10) > 0)
                    words += " " + unitsMap[number % 10];
            }
        }

        return words.Trim();
    }
    private string GenerateReceiptNumber(int registrationYear)
    {
        string receiptNo = "";

        using (SqlConnection con = new SqlConnection(Connection.My_Connection()))
        {
            con.Open();

            string query = @"SELECT ISNULL(MAX(CAST(RIGHT(PAYMENT_RECIEPT_NUMBER,4) AS INT)),0)
                         FROM TBL_REGISTRATION
                         WHERE LEFT(PAYMENT_RECIEPT_NUMBER,4)=@Year";

            SqlCommand cmd = new SqlCommand(query, con);
            cmd.Parameters.AddWithValue("@Year", registrationYear);

            int lastNo = Convert.ToInt32(cmd.ExecuteScalar());

            receiptNo = registrationYear.ToString() + (lastNo + 1).ToString("0000");
        }

        return receiptNo;
    }

    protected void btn_back_Click(object sender, EventArgs e)
    {        
        Response.Redirect("Student.aspx?rid=" + Request.QueryString["rid"]);
    }
}