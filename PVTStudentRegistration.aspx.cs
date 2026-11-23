using System;
using System.Data;
using System.Data.SqlClient;
using System.Globalization;
using System.Web.UI;
using System.Web.UI.WebControls;

public partial class PVTStudentRegistration : System.Web.UI.Page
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

            DataTable dt_details = SqlHelper.ExecuteDataTable(Connection.My_Connection(), CommandType.StoredProcedure, "ADMISSION_DETAILS_BY_PVT_REGISTRATION_ID", sp);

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

                DataTable dt_fees = SqlHelper.ExecuteDataTable(Connection.My_Connection(), CommandType.StoredProcedure, "SP_GET_PVT_COURSE_ID_ADMISSION_COURSE_ID", sp);

                if (dt_fees.Rows.Count > 0)
                {
                    DataRow dr = dt_fees.Rows[0];

                    lbl_admission_course_id.Text = dr["ADMISSION_COURSE_ID"].ToString();
                    lbl_course_id.Text = dr["COURSE_ID"].ToString();

                    int pdf = 0;
                    int ie = 150;
                    int jbs = 500;

                    if (ddl_admissionclass.SelectedValue == "B.Sc. Physics+Chemistry+Maths" ||
                        ddl_admissionclass.SelectedValue == "B.Sc. Chemistry+Botany+Biotech" ||
                        ddl_admissionclass.SelectedValue == "B.Sc. Chemistry+Botany+Zoology" ||
                        ddl_admissionclass.SelectedValue == "B.Sc. Chemistry+Zoology+Biotech")
                    {
                        pdf = 300;
                    }
                    else if (ddl_admissionclass.SelectedValue == "B.A. Hindi Lit+Economics+English Lit." ||
                        ddl_admissionclass.SelectedValue == "B.A. Hindi Lit+Economics+Pol.Sc." ||
                        ddl_admissionclass.SelectedValue == "B.A. Hindi Lit+Economics+Sociology" ||
                        ddl_admissionclass.SelectedValue == "B.A. Pol.Sc.+Sociology+English Lit." ||
                        ddl_admissionclass.SelectedValue == "B.A. Hindi Lit+English Lit.+Pol.Sc." ||
                        ddl_admissionclass.SelectedValue == "B.A. Hindi Lit+English Lit.+Sociology" ||
                        ddl_admissionclass.SelectedValue == "B.A. English Lit.+Pol. Sc.+Economics" ||
                        ddl_admissionclass.SelectedValue == "B.A. English Lit.+Sociology+Economics" ||
                        ddl_admissionclass.SelectedValue == "B.A. Pol.Sc.+Sociology+Economics" ||
                        ddl_admissionclass.SelectedValue == "B.A. Hindi Lit+Pol. Sc.+Sociology")
                    {
                        pdf = 100;
                    }
                    else if (ddl_admissionclass.SelectedValue == "B.Com")
                    {
                        pdf = 100;
                    }

                    if (ddl_part.SelectedValue == "3" || ddl_part.SelectedValue == "5")
                    {
                        pdf = 0;
                    }

                    int pd_total = pdf + ie;
                    int total = pdf + ie + jbs;

                    PDF.Text = pdf.ToString();
                    IE.Text = ie.ToString();
                    PD_TOTAL.Text = pd_total.ToString();
                    JBS.Text = jbs.ToString();
                    TOTAL.Text = total.ToString();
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
        lbl_admission_course_id.Text = "0"; lbl_course_id.Text = "0";  IE.Text = "0"; 
          JBS.Text = "0";   PDF.Text = "0";
        TOTAL.Text = "0";   lbl_feesdetails.Text = "Total Fees : Rs. 0";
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

        DataTable dtTable = SqlHelper.ExecuteDataTable(Connection.My_Connection(), CommandType.Text, "select REGISTRATION_ID from TBL_PVT_REGISTRATION where REGISTRATION_YEAR="+sql_operations.EnabledYear().ToString()+" AND " + paraname + " = @para", sp);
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
                using (SqlCommand cmd = new SqlCommand(isUpdate ? "SP_UPDATE_TBL_PVT_REGISTRATION" : "SP_INSERT_TBL_PVT_REGISTRATION", conn))
                {
                    cmd.CommandType = CommandType.StoredProcedure;

                    int registrationId = isUpdate
                        ? Convert.ToInt32(lbl_id.Text)
                        : op.generate_id_sql("SELECT ISNULL(MAX(REGISTRATION_ID),1000) FROM TBL_PVT_REGISTRATION");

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
                   
                    cmd.Parameters.AddWithValue("@IE", Convert.ToInt32(IE.Text)); 
                    cmd.Parameters.AddWithValue("@PDF", Convert.ToInt32(PDF.Text)); 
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

                    Response.Redirect("PVT_UG_admissionform_Details.aspx?rid=" + uiHelper.encrypt(registrationId.ToString()));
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