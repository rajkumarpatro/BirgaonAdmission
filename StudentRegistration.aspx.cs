using System;
using System.Data;
using System.Data.SqlClient;
using System.Globalization;
using System.Web.UI;
using System.Web.UI.WebControls;

public partial class StudentRegistration : System.Web.UI.Page
{
    SqlParameter[] sp = null;
    UIHelper uiHelper = new UIHelper();
    sql_operations op = new sql_operations();
    SendMsg msg = new SendMsg();

    protected void Page_Load(object sender, EventArgs e)
    {
        if (!IsPostBack)
        {
            uiHelper.setAdmissionClassType(ddl_admissionclasstype);
            uiHelper.setAdmissionEnabledClass(ddl_admissionclass, ddl_admissionclasstype.SelectedValue);
            uiHelper.setCategory(ddl_category);
            uiHelper.setGender(ddl_gender);
            uiHelper.setReligion(ddl_religion);
            uiHelper.setBloodGroup(ddl_bloodgroup);
            uiHelper.setMinority(ddl_minority);
            uiHelper.setYesNo(ddl_bpl);
            uiHelper.setMaritalStatus(ddl_marital);
            uiHelper.setYesNo(ddl_ph);
            uiHelper.setYesNo(ddl_parentingovtjob);
            uiHelper.setYesNo(ddl_sports);
            uiHelper.setYesNo(ddl_nss);
            uiHelper.setYesNo(ddl_redribbon);
            uiHelper.setOccupation(ddl_father_occ);
            uiHelper.setOccupation(ddl_mother_occ);
            ddl_mother_occ.SelectedValue = "House Wife";
            dv_university.Visible = false;
            uiHelper.setYesNo(ddl_gap);
            checkFor12thBoard();
            check_modeofstudy();
            //ManageSemesterDivs();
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

            DataTable dt_details = SqlHelper.ExecuteDataTable(Connection.My_Connection(), CommandType.StoredProcedure, "ADMISSION_DETAILS_BY_REGISTRATION_ID", sp);

            ddl_admissionclasstype.SelectedValue = dt_details.Rows[0]["REGISTRATION_TYPE"].ToString();
            uiHelper.setAdmissionEnabledClass(ddl_admissionclass, ddl_admissionclasstype.SelectedValue);            
            ddl_admissionclass.Items.FindByText(dt_details.Rows[0]["COURSE_NAME"].ToString()).Selected = true;            
            lbl_course_id.Text = dt_details.Rows[0]["COURSE"].ToString();
            lbl_admission_course_id.Text = dt_details.Rows[0]["ADMISSION_COURSE_ID"].ToString();
            uiHelper.setEnabledAdmissionPart(ddl_part, ddl_admissionclass.SelectedItem.Text.Trim(),true);
            ddl_part.SelectedValue = dt_details.Rows[0]["PART"].ToString(); 
            ddl_studymedium.SelectedValue = dt_details.Rows[0]["STUDY_MEDIUM"].ToString();
            ddl_gap.SelectedValue = dt_details.Rows[0]["GAP"].ToString();
            check_modeofstudy();
            ddl_12thboard.SelectedValue= dt_details.Rows[0]["BOARD12TH"].ToString();
            ddl_nss.SelectedValue= dt_details.Rows[0]["NSS"].ToString();
            ddl_redribbon.SelectedValue= dt_details.Rows[0]["REDRIBBON"].ToString();
            ddl_university.SelectedValue= dt_details.Rows[0]["UNIVERSITY_NAME"].ToString();

            txt_university_application.Text=dt_details.Rows[0]["UNIVERSITY_APPLICATION_NO"].ToString();

            if (Request.QueryString["editbyadmin"] != null)
            {
                lbl_password.Text = dt_details.Rows[0]["PASSWORD"].ToString();
            }
            
            txt_name.Text = dt_details.Rows[0]["STUDENT_NAME"].ToString();
            txt_abcid.Text = dt_details.Rows[0]["ABC_ID"].ToString();
            txt_enrollmentnumber.Text = dt_details.Rows[0]["ENROLLMENT_NUMBER"].ToString();
            txt_guardian.Text = dt_details.Rows[0]["GUARDIANNAME"].ToString();
            txt_dob.Text = dt_details.Rows[0]["DOB"].ToString();
            ddl_gender.SelectedValue = dt_details.Rows[0]["GENDER"].ToString();
            ddl_category.SelectedValue = dt_details.Rows[0]["CATEGORY"].ToString();
            txt_father.Text = dt_details.Rows[0]["FATHERNAME"].ToString();
            txt_mother.Text = dt_details.Rows[0]["MOTHERNAME"].ToString();
            txt_mobile.Text = dt_details.Rows[0]["MOBILENO"].ToString();
            txt_bplno.Text = dt_details.Rows[0]["BPL_NUMBER"].ToString();
            string registration_status = dt_details.Rows[0]["REGISTRATION_STATUS"].ToString();

            ddl_ph.SelectedValue = dt_details.Rows[0]["PHYSICALLY"].ToString();
            ddl_sports.SelectedValue = dt_details.Rows[0]["SPORTS"].ToString();
            ddl_religion.SelectedValue = dt_details.Rows[0]["RELIGION"].ToString();
            ddl_minority.SelectedValue = dt_details.Rows[0]["MINORITY"].ToString();
            ddl_bpl.SelectedValue = dt_details.Rows[0]["BPL"].ToString();
            ddl_bloodgroup.SelectedValue = dt_details.Rows[0]["BLOOD_GROUP"].ToString();
            ddl_marital.SelectedValue = dt_details.Rows[0]["MARITAL_STATUS"].ToString();

            ddl_father_occ.SelectedValue = dt_details.Rows[0]["OCCUPATION"].ToString();
            ddl_father_occ.SelectedValue = dt_details.Rows[0]["MOTHER_OCCUPATION"].ToString();
            txt_password.Text = dt_details.Rows[0]["PASSWORD"].ToString();
            txt_repassword.Text = dt_details.Rows[0]["PASSWORD"].ToString();
            txt_password.Attributes.Add("type", "password");
            txt_repassword.Attributes.Add("type", "password");

            txt_password.ReadOnly = true;
            txt_repassword.ReadOnly = true;
            // Validators disable
            txtpassword_Validator.Enabled = false;
            retxtpassword_Validator.Enabled = false;

            checkFor12thBoard();
            check_modeofstudy();
            GetFeesDetails();
        }
        catch (Exception ee)
        {
            ScriptManager.RegisterClientScriptBlock(this, this.GetType(), "", "alert('Error in fetching data " + ee.Message + "')", true);
        }
    }

    protected void ddl_studymedium_SelectedIndexChanged(object sender, EventArgs e)
    {
        check_modeofstudy();
        GetFeesDetails();
    }
     
    protected void check_modeofstudy()
    {
        if (ddl_admissionclasstype.SelectedValue == "PG")
        {
            dv_college.Visible = true;
            
            if(ddl_part.SelectedValue=="3")
            {
                ddl_studymedium.SelectedValue = "Regular";
                ddl_studymedium.Enabled = false;
                ddl_college.SelectedValue = "Shaheed Nandkumar Patel Shaskiya Mahavidyalaya Birgaon, Raipur Chhattisgarh";
                ddl_college.Enabled = false;
            }
            else
            {
                ddl_studymedium.Enabled = true;
                ddl_college.Enabled = true;
            }

            if (ddl_studymedium.SelectedValue == "Regular")
            {
                dv_college.Visible = true;
            }
            else
            {
                dv_college.Visible = false;
                ddl_university.Enabled = true;
            }

        }
        else
        {
            ddl_college.Enabled = true;
            ddl_studymedium.Enabled = true;

            if (ddl_studymedium.SelectedValue == "Regular" && (ddl_part.SelectedValue=="3" || ddl_part.SelectedValue == "5"))
            {
                dv_college.Visible = true;
            }
            else
            {
                dv_college.Visible = false;
            }
        }

        if(ddl_college.Visible==true && ddl_college.SelectedValue== "Shaheed Nandkumar Patel Shaskiya Mahavidyalaya Birgaon, Raipur Chhattisgarh")
        {
            ddl_university.SelectedValue = "Pt. Ravishankar Shukla University, Raipur";
            ddl_university.Enabled = false;
        }
        else if (ddl_college.Visible == true && ddl_college.SelectedValue != "Shaheed Nandkumar Patel Shaskiya Mahavidyalaya Birgaon, Raipur Chhattisgarh")
        {
            ddl_university.Enabled = true;
        }
        else if (ddl_college.Visible == false)
        {
            ddl_university.Enabled = true;
        }
    }

    protected void ddl_college_SelectedIndexChanged(object sender, EventArgs e)
    {
        check_modeofstudy();
        GetFeesDetails();
        if (ddl_college.SelectedItem.Text == "Other College")
        {
            //dv_3rdsem.Visible = false;
            //dv_5thsemm.Visible = false;
        }
        else
        {
            //ManageSemesterDivs();
        }
    }

    protected void ddl_university_SelectedIndexChanged(object sender, EventArgs e)
    {
        GetFeesDetails();         
    }
    protected void ddl_gap_SelectedIndexChanged(object sender, EventArgs e)
    {
        GetFeesDetails();
    }

    protected void GetFeesDetails()
    {
        try
        {
            if (!string.IsNullOrEmpty(ddl_part.SelectedValue))
            {
                SqlParameter[] sp = new SqlParameter[2];
                sp[0] = new SqlParameter("@COURSE_NAME", SqlDbType.VarChar, 100); // Changed length to match SP definition
                sp[0].Value = ddl_admissionclass.SelectedItem.Text.Trim();

                sp[1] = new SqlParameter("@PART", SqlDbType.Int);
                sp[1].Value = Convert.ToInt32(ddl_part.SelectedValue);

                DataTable dt_fees = SqlHelper.ExecuteDataTable(Connection.My_Connection(), CommandType.StoredProcedure, "GetAdmissionFees", sp);

                if (dt_fees.Rows.Count > 0)
                {
                    DataRow dr = dt_fees.Rows[0];

                    lbl_admission_course_id.Text = dr["ADMISSION_COURSE_ID"].ToString();
                    lbl_course_id.Text = dr["COURSE_ID"].ToString();

                    // --- 1. GOVERNMENT FEES LOGIC ---
                    int l_tf = Convert.ToInt32(dr["TF"]);
                    if (ddl_gender.SelectedValue == "FEMALE" || ddl_category.SelectedValue == "ST" || ddl_category.SelectedValue == "SC" || ddl_parentingovtjob.SelectedValue == "YES")
                    {
                        l_tf = 0;
                    }
                    TF.Text = l_tf.ToString();

                    int l_lab = Convert.ToInt32(dr["LAB"]);
                    LAB.Text = l_lab.ToString();

                    int l_ad = Convert.ToInt32(dr["AD"]);
                    AD.Text = l_ad.ToString();

                    int l_st = Convert.ToInt32(dr["ST"]);
                    ST.Text = l_st.ToString();

                    // --- 2. PERSONAL DEVELOPMENT (PD) FEES LOGIC ---
                    int l_cm = Convert.ToInt32(dr["CM"]);
                    if (ddl_admissionclasstype.SelectedValue == "UG")
                    {
                        if ((ddl_part.SelectedValue == "3" || ddl_part.SelectedValue == "5") && ddl_studymedium.SelectedValue == "Regular" && ddl_college.SelectedValue.Contains("Birgaon"))
                        {
                            l_cm = 0;
                        }
                    }
                    else if (ddl_admissionclasstype.SelectedValue == "PG")
                    {
                        if (ddl_part.SelectedValue == "3") { l_cm = 0; }
                        if (ddl_part.SelectedValue == "1" && ddl_studymedium.SelectedValue == "Regular" && ddl_college.SelectedValue.Contains("Birgaon"))
                        {
                            l_cm = 40;
                        }
                    }
                    CM.Text = l_cm.ToString();

                    int l_cs = Convert.ToInt32(dr["CS"]);
                    CS.Text = l_cs.ToString();

                    int l_lib = Convert.ToInt32(dr["LIB"]);
                    LIB.Text = l_lib.ToString();

                    int l_pw = Convert.ToInt32(dr["PW"]);
                    PW.Text = l_pw.ToString();

                    int l_bs = Convert.ToInt32(dr["BS"]);
                    BS.Text = l_bs.ToString();

                    int l_dev = Convert.ToInt32(dr["DEV"]);
                    DEV.Text = l_dev.ToString();

                    int l_id = Convert.ToInt32(dr["ID"]);
                    ID.Text = l_id.ToString();

                    int l_rc = Convert.ToInt32(dr["RC"]);
                    RC.Text = l_rc.ToString();

                    int l_mag = Convert.ToInt32(dr["MAG"]);
                    MAG.Text = l_mag.ToString();

                    int l_ie = Convert.ToInt32(dr["IE"]);
                    IE.Text = l_ie.ToString();

                    int l_usps = Convert.ToInt32(dr["USPS"]);
                    USPS.Text = l_usps.ToString();

                    int l_op = Convert.ToInt32(dr["OP"]);
                    OP.Text = l_op.ToString();
 

                    // Enrollment Related Logic
                    int l_enroll = Convert.ToInt32(dr["ENROLL"]);
                    if (ddl_admissionclasstype.SelectedValue == "UG" && (ddl_part.SelectedValue == "3" || ddl_part.SelectedValue == "5") && ddl_university.SelectedValue.Contains("Ravishankar") && ddl_studymedium.SelectedValue == "Regular")
                    {
                        l_enroll = 0;
                    }
                    else if (ddl_admissionclasstype.SelectedValue == "PG" && ddl_university.SelectedValue.Contains("Ravishankar") && ddl_studymedium.SelectedValue == "Regular" && ddl_gap.SelectedValue == "NO")
                    {
                        l_enroll = 0;
                    }
                    ENROLL.Text = l_enroll.ToString();

                    // --- 3. AMALGAMATED FUND (AF) FEES LOGIC ---
                    int l_infra = Convert.ToInt32(dr["INFRA"]);
                    int l_su = Convert.ToInt32(dr["SU"]);
                    int l_shs = Convert.ToInt32(dr["SHS"]);
                    int l_pd = Convert.ToInt32(dr["PD"]);
                    int l_ss = Convert.ToInt32(dr["SS"]);

                    INFRA.Text = l_infra.ToString();
                    SU.Text = l_su.ToString();
                    SHS.Text = l_shs.ToString();
                    PD.Text = l_pd.ToString();
                    SS.Text = l_ss.ToString();

                    // --- 4. OTHER MISC & NEW COLUMNS (DCF / PDF) ---
                    //Migration Related Login Here
                    int l_migration = Convert.ToInt32(dt_fees.Rows[0]["MIGRATION"].ToString());

                    if (ddl_admissionclasstype.SelectedValue == "UG" && ddl_part.SelectedValue == "1")
                    {
                        if (ddl_12thboard.SelectedValue != "CG Board" || ddl_12thboard.SelectedValue != "CG Open Board")
                        {
                            l_migration = Convert.ToInt32(dt_fees.Rows[0]["MIGRATION"].ToString());
                        }
                        else
                        {
                            l_migration = 0;
                        }
                    }
                    else
                    {
                        if (ddl_university.SelectedValue == "Pt. Ravishankar Shukla University, Raipur")
                        {
                            l_migration = 0;
                        }
                    }

                    MIGRATION.Text = l_migration.ToString();

                    int l_forwdingfees = Convert.ToInt32(dr["FORWARDINGFEES"]);
                    int l_jbs = Convert.ToInt32(dr["JBS"]);
                    int l_dcf = dr.Table.Columns.Contains("DCF") ? Convert.ToInt32(dr["DCF"]) : 0;
                    int l_pdf = dr.Table.Columns.Contains("PDF") ? Convert.ToInt32(dr["PDF"]) : 0;

                    FORWARDINGFEES.Text = l_forwdingfees.ToString();
                    JBS.Text = l_jbs.ToString();
                    DCF.Text = l_dcf.ToString();
                    PDF.Text = l_pdf.ToString();

                    // --- 5. CALCULATIONS BOUNDING AS PER SP ---
                    int l_govt_total = l_tf + l_lab + l_ad + l_st;
                    GOVT.Text = l_govt_total.ToString();

                    int l_total_pd = l_cs + l_cm + l_lib + l_pw + l_bs + l_dev + l_id + l_rc + l_mag + l_ie + l_enroll + l_usps + l_op;
                    TOTAL_PD.Text = l_total_pd.ToString();

                    int l_AF_pd = l_infra + l_su + l_shs + l_pd + l_ss;
                    TOTAL_AF.Text = l_AF_pd.ToString();

                    // Non Govt logic updated according to final formula rules
                    int l_NON_GOVT = l_total_pd + l_AF_pd + l_migration + l_forwdingfees + l_dcf + l_pdf;
                    TOTAL_NON_GOVT.Text = l_NON_GOVT.ToString();

                    // Final Grand Total
                    int l_total = l_govt_total + l_NON_GOVT + l_jbs;
                    TOTAL.Text = l_total.ToString();

                    lbl_feesdetails.Text = "Total Fees : Rs. " + l_total.ToString();
                    lbl_feesdetails.ForeColor = System.Drawing.Color.White; // Matched with new green dynamic UI card look
                }
                else
                {
                    ClearForm();
                }
            }
        }
        catch (Exception ee)
        {
            ScriptManager.RegisterClientScriptBlock(this, this.GetType(), "", "alert('Error while getting fees details: " + ee.Message.Replace("'", "\"") + "')", true);
        }
    }

    private void ClearForm()
    {
        lbl_admission_course_id.Text = "0"; lbl_course_id.Text = "0";
        TF.Text = "0"; LAB.Text = "0"; AD.Text = "0"; ST.Text = "0"; GOVT.Text = "0";
        CS.Text = "0"; CM.Text = "0"; LIB.Text = "0"; PW.Text = "0"; BS.Text = "0";
        DEV.Text = "0"; ID.Text = "0"; RC.Text = "0"; MAG.Text = "0"; IE.Text = "0";
        ENROLL.Text = "0"; USPS.Text = "0"; OP.Text = "0";  TOTAL_PD.Text = "0";
        INFRA.Text = "0"; SU.Text = "0"; SHS.Text = "0"; PD.Text = "0"; SS.Text = "0"; TOTAL_AF.Text = "0";
        MIGRATION.Text = "0"; FORWARDINGFEES.Text = "0"; JBS.Text = "0"; DCF.Text = "0"; PDF.Text = "0";
        TOTAL.Text = "0"; TOTAL_NON_GOVT.Text = "0"; lbl_feesdetails.Text = "Total Fees : Rs. 0";
    }
    protected void ddl_admissionclasstype_SelectedIndexChanged(object sender, EventArgs e)
    {
        uiHelper.setAdmissionEnabledClass(ddl_admissionclass, ddl_admissionclasstype.SelectedValue);
        checkFor12thBoard();
        check_modeofstudy();
        //passinglastyear.Visible = true;
    }

    protected void checkFor12thBoard()
    {
        if(ddl_admissionclasstype.SelectedValue=="UG" && ddl_part.SelectedValue=="1")
        {
            dv_12thboard.Visible = true;
            dv_university.Visible = false;
        }
        else
        {
            dv_12thboard.Visible = false;
            dv_university.Visible = true;
        }

        
    }

    protected void ddl_part_SelectedIndexChanged(object sender, EventArgs e)
    {
        checkFor12thBoard();
        check_modeofstudy();
        GetFeesDetails();
        //ManageSemesterDivs();
        //GetGE();
    }

    protected void ddl_parentingovtjob_SelectedIndexChanged(object sender, EventArgs e)
    {
        GetFeesDetails();
    }
    protected void ddl_12thboard_SelectedIndexChanged(object sender, EventArgs e)
    {
        GetFeesDetails();
    }
    protected void ddl_admissionclass_SelectedIndexChanged(object sender, EventArgs e)
    {
        uiHelper.setEnabledAdmissionPart(ddl_part, ddl_admissionclass.SelectedItem.Text.Trim(),true);
        //ManageSemesterDivs();
        //GetGE();
        checkFor12thBoard();
        check_modeofstudy();
        GetFeesDetails();
    }

    protected bool checkIfUserExists(string paraname, string paravalue)
    {
        sp = new SqlParameter[1];
        sp[0] = new SqlParameter("@para", SqlDbType.VarChar, 150);
        sp[0].Value = Server.HtmlEncode(paravalue);

        DataTable dtTable = SqlHelper.ExecuteDataTable(Connection.My_Connection(), CommandType.Text, "select REGISTRATION_ID from TBL_REGISTRATION where REGISTRATION_YEAR="+sql_operations.EnabledYear().ToString()+" AND " + paraname + " = @para", sp);
        return dtTable.Rows.Count == 1;
    }

    protected int ValidateMyPage()
    {
        if (checkIfUserExists("MOBILENO", txt_mobile.Text) && Request.QueryString["editbyadmin"] == null && Request.QueryString["rid"] == null)
        {
            ScriptManager.RegisterClientScriptBlock(this, this.GetType(), "", "alert('Registration with Mobile No. is already done')", true);
            return (0);
        }
        else
        {
            return (1);
        }
    }
    protected void btn_submit_Click(object sender, EventArgs e)
    {
        if (ValidateMyPage() == 1)
        {
            string connectionString = Connection.My_Connection();
            bool isUpdate = Request.QueryString["rid"] != null;

            try
            {
                using (SqlConnection conn = new SqlConnection(connectionString))
                using (SqlCommand cmd = new SqlCommand(isUpdate ? "SP_UPDATE_TBL_REGISTRATION" : "SP_INSERT_TBL_REGISTRATION", conn))
                {
                    cmd.CommandType = CommandType.StoredProcedure;

                    int registrationId = isUpdate
                        ? Convert.ToInt32(lbl_id.Text)
                        : op.generate_id_sql("SELECT ISNULL(MAX(REGISTRATION_ID),1000) FROM TBL_REGISTRATION");

                    string strYear = sql_operations.EnabledYear().ToString();
                    string permanentRegistrationNo = strYear + registrationId;

                    cmd.Parameters.AddWithValue("@REGISTRATION_ID", registrationId);
                    cmd.Parameters.AddWithValue("@REGISTRATION_TYPE", ddl_admissionclasstype.SelectedValue);
                    cmd.Parameters.AddWithValue("@RELIGION", ddl_religion.SelectedValue);
                    cmd.Parameters.AddWithValue("@CATEGORY", ddl_category.SelectedValue);
                    cmd.Parameters.AddWithValue("@GENDER", ddl_gender.SelectedValue);
                    cmd.Parameters.AddWithValue("@COURSE", Convert.ToInt32(lbl_course_id.Text));
                    cmd.Parameters.AddWithValue("@PART", Convert.ToInt32(ddl_part.SelectedValue)); 
                    cmd.Parameters.AddWithValue("@STUDENT_NAME", txt_name.Text.ToUpper());
                    cmd.Parameters.AddWithValue("@DOB", DateTime.ParseExact(txt_dob.Text, "dd-MM-yyyy", CultureInfo.InvariantCulture));
                    cmd.Parameters.AddWithValue("@PHYSICALLY", ddl_ph.SelectedValue);
                    cmd.Parameters.AddWithValue("@BLOOD_GROUP", ddl_bloodgroup.SelectedValue);
                    cmd.Parameters.AddWithValue("@FATHERNAME", txt_father.Text.ToUpper());
                    cmd.Parameters.AddWithValue("@MOTHERNAME", txt_mother.Text.ToUpper());
                    cmd.Parameters.AddWithValue("@MOBILENO", txt_mobile.Text);
                    cmd.Parameters.AddWithValue("@PASSWORD", txt_password.Text);
                    cmd.Parameters.AddWithValue("@MARITAL_STATUS", ddl_marital.SelectedValue);
                    cmd.Parameters.AddWithValue("@BPL", ddl_bpl.SelectedValue);
                    cmd.Parameters.AddWithValue("@OCCUPATION", ddl_father_occ.SelectedValue);
                    cmd.Parameters.AddWithValue("@MOTHER_OCCUPATION", ddl_mother_occ.SelectedValue);
                    cmd.Parameters.AddWithValue("@MINORITY", ddl_minority.SelectedValue);
                    cmd.Parameters.AddWithValue("@SPORTS", ddl_sports.SelectedValue);
                    cmd.Parameters.AddWithValue("@BPL_NUMBER", ddl_bpl.SelectedValue == "NO" ? "-" : txt_bplno.Text.ToUpper());

                    // --- FEES SECTION FIXED SYNTAX ---
                    cmd.Parameters.AddWithValue("@TF", Convert.ToInt32(TF.Text));
                    cmd.Parameters.AddWithValue("@LAB", Convert.ToInt32(LAB.Text));
                    cmd.Parameters.AddWithValue("@AD", Convert.ToInt32(AD.Text));
                    cmd.Parameters.AddWithValue("@ST", Convert.ToInt32(ST.Text));

                    cmd.Parameters.AddWithValue("@CS", Convert.ToInt32(CS.Text));
                    cmd.Parameters.AddWithValue("@CM", Convert.ToInt32(CM.Text));
                    cmd.Parameters.AddWithValue("@LIB", Convert.ToInt32(LIB.Text));
                    cmd.Parameters.AddWithValue("@PW", Convert.ToInt32(PW.Text));

                    cmd.Parameters.AddWithValue("@BS", Convert.ToInt32(BS.Text));
                    cmd.Parameters.AddWithValue("@DEV", Convert.ToInt32(DEV.Text));
                    cmd.Parameters.AddWithValue("@ID", Convert.ToInt32(ID.Text));
                    cmd.Parameters.AddWithValue("@RC", Convert.ToInt32(RC.Text));

                    cmd.Parameters.AddWithValue("@MAG", Convert.ToInt32(MAG.Text));
                    cmd.Parameters.AddWithValue("@IE", Convert.ToInt32(IE.Text));
                    cmd.Parameters.AddWithValue("@ENROLL", Convert.ToInt32(ENROLL.Text));
                    cmd.Parameters.AddWithValue("@USPS", Convert.ToInt32(USPS.Text));

                    cmd.Parameters.AddWithValue("@OP", Convert.ToInt32(OP.Text));
                    cmd.Parameters.AddWithValue("@INFRA", Convert.ToInt32(INFRA.Text));
                    cmd.Parameters.AddWithValue("@SU", Convert.ToInt32(SU.Text));

                    cmd.Parameters.AddWithValue("@SHS", Convert.ToInt32(SHS.Text));
                    cmd.Parameters.AddWithValue("@PD", Convert.ToInt32(PD.Text));
                    cmd.Parameters.AddWithValue("@SS", Convert.ToInt32(SS.Text));
                    cmd.Parameters.AddWithValue("@MIGRATION", Convert.ToInt32(MIGRATION.Text));

                    cmd.Parameters.AddWithValue("@PDF", Convert.ToInt32(PDF.Text));
                    cmd.Parameters.AddWithValue("@FORWARDINGFEES", Convert.ToInt32(FORWARDINGFEES.Text));
                    cmd.Parameters.AddWithValue("@DCF", Convert.ToInt32(DCF.Text));
                    cmd.Parameters.AddWithValue("@JBS", Convert.ToInt32(JBS.Text));
                    cmd.Parameters.AddWithValue("@TOTAL_FEES", Convert.ToInt32(TOTAL.Text));

                    // --- ACADEMIC ---
                    cmd.Parameters.AddWithValue("@ADMISSION_COURSE_ID", Convert.ToInt32(lbl_admission_course_id.Text));
                    cmd.Parameters.AddWithValue("@UNIVERSITY_APPLICATION_NO", txt_university_application.Text.ToUpper());
                    cmd.Parameters.AddWithValue("@COLLEGE", ddl_college.SelectedValue);
                    cmd.Parameters.AddWithValue("@PARENT_IN_GOVT_JOB", ddl_parentingovtjob.SelectedValue);
                    cmd.Parameters.AddWithValue("@BOARD12TH", ddl_12thboard.SelectedValue);
                    cmd.Parameters.AddWithValue("@UNIVERSITY_NAME", ddl_university.SelectedValue);
                    cmd.Parameters.AddWithValue("@NSS", ddl_nss.SelectedValue);
                    cmd.Parameters.AddWithValue("@REDRIBBON", ddl_redribbon.SelectedValue);
                    cmd.Parameters.AddWithValue("@STUDY_MEDIUM", ddl_studymedium.SelectedValue);
                    cmd.Parameters.AddWithValue("@GAP", ddl_gap.SelectedValue);
                    cmd.Parameters.AddWithValue("@ABC_ID", txt_abcid.Text.ToUpper());
                    cmd.Parameters.AddWithValue("@ENROLLMENT_NUMBER", txt_enrollmentnumber.Text.ToUpper());
                    cmd.Parameters.AddWithValue("@GUARDIANNAME", txt_guardian.Text.ToUpper());

                    if (!isUpdate)
                    {
                        cmd.Parameters.AddWithValue("@NATIONALITY", "INDIAN");
                        cmd.Parameters.AddWithValue("@PERMANENT_REGISTRATION_NO", Convert.ToInt32(permanentRegistrationNo));
                        cmd.Parameters.AddWithValue("@REGISTRATION_YEAR", Convert.ToInt32(strYear));
                    }

                    conn.Open();

                    // MAIN REGISTRATION SAVE
                    cmd.ExecuteNonQuery();

                    Response.Redirect("UG_admissionform_Details.aspx?rid=" + uiHelper.encrypt(registrationId.ToString()));
                }
            }
            catch (Exception ex)
            {
                lbl_msg.Text = "Error in registration process: " + ex.Message;
            }
        }
    }
   
    protected void ddl_gender_SelectedIndexChanged(object sender, EventArgs e)
    {
        GetFeesDetails();
    }

    protected void ddl_category_SelectedIndexChanged(object sender, EventArgs e)
    {
        GetFeesDetails();
    }
}