using Razorpay.Api;
using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;

public partial class AnualExamStudent : System.Web.UI.Page
{
    SqlParameter[] sp = null;
    UIHelper uiHelper = new UIHelper();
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
    public string classshortname = "";

    protected void Page_Load(object sender, EventArgs e)
    {
        // Razorpay callback is posted back to this same page.
        if (Request.HttpMethod == "POST" &&
            !string.IsNullOrEmpty(Request.Form["razorpay_payment_id"]))
        {
            ProcessRazorpayPayment();
            return;
        }

        if (!IsPostBack)
        {
            try
            {
                if (Request.QueryString["rid"] == null)
                {
                    Response.Redirect("AnualExamStudent.aspx");
                    return;
                }

                registrationid = uiHelper.Decrypt(Request.QueryString["rid"]);
                int regId;
                if (!int.TryParse(registrationid, out regId) || regId <= 0)
                {
                    ShowMessage("Invalid Registration ID.");
                    return;
                }

                lbl_regid.Text = regId.ToString();
                LoadStudentDetails(regId);
            }
            catch (Exception ex)
            {
                ShowMessage("Error: " + ex.Message);
            }
        }
    }

    private void LoadStudentDetails(int regId)
    {
        sp = new SqlParameter[1];
        sp[0] = new SqlParameter("@REGISTRATION_ID", SqlDbType.Int);
        sp[0].Value = regId;

        DataTable dt_details = SqlHelper.ExecuteDataTable(
            Connection.My_Connection(),
            CommandType.StoredProcedure,
            "ANUAL_EXAM_DETAILS_BY_REGISTRATION",
            sp
        );

        if (dt_details == null || dt_details.Rows.Count == 0)
        {
            ShowMessage("Application details not found.");
            return;
        }

        DataRow dr = dt_details.Rows[0];
        registrationid = dr["REGISTRATION_ID"].ToString();
        universityApplicationNo = dr["UNIVERSITY_APPILICATION_NO"].ToString();
        studentStatus = dr["STUDENT_TYPE"].ToString();
        registration_type = dr["REGISTRATION_TYPE"].ToString();
        studentName = dr["STUDENT_NAME"].ToString();
        dob = dr["DOB"].ToString();
        gender = dr["GENDER"].ToString();
        fathersName = dr["FATHERNAME"].ToString();
        mothername = dr["MOTHERNAME"].ToString();
        category = dr["CATEGORY"].ToString();
        mobileNumber = dr["MOBILENO"].ToString();
        emailId = dr["EMAIL"].ToString();
        studentClass = dr["COURSE_NAME"].ToString();
        classshortname = dr["COURSE_SHORT_NAME"].ToString();
        studentPart = dr["YEAR"].ToString();
        registrationYear = dr["REGISTRATION_YEAR"].ToString();
        feesTobePaid = dr["TOTAL_FEES"].ToString();
        feesPaidStatus = dr["FEES_PAID"].ToString();

        if (dr.Table.Columns.Contains("PRACTICAL"))
            practical = dr["PRACTICAL"].ToString();
        if (dr.Table.Columns.Contains("PRACTICAL_REGISTRATION_NO"))
            practicalRegistration = dr["PRACTICAL_REGISTRATION_NO"].ToString();
        if (dr.Table.Columns.Contains("FEES_DATE") && dr["FEES_DATE"] != DBNull.Value)
            paidDate = Convert.ToDateTime(dr["FEES_DATE"]).ToString("dd-MM-yyyy");
        if (dr.Table.Columns.Contains("PAID_AMT") && dr["PAID_AMT"] != DBNull.Value)
            paidAmt = dr["PAID_AMT"].ToString();

        paymentDate = DateTime.Now.ToString("dd-MM-yyyy");
        if (string.IsNullOrEmpty(emailId))
            emailId = "gdc.kohka@gmail.com";

        if (feesPaidStatus.ToUpper() == "YES")
        {
            btn_print.Visible = true;
            dv_fees.Visible = false;
            dv_reciept.Visible = true;
            return;
        }

        btn_print.Visible = false;
        if (dr.Table.Columns.Contains("DOCUMENT_ACCEPT") &&
            dr["DOCUMENT_ACCEPT"].ToString().Trim().ToUpper() == "YES")
        {
            dv_fees.Visible = true;
            dv_reciept.Visible = false;
            CreateRazorpayOrder(regId);
        }
        else
        {
            lbl_verify_padding.Visible = true;
            lbl_verify_padding.Text = "Your application is not verified. Please visit college for verification.";
            dv_fees.Visible = false;
            dv_reciept.Visible = false;
        }
    }

    private void CreateRazorpayOrder(int regId)
    {
        int totalFees;
        if (!int.TryParse(feesTobePaid, out totalFees) || totalFees <= 0)
        {
            ShowMessage("Invalid fees amount.");
            return;
        }

        int amountInPaise = checked(totalFees * 100);
        merchant_order_id = Guid.NewGuid().ToString("N").Substring(0, 20);

        Dictionary<string, object> input = new Dictionary<string, object>();
        input.Add("amount", amountInPaise);
        input.Add("currency", "INR");
        input.Add("receipt", merchant_order_id);
        input.Add("payment_capture", 1);

        System.Net.ServicePointManager.SecurityProtocol = System.Net.SecurityProtocolType.Tls12;
        RazorpayClient client = new RazorpayClient(Connection.paymentKey(), Connection.paymentSecret());
        Razorpay.Api.Order order = client.Order.Create(input);
        orderId = order["id"].ToString();

        string query = @"INSERT INTO TBL_ANUAL_EXAM_TRANSACTION
            (REGISTRATION_ID, TRANSACTIONID, AMT, TRANSACTION_CHECK,
             TRANSACTION_ATTEMPT, REFUND, TRANSACTION_IN_PROCESS, RAZOR_ORDER_ID)
            VALUES
            (@REGISTRATION_ID, @TRANSACTIONID, @AMT, 0,
             GETDATE(), 'No', 0, @RAZOR_ORDER_ID)";

        using (SqlConnection con = new SqlConnection(Connection.My_Connection()))
        using (SqlCommand cmd = new SqlCommand(query, con))
        {
            cmd.Parameters.Add("@REGISTRATION_ID", SqlDbType.Int).Value = regId;
            cmd.Parameters.Add("@TRANSACTIONID", SqlDbType.VarChar, 20).Value = merchant_order_id;
            cmd.Parameters.Add("@AMT", SqlDbType.Int).Value = totalFees; // Database amount is in rupees.
            cmd.Parameters.Add("@RAZOR_ORDER_ID", SqlDbType.VarChar, 200).Value = orderId;
            con.Open();
            cmd.ExecuteNonQuery();
        }
    }

    private void ProcessRazorpayPayment()
    {
        string paymentId = Request.Form["razorpay_payment_id"];
        string razorOrderId = Request.Form["razorpay_order_id"];
        string signature = Request.Form["razorpay_signature"];

        try
        {
            if (string.IsNullOrEmpty(paymentId) || string.IsNullOrEmpty(razorOrderId) || string.IsNullOrEmpty(signature))
            {
                ShowMessage("Razorpay payment details are missing. Please contact the college office before trying again.");
                return;
            }

            Dictionary<string, string> attributes = new Dictionary<string, string>();
            attributes.Add("razorpay_payment_id", paymentId);
            attributes.Add("razorpay_order_id", razorOrderId);
            attributes.Add("razorpay_signature", signature);
            Utils.verifyPaymentSignature(attributes);

            System.Net.ServicePointManager.SecurityProtocol = System.Net.SecurityProtocolType.Tls12;
            RazorpayClient client = new RazorpayClient(Connection.paymentKey(), Connection.paymentSecret());
            Payment payment = client.Payment.Fetch(paymentId);

            string paymentStatus = payment.Attributes["status"].ToString().ToLower();
            string fetchedOrderId = payment.Attributes["order_id"].ToString();
            long amountInPaise = Convert.ToInt64(payment.Attributes["amount"].ToString());

            if (fetchedOrderId != razorOrderId)
                throw new Exception("Payment order ID does not match.");

            if (paymentStatus != "captured")
            {
                UpdateNonCapturedTransaction(razorOrderId, paymentId, paymentStatus);
                ShowMessage("Payment status is '" + paymentStatus + "'. Fees will be marked paid only after Razorpay confirms captured status. Please contact the college office if amount was debited.");
                return;
            }

            int regId = 0;
            int amountInRupees = 0;
            string merchantTransactionId = "";
            bool alreadyPaid = false;

            using (SqlConnection con = new SqlConnection(Connection.My_Connection()))
            {
                con.Open();
                using (SqlTransaction sqlTran = con.BeginTransaction())
                {
                    try
                    {
                        string selectQuery = @"SELECT REGISTRATION_ID, TRANSACTIONID, AMT
                            FROM TBL_ANUAL_EXAM_TRANSACTION WITH (UPDLOCK, HOLDLOCK)
                            WHERE RAZOR_ORDER_ID = @ORDER_ID";

                        using (SqlCommand cmd = new SqlCommand(selectQuery, con, sqlTran))
                        {
                            cmd.Parameters.Add("@ORDER_ID", SqlDbType.VarChar, 200).Value = razorOrderId;
                            using (SqlDataReader reader = cmd.ExecuteReader())
                            {
                                if (!reader.Read())
                                    throw new Exception("Matching Razorpay order was not found in the transaction table.");

                                regId = Convert.ToInt32(reader["REGISTRATION_ID"]);
                                merchantTransactionId = reader["TRANSACTIONID"].ToString();
                                amountInRupees = Convert.ToInt32(reader["AMT"]);
                            }
                        }

                        if (amountInPaise != Convert.ToInt64(amountInRupees) * 100)
                            throw new Exception("Payment amount does not match the examination fees.");

                        using (SqlCommand cmd = new SqlCommand(
                            "SELECT FEES_PAID FROM TBL_ANUAL_EXAM_REGISTRATION WITH (UPDLOCK, HOLDLOCK) WHERE REGISTRATION_ID=@REGISTRATION_ID",
                            con, sqlTran))
                        {
                            cmd.Parameters.Add("@REGISTRATION_ID", SqlDbType.Int).Value = regId;
                            object paidValue = cmd.ExecuteScalar();
                            if (paidValue == null)
                                throw new Exception("Registration record was not found.");

                            alreadyPaid = paidValue != DBNull.Value && paidValue.ToString().Trim().ToUpper() == "YES";
                        }

                        if (!alreadyPaid)
                        {
                            string updateTransaction = @"UPDATE TBL_ANUAL_EXAM_TRANSACTION
                                SET TRANSACTION_CHECK=1,
                                    TRANSACTION_STATUS='captured',
                                    TRANSACTION_END=GETDATE(),
                                    TRANSACTION_IN_PROCESS=0,
                                    RAZOR_PAYMENT_ID=@PAYMENT_ID
                                WHERE RAZOR_ORDER_ID=@ORDER_ID";

                            using (SqlCommand cmd = new SqlCommand(updateTransaction, con, sqlTran))
                            {
                                cmd.Parameters.Add("@PAYMENT_ID", SqlDbType.VarChar, 200).Value = paymentId;
                                cmd.Parameters.Add("@ORDER_ID", SqlDbType.VarChar, 200).Value = razorOrderId;
                                if (cmd.ExecuteNonQuery() == 0)
                                    throw new Exception("Transaction row could not be updated.");
                            }

                            string updateRegistration = @"UPDATE TBL_ANUAL_EXAM_REGISTRATION
                                SET FEES_PAID='YES',
                                    FEES_DATE=GETDATE(),
                                    PAID_AMT=@PAID_AMT,
                                    TRANSACTIONID=@TRANSACTIONID
                                WHERE REGISTRATION_ID=@REGISTRATION_ID";

                            using (SqlCommand cmd = new SqlCommand(updateRegistration, con, sqlTran))
                            {
                                cmd.Parameters.Add("@PAID_AMT", SqlDbType.Int).Value = amountInRupees;
                                cmd.Parameters.Add("@TRANSACTIONID", SqlDbType.VarChar, 20).Value = merchantTransactionId;
                                cmd.Parameters.Add("@REGISTRATION_ID", SqlDbType.Int).Value = regId;
                                if (cmd.ExecuteNonQuery() == 0)
                                    throw new Exception("Registration payment details could not be updated.");
                            }
                        }
                        else
                        {
                            // Idempotent callback: do not update the registration a second time.
                            using (SqlCommand cmd = new SqlCommand(
                                @"UPDATE TBL_ANUAL_EXAM_TRANSACTION
                                  SET TRANSACTION_CHECK=1, TRANSACTION_STATUS='captured',
                                      TRANSACTION_END=ISNULL(TRANSACTION_END, GETDATE()),
                                      TRANSACTION_IN_PROCESS=0, RAZOR_PAYMENT_ID=@PAYMENT_ID
                                  WHERE RAZOR_ORDER_ID=@ORDER_ID",
                                con, sqlTran))
                            {
                                cmd.Parameters.Add("@PAYMENT_ID", SqlDbType.VarChar, 200).Value = paymentId;
                                cmd.Parameters.Add("@ORDER_ID", SqlDbType.VarChar, 200).Value = razorOrderId;
                                cmd.ExecuteNonQuery();
                            }
                        }

                        sqlTran.Commit();
                    }
                    catch
                    {
                        sqlTran.Rollback();
                        throw;
                    }
                }
            }

            Response.Redirect("AnualExamFormReciept.aspx?rid=" + uiHelper.encrypt(regId.ToString()), false);
            Context.ApplicationInstance.CompleteRequest();
        }
        catch (Exception ex)
        {
            ShowMessage("Payment processing error: " + ex.Message);
        }
    }

    private void UpdateNonCapturedTransaction(string razorOrderId, string paymentId, string status)
    {
        string query = @"UPDATE TBL_ANUAL_EXAM_TRANSACTION
            SET TRANSACTION_STATUS=@STATUS,
                RAZOR_PAYMENT_ID=@PAYMENT_ID,
                TRANSACTION_END=GETDATE()
            WHERE RAZOR_ORDER_ID=@ORDER_ID";

        using (SqlConnection con = new SqlConnection(Connection.My_Connection()))
        using (SqlCommand cmd = new SqlCommand(query, con))
        {
            cmd.Parameters.Add("@STATUS", SqlDbType.VarChar, 200).Value = status;
            cmd.Parameters.Add("@PAYMENT_ID", SqlDbType.VarChar, 200).Value = paymentId;
            cmd.Parameters.Add("@ORDER_ID", SqlDbType.VarChar, 200).Value = razorOrderId;
            con.Open();
            cmd.ExecuteNonQuery();
        }
    }

    private void ShowMessage(string message)
    {
        lbl_verify_padding.Visible = true;
        lbl_verify_padding.Text = message;
        dv_fees.Visible = false;
        dv_reciept.Visible = false;
        btn_print.Visible = false;
    }

    protected void btn_print_Click(object sender, EventArgs e)
    {
        Response.Redirect("AnualExamFormReciept.aspx?rid=" + uiHelper.encrypt(lbl_regid.Text));
    }

    protected void btn_edit_Click(object sender, EventArgs e)
    {
        Response.Redirect("AnualExamRegistration.aspx?rid=" + uiHelper.encrypt(lbl_regid.Text));
    }
}
