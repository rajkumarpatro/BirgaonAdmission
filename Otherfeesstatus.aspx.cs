using System;
using System.Data;
using System.Data.SqlClient;
using System.Text.RegularExpressions;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Web.Util;

public partial class Otherfeesstatus : System.Web.UI.Page
{
    protected void Page_Load(object sender, EventArgs e)
    {
        if (!IsPostBack)
        {
            pnlDetails.Visible = false;
        }
    }

    protected void btnSearch_Click(object sender, EventArgs e)
    {
        try
        {
            if (string.IsNullOrEmpty(txtSearchRegId.Text))
            {
                ScriptManager.RegisterClientScriptBlock(this, this.GetType(), "", "alert('Please enter Registration ID and select Student Type.');", true);
                return;
            }

            int regId = Convert.ToInt32(txtSearchRegId.Text.Trim());

            // 1. Safely determine table based on Student Type (preventing injection) 
            string query = "SELECT * FROM TBL_REGISTRATION WHERE REGISTRATION_ID = @RegId";

            using (SqlConnection con = new SqlConnection(Connection.My_Connection()))
            {
                con.Open();

                // Get Student Details
                using (SqlCommand cmd = new SqlCommand(query, con))
                {
                    cmd.Parameters.AddWithValue("@RegId", regId);
                    using (SqlDataReader reader = cmd.ExecuteReader())
                    {
                        if (reader.Read())
                        {
                            lblStudentName.Text = reader["STUDENT_NAME"].ToString();
                            lblFatherName.Text = reader["FATHERNAME"].ToString();
                            lblMobileNo.Text = reader["MOBILENO"].ToString();
                            lblPart.Text = reader["PART"].ToString();
                            pnlDetails.Visible = true;
                        }
                        else
                        {
                            ScriptManager.RegisterClientScriptBlock(this, this.GetType(), "", "alert('Student not found in Regular table!');", true);
                            pnlDetails.Visible = false;
                            return;
                        }
                    }
                }

                // 2. Check existing fees in TBL_COLLEGE_OTHER_FEES
                string feesQuery = "SELECT FEES_PAID, RAZOR_ORDER_ID, TRANSACTIONID, PAID_AMT,FEES_DATE, ATKT,FEES_DATE FROM TBL_COLLEGE_OTHER_FEES WHERE REGISTRATION_ID = @RegId AND STUDENT_TYPE = 'Regular' ";
                using (SqlCommand cmdFees = new SqlCommand(feesQuery, con))
                {
                    cmdFees.Parameters.AddWithValue("@RegId", regId);
                    using (SqlDataReader feesReader = cmdFees.ExecuteReader())
                    {
                        if (feesReader.Read())
                        {
                            string paid = feesReader["FEES_PAID"].ToString();
                            lblFeesStatus.Text = (paid == "Yes") ? "Paid (Yes)" : "Not Paid (No)";
                            lblFeesStatus.CssClass = (paid == "Yes") ? "text-success fw-bold" : "text-danger fw-bold";

                            txtOrderId.Text = feesReader["RAZOR_ORDER_ID"].ToString();
                            txtOrderId.Text = feesReader["TRANSACTIONID"].ToString();
                            txtPaidAmt.Text = feesReader["PAID_AMT"].ToString();
                            txt_transaction_date.Text = feesReader["FEES_DATE"].ToString();
                            ddl_Atkt.SelectedValue = feesReader["ATKT"].ToString();
                        }
                        else
                        {
                            lblFeesStatus.Text = "Not Paid (No)";
                            lblFeesStatus.CssClass = "text-danger fw-bold";
                            txtOrderId.Text = "";
                            txtPaidAmt.Text = "40";
                        }
                    }
                }
            }
        }
        catch (Exception ex)
        {
            ScriptManager.RegisterClientScriptBlock(this, this.GetType(), "", "alert('Error: " + ex.Message.Replace("'", "") + "');", true);
        }
    }

    protected void btnUpdateFees_Click(object sender, EventArgs e)
    {
        try
        {
            int regId = Convert.ToInt32(txtSearchRegId.Text.Trim());
            string orderId = txtOrderId.Text.Trim();
            int paidAmt = Convert.ToInt32(txtPaidAmt.Text.Trim());
            string atkt = ddl_Atkt.SelectedValue;

            DateTime feesDateValue;
            string rawDate = txt_transaction_date.Text.Trim();

            if (!string.IsNullOrEmpty(rawDate))
            {
                string[] formats = { "dd-MM-yyyy", "dd/MM/yyyy", "yyyy-MM-dd" };
                System.Globalization.CultureInfo culture = System.Globalization.CultureInfo.CreateSpecificCulture("en-IN");

                if (!DateTime.TryParseExact(rawDate, formats, culture, System.Globalization.DateTimeStyles.None, out feesDateValue))
                {
                    ScriptManager.RegisterClientScriptBlock(this, this.GetType(), "", "alert('Please enter a valid date (dd-MM-yyyy).');", true);
                    return;
                }
            }
            else
            {
                feesDateValue = DateTime.Now;
            }

            using (SqlConnection con = new SqlConnection(Connection.My_Connection()))
            {
                con.Open();
                using (SqlTransaction transaction = con.BeginTransaction())
                {
                    try
                    {
                        string feesQuery = @"UPDATE TBL_COLLEGE_OTHER_FEES 
                                         SET FEES_PAID = 'Yes',                                           
                                             FEES_DATE = @feesdate,                                           
                                             PAID_AMT = @PaidAmt,                                           
                                             TRANSACTIONID = @OrderId,                                           
                                             RAZOR_ORDER_ID = @OrderId,                                           
                                             RAZOR_PAYMENT_ID = @OrderId,                                           
                                             ATKT = @Atkt                                       
                                         WHERE REGISTRATION_ID = @RegId AND STUDENT_TYPE = 'Regular'";

                        using (SqlCommand cmdFees = new SqlCommand(feesQuery, con, transaction))
                        {
                            cmdFees.Parameters.Add("@RegId", SqlDbType.Int).Value = regId;
                            cmdFees.Parameters.Add("@PaidAmt", SqlDbType.Int).Value = paidAmt;
                            cmdFees.Parameters.Add("@OrderId", SqlDbType.NVarChar, 100).Value = orderId;
                            cmdFees.Parameters.Add("@Atkt", SqlDbType.NVarChar, 50).Value = atkt;
                            cmdFees.Parameters.Add("@feesdate", SqlDbType.DateTime).Value = feesDateValue;
                            cmdFees.ExecuteNonQuery();
                        }

                        transaction.Commit();
                        ScriptManager.RegisterClientScriptBlock(this, this.GetType(), "", "alert('Fees updated successfully to YES!'); window.location='PVTOtherfeesstatus.aspx';", true);
                    }
                    catch (Exception exInner)
                    {
                        transaction.Rollback();
                        ScriptManager.RegisterClientScriptBlock(this, this.GetType(), "", "alert('Transaction Error: " + exInner.Message.Replace("'", "") + "');", true);
                    }
                }
            }
        }
        catch (Exception ex)
        {
            ScriptManager.RegisterClientScriptBlock(this, this.GetType(), "", "alert('Error: " + ex.Message.Replace("'", "") + "');", true);
        }
    }


}