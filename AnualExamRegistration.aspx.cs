using System;
using System.Data;
using System.Data.SqlClient;
using System.Web.UI;
using System.Web.UI.WebControls;

public partial class AnualExamRegistration : System.Web.UI.Page
{
    SqlParameter[] sp = null;
    UIHelper uiHelper = new UIHelper();
    sql_operations op = new sql_operations();
    SendMsg msg = new SendMsg();
    SqlConnection con = new SqlConnection(Connection.My_Connection());

    protected void Page_Load(object sender, EventArgs e)
    {
        if (!IsPostBack)
        {
            uiHelper.setExamClassType(ddl_admissionclasstype);
            uiHelper.SetAnnualExamsClass(ddl_admissionclass, ddl_admissionclasstype.SelectedValue);
            uiHelper.setCategory(ddl_category);
            uiHelper.setGender(ddl_gender);
            uiHelper.BindStudentType(ddl_StudentType);
            setAnualYear();
            GetAnualFeesDetails();
            lbl_course_id.Text = uiHelper.GetCourseIdFromExamFeesByExamName(ddl_admissionclass.SelectedItem.Text).ToString();
            string workmode = Connection.workMode();
            if (workmode == "Live Mode")
            {
                dv_feesdetails.Visible = false;
            }
            else
            {
                dv_feesdetails.Visible = true;
            }

            if (Request.QueryString["rid"] != null)
            {
                lbl_id.Text = uiHelper.Decrypt(Request.QueryString["rid"]);
                GetAnualdetails();
            }
        }
    }

    protected void GetAnualdetails()
    {
        try
        {
            sp = new SqlParameter[1];
            sp[0] = new SqlParameter("@REGISTRATION_ID", SqlDbType.Int);
            sp[0].Value = Convert.ToInt32(lbl_id.Text);

            DataTable dt_details = SqlHelper.ExecuteDataTable(Connection.My_Connection(), CommandType.StoredProcedure, "ANUAL_EXAM_DETAILS_BY_REGISTRATION", sp);

            txt_university_application.Text = dt_details.Rows[0]["UNIVERSITY_APPILICATION_NO"].ToString();
            ddl_admissionclasstype.SelectedValue = dt_details.Rows[0]["REGISTRATION_TYPE"].ToString();
            ddl_StudentType.SelectedValue = dt_details.Rows[0]["STUDENT_TYPE"].ToString();
            uiHelper.SetAnnualExamsClass(ddl_admissionclass, ddl_admissionclasstype.SelectedValue);
            ddl_admissionclass.SelectedValue = dt_details.Rows[0]["COURSE_NAME"].ToString();
            lbl_course_id.Text = dt_details.Rows[0]["COURSE"].ToString();
            lbl_admission_course_id.Text = dt_details.Rows[0]["EXAM_COURSE_ID"].ToString();
            lbl_coursename.Text = dt_details.Rows[0]["COURSE_SHORT_NAME"].ToString();
            txt_emailid.Text = dt_details.Rows[0]["EMAIL"].ToString();
            ddl_gender.SelectedValue = dt_details.Rows[0]["GENDER"].ToString();
            uiHelper.setCategory(ddl_category);
            ddl_category.SelectedValue = dt_details.Rows[0]["CATEGORY"].ToString();
            setAnualYear();
            ddl_YEAR.SelectedValue = dt_details.Rows[0]["YEAR"].ToString();

            txt_name.Text = dt_details.Rows[0]["STUDENT_NAME"].ToString();
            txt_dob.Text = dt_details.Rows[0]["DOB"].ToString();

            txt_father.Text = dt_details.Rows[0]["FATHERNAME"].ToString();
            txt_mother.Text = dt_details.Rows[0]["MOTHERNAME"].ToString();
            txt_mobile.Text = dt_details.Rows[0]["MOBILENO"].ToString();

            if (Request.QueryString["editbyadmin"] != null)
            {
                lbl_password.Text = dt_details.Rows[0]["PASSWORD"].ToString();
            }

            GetAnualFeesDetails();
            lbl_fees_done.Text = dt_details.Rows[0]["FEES_PAID"].ToString();

            if (lbl_fees_done.Text.ToUpper() == "YES")
            {
                btn_submit.Visible = false;
            }

            if (Request.QueryString["editbyadmin"] != null)
            {
                lbl_password.Text = dt_details.Rows[0]["PASSWORD"].ToString();
                btn_submit.Visible = true;
            }
        }
        catch (Exception ee)
        {
            ScriptManager.RegisterClientScriptBlock(this, this.GetType(), "", "alert('Error in fetching data " + ee.Message + "')", true);
        }
    }

    protected void GetAnualFeesDetails()
    {
        try
        {
            if (ddl_YEAR.SelectedValue != "")
            {
                sp = new SqlParameter[2];
                sp[0] = new SqlParameter("@COURSE_NAME", SqlDbType.VarChar, 100);
                sp[0].Value = ddl_admissionclass.SelectedItem.Text.Trim();

                sp[1] = new SqlParameter("@YEAR", SqlDbType.Int);
                sp[1].Value = Convert.ToInt32(ddl_YEAR.SelectedValue);

                DataTable dt_fees = SqlHelper.ExecuteDataTable(Connection.My_Connection(), CommandType.StoredProcedure, "GetAnualExamFees", sp);

                if (dt_fees.Rows.Count > 0)
                {
                    DataRow row = dt_fees.Rows[0];

                    lbl_admission_course_id.Text = row["EXAM_COURSE_ID"].ToString();
                    lbl_course_id.Text = row["COURSE_ID"].ToString();

                    int l_forwarding = Convert.ToInt32(row["FORWARDING_FEES"]);
                    int l_jbs = Convert.ToInt32(row["JBS_CYL"]);
                    int l_practical = Convert.ToInt32(row["PRACTICAL_FEES"]);
                    int l_total = Convert.ToInt32(row["TOTAL"]);

                    FORWARDING_FEES.Text = l_forwarding.ToString();
                    JBS_CYL.Text = l_jbs.ToString();
                    PRACTICAL.Text = l_practical.ToString();

                    TOTAL.Text = l_total.ToString();
                    TOTAL1.Text = l_total.ToString();

                    lbl_feesdetails.Text = "Total Fees: Rs. " + l_total.ToString();
                    lbl_feesdetails.ForeColor = System.Drawing.Color.Red;
                }
                else
                {
                    lbl_admission_course_id.Text = "";
                    lbl_course_id.Text = "";

                    FORWARDING_FEES.Text = "";
                    JBS_CYL.Text = "";
                    PRACTICAL.Text = "";

                    TOTAL.Text = "";
                    TOTAL1.Text = "";

                    lbl_feesdetails.Text = "Total Fees: Rs. 0";
                }
            }
        }
        catch (Exception ee)
        {
            ScriptManager.RegisterClientScriptBlock(this, this.GetType(), "", "alert('Error while getting fees details: " + ee.Message.Replace("'", "\\'") + "')", true);
        }
    }

    protected void ddl_admissionclasstype_SelectedIndexChanged(object sender, EventArgs e)
    {
        uiHelper.SetAnnualExamsClass(ddl_admissionclass, ddl_admissionclasstype.SelectedValue);
        GetAnualFeesDetails();
        //uiHelper.setEnabledPrivateAdmissionPart(ddl_YEAR, ddl_admissionclass.SelectedItem.Text.Trim());
    }

    protected void setAnualYear()
    {
        try
        {
            string str_query = "SELECT [COURSE_NAME],[COURSE_SHORT_NAME],[YEAR],[ENABLE] FROM [dbo].[TBL_ANUAL_EXAM_FEES]  where COURSE_NAME='" + ddl_admissionclass.SelectedValue + "' and ENABLE = 'Yes'";

            DataTable dt_vacsubject = SqlHelper.ExecuteDataTable(Connection.My_Connection(), CommandType.Text, str_query);
            ddl_YEAR.DataSource = dt_vacsubject;
            ddl_YEAR.DataTextField = "YEAR";
            ddl_YEAR.DataValueField = "YEAR";
            ddl_YEAR.DataBind();
            ddl_YEAR.Items.Insert(0, new ListItem("Select YEAR", ""));
        }
        catch (Exception ee)
        {
            ScriptManager.RegisterClientScriptBlock(this, this.GetType(), "", "alert('Error Semester YEAR " + ee.Message + "')", true);
        }
    }

    protected bool checkIfUserExists(string paraname, string paravalue)
    {
        sp = new SqlParameter[1];
        sp[0] = new SqlParameter("@para", SqlDbType.VarChar, 150);
        sp[0].Value = Server.HtmlEncode(paravalue);

        DataTable dtTable = SqlHelper.ExecuteDataTable(Connection.My_Connection(), CommandType.Text, "select REGISTRATION_ID from TBL_ANUAL_EXAM_REGISTRATION where REGISTRATION_YEAR=" + sql_operations.EnabledYear().ToString() + " AND " + paraname + " = @para", sp);
        return dtTable.Rows.Count == 1;
    }

    protected int ValidateMyPage()
    {
        if (checkIfUserExists("UNIVERSITY_APPILICATION_NO", txt_university_application.Text))
        {
            ScriptManager.RegisterClientScriptBlock(this, this.GetType(), "", "alert('Registration with University Application No. is already done, you can login to update your details or check your University Application No.')", true);
            return (0);
        }
        else
        {
            return (1);
        }

    }

    protected void btn_submit_Click(object sender, EventArgs e)
    {
        string str_year = sql_operations.EnabledYear().ToString();
        int REGISTRATION_ID;
        if (Request.QueryString["rid"] != null)
        {
            #region Update
            try
            {
                try
                {
                    REGISTRATION_ID = Convert.ToInt32(lbl_id.Text);

                    string str_update = @"UPDATE [dbo].[TBL_ANUAL_EXAM_REGISTRATION] SET [EXAM_COURSE_ID]=@EXAM_COURSE_ID,[UNIVERSITY_APPILICATION_NO] = @UNIVERSITY_APPILICATION_NO 
                                        ,[STUDENT_STATUS] = @STUDENT_STATUS ,[REGISTRATION_TYPE] = @REGISTRATION_TYPE ,[STUDENT_TYPE] = @STUDENT_TYPE 
                                        ,[CATEGORY] = @CATEGORY ,[GENDER] = @GENDER ,[COURSE] = @COURSE ,[YEAR] = @YEAR ,[STUDENT_NAME] = @STUDENT_NAME  
                                        ,[DOB] = @DOB ,[FATHERNAME] = @FATHERNAME ,[MOTHERNAME] = @MOTHERNAME ,[MOBILENO] = @MOBILENO
                                        ,[REGISTRATION_YEAR] = @REGISTRATION_YEAR ,[PASSWORD] = @PASSWORD,[EMAIL]=@EMAIL
                                        ,[TOTAL_FEES] = @TOTAL_FEES,[JBS_CYL]=@JBS_CYL,[PRACTICAL_FEES]=@PRACTICAL_FEES                                         
                                        ,[ACTION] = 'UPDATE' ,[DATETIMESTAMP] = GETDATE() WHERE [REGISTRATION_ID] = @REGISTRATION_ID";

                    SqlCommand cmd = new SqlCommand(str_update, con);

                    cmd.Parameters.AddWithValue("@EXAM_COURSE_ID", Convert.ToInt32(lbl_admission_course_id.Text));
                    cmd.Parameters.AddWithValue("@UNIVERSITY_APPILICATION_NO", txt_university_application.Text);
                    cmd.Parameters.AddWithValue("@STUDENT_STATUS", "");
                    cmd.Parameters.AddWithValue("@REGISTRATION_TYPE", ddl_admissionclasstype.Text);
                    cmd.Parameters.AddWithValue("@STUDENT_TYPE", ddl_StudentType.Text);
                    cmd.Parameters.AddWithValue("@CATEGORY", ddl_category.SelectedValue);
                    cmd.Parameters.AddWithValue("@GENDER", ddl_gender.SelectedValue);
                    cmd.Parameters.AddWithValue("@COURSE", Convert.ToInt32(lbl_course_id.Text));
                    cmd.Parameters.AddWithValue("@YEAR", Convert.ToInt32(ddl_YEAR.SelectedValue));
                    cmd.Parameters.AddWithValue("@STUDENT_NAME", txt_name.Text);
                    cmd.Parameters.AddWithValue("@DOB", txt_dob.Text);

                    cmd.Parameters.AddWithValue("@FATHERNAME", txt_father.Text);
                    cmd.Parameters.AddWithValue("@MOTHERNAME", txt_mother.Text);
                    cmd.Parameters.AddWithValue("@MOBILENO", txt_mobile.Text);

                    cmd.Parameters.AddWithValue("@REGISTRATION_YEAR", Convert.ToInt32(str_year));
                    cmd.Parameters.AddWithValue("@PASSWORD", txt_password.Text);
                    cmd.Parameters.AddWithValue("@JBS_CYL", JBS_CYL.Text);
                    cmd.Parameters.AddWithValue("@PRACTICAL_FEES", PRACTICAL.Text);
                    cmd.Parameters.AddWithValue("@EMAIL", Server.HtmlDecode(txt_emailid.Text));
                    cmd.Parameters.AddWithValue("@TOTAL_FEES", Convert.ToInt32(TOTAL.Text));
                    cmd.Parameters.AddWithValue("@REGISTRATION_ID", REGISTRATION_ID);


                    con.Open();
                    cmd.ExecuteNonQuery();
                    Response.Redirect("AnualExamform_print.aspx?rid=" + (uiHelper.encrypt(REGISTRATION_ID.ToString())));
                }
                catch (Exception ee)
                {
                    //ScriptManager.RegisterClientScriptBlock(this, this.GetType(), "", "alert('Error in registration process " + ee.Message + "')", true);
                    lbl_msg.Text = "Error in registration process " + ee.Message + "";
                }
                finally
                {
                    con.Close();
                }
            }
            catch (Exception ee)
            {
                //ScriptManager.RegisterClientScriptBlock(this, this.GetType(), "", "alert('Error in registration process " + ee.Message + "')", true);
                lbl_msg.Text = "Error in registration process " + ee.Message + "";
            }
            #endregion
        }
        else
        {

            #region Insert
            if (ValidateMyPage() == 1)
            {

                REGISTRATION_ID = op.generate_id_sql("SELECT ISNULL(MAX(REGISTRATION_ID),1000) FROM TBL_ANUAL_EXAM_REGISTRATION");

                try
                {
                    string str_insert = @"INSERT INTO [dbo].[TBL_ANUAL_EXAM_REGISTRATION]
                    ([REGISTRATION_ID] ,[EXAM_COURSE_ID],[UNIVERSITY_APPILICATION_NO] ,[STUDENT_STATUS] ,[REGISTRATION_TYPE] ,[STUDENT_TYPE],
                    [CATEGORY] ,[GENDER] ,[COURSE] ,[YEAR] ,[STUDENT_NAME] ,[DOB] ,
                    [FATHERNAME] ,[MOTHERNAME] ,[MOBILENO] ,[DOCUMENT_VERIFICATION] ,[REGISTRATION_DATE] ,
                    [REGISTRATION_YEAR] ,PASSWORD,[JBS_CYL],[PRACTICAL_FEES],[EMAIL],
                    [TOTAL_FEES] ,[ACTION] ,[DATETIMESTAMP])

                    VALUES (@REGISTRATION_ID ,@EXAM_COURSE_ID, @UNIVERSITY_APPILICATION_NO ,@STUDENT_STATUS ,@REGISTRATION_TYPE ,@STUDENT_TYPE,
                    @CATEGORY ,@GENDER ,@COURSE ,@YEAR ,@STUDENT_NAME ,@DOB ,
                    @FATHERNAME ,@MOTHERNAME ,@MOBILENO ,'NO' , GETDATE(),
                    @REGISTRATION_YEAR ,@PASSWORD,@JBS_CYL,@PRACTICAL_FEES,@EMAIL ,@TOTAL_FEES ,'INSERT' ,GETDATE())";

                    SqlCommand cmd = new SqlCommand(str_insert, con);
                    cmd.Parameters.AddWithValue("@REGISTRATION_ID", REGISTRATION_ID);
                    cmd.Parameters.AddWithValue("@EXAM_COURSE_ID", Convert.ToInt32(lbl_admission_course_id.Text));
                    cmd.Parameters.AddWithValue("@UNIVERSITY_APPILICATION_NO", txt_university_application.Text);
                    cmd.Parameters.AddWithValue("@STUDENT_STATUS", "");
                    cmd.Parameters.AddWithValue("@REGISTRATION_TYPE", ddl_admissionclasstype.Text);
                    cmd.Parameters.AddWithValue("@STUDENT_TYPE", ddl_StudentType.Text);

                    cmd.Parameters.AddWithValue("@CATEGORY", ddl_category.SelectedValue);
                    cmd.Parameters.AddWithValue("@GENDER", ddl_gender.SelectedValue);
                    cmd.Parameters.AddWithValue("@COURSE", Convert.ToInt32(lbl_course_id.Text));
                    cmd.Parameters.AddWithValue("@YEAR", Convert.ToInt32(ddl_YEAR.SelectedValue));
                    cmd.Parameters.AddWithValue("@STUDENT_NAME", txt_name.Text);
                    cmd.Parameters.AddWithValue("@DOB", txt_dob.Text);

                    cmd.Parameters.AddWithValue("@FATHERNAME", txt_father.Text);
                    cmd.Parameters.AddWithValue("@MOTHERNAME", txt_mother.Text);
                    cmd.Parameters.AddWithValue("@MOBILENO", txt_mobile.Text);

                    cmd.Parameters.AddWithValue("@REGISTRATION_YEAR", Convert.ToInt32(str_year));

                    cmd.Parameters.AddWithValue("@PASSWORD", txt_password.Text);
                    cmd.Parameters.AddWithValue("@JBS_CYL", JBS_CYL.Text);
                    cmd.Parameters.AddWithValue("@PRACTICAL_FEES", PRACTICAL.Text);

                    cmd.Parameters.AddWithValue("@EMAIL", Server.HtmlDecode(txt_emailid.Text));
                    cmd.Parameters.AddWithValue("@TOTAL_FEES", Convert.ToInt32(TOTAL.Text));

                    con.Open();
                    cmd.ExecuteNonQuery();



                    Response.Redirect("AnualExamform_print.aspx?rid=" + (uiHelper.encrypt(REGISTRATION_ID.ToString())));
                }
                catch (Exception ee)
                {
                    //ScriptManager.RegisterClientScriptBlock(this, this.GetType(), "", "alert('Error in registration process " + ee.Message + "')", true);
                    lbl_msg.Text = "Error in registration process " + ee.Message + "";
                }
                finally
                {
                    con.Close();
                }
            }
            #endregion
        }

    }

    protected void ddl_admissionclass_SelectedIndexChanged(object sender, EventArgs e)
    { 
        setAnualYear();
        GetAnualFeesDetails();
    }
 

    protected void ddl_YEAR_SelectedIndexChanged(object sender, EventArgs e)
    {
        GetAnualFeesDetails();
    }
}