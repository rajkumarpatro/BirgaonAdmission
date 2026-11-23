using System;
using System.Data;
using System.Data.SqlClient;
using System.Web.UI;

public partial class PVT_UG_admissionform_Details : System.Web.UI.Page
{
    SqlParameter[] sp = null;
    UIHelper uiHelper = new UIHelper();
    sql_operations op = new sql_operations();
    SendMsg msg = new SendMsg();

    protected void Page_Load(object sender, EventArgs e)
    {
        if (!IsPostBack)
        {
            if (Request.QueryString["rid"] != null)
            {
                lbl_id.Text = uiHelper.Decrypt(Request.QueryString["rid"]);
                  
                uiHelper.setBankName(ddl_bank);
                uiHelper.setPassingYear(ddl_passing_year);
                uiHelper.GetDistrict(ddl_district);
                uiHelper.setYesNo(ddl_gap);
                ddl_district.SelectedValue = "23";
                
                CheckGapStatus();  
                Getdetails();
            }
            else
            {
                Response.Redirect("PVTadmissionindex.aspx");
            }
        }
    }


    private void CheckGapStatus()
    {
        SqlParameter[] sp = new SqlParameter[1];
        sp[0] = new SqlParameter("@REGISTRATION_ID", Convert.ToInt32(lbl_id.Text)); 
        DataTable dt = SqlHelper.ExecuteDataTable( Connection.My_Connection(), CommandType.StoredProcedure, "ADMISSION_DETAILS_BY_PVT_REGISTRATION_ID", sp);

        if (dt.Rows.Count > 0)
        {
            string gap = dt.Rows[0]["GAP"].ToString();

            if (gap == "NO")
            {
                ddl_passing_year.Attributes.Add("style", "pointer-events:none;background:#f5f5f5;");
            }
            else
            {
                ddl_passing_year.Attributes.Remove("style");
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

            lbl_permanent_reg_no.Text = dt_details.Rows[0]["PERMANENT_REGISTRATION_NO"].ToString();

            lbl_classtype.Text = dt_details.Rows[0]["REGISTRATION_TYPE"].ToString();
            lbl_class.Text = dt_details.Rows[0]["COURSE_NAME"].ToString();
            lbl_part.Text = dt_details.Rows[0]["PART"].ToString();
            lbl_name.Text = dt_details.Rows[0]["STUDENT_NAME"].ToString();
            string registration_status = dt_details.Rows[0]["REGISTRATION_STATUS"].ToString();

            txt_address.Text = dt_details.Rows[0]["ADDRESS"].ToString();
            ddl_district.SelectedValue = dt_details.Rows[0]["DIST_ID"].ToString();
            txt_pincode.Text = dt_details.Rows[0]["PINCODE"].ToString();

            txt_alternatemobile.Text = dt_details.Rows[0]["ALTERNATE_NO"].ToString();
            txt_emailid.Text = dt_details.Rows[0]["E_MAIL"].ToString();
            txt_aadharnumber.Text = dt_details.Rows[0]["ADHARNUMBER"].ToString();

            ddl_bank.SelectedValue = dt_details.Rows[0]["BANK_NAME"].ToString();
            txt_bankbranch.Text = dt_details.Rows[0]["BANK_BRANCH"].ToString();
            txt_bankacno.Text = dt_details.Rows[0]["BANK_ACCOUNT"].ToString();
            txt_ifsc.Text = dt_details.Rows[0]["BANK_IFSC"].ToString();

            txt_local_guardian_details.Text = dt_details.Rows[0]["LOCAL_ADDRESS"].ToString();

            ddl_gap.SelectedValue = dt_details.Rows[0]["GAP"].ToString();
            if (string.IsNullOrEmpty(dt_details.Rows[0]["PASSING_EXAM"].ToString()))
            {
                CheckAdmissionSemester();
            }
            else
            {
                txt_passingexam.Text = dt_details.Rows[0]["PASSING_EXAM"].ToString();
            }
            ddl_passing_year.Text = dt_details.Rows[0]["PASSING_YEAR"].ToString();
            ddl_boardUniversity.SelectedValue = dt_details.Rows[0]["BOARD_UNIVERSITY"].ToString();
            txt_school_college.Text = dt_details.Rows[0]["SCHOOL_COLLEGE"].ToString();
            txt_marks_obtained.Text = dt_details.Rows[0]["MARKS"].ToString();
            txt_total_marks.Text = dt_details.Rows[0]["TOTALMARKS"].ToString();
            txt_rollno.Text = dt_details.Rows[0]["ROLLNO"].ToString();
            txt_percentage.Text = dt_details.Rows[0]["PERCENTAGE"].ToString();
        }
        catch (Exception ee)
        {
            ScriptManager.RegisterClientScriptBlock(this, this.GetType(), "", "alert('Error in fetching data " + ee.Message + "')", true);
        }
    }


    protected void CheckAdmissionSemester()
    {
        // Ensure case-insensitive matching, if needed
        string classType = lbl_classtype.Text.ToUpper();
        string part = lbl_part.Text;

        dv_exam_1st.Visible = false;
        txt_passingexam.Text = "";

        if (classType == "PG")
        {
            dv_exam_1st.Visible = true;

            if (part == "1")
                txt_passingexam.Text = "Overall Graduation";
            else if (part == "3")
                txt_passingexam.Text = "2st Sem";
        }
        else if (classType == "UG")
        {
            dv_exam_1st.Visible = true;

            switch (part.Trim())
            {
                case "1":
                    txt_passingexam.Text = "12th";
                    break;

                case "3":
                    txt_passingexam.Text = "2nd Sem";
                    break;

                case "5":
                    txt_passingexam.Text = "4th Sem";
                    break;
            }
        }

        // Set board and school/college captions
        if (classType == "UG" && part == "1")
        {
            lblBoardUniversityCaption.Text = "Board Name";
            lblSchoolCollegeCaption.Text = "School Name";
            uiHelper.setBoard(ddl_boardUniversity);
        }
        else
        {
            lblBoardUniversityCaption.Text = "University Name";
            lblSchoolCollegeCaption.Text = "College Name";


            uiHelper.setUniversity(ddl_boardUniversity);
            txt_school_college.Text = "Shaheed Nandkumar Patel Shaskiya Mahavidyalaya Birgaon, Raipur Chhattisgarh";
        }
    }

    protected void btn_submit_Click(object sender, EventArgs e)
    {

        try
        {
            if (dv_exam_1st.Visible && txt_total_marks.Text == "")
            {
                ScriptManager.RegisterClientScriptBlock(this, this.GetType(), "", "alert('Please Enter Past Academic Details then proceed')", true);
                return;
            }

            double marks = Convert.ToDouble(txt_marks_obtained.Text);
            double total = Convert.ToDouble(txt_total_marks.Text);
            double per = (marks * 100) / total;
            txt_percentage.Text = per.ToString("F2");

            using (SqlConnection conn = new SqlConnection(Connection.My_Connection()))
            {
                conn.Open();
                SqlTransaction transaction = conn.BeginTransaction();

                try
                {
                    // 1. Update TBL_REGISTRATION
                    using (SqlCommand cmd = new SqlCommand("SP_UPDATE_TBL_PVT_REGISTRATION_PART_2", conn, transaction))
                    {
                        cmd.CommandType = CommandType.StoredProcedure;

                        cmd.Parameters.AddWithValue("@REGISTRATION_ID", Convert.ToInt32(lbl_id.Text));
                        cmd.Parameters.AddWithValue("@ADDRESS", txt_address.Text.ToUpper());
                        cmd.Parameters.AddWithValue("@DIST_ID", Convert.ToInt32(ddl_district.SelectedValue));
                        cmd.Parameters.AddWithValue("@PINCODE", txt_pincode.Text.ToUpper());
                        cmd.Parameters.AddWithValue("@E_MAIL", txt_emailid.Text);
                        cmd.Parameters.AddWithValue("@ALTERNATE_NO", txt_alternatemobile.Text.ToUpper());
                        cmd.Parameters.AddWithValue("@ADHARNUMBER", txt_aadharnumber.Text.ToUpper());
                        cmd.Parameters.AddWithValue("@LOCAL_ADDRESS", txt_local_guardian_details.Text.ToUpper());
                        cmd.Parameters.AddWithValue("@BANK_NAME", ddl_bank.SelectedValue.ToUpper());
                        cmd.Parameters.AddWithValue("@BANK_BRANCH", txt_bankbranch.Text.ToUpper());
                        cmd.Parameters.AddWithValue("@BANK_ACCOUNT", txt_bankacno.Text.ToUpper());
                        cmd.Parameters.AddWithValue("@BANK_IFSC", txt_ifsc.Text.ToUpper());
                        cmd.Parameters.AddWithValue("@GAP", ddl_gap.SelectedValue.ToUpper());
                        cmd.Parameters.AddWithValue("@PASSING_EXAM", txt_passingexam.Text.ToUpper());
                        cmd.Parameters.AddWithValue("@PASSING_YEAR", Convert.ToInt32(ddl_passing_year.SelectedValue));
                        cmd.Parameters.AddWithValue("@BOARD_UNIVERSITY", ddl_boardUniversity.SelectedValue);
                        cmd.Parameters.AddWithValue("@SCHOOL_COLLEGE", txt_school_college.Text.ToUpper());
                        cmd.Parameters.AddWithValue("@ROLLNO", txt_rollno.Text.ToUpper());
                        cmd.Parameters.AddWithValue("@MARKS", marks);
                        cmd.Parameters.AddWithValue("@TOTALMARKS", Convert.ToInt32(txt_total_marks.Text));
                        cmd.Parameters.AddWithValue("@PERCENTAGE", per);

                        cmd.ExecuteNonQuery();
                    }

                    //// 2. Delete existing records
                    //using (SqlCommand delCmd = new SqlCommand("DELETE FROM TBL_PASSING_EXAM WHERE REGISTRATION_ID=@REGID", conn, transaction))
                    //{
                    //    delCmd.Parameters.AddWithValue("@REGID", Convert.ToInt32(lbl_id.Text));
                    //    delCmd.ExecuteNonQuery();
                    //}

                    //// 3. Re-insert if visible
                    //if (dv_exam_1st.Visible)
                    //{
                    //    using (SqlCommand insertCmd = new SqlCommand("INSERT INTO TBL_PASSING_EXAM (REGISTRATION_ID, PASSING_EXAM, PASSING_YEAR, BOARD_UNIVERSITY, SCHOOL_COLLEGE, ROLLNO, MARKS, TOTALMARKS, PERCENTAGE, COURSE, EXAM_ORDER, PRE_COURSE, TYPE) VALUES (@REGISTRATION_ID, @PASSING_EXAM, @PASSING_YEAR, @BOARD_UNIVERSITY, @SCHOOL_COLLEGE, @ROLLNO, @MARKS, @TOTALMARKS, @PERCENTAGE, @COURSE, @EXAM_ORDER, @PRE_COURSE, @TYPE)", conn, transaction))
                    //    {
                    //        insertCmd.Parameters.AddWithValue("@REGISTRATION_ID", Convert.ToInt32(lbl_id.Text));
                    //        insertCmd.Parameters.AddWithValue("@PASSING_EXAM", txt_passingexam.Text.ToUpper());
                    //        insertCmd.Parameters.AddWithValue("@PASSING_YEAR", Convert.ToInt32(ddl_passing_year.SelectedValue));
                    //        insertCmd.Parameters.AddWithValue("@BOARD_UNIVERSITY", txt_board_university.Text.ToUpper());
                    //        insertCmd.Parameters.AddWithValue("@SCHOOL_COLLEGE", txt_school_college.Text.ToUpper());
                    //        insertCmd.Parameters.AddWithValue("@ROLLNO", txt_rollno.Text.ToUpper());
                    //        insertCmd.Parameters.AddWithValue("@MARKS", marks);
                    //        insertCmd.Parameters.AddWithValue("@TOTALMARKS", Convert.ToInt32(txt_total_marks.Text));
                    //        insertCmd.Parameters.AddWithValue("@PERCENTAGE", per);
                    //        insertCmd.Parameters.AddWithValue("@COURSE", ""); // Optional
                    //        insertCmd.Parameters.AddWithValue("@EXAM_ORDER", 3); // Static or dynamic
                    //        insertCmd.Parameters.AddWithValue("@TYPE", "Normal");

                    //        insertCmd.ExecuteNonQuery();
                    //    }
                    //}

                    transaction.Commit();
                    Response.Redirect("PVTadmissionphoto.aspx?rid=" + uiHelper.encrypt(lbl_id.Text));
                }
                catch (Exception ex1)
                {
                    transaction.Rollback();
                    Console.WriteLine("Transaction rolled back: " + ex1.Message);
                }
            }
        }
        catch (Exception ee)
        {
            Console.WriteLine("Outer exception: " + ee.Message);
        }
    }

    protected void btn_back_Click(object sender, EventArgs e)
    {
        sp = new SqlParameter[1];
        sp[0] = new SqlParameter("@REGISTRATION_ID", SqlDbType.Int);
        sp[0].Value = Convert.ToInt32(lbl_id.Text);

        DataTable dt_details = SqlHelper.ExecuteDataTable(Connection.My_Connection(), CommandType.StoredProcedure, "ADMISSION_DETAILS_BY_PVT_REGISTRATION_ID", sp);        
        lbl_part.Text = dt_details.Rows[0]["PART"].ToString();
        string encryptedRid = uiHelper.encrypt(lbl_id.Text.ToString());
        string encryptedPart = uiHelper.encrypt(lbl_part.Text.ToString());
        Response.Redirect("PVTStudentRegistration.aspx?rid=" + encryptedRid + "&part=" + encryptedPart);
    }

    protected void ClearMyPage()
    {

        txt_address.Text = "";
        txt_emailid.Text = "";
        txt_alternatemobile.Text = "";
        txt_aadharnumber.Text = "";
        ddl_bank.SelectedIndex = 0;
        txt_bankbranch.Text = "";
        txt_bankacno.Text = "";
        txt_ifsc.Text = "";
        txt_passingexam.Text = "";
        ddl_passing_year.SelectedIndex = 0;
        
        txt_school_college.Text = "";
        txt_marks_obtained.Text = "";
        txt_total_marks.Text = "";
        txt_percentage.Text = "";
        Getdetails();
    }
    protected void ddl_part_SelectedIndexChanged(object sender, EventArgs e)
    {
        CheckAdmissionSemester();
    }

 

    protected void EnableDisabledth(bool enabledisable)
    {
        txt_passingexam.Enabled = enabledisable;
        ddl_passing_year.Enabled = enabledisable;
        txt_school_college.Enabled = enabledisable;
        txt_marks_obtained.Enabled = enabledisable;
        txt_total_marks.Enabled = enabledisable;
        txt_rollno.Enabled = enabledisable;
        txt_percentage.Enabled = enabledisable;
    }
}
