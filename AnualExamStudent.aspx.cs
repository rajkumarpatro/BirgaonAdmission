using Razorpay.Api;
using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;

public partial class AnualExamStudent : System.Web.UI.Page
{
    SqlParameter[] sp = null;
    UIHelper uiHelper = new UIHelper();
    sql_operations op = new sql_operations();
    SendMsg msg = new SendMsg();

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

    public string subject1="";
    public string subject2="";
    public string subject3="";
    public string subject4="";
    public string subject5="";
    public string subject6="";
    public string gecsubject = "";
    public string vacsubject = "";
    public string classshortname = "";


    protected void Page_Load(object sender, EventArgs e)
    {
        if (!IsPostBack)
        {
            if (Request.QueryString["rid"] == null)
            {
                Response.Redirect("AnualExamStudent.aspx");
            }
            else
            {
                lbl_regid.Text = uiHelper.Decrypt(Request.QueryString["rid"].ToString());
                registrationid = lbl_regid.Text;
                merchant_order_id =lbl_regid.Text+ DateTime.Now.ToString("ddMMhhmmssfff");

                sp = new SqlParameter[1];

                sp[0] = new SqlParameter("@REGISTRATION_ID", SqlDbType.Int);
                sp[0].Value = Convert.ToInt32(lbl_regid.Text);

                DataTable dt_details = SqlHelper.ExecuteDataTable(Connection.My_Connection(), CommandType.StoredProcedure, "ANUAL_EXAM_DETAILS_BY_REGISTRATION", sp);


                emailId = "gdc.kohka@gmail.com";

                //permanentregistrationNumber = dt_details.Rows[0]["PERMANENT_REGISTRATION_NO"].ToString();
                studentName = dt_details.Rows[0]["STUDENT_NAME"].ToString();
                dob = dt_details.Rows[0]["DOB"].ToString();
                gender = dt_details.Rows[0]["GENDER"].ToString();
                fathersName = dt_details.Rows[0]["FATHERNAME"].ToString();
                mothername = dt_details.Rows[0]["MOTHERNAME"].ToString();
                studentStatus = dt_details.Rows[0]["STUDENT_STATUS"].ToString();
                category = dt_details.Rows[0]["CATEGORY"].ToString();
                mobileNumber = dt_details.Rows[0]["MOBILENO"].ToString();
                studentClass = dt_details.Rows[0]["COURSE_NAME"].ToString();
                classshortname = dt_details.Rows[0]["COURSE_SHORT_NAME"].ToString();
                studentPart = dt_details.Rows[0]["YEAR"].ToString();
                feesTobePaid = dt_details.Rows[0]["TOTAL_FEES"].ToString();
                registrationYear = dt_details.Rows[0]["REGISTRATION_YEAR"].ToString();
                universityApplicationNo = dt_details.Rows[0]["UNIVERSITY_APPILICATION_NO"].ToString();
                registration_type = dt_details.Rows[0]["REGISTRATION_TYPE"].ToString();
                practical = dt_details.Rows[0]["PRACTICAL"].ToString();
                practicalRegistration = dt_details.Rows[0]["PRACTICAL_REGISTRATION_NO"].ToString();
                feesPaidStatus = dt_details.Rows[0]["FEES_PAID"].ToString();
                gecsubject = dt_details.Rows[0]["GEC_SUBJECT_ID"].ToString();
                vacsubject = dt_details.Rows[0]["VAC_SUBJECT_ID"].ToString();


                if (feesPaidStatus.ToUpper() == "YES")
                {
                    btn_print.Visible = true;
                }
                else
                {
                    btn_print.Visible = false;
                }
                paidDate = dt_details.Rows[0]["FEES_DATE"].ToString();
                paidAmt = dt_details.Rows[0]["PAID_AMT"].ToString();
                paymentDate = DateTime.Now.ToString("dd-MM-yyyy").ToString();

                if (dt_details.Rows[0]["DOCUMENT_VERIFICATION"].ToString() == "NO")
                {
                    lbl_verify_padding.Visible = true;
                    lbl_verify_padding.Text = "Your Application is not verified, please visit to college to verify your application. Once your application will be verified, login again here to pay your fees";
                }
                else
                {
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
                        string key = Connection.paymentKey();
                        string secret = Connection.paymentSecret();

                        System.Net.ServicePointManager.SecurityProtocol = System.Net.SecurityProtocolType.Tls12;
                        RazorpayClient client = new RazorpayClient(key, secret);

                        Razorpay.Api.Order order = client.Order.Create(input);
                        orderId = order["id"].ToString();

                        string str_transaction = @"INSERT INTO [dbo].[TBL_EXAM_TRANSACTION] ([REGISTRATION_ID] ,[TRANSACTIONID],[AMT] ,[TRANSACTION_CHECK],[TRANSACTION_ATTEMPT] ,[REFUND],TRANSACTION_IN_PROCESS,RAZOR_ORDER_ID)
                                                VALUES (" + registrationid + " ,'" + merchant_order_id + "'," + feesTobePaid + ",0 ,GETDATE(),'No',0,'" + orderId + "')";
                        SqlHelper.ExecuteNonQuery(Connection.My_Connection(), CommandType.Text, str_transaction);
                    }
                    else
                    {
                        dv_fees.Visible = false;
                        dv_reciept.Visible = true;
                    }
                }
            }
        }
    }

    protected void btn_print_Click(object sender, EventArgs e)
    {
        Response.Redirect("AnualExamFormReciept.aspx?rid=" + (uiHelper.encrypt(lbl_regid.Text)));
    }

    protected void btn_edit_Click(object sender, EventArgs e)
    {
        Response.Redirect("AnualExamRegistration.aspx?rid=" + (uiHelper.encrypt(lbl_regid.Text)));
    }
 
}