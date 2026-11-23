using Razorpay.Api;
using System;
using System.Collections.Generic;
using System.Data;

public partial class Test : System.Web.UI.Page
{
    SendMsg msg = new SendMsg();
    protected void Page_Load(object sender, EventArgs e)
    {
        CheckPaymentStatus();
    }

    protected void CheckPaymentStatus()
    {
        //string query = @"SELECT top 10 REGISTRATION_ID,RAZOR_ORDER_ID,AMT FROM [dbo].[TBL_ADMISSION_TRANSACTION] WHERE 
        //                    REGISTRATION_ID NOT IN(SELECT REGISTRATION_ID FROM TBL_ADMISSION_TRANSACTION WHERE TRANSACTION_STATUS = 'captured') AND
        //                    TRANSACTION_IN_PROCESS = 0 AND DATEDIFF(MINUTE, TRANSACTION_ATTEMPT , GETDATE())> 10 ";

        //int id = 3025; //test id
        //int id = 1201; //live id

        string query = @"SELECT TOP 1000 REGISTRATION_ID,RAZOR_ORDER_ID,AMT FROM [dbo].[TBL_ADMISSION_TRANSACTION] WHERE 
                     REGISTRATION_ID NOT IN(SELECT REGISTRATION_ID FROM TBL_REGISTRATION WHERE FEES_PAID = 'YES') AND
                     TRANSACTION_IN_PROCESS = 0 AND DATEDIFF(MINUTE, TRANSACTION_ATTEMPT , GETDATE())> 10";

        DataTable dtUncheckedRecord = SqlHelper.ExecuteDataTable(Connection.My_Connection(), CommandType.Text, query);

        foreach(DataRow dr in dtUncheckedRecord.Rows)
        {

            string orderId = dr["RAZOR_ORDER_ID"].ToString();

            Dictionary<string, object> input = new Dictionary<string, object>();

            string amt1 = dr["AMT"].ToString();
            int amount = Convert.ToInt32(amt1) * 100;

            input.Add("amount", amount); // this amount should be same as transaction amount

            //Key and Secret from web.config file
            string key = Connection.paymentKey();
            string secret = Connection.paymentSecret();

            RazorpayClient client = new RazorpayClient(key, secret);

            Order orderdata = client.Order.Fetch(orderId);
            var payment = orderdata.Payments();

            string paymentStatus = orderdata.Attributes["status"].ToString();
            string recieptId = orderdata.Attributes["receipt"].ToString();

            if (paymentStatus == "paid")
            {
                string razorPaymentId = payment[0].Attributes["id"].ToString();
                string feesPaidStatus = payment[0].Attributes["status"].ToString();
                string merchant_order_id = payment[0].Attributes["notes"]["merchant_order_id"].ToString();
                string feesTobePaid = payment[0].Attributes["notes"]["fees_tobe_paid"].ToString();
                string paymentDate = payment[0].Attributes["notes"]["payment_date"].ToString();
                string paidAmt = payment[0].Attributes["amount"].ToString();
                string mobileNumber = payment[0].Attributes["notes"]["mobile_number"].ToString();
                string registrationid = payment[0].Attributes["notes"]["registration_id"].ToString();

                //Update Registraion Table
                string str_update = @"UPDATE TBL_REGISTRATION SET FEES_PAID='YES', FEES_DATE='"+ DateTime.ParseExact(paymentDate, "dd-MM-yyyy", System.Globalization.CultureInfo.InvariantCulture) + "', TRANSACTIONID='" + merchant_order_id + "',PAID_AMT=" + feesTobePaid + ", BALANCE_AMT=0 WHERE REGISTRATION_ID=" + registrationid + "";
                SqlHelper.ExecuteNonQuery(Connection.My_Connection(), CommandType.Text, str_update);

                //Update Transaction Table
                string str_update_transaction = @"UPDATE TBL_ADMISSION_TRANSACTION SET TRANSACTION_CHECK=1,TRANSACTION_STATUS='" + feesPaidStatus + "',TRANSACTION_END=GETDATE(),TRANSACTION_IN_PROCESS=1, RAZOR_PAYMENT_ID='" + razorPaymentId + "' WHERE REGISTRATION_ID=" + registrationid + " and TRANSACTIONID='" + merchant_order_id + "'";
                SqlHelper.ExecuteNonQuery(Connection.My_Connection(), CommandType.Text, str_update_transaction);

                string PASSWORD = SqlHelper.ExecuteScalar(Connection.My_Connection(), CommandType.Text, "select PASSWORD from TBL_REGISTRATION where REGISTRATION_ID=" + registrationid).ToString();

                string str_msg = "Your Login Id : " + mobileNumber + " and Password : " + PASSWORD + ". Now you can login in to your application. Payment Successful. Rs-" + feesTobePaid + " TTCODE";
                msg.Send(mobileNumber, str_msg, "1507165208196339984");
            }
            else
            {
                //Update Transaction Table
                string str_update_transaction = @"UPDATE TBL_ADMISSION_TRANSACTION SET TRANSACTION_CHECK=1,TRANSACTION_STATUS='" + paymentStatus + "',TRANSACTION_END=GETDATE(),TRANSACTION_IN_PROCESS=1, RAZOR_PAYMENT_ID='Not Done' WHERE TRANSACTIONID='" + recieptId + "'";
                SqlHelper.ExecuteNonQuery(Connection.My_Connection(), CommandType.Text, str_update_transaction);
            }
        }

        
    }




}