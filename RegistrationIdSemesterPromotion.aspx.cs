using Razorpay.Api;
using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

public partial class RegistrationIdSemesterPromotion : System.Web.UI.Page
{
    SqlParameter[] sp = null;
    UIHelper uiHelper = new UIHelper();
    sql_operations op = new sql_operations();
    SqlParameter[] regsemester = null; 
    SendMsg msg = new SendMsg();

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

    public string paymentDate;
    public string key;

    public string dsesubject;
    public string gecsubject;
    public string secsubject;
    public string aecsubject;
    public string vacsubject;
    protected void Page_Load(object sender, EventArgs e)
    {
        if (!IsPostBack)
        {
            
        }
    }

    protected void btn_search_Click(object sender, EventArgs e)
    {
        Getdetails();
    }


    protected void Getdetails()
    {
        try
        {
            dv_search.Visible = true;            

            sp = new SqlParameter[1];

            sp[0] = new SqlParameter("@REGISTRATION_ID", SqlDbType.Int);
            sp[0].Value = Convert.ToInt32(lbl_regid.Text);

            lbl_regid.Text = Convert.ToInt32(lbl_regid.Text).ToString();
            registrationid = lbl_regid.Text;
            merchant_order_id = lbl_regid.Text + DateTime.Now.ToString("ddMMhhmmssfff");

            DataTable dt_details = SqlHelper.ExecuteDataTable(Connection.My_Connection(), CommandType.StoredProcedure, "ADMISSION_DETAILS_BY_REGISTRATION_ID", sp);

            string reg_status = dt_details.Rows[0]["REGISTRATION_STATUS"].ToString();

            
            regsemester = new SqlParameter[1];

            regsemester[0] = new SqlParameter("@REGISTRATION_ID", SqlDbType.Int);
            regsemester[0].Value = Convert.ToInt32(lbl_regid.Text);

            DataTable dt_regsemester = SqlHelper.ExecuteDataTable(Connection.My_Connection(), CommandType.Text, @"select REGISTRATION_SEMESTER_ID,REGISTRATION_ID,SEMESTER,COURSE,DSE_SUBJECT_NAME,GEC_SUBJECT_NAME,SEC_SUBJECT_NAME,AEC_SUBJECT_NAME,VAC_SUBJECT_NAME FROM [dbo].[TBL_REGISTRATIONSEMESTER] where REGISTRATION_ID=@REGISTRATION_ID", regsemester);

            SetSubjectButtonText();
            GetAECGEVACSEC();
            emailId = "gdc.kohka@gmail.com";

            if (dt_regsemester.Rows.Count > 0)
            {
                lbl_regsubjectid.Text = dt_regsemester.Rows[0]["REGISTRATION_SEMESTER_ID"].ToString();
                studentPart = dt_regsemester.Rows[0]["SEMESTER"].ToString();
                dsesubject = dt_regsemester.Rows[0]["DSE_SUBJECT_NAME"].ToString();
                gecsubject = dt_regsemester.Rows[0]["GEC_SUBJECT_NAME"].ToString();
                secsubject = dt_regsemester.Rows[0]["SEC_SUBJECT_NAME"].ToString();
                aecsubject = dt_regsemester.Rows[0]["AEC_SUBJECT_NAME"].ToString();
                vacsubject = dt_regsemester.Rows[0]["VAC_SUBJECT_NAME"].ToString(); 

                // 🔹 Page par show karna (IMPORTANT)
                ddl_DSE_select.SelectedItem.Text = dsesubject;
                ddl_GE_Select.SelectedItem.Text = gecsubject;
                ddl_SEC_Select.SelectedItem.Text = secsubject;
                ddl_AEC_Select.SelectedItem.Text = aecsubject;
                ddl_VAC_Select.SelectedItem.Text = vacsubject;

                //ddl_GE_Select.Enabled = false;
                if (gecsubject == "")
                    ddl_GE_Select.Enabled = true;
                else
                    ddl_GE_Select.Enabled = false;

                if (dsesubject == "")
                {
                    ddl_DSE_select.Enabled = true;
                    //ddl_GE_Select.Enabled = false;
                }
                else
                {
                    ddl_DSE_select.Enabled = false;
                    ddl_GE_Select.Enabled = false;
                    ddl_GE_Select.SelectedItem.Text = "Coming Soon";
                }

                if (secsubject == "")
                    ddl_SEC_Select.Enabled = true;
                else
                    ddl_SEC_Select.Enabled = false;

                if (aecsubject == "")
                    ddl_AEC_Select.Enabled = true;
                else
                    ddl_AEC_Select.Enabled = false;

                if (vacsubject == "")
                    ddl_VAC_Select.Enabled = true;
                else
                    ddl_VAC_Select.Enabled = false;


                permanentregistrationNumber = dt_details.Rows[0]["PERMANENT_REGISTRATION_NO"].ToString();
                studentName = dt_details.Rows[0]["STUDENT_NAME"].ToString();
                gender = dt_details.Rows[0]["GENDER"].ToString();
                fathersName = dt_details.Rows[0]["FATHERNAME"].ToString();
                category = dt_details.Rows[0]["CATEGORY"].ToString();
                mobileNumber = dt_details.Rows[0]["MOBILENO"].ToString();
                studentClass = dt_details.Rows[0]["COURSE_NAME"].ToString();
                studentPart = dt_details.Rows[0]["PART"].ToString();
                feesTobePaid = dt_details.Rows[0]["TOTAL_FEES"].ToString();
                registrationYear = dt_details.Rows[0]["REGISTRATION_YEAR"].ToString();
                universityApplicationNo = dt_details.Rows[0]["UNIVERSITY_APPLICATION_NO"].ToString();
                feesPaidStatus = dt_details.Rows[0]["FEES_PAID"].ToString();
                paidDate = dt_details.Rows[0]["FEES_DATE"].ToString();
                paidAmt = dt_details.Rows[0]["PAID_AMT"].ToString();
                paymentDate = DateTime.Now.ToString("dd-MM-yyyy").ToString();



                if (universityApplicationNo == "")
                {
                    dv_applicationnumber.Visible = false;
                }
                else
                {
                    dv_applicationnumber.Visible = true;
                }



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
                    key = Connection.paymentKey();
                    string secret = Connection.paymentSecret();

                    System.Net.ServicePointManager.SecurityProtocol = System.Net.SecurityProtocolType.Tls12;
                    RazorpayClient client = new RazorpayClient(key, secret);

                    Razorpay.Api.Order order = client.Order.Create(input);
                    orderId = order["id"].ToString();

                    string str_transaction = @"INSERT INTO [dbo].[TBL_ADMISSION_TRANSACTION] ([REGISTRATION_ID] ,[TRANSACTIONID],[AMT] ,[TRANSACTION_CHECK],[TRANSACTION_ATTEMPT] ,[REFUND],TRANSACTION_IN_PROCESS,RAZOR_ORDER_ID)
                                                VALUES (" + registrationid + " ,'" + merchant_order_id + "'," + feesTobePaid + ",0 ,GETDATE(),'No',0,'" + orderId + "')";
                    SqlHelper.ExecuteNonQuery(Connection.My_Connection(), CommandType.Text, str_transaction);
                }
                else
                {
                    dv_fees.Visible = false;
                    dv_reciept.Visible = true;

                }

                documentAccepted = dt_details.Rows[0]["DOCUMENT_ACCEPT"].ToString();
                if (documentAccepted == "Yes")
                {
                    registrationStatus = "Verified";
                }
                else
                {
                    registrationStatus = "Not Verified";                   
                    dv_fees.Visible = false;
                }

            }
            else
            {
                permanentregistrationNumber = dt_details.Rows[0]["PERMANENT_REGISTRATION_NO"].ToString();
                studentName = dt_details.Rows[0]["STUDENT_NAME"].ToString();
                gender = dt_details.Rows[0]["GENDER"].ToString();
                fathersName = dt_details.Rows[0]["FATHERNAME"].ToString();
                category = dt_details.Rows[0]["CATEGORY"].ToString();
                mobileNumber = dt_details.Rows[0]["MOBILENO"].ToString();
                studentClass = dt_details.Rows[0]["COURSE_NAME"].ToString();
                studentPart = dt_details.Rows[0]["PART"].ToString();
                feesTobePaid = dt_details.Rows[0]["TOTAL_FEES"].ToString();
                registrationYear = dt_details.Rows[0]["REGISTRATION_YEAR"].ToString();
                universityApplicationNo = dt_details.Rows[0]["UNIVERSITY_APPLICATION_NO"].ToString();
                feesPaidStatus = dt_details.Rows[0]["FEES_PAID"].ToString();
                paidDate = dt_details.Rows[0]["FEES_DATE"].ToString();
                paidAmt = dt_details.Rows[0]["PAID_AMT"].ToString();
                paymentDate = DateTime.Now.ToString("dd-MM-yyyy").ToString();



                if (universityApplicationNo == "")
                {
                    dv_applicationnumber.Visible = false;
                }
                else
                {
                    dv_applicationnumber.Visible = true;
                }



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
                    key = Connection.paymentKey();
                    string secret = Connection.paymentSecret();

                    System.Net.ServicePointManager.SecurityProtocol = System.Net.SecurityProtocolType.Tls12;
                    RazorpayClient client = new RazorpayClient(key, secret);

                    Razorpay.Api.Order order = client.Order.Create(input);
                    orderId = order["id"].ToString();

                    string str_transaction = @"INSERT INTO [dbo].[TBL_ADMISSION_TRANSACTION] ([REGISTRATION_ID] ,[TRANSACTIONID],[AMT] ,[TRANSACTION_CHECK],[TRANSACTION_ATTEMPT] ,[REFUND],TRANSACTION_IN_PROCESS,RAZOR_ORDER_ID)
                                                VALUES (" + registrationid + " ,'" + merchant_order_id + "'," + feesTobePaid + ",0 ,GETDATE(),'No',0,'" + orderId + "')";
                    SqlHelper.ExecuteNonQuery(Connection.My_Connection(), CommandType.Text, str_transaction);
                }
                else
                {
                    dv_fees.Visible = false;
                    dv_reciept.Visible = true;

                }

                documentAccepted = dt_details.Rows[0]["DOCUMENT_ACCEPT"].ToString();
                if (documentAccepted == "Yes")
                {
                    registrationStatus = "Verified";                    
                }
                else
                {
                    registrationStatus = "Not Verified";                    
                    dv_fees.Visible = false;
                }
            }
        }
        catch (Exception ee)
        {
            ScriptManager.RegisterClientScriptBlock(this, this.GetType(), "", "alert('Error in Load Student Details<br>" + ee.Message + "')", true);
        }
    }

    private void SetSubjectButtonText()
    {
        sp = new SqlParameter[1];

        sp[0] = new SqlParameter("@REGISTRATION_ID", SqlDbType.Int);
        sp[0].Value = Convert.ToInt32(lbl_regid.Text);
        lbl_regid.Text = Convert.ToInt32(lbl_regid.Text).ToString();
        registrationid = lbl_regid.Text;
        DataTable dt_regsemester = SqlHelper.ExecuteDataTable(Connection.My_Connection(), CommandType.Text, @"select REGISTRATION_ID,PART,COURSE FROM [dbo].[TBL_REGISTRATION] where REGISTRATION_ID=@REGISTRATION_ID", sp);

        if (dt_regsemester != null && dt_regsemester.Rows.Count > 0)
        {
            int part = Convert.ToInt32(dt_regsemester.Rows[0]["PART"]);

            btn_subject.InnerText = GetSemesterText(part);

            if (part == 1)
            {
                GE.Visible = true;
                VAC.Visible = true;
                AEC.Visible = true;
                ddl_GE_Select.Enabled = true;

                DSE.Visible = false;                
                SEC.Visible = false;
            }
            if (part == 2)
            {
                VAC.Visible = false;
                DSE.Visible = false;
                GE.Visible = true;
                ddl_GE_Select.Enabled = true;
            }
            if (part == 3)
            {
                VAC.Visible = true;
                DSE.Visible = true;
                GE.Visible = true;
                ddl_GE_Select.Enabled = false;
                ddl_GE_Select.Items.Add(new ListItem("Not Applicable", "0"));
                SEC.Visible = false;
            }
            if (part == 4)
            {
                VAC.Visible = false;
                GE.Visible = true;
                ddl_GE_Select.Enabled = false;
                ddl_GE_Select.Items.Add(new ListItem("Not Applicable", "0"));
                DSE.Visible = true;
                SEC.Visible = true;
                AEC.Visible = true;
            }

        }
        else
        {
            btn_subject.InnerText = "SUBJECT REGISTRATION";
        }
    }

    private string GetSemesterText(int semester)
    {
        return semester + GetSuffix(semester) + " SEM SUBJECT REGISTRATION";
    }

    private string GetSuffix(int number)
    {
        if (number % 100 >= 11 && number % 100 <= 13)
            return "th";

        switch (number % 10)
        {
            case 1: return "st";
            case 2: return "nd";
            case 3: return "rd";
            default: return "th";
        }
    }

    protected void GetAECGEVACSEC()
    {
        try
        {            

            sp = new SqlParameter[1];

            sp[0] = new SqlParameter("@REGISTRATION_ID", SqlDbType.Int);
            sp[0].Value = Convert.ToInt32(lbl_regid.Text);

            lbl_regid.Text = Convert.ToInt32(lbl_regid.Text).ToString();
            registrationid = lbl_regid.Text;


            DataTable dt_details = SqlHelper.ExecuteDataTable(Connection.My_Connection(), CommandType.StoredProcedure, "ADMISSION_DETAILS_BY_REGISTRATION_ID", sp);

            int nextSem = Convert.ToInt32(dt_details.Rows[0]["PART"]);
            int course = Convert.ToInt32(dt_details.Rows[0]["COURSE"]);
            string courseshortname = dt_details.Rows[0]["COURSE_SHORT_NAME"].ToString();

            SqlParameter[] AEC = null;
            AEC = new SqlParameter[2];

            AEC[0] = new SqlParameter("@Semester", SqlDbType.Int);
            AEC[0].Value = nextSem;

            AEC[1] = new SqlParameter("@courseshortname", SqlDbType.NVarChar, 200);
            AEC[1].Value = courseshortname;

            DataTable dt_AEC = SqlHelper.ExecuteDataTable(Connection.My_Connection(), CommandType.Text, @"SELECT        dbo.TBL_AEC_SUBJECT_MAPPING.COURSE, dbo.TBL_AEC_SUBJECT_MAPPING.SubjectId, dbo.TBL_AEC_SUBJECT_MAPPING.Semester, dbo.tbl_Subject.SubjectName, dbo.tbl_Course.CourseId, 
                         dbo.tbl_Course.CourseShortname FROM  dbo.TBL_AEC_SUBJECT_MAPPING INNER JOIN
                         dbo.tbl_Subject ON dbo.TBL_AEC_SUBJECT_MAPPING.SubjectId = dbo.tbl_Subject.SubjectId INNER JOIN
                         dbo.tbl_Course ON dbo.tbl_Subject.SubjectId = dbo.tbl_Course.CourseId
            where Semester=@Semester and dbo.TBL_AEC_SUBJECT_MAPPING.COURSE=@courseshortname", AEC);
            ddl_AEC_Select.DataSource = dt_AEC;
            ddl_AEC_Select.DataTextField = "SubjectName";
            ddl_AEC_Select.DataValueField = "SubjectId";
            ddl_AEC_Select.DataBind();
            ddl_AEC_Select.Items.Insert(0, new ListItem("Select AEC", "0"));


            SqlParameter[] GE = null;
            GE = new SqlParameter[2];

            GE[0] = new SqlParameter("@Semester", SqlDbType.Int);
            GE[0].Value = nextSem;

            GE[1] = new SqlParameter("@courseshortname", SqlDbType.NVarChar,200);
            GE[1].Value = courseshortname;

            DataTable dt_GE = SqlHelper.ExecuteDataTable(Connection.My_Connection(), CommandType.Text, @"SELECT        dbo.TBL_GEC_SUBJECT.COURSE, dbo.TBL_GEC_SUBJECT.SubjectId, dbo.TBL_GEC_SUBJECT.Semester, dbo.tbl_Subject.SubjectName
FROM            dbo.TBL_GEC_SUBJECT INNER JOIN
                         dbo.tbl_Subject ON dbo.TBL_GEC_SUBJECT.SubjectId = dbo.tbl_Subject.SubjectId
            where Semester=@Semester and dbo.TBL_GEC_SUBJECT.COURSE=@courseshortname", GE);
            ddl_GE_Select.DataSource = dt_GE;
            ddl_GE_Select.DataTextField = "SubjectName";
            ddl_GE_Select.DataValueField = "SubjectId";
            ddl_GE_Select.DataBind();
            ddl_GE_Select.Items.Insert(0, new ListItem("Select GE", "0"));


            SqlParameter[] VAC = null;
            VAC = new SqlParameter[1];

            VAC[0] = new SqlParameter("@Part", SqlDbType.Int);
            VAC[0].Value = nextSem;

            DataTable dt_VAC = SqlHelper.ExecuteDataTable(Connection.My_Connection(), CommandType.Text, @"SELECT [SUBJECTID],[SUBJECTNAME],[Enable],[Part] FROM [dbo].[tbl_VAC_Subject]", VAC);
            ddl_VAC_Select.DataSource = dt_VAC;
            ddl_VAC_Select.DataTextField = "SubjectName";
            ddl_VAC_Select.DataValueField = "SubjectId";
            ddl_VAC_Select.DataBind();
            ddl_VAC_Select.Items.Insert(0, new ListItem("Select VAC", "0"));


            SqlParameter[] SEC = null;
            SEC = new SqlParameter[1];

            SEC[0] = new SqlParameter("@Part", SqlDbType.Int);
            SEC[0].Value = nextSem;
            DataTable dt_SEC = SqlHelper.ExecuteDataTable(Connection.My_Connection(), CommandType.Text, @"SELECT [SUBJECTID],[SUBJECTNAME],[Enable],[Part] FROM [dbo].[tbl_SEC_Subject] where Enable='YES'", SEC);
            ddl_SEC_Select.DataSource = dt_SEC;
            ddl_SEC_Select.DataTextField = "SubjectName";
            ddl_SEC_Select.DataValueField = "SubjectId";
            ddl_SEC_Select.DataBind();
            ddl_SEC_Select.Items.Insert(0, new ListItem("Select SEC", "0"));



            SqlParameter[] DSE = null;
            DSE = new SqlParameter[2];

            DSE[0] = new SqlParameter("@Semester", SqlDbType.Int);
            DSE[0].Value = nextSem;

            DSE[1] = new SqlParameter("@COURSE", SqlDbType.Int);
            DSE[1].Value = course;

            DataTable dt_DSE = SqlHelper.ExecuteDataTable(Connection.My_Connection(), CommandType.Text, @"SELECT        dbo.tbl_Subject.SubjectId, dbo.TBL_DSE_SUBJECT_MAPPING.Semester, dbo.tbl_Subject.SubjectName, dbo.TBL_DSE_SUBJECT_MAPPING.COURSE
            FROM  dbo.TBL_DSE_SUBJECT_MAPPING INNER JOIN  dbo.tbl_Subject ON dbo.TBL_DSE_SUBJECT_MAPPING.SubjectId = dbo.tbl_Subject.SubjectId 
            where dbo.TBL_DSE_SUBJECT_MAPPING.Semester=@Semester and dbo.TBL_DSE_SUBJECT_MAPPING.COURSE=@COURSE", DSE);
            ddl_DSE_select.DataSource = dt_DSE;
            ddl_DSE_select.DataTextField = "SubjectName";
            ddl_DSE_select.DataValueField = "SubjectId";
            ddl_DSE_select.DataBind();
            ddl_DSE_select.Items.Insert(0, new ListItem("Select DSE", "0"));
        }
        catch (Exception ee)
        {
            ScriptManager.RegisterClientScriptBlock(this, this.GetType(), "", "alert('Error in AEC GE VAC SEC <br>" + ee.Message + "')", true);
        }
    }


    protected void lnk_logout_Click(object sender, EventArgs e)
    {
        Session.Abandon();
        Session.Clear();
        Response.Redirect("admissionindex.aspx");
    }   


    protected void btn_update_Click(object sender, EventArgs e)
    {
        try
        {
            if (lbl_regid.Text != "")
            {
                //Update Process

                SqlParameter[] sp = new SqlParameter[12];

                sp[0] = new SqlParameter("@REGISTRATION_ID", SqlDbType.Int);
                sp[0].Value = Convert.ToInt32(lbl_regid.Text);

                sp[1] = new SqlParameter("@GEC_SUBJECT_ID", SqlDbType.Int);
                sp[2] = new SqlParameter("@GEC_SUBJECT_NAME", SqlDbType.NVarChar, 200);

                if (ddl_GE_Select.Visible == true)
                {
                    sp[1].Value = Server.HtmlDecode(ddl_GE_Select.SelectedValue);
                    sp[2].Value = Server.HtmlDecode(ddl_GE_Select.SelectedItem.Text);
                }
                else
                {
                    sp[1].Value = DBNull.Value;
                    sp[2].Value = DBNull.Value;
                }


                sp[3] = new SqlParameter("@VAC_SUBJECT_ID", SqlDbType.Int);
                sp[4] = new SqlParameter("@VAC_SUBJECT_NAME", SqlDbType.NVarChar, 200);

                if (ddl_VAC_Select.Visible == true)
                {
                    sp[3].Value = Server.HtmlDecode(ddl_VAC_Select.SelectedValue);
                    sp[4].Value = Server.HtmlDecode(ddl_VAC_Select.SelectedItem.Text);
                }
                else
                {
                    sp[3].Value = DBNull.Value;
                    sp[4].Value = DBNull.Value;
                }


                sp[5] = new SqlParameter("@SEC_SUBJECT_ID", SqlDbType.Int);
                sp[6] = new SqlParameter("@SEC_SUBJECT_NAME", SqlDbType.NVarChar, 200);

                if (ddl_SEC_Select.Visible == true)
                {
                    sp[5].Value = Server.HtmlDecode(ddl_SEC_Select.SelectedValue);
                    sp[6].Value = Server.HtmlDecode(ddl_SEC_Select.SelectedItem.Text);
                }
                else
                {
                    sp[5].Value = DBNull.Value;
                    sp[6].Value = DBNull.Value;
                }


                sp[7] = new SqlParameter("@DSE_SUBJECT_ID", SqlDbType.Int);
                sp[8] = new SqlParameter("@DSE_SUBJECT_NAME", SqlDbType.NVarChar, 200);

                if (ddl_DSE_select.Visible == true)
                {
                    sp[7].Value = Server.HtmlDecode(ddl_DSE_select.SelectedValue);
                    sp[8].Value = Server.HtmlDecode(ddl_DSE_select.SelectedItem.Text);
                }
                else
                {
                    sp[7].Value = DBNull.Value;
                    sp[8].Value = DBNull.Value;
                }


                sp[9] = new SqlParameter("@AEC_SUBJECT_ID", SqlDbType.Int);
                sp[10] = new SqlParameter("@AEC_SUBJECT_NAME", SqlDbType.NVarChar, 200);

                if (ddl_AEC_Select.Visible == true)
                {
                    sp[9].Value = Server.HtmlDecode(ddl_AEC_Select.SelectedValue);
                    sp[10].Value = Server.HtmlDecode(ddl_AEC_Select.SelectedItem.Text);
                }
                else
                {
                    sp[9].Value = DBNull.Value;
                    sp[10].Value = DBNull.Value;
                }


                sp[11] = new SqlParameter("@REGISTRATION_SEMESTER_ID", SqlDbType.Int);
                sp[11].Value = Convert.ToInt32(lbl_regsubjectid.Text);

                SqlHelper.ExecuteNonQuery(Connection.My_Connection(), CommandType.StoredProcedure, "SP_UPDATE_REGISTRATION_SEMESTER", sp);
                Getdetails();
                ScriptManager.RegisterClientScriptBlock(this, this.GetType(), "", "alert('Record Update Successfully')", true);
            }

        }
        catch (Exception ee)
        {
            ScriptManager.RegisterClientScriptBlock(this, this.GetType(), "", "alert('Error in Save/Update " + ee.Message + "')", true);
        }
    }

}