using System;
using System.Data;
using System.Data.SqlClient;

public partial class OtherFeesReceipt : System.Web.UI.Page
{
    UIHelper uiHelper = new UIHelper();

    public string registrationId = "";
    public string studentName = "";
    public string fathersName = "";
    public string studentClass = "";
    public string studentPart = "";
    public string permanentRegistrationNo = "";
    public string mobileNo = "";
    public string paidAmount = "";
    public string feesDate = "";
    public string transactionId = "";
    public string razorpayPaymentId = "";
    public string atktDetails = "";
      
    protected void Page_Load(object sender, EventArgs e)
    {
        if (!IsPostBack)
        {
            if (Request.QueryString["rid"] != null)
            { 

                string rid = uiHelper.Decrypt(Request.QueryString["rid"]);  
                lbl_id.Text = rid;
                int regId = Convert.ToInt32(rid);
                 
                string studentType = Request.QueryString["type"] != null ? Request.QueryString["type"].ToString() : "";
                 
                if (studentType.Equals("Private", StringComparison.OrdinalIgnoreCase))
                {
                    PrivateLoadReceiptDetails(regId);
                }
                else if(studentType.Equals("Regular", StringComparison.OrdinalIgnoreCase))
                {
                    RegularLoadReceiptDetails(regId);
                }
            }
            else
            {
                Response.Redirect("admissionindex.aspx");
            }
        }
    }

    private void RegularLoadReceiptDetails(int regId)
    {
        string query = @"SELECT TOP 1 f.PAID_AMT, f.FEES_DATE, f.TRANSACTIONID, f.RAZOR_PAYMENT_ID, f.ATKT,
                                d.STUDENT_NAME, d.FATHERNAME, C.CourseName, d.PART, d.PERMANENT_REGISTRATION_NO, d.MOBILENO
                         FROM TBL_COLLEGE_OTHER_FEES f
                         INNER JOIN TBL_REGISTRATION d ON f.REGISTRATION_ID = d.REGISTRATION_ID
                         INNER JOIN TBL_COURSE C ON d.COURSE = C.CourseId
                         WHERE f.REGISTRATION_ID = @RegId AND f.STUDENT_TYPE = 'Regular' AND f.FEES_PAID = 'Yes'
                         ORDER BY f.FEES_DATE DESC";

        using (SqlConnection con = new SqlConnection(Connection.My_Connection()))
        {
            using (SqlCommand cmd = new SqlCommand(query, con))
            {
                cmd.Parameters.AddWithValue("@RegId", regId);
                con.Open();
                using (SqlDataReader dr = cmd.ExecuteReader())
                {
                    if (dr.Read())
                    {
                        paidAmount = dr["PAID_AMT"].ToString();
                        lbl_feesDate.Text = Convert.ToDateTime(dr["FEES_DATE"]).ToString("dd-MM-yyyy");
                        feesDate = Convert.ToDateTime(dr["FEES_DATE"]).ToString("dd-MM-yyyy hh:mm tt");
                        transactionId = dr["TRANSACTIONID"].ToString();
                        razorpayPaymentId = dr["RAZOR_PAYMENT_ID"].ToString();
                        atktDetails = dr["ATKT"].ToString();

                        studentName = dr["STUDENT_NAME"].ToString();
                        fathersName = dr["FATHERNAME"].ToString();
                        studentClass = dr["CourseName"].ToString();
                        studentPart = dr["PART"].ToString();
                        permanentRegistrationNo = dr["PERMANENT_REGISTRATION_NO"].ToString();
                        mobileNo = dr["MOBILENO"].ToString();
                    }
                }
            }
        }
    }

    private void PrivateLoadReceiptDetails(int regId)
    {
        string query = @"SELECT TOP 1 f.PAID_AMT, f.FEES_DATE, f.TRANSACTIONID, f.RAZOR_PAYMENT_ID, f.ATKT,
                                d.STUDENT_NAME, d.FATHERNAME, C.CourseName, d.PART, d.PERMANENT_REGISTRATION_NO, d.MOBILENO
                         FROM TBL_COLLEGE_OTHER_FEES f
                         INNER JOIN TBL_PVT_REGISTRATION d ON f.REGISTRATION_ID = d.REGISTRATION_ID
                         INNER JOIN TBL_COURSE C ON d.COURSE = C.CourseId
                         WHERE f.REGISTRATION_ID = @RegId AND f.STUDENT_TYPE = 'Private' AND f.FEES_PAID = 'Yes'
                         ORDER BY f.FEES_DATE DESC";

        using (SqlConnection con = new SqlConnection(Connection.My_Connection()))
        {
            using (SqlCommand cmd = new SqlCommand(query, con))
            {
                cmd.Parameters.AddWithValue("@RegId", regId);
                con.Open();
                using (SqlDataReader dr = cmd.ExecuteReader())
                {
                    if (dr.Read())
                    {
                        paidAmount = dr["PAID_AMT"].ToString();
                        lbl_feesDate.Text = Convert.ToDateTime(dr["FEES_DATE"]).ToString("dd-MM-yyyy");
                        feesDate = Convert.ToDateTime(dr["FEES_DATE"]).ToString("dd-MM-yyyy hh:mm tt");
                        transactionId = dr["TRANSACTIONID"].ToString();
                        razorpayPaymentId = dr["RAZOR_PAYMENT_ID"].ToString();
                        atktDetails = dr["ATKT"].ToString();

                        studentName = dr["STUDENT_NAME"].ToString();
                        fathersName = dr["FATHERNAME"].ToString();
                        studentClass = dr["CourseName"].ToString();
                        studentPart = dr["PART"].ToString();
                        permanentRegistrationNo = dr["PERMANENT_REGISTRATION_NO"].ToString();
                        mobileNo = dr["MOBILENO"].ToString();
                    }
                }
            }
        }
    }
}