using System;
using System.Data;
using System.Data.SqlClient;
using System.Net.Mail;
using System.Net;
using System.Web.UI.WebControls;
using System.Globalization;

/// <summary>
/// Summary description for UIHelper
/// </summary>
public class FeesHelper
{
    public FeesHelper()
    {
        //
        // TODO: Add constructor logic here
        //

    }

    public bool CheckOtherFees(int registrationId, string studenttype)
    {
        bool exists = false;
        string query = "SELECT COUNT(1) FROM TBL_COLLEGE_OTHER_FEES WHERE REGISTRATION_ID = @REGISTRATION_ID AND STUDENT_TYPE = @studenttype AND FEES_PAID IS NOT NULL";

        using (SqlConnection con = new SqlConnection(Connection.My_Connection()))
        {
            using (SqlCommand cmd = new SqlCommand(query, con))
            {
                cmd.Parameters.AddWithValue("@REGISTRATION_ID", registrationId);
                cmd.Parameters.AddWithValue("@studenttype", studenttype);
                con.Open();
                exists = Convert.ToInt32(cmd.ExecuteScalar()) > 0;
            }
        }
        return exists;
    }


    public void SaveInitialStudentFeeRecord(int registrationId, string studenttype)
    {
        string insertInitialFees = @"IF NOT EXISTS (SELECT 1 FROM TBL_COLLEGE_OTHER_FEES WHERE REGISTRATION_ID = @RegId)
                                 BEGIN
                                     INSERT INTO TBL_COLLEGE_OTHER_FEES (REGISTRATION_ID, STUDENT_TYPE)
                                     VALUES (@RegId, @studenttype)
                                 END";

        using (SqlConnection con = new SqlConnection(Connection.My_Connection()))
        {
            using (SqlCommand cmd = new SqlCommand(insertInitialFees, con))
            {
                cmd.Parameters.AddWithValue("@RegId", registrationId);
                cmd.Parameters.AddWithValue("@studenttype", studenttype);
                con.Open();
                cmd.ExecuteNonQuery();
            }
        }
    }

    public static bool VerifyAndSaveOtherFees(int regId, int calculatedAmount, string paymentId, string orderIdRes, string atktValue, out string errorMessage)
    {
        errorMessage = string.Empty;

        using (SqlConnection con = new SqlConnection(Connection.My_Connection()))
        {
            con.Open();
            using (SqlTransaction transaction = con.BeginTransaction())
            {
                try
                {
                    int otherFeesId = 0;

                    // 1. Get or Generate OTHER_FEES_ID
                    string getIdQuery = "SELECT OTHER_FEES_ID FROM TBL_COLLEGE_OTHER_FEES WHERE REGISTRATION_ID = @RegId";
                    using (SqlCommand cmdGetId = new SqlCommand(getIdQuery, con, transaction))
                    {
                        cmdGetId.Parameters.AddWithValue("@RegId", regId);
                        object existingId = cmdGetId.ExecuteScalar();

                        if (existingId != null && existingId != DBNull.Value)
                        {
                            otherFeesId = Convert.ToInt32(existingId);
                        }
                        else
                        {
                            string getMaxIdQuery = "SELECT ISNULL(MAX(OTHER_FEES_ID), 0) + 1 FROM TBL_COLLEGE_OTHER_FEES";
                            using (SqlCommand cmdMaxId = new SqlCommand(getMaxIdQuery, con, transaction))
                            {
                                otherFeesId = Convert.ToInt32(cmdMaxId.ExecuteScalar());
                            }
                        }
                    }

                    // 2. Insert into TBL_COLLEGE_OTHER_FEES_TRANSACTION (Har payment attempt par naya record)
                    string insertTxn = @"INSERT INTO TBL_COLLEGE_OTHER_FEES_TRANSACTION 
                                        (OTHER_FEES_ID, REGISTRATION_ID, TRANSACTIONID, RAZOR_ORDER_ID, RAZOR_PAYMENT_ID, AMT, TRANSACTION_CHECK, TRANSACTION_STATUS, TRANSACTION_ATTEMPT, TRANSACTION_END, TRANSACTION_IN_PROCESS) 
                                        VALUES (@OtherFeesId, @RegId, @TxnId, @OrderId, @PaymentId, @PaidAmt, 1, 'SUCCESS', GETDATE(), GETDATE(), 0)";

                    using (SqlCommand cmd1 = new SqlCommand(insertTxn, con, transaction))
                    {
                        cmd1.Parameters.AddWithValue("@OtherFeesId", otherFeesId);
                        cmd1.Parameters.AddWithValue("@RegId", regId);
                        cmd1.Parameters.AddWithValue("@TxnId", paymentId);
                        cmd1.Parameters.AddWithValue("@OrderId", orderIdRes);
                        cmd1.Parameters.AddWithValue("@PaymentId", paymentId);
                        cmd1.Parameters.AddWithValue("@PaidAmt", calculatedAmount);
                        cmd1.ExecuteNonQuery();
                    }

                    // 3. Check if record exists in TBL_COLLEGE_OTHER_FEES
                    string checkExistsQuery = "SELECT COUNT(1) FROM TBL_COLLEGE_OTHER_FEES WHERE REGISTRATION_ID = @RegId";
                    bool recordExists = false;

                    using (SqlCommand cmdCheck = new SqlCommand(checkExistsQuery, con, transaction))
                    {
                        cmdCheck.Parameters.AddWithValue("@RegId", regId);
                        int count = Convert.ToInt32(cmdCheck.ExecuteScalar());
                        recordExists = (count > 0);
                    }

                    // 4. Update or Insert into TBL_COLLEGE_OTHER_FEES
                    string feesQuery = "";
                    if (recordExists)
                    {
                        feesQuery = @"UPDATE TBL_COLLEGE_OTHER_FEES 
                                      SET FEES_PAID = 'Yes', 
                                          FEES_DATE = GETDATE(), 
                                          PAID_AMT = @PaidAmt, 
                                          TRANSACTIONID = @TxnId, 
                                          RAZOR_ORDER_ID = @OrderId, 
                                          RAZOR_PAYMENT_ID = @PaymentId, 
                                          ATKT = @Atkt 
                                      WHERE REGISTRATION_ID = @RegId";
                    }
                    else
                    {
                        feesQuery = @"INSERT INTO TBL_COLLEGE_OTHER_FEES 
                                      (OTHER_FEES_ID, REGISTRATION_ID, FEES_PAID, FEES_DATE, PAID_AMT, TRANSACTIONID, RAZOR_ORDER_ID, RAZOR_PAYMENT_ID, ATKT) 
                                      VALUES (@OtherFeesId, @RegId, 'Yes', GETDATE(), @PaidAmt, @TxnId, @OrderId, @PaymentId, @Atkt)";
                    }

                    using (SqlCommand cmd2 = new SqlCommand(feesQuery, con, transaction))
                    {
                        cmd2.Parameters.AddWithValue("@OtherFeesId", otherFeesId);
                        cmd2.Parameters.AddWithValue("@RegId", regId);
                        cmd2.Parameters.AddWithValue("@PaidAmt", calculatedAmount);
                        cmd2.Parameters.AddWithValue("@TxnId", paymentId);
                        cmd2.Parameters.AddWithValue("@OrderId", orderIdRes);
                        cmd2.Parameters.AddWithValue("@PaymentId", paymentId);
                        cmd2.Parameters.AddWithValue("@Atkt", atktValue);

                        cmd2.ExecuteNonQuery();
                    }

                    transaction.Commit();
                    return true;
                }
                catch (Exception ex)
                {
                    transaction.Rollback();
                    errorMessage = ex.Message;
                    return false;
                }
            }
        }
    }


}