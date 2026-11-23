using System;
using System.Data.SqlClient;
using System.Collections.Generic;
using Razorpay.Api;

/// <summary>
/// Summary description for FeesHelper
/// </summary>
public class FeesHelper
{
    public FeesHelper()
    {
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
                cmd.Parameters.AddWithValue("@studenttype", (studenttype ?? "").Trim());
                con.Open();
                exists = Convert.ToInt32(cmd.ExecuteScalar()) > 0;
            }
        }
        return exists;
    }

    public void SaveInitialStudentFeeRecord(int registrationId, string studenttype)
    {
        string cleanStudentType = (studenttype ?? "").Trim();
        string insertInitialFees = @"IF NOT EXISTS (SELECT 1 FROM TBL_COLLEGE_OTHER_FEES WHERE REGISTRATION_ID = @RegId AND STUDENT_TYPE = @studenttype)
                                     BEGIN
                                         INSERT INTO TBL_COLLEGE_OTHER_FEES (REGISTRATION_ID, STUDENT_TYPE)
                                         VALUES (@RegId, @studenttype)
                                     END";

        using (SqlConnection con = new SqlConnection(Connection.My_Connection()))
        {
            using (SqlCommand cmd = new SqlCommand(insertInitialFees, con))
            {
                cmd.Parameters.AddWithValue("@RegId", registrationId);
                cmd.Parameters.AddWithValue("@studenttype", cleanStudentType);
                con.Open();
                cmd.ExecuteNonQuery();
            }
        }
    }

    public static bool VerifyAndSaveOtherFees(int regId, string studentType, int calculatedAmount, string paymentId, string orderIdRes, string atktValue, out string errorMessage)
    {
        return VerifyAndSaveOtherFees(regId, studentType, calculatedAmount, paymentId, orderIdRes, atktValue, null, out errorMessage);
    }

    public static bool VerifyAndSaveOtherFees(int regId, string studentType, int calculatedAmount, string paymentId, string orderIdRes, string atktValue, string signature, out string errorMessage)
    {
        errorMessage = string.Empty;
        string cleanStudentType = (studentType ?? "").Trim();

        // Optional Razorpay signature verification if signature is provided
        if (!string.IsNullOrEmpty(signature) && !string.IsNullOrEmpty(paymentId) && !string.IsNullOrEmpty(orderIdRes))
        {
            try
            {
                Dictionary<string, string> attributes = new Dictionary<string, string>();
                attributes.Add("razorpay_payment_id", paymentId);
                attributes.Add("razorpay_order_id", orderIdRes);
                attributes.Add("razorpay_signature", signature);
                Utils.verifyPaymentSignature(attributes);
            }
            catch (Exception sigEx)
            {
                errorMessage = "Signature verification failed: " + sigEx.Message;
                return false;
            }
        }

        using (SqlConnection con = new SqlConnection(Connection.My_Connection()))
        {
            con.Open();
            using (SqlTransaction transaction = con.BeginTransaction())
            {
                try
                {
                    int otherFeesId = 0;

                    // 1. Get or Generate OTHER_FEES_ID for this specific student and student_type
                    string getIdQuery = "SELECT OTHER_FEES_ID FROM TBL_COLLEGE_OTHER_FEES WHERE REGISTRATION_ID = @RegId AND STUDENT_TYPE = @studenttype";
                    using (SqlCommand cmdGetId = new SqlCommand(getIdQuery, con, transaction))
                    {
                        cmdGetId.Parameters.AddWithValue("@RegId", regId);
                        cmdGetId.Parameters.AddWithValue("@studenttype", cleanStudentType);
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

                    // 2. Insert into TBL_COLLEGE_OTHER_FEES_TRANSACTION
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

                    // 3. Check if record exists in TBL_COLLEGE_OTHER_FEES for this (REGISTRATION_ID, STUDENT_TYPE)
                    string checkExistsQuery = "SELECT COUNT(1) FROM TBL_COLLEGE_OTHER_FEES WHERE REGISTRATION_ID = @RegId AND STUDENT_TYPE = @studenttype";
                    bool recordExists = false;

                    using (SqlCommand cmdCheck = new SqlCommand(checkExistsQuery, con, transaction))
                    {
                        cmdCheck.Parameters.AddWithValue("@RegId", regId);
                        cmdCheck.Parameters.AddWithValue("@studenttype", cleanStudentType);
                        int count = Convert.ToInt32(cmdCheck.ExecuteScalar());
                        recordExists = (count > 0);
                    }

                    // 4. Update or Insert into TBL_COLLEGE_OTHER_FEES strictly scoped to STUDENT_TYPE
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
                                      WHERE REGISTRATION_ID = @RegId AND STUDENT_TYPE = @studenttype";
                    }
                    else
                    {
                        feesQuery = @"INSERT INTO TBL_COLLEGE_OTHER_FEES 
                                      (OTHER_FEES_ID, REGISTRATION_ID, STUDENT_TYPE, FEES_PAID, FEES_DATE, PAID_AMT, TRANSACTIONID, RAZOR_ORDER_ID, RAZOR_PAYMENT_ID, ATKT) 
                                      VALUES (@OtherFeesId, @RegId, @studenttype, 'Yes', GETDATE(), @PaidAmt, @TxnId, @OrderId, @PaymentId, @Atkt)";
                    }

                    using (SqlCommand cmd2 = new SqlCommand(feesQuery, con, transaction))
                    {
                        cmd2.Parameters.AddWithValue("@OtherFeesId", otherFeesId);
                        cmd2.Parameters.AddWithValue("@RegId", regId);
                        cmd2.Parameters.AddWithValue("@studenttype", cleanStudentType);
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
