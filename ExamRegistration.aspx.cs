using System;
using System.Data;
using System.Data.SqlClient;
using System.Web.UI;
using System.Web.UI.WebControls;

public partial class ExamRegistration : System.Web.UI.Page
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
            uiHelper.setPrivateEnabledClass(ddl_admissionclass, ddl_admissionclasstype.SelectedValue);
            uiHelper.setCategory(ddl_category);
            uiHelper.setGender(ddl_gender);
            setPart();
            GetFeesDetails();
            lbl_course_id.Text = uiHelper.GetCourseIdFromExamFeesByExamName(ddl_admissionclass.SelectedItem.Text).ToString();
            string workmode = Connection.workMode();
            if(workmode== "Live Mode")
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
                Getdetails();
            }
        }
    }

    protected void Getdetails()
    {
        try
        {


            sp = new SqlParameter[1];
            sp[0] = new SqlParameter("@REGISTRATION_ID", SqlDbType.Int);
            sp[0].Value = Convert.ToInt32(lbl_id.Text);

            DataTable dt_details = SqlHelper.ExecuteDataTable(Connection.My_Connection(), CommandType.StoredProcedure, "PRIVATE_EXAM_DETAILS_BY_REGISTRATION", sp);

            txt_university_application.Text = dt_details.Rows[0]["UNIVERSITY_APPILICATION_NO"].ToString();
            ddl_admissionclasstype.SelectedValue = dt_details.Rows[0]["REGISTRATION_TYPE"].ToString();
            uiHelper.setPrivateEnabledClass(ddl_admissionclass, ddl_admissionclasstype.SelectedValue);
            ddl_admissionclass.SelectedValue = dt_details.Rows[0]["COURSE_NAME"].ToString();
            lbl_course_id.Text = dt_details.Rows[0]["COURSE"].ToString();
            lbl_admission_course_id.Text = dt_details.Rows[0]["EXAM_COURSE_ID"].ToString();
            lbl_coursename.Text = dt_details.Rows[0]["COURSE_SHORT_NAME"].ToString();
            txt_emailid.Text = dt_details.Rows[0]["EMAIL"].ToString(); 
            ddl_gender.SelectedValue = dt_details.Rows[0]["GENDER"].ToString();
            uiHelper.setCategory(ddl_category);
            ddl_category.SelectedValue = dt_details.Rows[0]["CATEGORY"].ToString();                        
            setPart();
            ddl_part.SelectedValue = dt_details.Rows[0]["PART"].ToString();
            
            //ddl_gecsubject.SelectedValue = dt_details.Rows[0]["GEC_SUBJECT_ID"].ToString();
            //GetVACSubject();
            //ddl_vacsubject.SelectedValue = dt_details.Rows[0]["VAC_SUBJECT_ID"].ToString();
            

            txt_name.Text = dt_details.Rows[0]["STUDENT_NAME"].ToString();
            txt_dob.Text = dt_details.Rows[0]["DOB"].ToString();
            
            txt_father.Text = dt_details.Rows[0]["FATHERNAME"].ToString();
            txt_mother.Text = dt_details.Rows[0]["MOTHERNAME"].ToString();
            txt_mobile.Text = dt_details.Rows[0]["MOBILENO"].ToString();

            if (Request.QueryString["editbyadmin"] != null)
            {
                lbl_password.Text = dt_details.Rows[0]["PASSWORD"].ToString();
            }

            GetFeesDetails();
            lbl_fees_done.Text = dt_details.Rows[0]["FEES_PAID"].ToString();

            if(lbl_fees_done.Text.ToUpper()=="YES")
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

   
    protected void GetFeesDetails()
    {
        try
        {
            if (ddl_part.SelectedValue != "")
            {
                sp = new SqlParameter[2];
                sp[0] = new SqlParameter("@COURSE_NAME", SqlDbType.VarChar, 200);
                sp[0].Value = ddl_admissionclass.SelectedItem.Text.Trim();

                sp[1] = new SqlParameter("@PART", SqlDbType.Int);
                sp[1].Value = Convert.ToInt32(ddl_part.SelectedValue);

                DataTable dt_fees = SqlHelper.ExecuteDataTable(Connection.My_Connection(), CommandType.StoredProcedure, "GetExamFees", sp);

                if (dt_fees.Rows.Count > 0)
                {
                    lbl_admission_course_id.Text = dt_fees.Rows[0]["EXAM_COURSE_ID"].ToString();
                    lbl_course_id.Text = dt_fees.Rows[0]["COURSE_ID"].ToString();                    

                    int l_jbs = Convert.ToInt32(dt_fees.Rows[0]["JBS_CYL"].ToString());
                    JBS_CYL.Text = l_jbs.ToString();

                    int l_dsc = Convert.ToInt32(dt_fees.Rows[0]["PRACTICAL_FEES"].ToString());
                    PRACTICAL.Text = l_dsc.ToString();                    

                    int l_total = l_jbs + l_dsc ;
                    TOTAL.Text = l_total.ToString();
                    TOTAL1.Text = l_total.ToString();

                    lbl_feesdetails.Text = "Total Fees: Rs. " + TOTAL.Text;
                    lbl_feesdetails.ForeColor = System.Drawing.Color.Red;
                }
                else
                {
                    lbl_admission_course_id.Text = "0";
                    lbl_course_id.Text = "0";

                    JBS_CYL.Text = "0";
                    PRACTICAL.Text = "0";
                    

                    TOTAL.Text = "0";
                    TOTAL1.Text = "0";
                }
            }
        }
        catch (Exception ee)
        {
            ScriptManager.RegisterClientScriptBlock(this, this.GetType(), "", "alert('Error while getting fees details " + ee.Message + "')", true);
        }
    }
    protected void ddl_admissionclasstype_SelectedIndexChanged(object sender, EventArgs e)
    {
        uiHelper.setPrivateEnabledClass(ddl_admissionclass, ddl_admissionclasstype.SelectedValue);
        GetFeesDetails();
        uiHelper.setEnabledPrivateAdmissionPart(ddl_part, ddl_admissionclass.SelectedItem.Text.Trim());
    }

    private void ManageSemesterDivs()
    {
        // पहले दोनों div hide
        dv_3rdsem.Visible = false;
        dv_5thsemm.Visible = false;

        // Semester Value
        string semester = ddl_part.SelectedValue;

        // =========================
        // Semester 1
        // =========================
        if (semester == "1")
        {
            // कोई div show नहीं होगा
            // लेकिन controls hidden रहेंगे इसलिए value save हो जाएगी
        }

        // =========================
        // Semester 3
        // =========================
        else if (semester == "3")
        {
            // केवल 1st & 2nd semester subject div
            //dv_3rdsem.Visible = true;
        }

        // =========================
        // Semester 5
        // =========================
        else if (semester == "5")
        {
            // दोनों div show होंगे
            //dv_3rdsem.Visible = true;
            //dv_5thsemm.Visible = true;
        }
    }

    protected void GetGE()
    {
        try
        {
            string semester = ddl_part.SelectedValue;

            string Query = @"SELECT S.SubjectName,G.SubjectId FROM dbo.tbl_Subject AS S INNER JOIN dbo.TBL_GEC_SUBJECT AS G ON S.SubjectId = G.SubjectId WHERE G.Semester = @Semester AND G.COURSE = @COURSE";
            string Querydsc = @"SELECT S.SubjectName,G.SubjectId FROM dbo.tbl_Subject AS S INNER JOIN dbo.TBL_DSE_SUBJECT_MAPPING AS G ON S.SubjectId = G.SubjectId WHERE G.Semester = @Semester AND G.COURSE = @COURSE";
            string vacquery = @"SELECT [SubjectId],[SubjectName],[Part],[Enable] FROM [dbo].[tbl_VAC_Subject] WHERE Part = @Part and Enable='YES'";
            string secquery = @"SELECT [SubjectId],[SubjectName],[Part],[Enable] FROM [dbo].[tbl_SEC_Subject] WHERE Part = @Part and Enable='YES'";
            // =====================
            // 1st Semester
            // =====================

            DataTable dt_sem1 = SqlHelper.ExecuteDataTable(Connection.My_Connection(), CommandType.Text, Query, new SqlParameter("@Semester", 1), new SqlParameter("@COURSE", ddl_admissionclass.SelectedValue));
            DataTable dt_vacsem1 = SqlHelper.ExecuteDataTable(Connection.My_Connection(), CommandType.Text, vacquery, new SqlParameter("@Part", 1));
            DataTable dt_vacsem3 = SqlHelper.ExecuteDataTable(Connection.My_Connection(), CommandType.Text, vacquery, new SqlParameter("@Part", 3));
            DataTable dt_semdsc3 = SqlHelper.ExecuteDataTable(Connection.My_Connection(), CommandType.Text, Querydsc, new SqlParameter("@Semester", 3), new SqlParameter("@COURSE", ddl_admissionclass.SelectedValue));
            // =====================
            // 2nd Semester
            // =====================

            DataTable dt_sem2 = SqlHelper.ExecuteDataTable(Connection.My_Connection(), CommandType.Text, Query, new SqlParameter("@Semester", 2), new SqlParameter("@COURSE", ddl_admissionclass.SelectedValue));
            DataTable dt_secsem2 = SqlHelper.ExecuteDataTable(Connection.My_Connection(), CommandType.Text, secquery, new SqlParameter("@Part", 2));
            DataTable dt_secsem4 = SqlHelper.ExecuteDataTable(Connection.My_Connection(), CommandType.Text, secquery, new SqlParameter("@Part", 4));
            DataTable dt_semdsc4 = SqlHelper.ExecuteDataTable(Connection.My_Connection(), CommandType.Text, Querydsc, new SqlParameter("@Semester", 4), new SqlParameter("@COURSE", ddl_admissionclass.SelectedValue));

            if (semester == "3")
            {

                ddl_ge_sem1.DataSource = dt_sem1;
                ddl_ge_sem1.DataTextField = "SubjectName";
                ddl_ge_sem1.DataValueField = "SubjectId";
                ddl_ge_sem1.DataBind();
                ddl_ge_sem1.Items.Insert(0, new ListItem("--Select Subject--", "0"));

                ddl_vac_sem1.DataSource = dt_vacsem1;
                ddl_vac_sem1.DataTextField = "SubjectName";
                ddl_vac_sem1.DataValueField = "SubjectId";
                ddl_vac_sem1.DataBind();
                ddl_vac_sem1.Items.Insert(0, new ListItem("--Select Subject--", "0"));

                ddl_ge_sem2.DataSource = dt_sem2;
                ddl_ge_sem2.DataTextField = "SubjectName";
                ddl_ge_sem2.DataValueField = "SubjectId";
                ddl_ge_sem2.DataBind();
                ddl_ge_sem2.Items.Insert(0, new ListItem("--Select Subject--", "0"));

                ddl_sec_sem2.DataSource = dt_secsem2;
                ddl_sec_sem2.DataTextField = "SubjectName";
                ddl_sec_sem2.DataValueField = "SubjectId";
                ddl_sec_sem2.DataBind();
                ddl_sec_sem2.Items.Insert(0, new ListItem("--Select Subject--", "0"));
            }
            else if (semester == "5")
            {
                // Start 1st Semester              
                ddl_ge_sem1.DataSource = dt_sem1;
                ddl_ge_sem1.DataTextField = "SubjectName";
                ddl_ge_sem1.DataValueField = "SubjectId";
                ddl_ge_sem1.DataBind();
                ddl_ge_sem1.Items.Insert(0, new ListItem("--Select Subject--", "0"));

                ddl_vac_sem1.DataSource = dt_vacsem1;
                ddl_vac_sem1.DataTextField = "SubjectName";
                ddl_vac_sem1.DataValueField = "SubjectId";
                ddl_vac_sem1.DataBind();
                ddl_vac_sem1.Items.Insert(0, new ListItem("--Select Subject--", "0"));

                // Start 2nd Semester
                ddl_ge_sem2.DataSource = dt_sem2;
                ddl_ge_sem2.DataTextField = "SubjectName";
                ddl_ge_sem2.DataValueField = "SubjectId";
                ddl_ge_sem2.DataBind();
                ddl_ge_sem2.Items.Insert(0, new ListItem("--Select Subject--", "0"));

                ddl_sec_sem2.DataSource = dt_secsem2;
                ddl_sec_sem2.DataTextField = "SubjectName";
                ddl_sec_sem2.DataValueField = "SubjectId";
                ddl_sec_sem2.DataBind();
                ddl_sec_sem2.Items.Insert(0, new ListItem("--Select Subject--", "0"));

                // Start 3rd Semester
                ddl_dse_sem3rd_5th.DataSource = dt_semdsc3;
                ddl_dse_sem3rd_5th.DataTextField = "SubjectName";
                ddl_dse_sem3rd_5th.DataValueField = "SubjectId";
                ddl_dse_sem3rd_5th.DataBind();
                ddl_dse_sem3rd_5th.Items.Insert(0, new ListItem("--Select Subject--", "0"));

                ddl_vac_sem3rd_5th.DataSource = dt_vacsem3;
                ddl_vac_sem3rd_5th.DataTextField = "SubjectName";
                ddl_vac_sem3rd_5th.DataValueField = "SubjectId";
                ddl_vac_sem3rd_5th.DataBind();
                ddl_vac_sem3rd_5th.Items.Insert(0, new ListItem("--Select Subject--", "0"));

                // Start 4th Semester
                ddl_dse_sem4th_5th.DataSource = dt_semdsc4;
                ddl_dse_sem4th_5th.DataTextField = "SubjectName";
                ddl_dse_sem4th_5th.DataValueField = "SubjectId";
                ddl_dse_sem4th_5th.DataBind();
                ddl_dse_sem4th_5th.Items.Insert(0, new ListItem("--Select Subject--", "0"));

                ddl_sec_sem4th_5th.DataSource = dt_secsem4;
                ddl_sec_sem4th_5th.DataTextField = "SubjectName";
                ddl_sec_sem4th_5th.DataValueField = "SubjectId";
                ddl_sec_sem4th_5th.DataBind();
                ddl_sec_sem4th_5th.Items.Insert(0, new ListItem("--Select Subject--", "0"));
            }
        }
        catch (Exception ee)
        {
            ScriptManager.RegisterClientScriptBlock(this, this.GetType(), "", "alert('Error in GE <br>" + ee.Message + "')", true);
        }
    }

    protected void setPart()
    {
        try
        {
            string str_query = "SELECT [COURSE_NAME],[COURSE_SHORT_NAME],[PART],[ENABLE] FROM [dbo].[TBL_EXAM_FEES]  where COURSE_NAME='" + ddl_admissionclass.SelectedValue + "' and ENABLE = 'Yes'";

            DataTable dt_vacsubject = SqlHelper.ExecuteDataTable(Connection.My_Connection(), CommandType.Text, str_query);
            ddl_part.DataSource = dt_vacsubject;
            ddl_part.DataTextField = "PART";
            ddl_part.DataValueField = "PART";
            ddl_part.DataBind();
            ddl_part.Items.Insert(0, new ListItem("Select Part", "0"));
        }
        catch (Exception ee)
        {
            ScriptManager.RegisterClientScriptBlock(this, this.GetType(), "", "alert('Error Semester Part " + ee.Message + "')", true);
        }
    }
    protected bool checkIfUserExists(string paraname, string paravalue)
    {
        sp = new SqlParameter[1];
        sp[0] = new SqlParameter("@para", SqlDbType.VarChar, 150);
        sp[0].Value = Server.HtmlEncode(paravalue);

        DataTable dtTable = SqlHelper.ExecuteDataTable(Connection.My_Connection(), CommandType.Text, "select REGISTRATION_ID from TBL_EXAM_REGISTRATION where REGISTRATION_YEAR="+sql_operations.EnabledYear().ToString()+" AND " + paraname + " = @para", sp);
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
        if (Request.QueryString["rid"]!=null)
        {
            #region Update
            try
            {
                try
                {
                    REGISTRATION_ID = Convert.ToInt32(lbl_id.Text);

                    string str_update = @"UPDATE [dbo].[TBL_EXAM_REGISTRATION] SET [EXAM_COURSE_ID]=@EXAM_COURSE_ID,[UNIVERSITY_APPILICATION_NO] = @UNIVERSITY_APPILICATION_NO 
                                        ,[STUDENT_STATUS] = @STUDENT_STATUS
                                        ,[REGISTRATION_TYPE] = @REGISTRATION_TYPE

                                        ,[CATEGORY] = @CATEGORY
                                        ,[GENDER] = @GENDER
                                        ,[COURSE] = @COURSE
                                        ,[PART] = @PART
                                        ,[STUDENT_NAME] = @STUDENT_NAME
                                        ,[DOB] = @DOB

                                        ,[FATHERNAME] = @FATHERNAME
                                        ,[MOTHERNAME] = @MOTHERNAME
                                        ,[MOBILENO] = @MOBILENO

                                        ,[REGISTRATION_YEAR] = @REGISTRATION_YEAR  
                                        
                                        ,[PASSWORD] = @PASSWORD,[EMAIL]=@EMAIL
                                        ,[TOTAL_FEES] = @TOTAL_FEES,[JBS_CYL]=@JBS_CYL,[PRACTICAL_FEES]=@PRACTICAL_FEES                                         
                                        ,[ACTION] = 'UPDATE'
                                        ,[DATETIMESTAMP] = GETDATE() WHERE [REGISTRATION_ID] = @REGISTRATION_ID";

                    SqlCommand cmd = new SqlCommand(str_update, con);

                    cmd.Parameters.AddWithValue("@EXAM_COURSE_ID", Convert.ToInt32(lbl_admission_course_id.Text));
                    cmd.Parameters.AddWithValue("@UNIVERSITY_APPILICATION_NO", txt_university_application.Text);
                    cmd.Parameters.AddWithValue("@STUDENT_STATUS", "PRIVATE");
                    cmd.Parameters.AddWithValue("@REGISTRATION_TYPE", ddl_admissionclasstype.Text);

                    cmd.Parameters.AddWithValue("@CATEGORY", ddl_category.SelectedValue);
                    cmd.Parameters.AddWithValue("@GENDER", ddl_gender.SelectedValue);
                    cmd.Parameters.AddWithValue("@COURSE", Convert.ToInt32(lbl_course_id.Text));
                    cmd.Parameters.AddWithValue("@PART", Convert.ToInt32(ddl_part.SelectedValue));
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

                    //if (ddl_college.SelectedValue == "Other College")
                    //{
                    //    SqlCommand cmdothercollege = new SqlCommand(@"
                    //    INSERT INTO TBL_REGISTRATIONSEMESTER_SUBJECT
                    //    (
                    //        REGISTRATION_ID,
                    //        SEMESTER,
                    //        GEC_SUBJECT_ID,GEC_SUBJECT_NAME,
                    //        VAC_SUBJECT_ID,VAC_SUBJECT_NAME,
                    //        SEC_SUBJECT_ID,SEC_SUBJECT_NAME,
                    //        DSE_SUBJECT_ID,DSE_SUBJECT_NAME,
                    //        AEC_SUBJECT_ID,AEC_SUBJECT_NAME
                    //    )
                    //    VALUES
                    //    (
                    //        @REGISTRATION_ID,
                    //        1,
                    //        NULL,NULL,
                    //        NULL,NULL,
                    //        NULL,NULL,
                    //        NULL,NULL,
                    //        NULL,NULL
                    //    )", conn);

                    //    cmdothercollege.Parameters.AddWithValue("@REGISTRATION_ID", registrationId);
                    //    cmdothercollege.ExecuteNonQuery();
                    //}
                    //else
                    //{
                    //    // SUBJECT TABLE INSERT / UPDATE
                    //    // ==========================================================

                    //    if (isUpdate)
                    //    {
                    //        // OLD DATA DELETE
                    //        SqlCommand delCmd = new SqlCommand(
                    //        @"DELETE FROM TBL_REGISTRATIONSEMESTER_SUBJECT 
                    //  WHERE REGISTRATION_ID=@REGISTRATION_ID", conn);

                    //        delCmd.Parameters.AddWithValue("@REGISTRATION_ID", registrationId);
                    //        delCmd.ExecuteNonQuery();
                    //    }

                    //    // ==========================================================
                    //    // 3RD SEMESTER
                    //    // ==========================================================

                    //    if (ddl_part.SelectedValue == "3")
                    //    {
                    //        // -------------------------
                    //        // SEMESTER 1
                    //        // -------------------------

                    //        string insertSem1 = @"
                    //INSERT INTO TBL_REGISTRATIONSEMESTER_SUBJECT
                    //(
                    //    REGISTRATION_ID,
                    //    SEMESTER,
                    //    GEC_SUBJECT_ID,
                    //    GEC_SUBJECT_NAME,
                    //    VAC_SUBJECT_ID,
                    //    VAC_SUBJECT_NAME,
                    //    SEC_SUBJECT_ID,
                    //    SEC_SUBJECT_NAME,
                    //    DSE_SUBJECT_ID,
                    //    DSE_SUBJECT_NAME,
                    //    AEC_SUBJECT_ID,
                    //    AEC_SUBJECT_NAME
                    //)
                    //VALUES
                    //(
                    //    @REGISTRATION_ID,
                    //    1,
                    //    @GEC_SUBJECT_ID,
                    //    @GEC_SUBJECT_NAME,
                    //    @VAC_SUBJECT_ID,
                    //    @VAC_SUBJECT_NAME,
                    //    NULL,
                    //    NULL,
                    //    NULL,
                    //    NULL,
                    //    NULL,
                    //    NULL
                    //)";

                    //        SqlCommand cmdSem1 = new SqlCommand(insertSem1, conn);

                    //        cmdSem1.Parameters.AddWithValue("@REGISTRATION_ID", registrationId);
                    //        cmdSem1.Parameters.AddWithValue("@GEC_SUBJECT_ID", ddl_ge_sem1.SelectedValue);
                    //        cmdSem1.Parameters.AddWithValue("@GEC_SUBJECT_NAME", ddl_ge_sem1.SelectedItem.Text);

                    //        cmdSem1.Parameters.AddWithValue("@VAC_SUBJECT_ID", ddl_vac_sem1.SelectedValue);
                    //        cmdSem1.Parameters.AddWithValue("@VAC_SUBJECT_NAME", ddl_vac_sem1.SelectedItem.Text);

                    //        cmdSem1.ExecuteNonQuery();

                    //        // -------------------------
                    //        // SEMESTER 2
                    //        // -------------------------

                    //        string insertSem2 = @"
                    //INSERT INTO TBL_REGISTRATIONSEMESTER_SUBJECT
                    //(
                    //    REGISTRATION_ID,
                    //    SEMESTER,
                    //    GEC_SUBJECT_ID,
                    //    GEC_SUBJECT_NAME,
                    //    VAC_SUBJECT_ID,
                    //    VAC_SUBJECT_NAME,
                    //    SEC_SUBJECT_ID,
                    //    SEC_SUBJECT_NAME,
                    //    DSE_SUBJECT_ID,
                    //    DSE_SUBJECT_NAME,
                    //    AEC_SUBJECT_ID,
                    //    AEC_SUBJECT_NAME
                    //)
                    //VALUES
                    //(
                    //    @REGISTRATION_ID,
                    //    2,
                    //    @GEC_SUBJECT_ID,
                    //    @GEC_SUBJECT_NAME,
                    //    NULL,
                    //    NULL,
                    //    @SEC_SUBJECT_ID,
                    //    @SEC_SUBJECT_NAME,
                    //    NULL,
                    //    NULL,
                    //    NULL,
                    //    NULL
                    //)";

                    //        SqlCommand cmdSem2 = new SqlCommand(insertSem2, conn);

                    //        cmdSem2.Parameters.AddWithValue("@REGISTRATION_ID", registrationId);

                    //        cmdSem2.Parameters.AddWithValue("@GEC_SUBJECT_ID", ddl_ge_sem2.SelectedValue);
                    //        cmdSem2.Parameters.AddWithValue("@GEC_SUBJECT_NAME", ddl_ge_sem2.SelectedItem.Text);

                    //        cmdSem2.Parameters.AddWithValue("@SEC_SUBJECT_ID", ddl_sec_sem2.SelectedValue);
                    //        cmdSem2.Parameters.AddWithValue("@SEC_SUBJECT_NAME", ddl_sec_sem2.SelectedItem.Text);

                    //        cmdSem2.ExecuteNonQuery();
                    //    }

                    //    // ==========================================================
                    //    // 5TH SEMESTER
                    //    // ==========================================================

                    //    if (ddl_part.SelectedValue == "5")
                    //    {
                    //        // -------------------------
                    //        // SEMESTER 1
                    //        // -------------------------

                    //        SqlCommand cmdSem1 = new SqlCommand(@"
                    //        INSERT INTO TBL_REGISTRATIONSEMESTER_SUBJECT
                    //        (
                    //            REGISTRATION_ID,SEMESTER,
                    //            GEC_SUBJECT_ID,GEC_SUBJECT_NAME,
                    //            VAC_SUBJECT_ID,VAC_SUBJECT_NAME,
                    //            SEC_SUBJECT_ID,SEC_SUBJECT_NAME,
                    //            DSE_SUBJECT_ID,DSE_SUBJECT_NAME,
                    //            AEC_SUBJECT_ID,AEC_SUBJECT_NAME
                    //        )
                    //        VALUES
                    //        (
                    //            @REGISTRATION_ID,1,
                    //            @GEC_SUBJECT_ID,@GEC_SUBJECT_NAME,
                    //            @VAC_SUBJECT_ID,@VAC_SUBJECT_NAME,
                    //            NULL,NULL,NULL,NULL,NULL,NULL)", conn);

                    //        cmdSem1.Parameters.AddWithValue("@REGISTRATION_ID", registrationId);
                    //        cmdSem1.Parameters.AddWithValue("@GEC_SUBJECT_ID", ddl_ge_sem1.SelectedValue);
                    //        cmdSem1.Parameters.AddWithValue("@GEC_SUBJECT_NAME", ddl_ge_sem1.SelectedItem.Text);

                    //        cmdSem1.Parameters.AddWithValue("@VAC_SUBJECT_ID", ddl_vac_sem1.SelectedValue);
                    //        cmdSem1.Parameters.AddWithValue("@VAC_SUBJECT_NAME", ddl_vac_sem1.SelectedItem.Text);

                    //        cmdSem1.ExecuteNonQuery();

                    //        // -------------------------
                    //        // SEMESTER 2
                    //        // -------------------------

                    //        SqlCommand cmdSem2 = new SqlCommand(@"
                    //        INSERT INTO TBL_REGISTRATIONSEMESTER_SUBJECT
                    //        (
                    //            REGISTRATION_ID,SEMESTER,
                    //            GEC_SUBJECT_ID,GEC_SUBJECT_NAME,
                    //            VAC_SUBJECT_ID,VAC_SUBJECT_NAME,
                    //            SEC_SUBJECT_ID,SEC_SUBJECT_NAME,
                    //            DSE_SUBJECT_ID,DSE_SUBJECT_NAME,
                    //            AEC_SUBJECT_ID,AEC_SUBJECT_NAME
                    //        )
                    //        VALUES
                    //        (
                    //            @REGISTRATION_ID,2,
                    //            @GEC_SUBJECT_ID,@GEC_SUBJECT_NAME,
                    //            NULL,NULL,
                    //            @SEC_SUBJECT_ID,@SEC_SUBJECT_NAME,
                    //            NULL,NULL,NULL,NULL)", conn);

                    //        cmdSem2.Parameters.AddWithValue("@REGISTRATION_ID", registrationId);

                    //        cmdSem2.Parameters.AddWithValue("@GEC_SUBJECT_ID", ddl_ge_sem2.SelectedValue);
                    //        cmdSem2.Parameters.AddWithValue("@GEC_SUBJECT_NAME", ddl_ge_sem2.SelectedItem.Text);

                    //        cmdSem2.Parameters.AddWithValue("@SEC_SUBJECT_ID", ddl_sec_sem2.SelectedValue);
                    //        cmdSem2.Parameters.AddWithValue("@SEC_SUBJECT_NAME", ddl_sec_sem2.SelectedItem.Text);

                    //        cmdSem2.ExecuteNonQuery();

                    //        // -------------------------
                    //        // SEMESTER 3
                    //        // -------------------------

                    //        SqlCommand cmdSem3 = new SqlCommand(@"
                    //INSERT INTO TBL_REGISTRATIONSEMESTER_SUBJECT
                    //(
                    //    REGISTRATION_ID,SEMESTER,
                    //    GEC_SUBJECT_ID,GEC_SUBJECT_NAME,
                    //    VAC_SUBJECT_ID,VAC_SUBJECT_NAME,
                    //    SEC_SUBJECT_ID,SEC_SUBJECT_NAME,
                    //    DSE_SUBJECT_ID,DSE_SUBJECT_NAME,
                    //    AEC_SUBJECT_ID,AEC_SUBJECT_NAME
                    //)
                    //VALUES
                    //(
                    //    @REGISTRATION_ID,3,
                    //    NULL,NULL,
                    //    @VAC_SUBJECT_ID,@VAC_SUBJECT_NAME,
                    //    NULL,NULL,
                    //    @DSE_SUBJECT_ID,@DSE_SUBJECT_NAME,
                    //    NULL,NULL
                    //)", conn);

                    //        cmdSem3.Parameters.AddWithValue("@REGISTRATION_ID", registrationId);

                    //        cmdSem3.Parameters.AddWithValue("@VAC_SUBJECT_ID", ddl_vac_sem3rd_5th.SelectedValue);
                    //        cmdSem3.Parameters.AddWithValue("@VAC_SUBJECT_NAME", ddl_vac_sem3rd_5th.SelectedItem.Text);

                    //        cmdSem3.Parameters.AddWithValue("@DSE_SUBJECT_ID", ddl_dse_sem3rd_5th.SelectedValue);
                    //        cmdSem3.Parameters.AddWithValue("@DSE_SUBJECT_NAME", ddl_dse_sem3rd_5th.SelectedItem.Text);

                    //        cmdSem3.ExecuteNonQuery();

                    //        // -------------------------
                    //        // SEMESTER 4
                    //        // -------------------------

                    //        SqlCommand cmdSem4 = new SqlCommand(@"
                    //INSERT INTO TBL_REGISTRATIONSEMESTER_SUBJECT
                    //(
                    //    REGISTRATION_ID,SEMESTER,
                    //    GEC_SUBJECT_ID,GEC_SUBJECT_NAME,
                    //    VAC_SUBJECT_ID,VAC_SUBJECT_NAME,
                    //    SEC_SUBJECT_ID,SEC_SUBJECT_NAME,
                    //    DSE_SUBJECT_ID,DSE_SUBJECT_NAME,
                    //    AEC_SUBJECT_ID,AEC_SUBJECT_NAME
                    //)
                    //VALUES
                    //(
                    //    @REGISTRATION_ID,4,
                    //    NULL,NULL,
                    //    NULL,NULL,
                    //    @SEC_SUBJECT_ID,@SEC_SUBJECT_NAME,
                    //    @DSE_SUBJECT_ID,@DSE_SUBJECT_NAME,
                    //    NULL,NULL
                    //)", conn);

                    //        cmdSem4.Parameters.AddWithValue("@REGISTRATION_ID", registrationId);

                    //        cmdSem4.Parameters.AddWithValue("@SEC_SUBJECT_ID", ddl_sec_sem4th_5th.SelectedValue);
                    //        cmdSem4.Parameters.AddWithValue("@SEC_SUBJECT_NAME", ddl_sec_sem4th_5th.SelectedItem.Text);

                    //        cmdSem4.Parameters.AddWithValue("@DSE_SUBJECT_ID", ddl_dse_sem4th_5th.SelectedValue);
                    //        cmdSem4.Parameters.AddWithValue("@DSE_SUBJECT_NAME", ddl_dse_sem4th_5th.SelectedItem.Text);

                    //        cmdSem4.ExecuteNonQuery();
                    //    }
                    //}  

                    Response.Redirect("Examform_print.aspx?rid=" + (uiHelper.encrypt(REGISTRATION_ID.ToString())));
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
                
                REGISTRATION_ID = op.generate_id_sql("SELECT ISNULL(MAX(REGISTRATION_ID),1000) FROM TBL_EXAM_REGISTRATION");

                try
                {
                    string str_insert = @"INSERT INTO [dbo].[TBL_EXAM_REGISTRATION]
                    ([REGISTRATION_ID] ,[EXAM_COURSE_ID],[UNIVERSITY_APPILICATION_NO] ,[STUDENT_STATUS] ,[REGISTRATION_TYPE] ,
                    [CATEGORY] ,[GENDER] ,[COURSE] ,[PART] ,[STUDENT_NAME] ,[DOB] ,
                    [FATHERNAME] ,[MOTHERNAME] ,[MOBILENO] ,[DOCUMENT_VERIFICATION] ,[REGISTRATION_DATE] ,
                    [REGISTRATION_YEAR] ,PASSWORD,[JBS_CYL],[PRACTICAL_FEES],[EMAIL],
                    [TOTAL_FEES] ,[ACTION] ,[DATETIMESTAMP])

                    VALUES (@REGISTRATION_ID ,@EXAM_COURSE_ID, @UNIVERSITY_APPILICATION_NO ,@STUDENT_STATUS ,@REGISTRATION_TYPE ,
                    @CATEGORY ,@GENDER ,@COURSE ,@PART ,@STUDENT_NAME ,@DOB ,
                    @FATHERNAME ,@MOTHERNAME ,@MOBILENO ,'NO' , GETDATE(),
                    @REGISTRATION_YEAR ,@PASSWORD,@JBS_CYL,@PRACTICAL_FEES,@EMAIL ,@TOTAL_FEES ,'INSERT' ,GETDATE())";

                    SqlCommand cmd = new SqlCommand(str_insert, con);
                    cmd.Parameters.AddWithValue("@REGISTRATION_ID", REGISTRATION_ID);
                    cmd.Parameters.AddWithValue("@EXAM_COURSE_ID", Convert.ToInt32(lbl_admission_course_id.Text));
                    cmd.Parameters.AddWithValue("@UNIVERSITY_APPILICATION_NO", txt_university_application.Text);
                    cmd.Parameters.AddWithValue("@STUDENT_STATUS", "PRIVATE");
                    cmd.Parameters.AddWithValue("@REGISTRATION_TYPE", ddl_admissionclasstype.Text);

                    cmd.Parameters.AddWithValue("@CATEGORY", ddl_category.SelectedValue);
                    cmd.Parameters.AddWithValue("@GENDER", ddl_gender.SelectedValue);
                    cmd.Parameters.AddWithValue("@COURSE", Convert.ToInt32(lbl_course_id.Text));
                    cmd.Parameters.AddWithValue("@PART", Convert.ToInt32(ddl_part.SelectedValue));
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

                    //if (ddl_college.SelectedValue == "Other College")
                    //{
                    //    SqlCommand cmdothercollege = new SqlCommand(@"
                    //    INSERT INTO TBL_REGISTRATIONSEMESTER_SUBJECT
                    //    (
                    //        REGISTRATION_ID,
                    //        SEMESTER,
                    //        GEC_SUBJECT_ID,GEC_SUBJECT_NAME,
                    //        VAC_SUBJECT_ID,VAC_SUBJECT_NAME,
                    //        SEC_SUBJECT_ID,SEC_SUBJECT_NAME,
                    //        DSE_SUBJECT_ID,DSE_SUBJECT_NAME,
                    //        AEC_SUBJECT_ID,AEC_SUBJECT_NAME
                    //    )
                    //    VALUES
                    //    (
                    //        @REGISTRATION_ID,
                    //        1,
                    //        NULL,NULL,
                    //        NULL,NULL,
                    //        NULL,NULL,
                    //        NULL,NULL,
                    //        NULL,NULL
                    //    )", conn);

                    //    cmdothercollege.Parameters.AddWithValue("@REGISTRATION_ID", registrationId);
                    //    cmdothercollege.ExecuteNonQuery();
                    //}
                    //else
                    //{
                    //    // SUBJECT TABLE INSERT / UPDATE
                    //    // ==========================================================

                    //    if (isUpdate)
                    //    {
                    //        // OLD DATA DELETE
                    //        SqlCommand delCmd = new SqlCommand(
                    //        @"DELETE FROM TBL_REGISTRATIONSEMESTER_SUBJECT 
                    //  WHERE REGISTRATION_ID=@REGISTRATION_ID", conn);

                    //        delCmd.Parameters.AddWithValue("@REGISTRATION_ID", registrationId);
                    //        delCmd.ExecuteNonQuery();
                    //    }

                    //    // ==========================================================
                    //    // 3RD SEMESTER
                    //    // ==========================================================

                    //    if (ddl_part.SelectedValue == "3")
                    //    {
                    //        // -------------------------
                    //        // SEMESTER 1
                    //        // -------------------------

                    //        string insertSem1 = @"
                    //INSERT INTO TBL_REGISTRATIONSEMESTER_SUBJECT
                    //(
                    //    REGISTRATION_ID,
                    //    SEMESTER,
                    //    GEC_SUBJECT_ID,
                    //    GEC_SUBJECT_NAME,
                    //    VAC_SUBJECT_ID,
                    //    VAC_SUBJECT_NAME,
                    //    SEC_SUBJECT_ID,
                    //    SEC_SUBJECT_NAME,
                    //    DSE_SUBJECT_ID,
                    //    DSE_SUBJECT_NAME,
                    //    AEC_SUBJECT_ID,
                    //    AEC_SUBJECT_NAME
                    //)
                    //VALUES
                    //(
                    //    @REGISTRATION_ID,
                    //    1,
                    //    @GEC_SUBJECT_ID,
                    //    @GEC_SUBJECT_NAME,
                    //    @VAC_SUBJECT_ID,
                    //    @VAC_SUBJECT_NAME,
                    //    NULL,
                    //    NULL,
                    //    NULL,
                    //    NULL,
                    //    NULL,
                    //    NULL
                    //)";

                    //        SqlCommand cmdSem1 = new SqlCommand(insertSem1, conn);

                    //        cmdSem1.Parameters.AddWithValue("@REGISTRATION_ID", registrationId);
                    //        cmdSem1.Parameters.AddWithValue("@GEC_SUBJECT_ID", ddl_ge_sem1.SelectedValue);
                    //        cmdSem1.Parameters.AddWithValue("@GEC_SUBJECT_NAME", ddl_ge_sem1.SelectedItem.Text);

                    //        cmdSem1.Parameters.AddWithValue("@VAC_SUBJECT_ID", ddl_vac_sem1.SelectedValue);
                    //        cmdSem1.Parameters.AddWithValue("@VAC_SUBJECT_NAME", ddl_vac_sem1.SelectedItem.Text);

                    //        cmdSem1.ExecuteNonQuery();

                    //        // -------------------------
                    //        // SEMESTER 2
                    //        // -------------------------

                    //        string insertSem2 = @"
                    //INSERT INTO TBL_REGISTRATIONSEMESTER_SUBJECT
                    //(
                    //    REGISTRATION_ID,
                    //    SEMESTER,
                    //    GEC_SUBJECT_ID,
                    //    GEC_SUBJECT_NAME,
                    //    VAC_SUBJECT_ID,
                    //    VAC_SUBJECT_NAME,
                    //    SEC_SUBJECT_ID,
                    //    SEC_SUBJECT_NAME,
                    //    DSE_SUBJECT_ID,
                    //    DSE_SUBJECT_NAME,
                    //    AEC_SUBJECT_ID,
                    //    AEC_SUBJECT_NAME
                    //)
                    //VALUES
                    //(
                    //    @REGISTRATION_ID,
                    //    2,
                    //    @GEC_SUBJECT_ID,
                    //    @GEC_SUBJECT_NAME,
                    //    NULL,
                    //    NULL,
                    //    @SEC_SUBJECT_ID,
                    //    @SEC_SUBJECT_NAME,
                    //    NULL,
                    //    NULL,
                    //    NULL,
                    //    NULL
                    //)";

                    //        SqlCommand cmdSem2 = new SqlCommand(insertSem2, conn);

                    //        cmdSem2.Parameters.AddWithValue("@REGISTRATION_ID", registrationId);

                    //        cmdSem2.Parameters.AddWithValue("@GEC_SUBJECT_ID", ddl_ge_sem2.SelectedValue);
                    //        cmdSem2.Parameters.AddWithValue("@GEC_SUBJECT_NAME", ddl_ge_sem2.SelectedItem.Text);

                    //        cmdSem2.Parameters.AddWithValue("@SEC_SUBJECT_ID", ddl_sec_sem2.SelectedValue);
                    //        cmdSem2.Parameters.AddWithValue("@SEC_SUBJECT_NAME", ddl_sec_sem2.SelectedItem.Text);

                    //        cmdSem2.ExecuteNonQuery();
                    //    }

                    //    // ==========================================================
                    //    // 5TH SEMESTER
                    //    // ==========================================================

                    //    if (ddl_part.SelectedValue == "5")
                    //    {
                    //        // -------------------------
                    //        // SEMESTER 1
                    //        // -------------------------

                    //        SqlCommand cmdSem1 = new SqlCommand(@"
                    //        INSERT INTO TBL_REGISTRATIONSEMESTER_SUBJECT
                    //        (
                    //            REGISTRATION_ID,SEMESTER,
                    //            GEC_SUBJECT_ID,GEC_SUBJECT_NAME,
                    //            VAC_SUBJECT_ID,VAC_SUBJECT_NAME,
                    //            SEC_SUBJECT_ID,SEC_SUBJECT_NAME,
                    //            DSE_SUBJECT_ID,DSE_SUBJECT_NAME,
                    //            AEC_SUBJECT_ID,AEC_SUBJECT_NAME
                    //        )
                    //        VALUES
                    //        (
                    //            @REGISTRATION_ID,1,
                    //            @GEC_SUBJECT_ID,@GEC_SUBJECT_NAME,
                    //            @VAC_SUBJECT_ID,@VAC_SUBJECT_NAME,
                    //            NULL,NULL,NULL,NULL,NULL,NULL)", conn);

                    //        cmdSem1.Parameters.AddWithValue("@REGISTRATION_ID", registrationId);
                    //        cmdSem1.Parameters.AddWithValue("@GEC_SUBJECT_ID", ddl_ge_sem1.SelectedValue);
                    //        cmdSem1.Parameters.AddWithValue("@GEC_SUBJECT_NAME", ddl_ge_sem1.SelectedItem.Text);

                    //        cmdSem1.Parameters.AddWithValue("@VAC_SUBJECT_ID", ddl_vac_sem1.SelectedValue);
                    //        cmdSem1.Parameters.AddWithValue("@VAC_SUBJECT_NAME", ddl_vac_sem1.SelectedItem.Text);

                    //        cmdSem1.ExecuteNonQuery();

                    //        // -------------------------
                    //        // SEMESTER 2
                    //        // -------------------------

                    //        SqlCommand cmdSem2 = new SqlCommand(@"
                    //        INSERT INTO TBL_REGISTRATIONSEMESTER_SUBJECT
                    //        (
                    //            REGISTRATION_ID,SEMESTER,
                    //            GEC_SUBJECT_ID,GEC_SUBJECT_NAME,
                    //            VAC_SUBJECT_ID,VAC_SUBJECT_NAME,
                    //            SEC_SUBJECT_ID,SEC_SUBJECT_NAME,
                    //            DSE_SUBJECT_ID,DSE_SUBJECT_NAME,
                    //            AEC_SUBJECT_ID,AEC_SUBJECT_NAME
                    //        )
                    //        VALUES
                    //        (
                    //            @REGISTRATION_ID,2,
                    //            @GEC_SUBJECT_ID,@GEC_SUBJECT_NAME,
                    //            NULL,NULL,
                    //            @SEC_SUBJECT_ID,@SEC_SUBJECT_NAME,
                    //            NULL,NULL,NULL,NULL)", conn);

                    //        cmdSem2.Parameters.AddWithValue("@REGISTRATION_ID", registrationId);

                    //        cmdSem2.Parameters.AddWithValue("@GEC_SUBJECT_ID", ddl_ge_sem2.SelectedValue);
                    //        cmdSem2.Parameters.AddWithValue("@GEC_SUBJECT_NAME", ddl_ge_sem2.SelectedItem.Text);

                    //        cmdSem2.Parameters.AddWithValue("@SEC_SUBJECT_ID", ddl_sec_sem2.SelectedValue);
                    //        cmdSem2.Parameters.AddWithValue("@SEC_SUBJECT_NAME", ddl_sec_sem2.SelectedItem.Text);

                    //        cmdSem2.ExecuteNonQuery();

                    //        // -------------------------
                    //        // SEMESTER 3
                    //        // -------------------------

                    //        SqlCommand cmdSem3 = new SqlCommand(@"
                    //INSERT INTO TBL_REGISTRATIONSEMESTER_SUBJECT
                    //(
                    //    REGISTRATION_ID,SEMESTER,
                    //    GEC_SUBJECT_ID,GEC_SUBJECT_NAME,
                    //    VAC_SUBJECT_ID,VAC_SUBJECT_NAME,
                    //    SEC_SUBJECT_ID,SEC_SUBJECT_NAME,
                    //    DSE_SUBJECT_ID,DSE_SUBJECT_NAME,
                    //    AEC_SUBJECT_ID,AEC_SUBJECT_NAME
                    //)
                    //VALUES
                    //(
                    //    @REGISTRATION_ID,3,
                    //    NULL,NULL,
                    //    @VAC_SUBJECT_ID,@VAC_SUBJECT_NAME,
                    //    NULL,NULL,
                    //    @DSE_SUBJECT_ID,@DSE_SUBJECT_NAME,
                    //    NULL,NULL
                    //)", conn);

                    //        cmdSem3.Parameters.AddWithValue("@REGISTRATION_ID", registrationId);

                    //        cmdSem3.Parameters.AddWithValue("@VAC_SUBJECT_ID", ddl_vac_sem3rd_5th.SelectedValue);
                    //        cmdSem3.Parameters.AddWithValue("@VAC_SUBJECT_NAME", ddl_vac_sem3rd_5th.SelectedItem.Text);

                    //        cmdSem3.Parameters.AddWithValue("@DSE_SUBJECT_ID", ddl_dse_sem3rd_5th.SelectedValue);
                    //        cmdSem3.Parameters.AddWithValue("@DSE_SUBJECT_NAME", ddl_dse_sem3rd_5th.SelectedItem.Text);

                    //        cmdSem3.ExecuteNonQuery();

                    //        // -------------------------
                    //        // SEMESTER 4
                    //        // -------------------------

                    //        SqlCommand cmdSem4 = new SqlCommand(@"
                    //INSERT INTO TBL_REGISTRATIONSEMESTER_SUBJECT
                    //(
                    //    REGISTRATION_ID,SEMESTER,
                    //    GEC_SUBJECT_ID,GEC_SUBJECT_NAME,
                    //    VAC_SUBJECT_ID,VAC_SUBJECT_NAME,
                    //    SEC_SUBJECT_ID,SEC_SUBJECT_NAME,
                    //    DSE_SUBJECT_ID,DSE_SUBJECT_NAME,
                    //    AEC_SUBJECT_ID,AEC_SUBJECT_NAME
                    //)
                    //VALUES
                    //(
                    //    @REGISTRATION_ID,4,
                    //    NULL,NULL,
                    //    NULL,NULL,
                    //    @SEC_SUBJECT_ID,@SEC_SUBJECT_NAME,
                    //    @DSE_SUBJECT_ID,@DSE_SUBJECT_NAME,
                    //    NULL,NULL
                    //)", conn);

                    //        cmdSem4.Parameters.AddWithValue("@REGISTRATION_ID", registrationId);

                    //        cmdSem4.Parameters.AddWithValue("@SEC_SUBJECT_ID", ddl_sec_sem4th_5th.SelectedValue);
                    //        cmdSem4.Parameters.AddWithValue("@SEC_SUBJECT_NAME", ddl_sec_sem4th_5th.SelectedItem.Text);

                    //        cmdSem4.Parameters.AddWithValue("@DSE_SUBJECT_ID", ddl_dse_sem4th_5th.SelectedValue);
                    //        cmdSem4.Parameters.AddWithValue("@DSE_SUBJECT_NAME", ddl_dse_sem4th_5th.SelectedItem.Text);

                    //        cmdSem4.ExecuteNonQuery();
                    //    }
                    //}  

                    Response.Redirect("Examform_print.aspx?rid=" + (uiHelper.encrypt(REGISTRATION_ID.ToString())));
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
        GetCourseShortName(ddl_admissionclass.SelectedValue);
        setPart();
        GetFeesDetails();       
    }

    private string GetCourseShortName(string courseName)
    { 
        string query = "select distinct(COURSE_SHORT_NAME) from TBL_EXAM_FEES WHERE COURSE_NAME='"+courseName+"'";
        string courseShortName = SqlHelper.ExecuteScalar(Connection.My_Connection(), CommandType.Text, query).ToString();
        lbl_coursename.Text = courseShortName;
        return courseShortName;
    }
    protected void ddl_part_SelectedIndexChanged(object sender, EventArgs e)
    {   
        //
        //GetVACSubject();
        GetFeesDetails();
    }
}