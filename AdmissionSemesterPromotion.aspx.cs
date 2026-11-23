using System;
using System.Data;
using System.Data.SqlClient;
using System.Globalization;
using System.Linq;
using System.Web.UI;
using System.Web.UI.WebControls;

public partial class AdmissionSemesterPromotion : System.Web.UI.Page
{
    AdmissionHelper admissionHelper = new AdmissionHelper();
    UIHelper uiHelper = new UIHelper();
    int admissionYear = 0;
    protected void Page_Load(object sender, EventArgs e)
    {
        if (!IsPostBack)
        {
            //if (Session["User_status"] == null)
            //{
            //    //DataTable dt_admin = Session["User_status"] as DataTable;
            //}
            //else
            //{
            //    Response.Redirect("Login.aspx");
            //}
            ddl_part.Items.Clear();
            for (int i = 1; i <= 8; i++)
            {
                ddl_part.Items.Add(new ListItem(i.ToString(), i.ToString()));
            }
            admissionHelper.setAdmissionshortClass(ddl_admissionclass, ddl_admissionclasstype.SelectedValue);
            admissionHelper.setAdmissionAllClass(ddl_combination, ddl_admissionclasstype.SelectedValue);
            GetYear();

        }
    }

    protected void GetYear()
    {
        try
        {
            string str_query = "SELECT [YEAR_ID],[YEAR_VALUE],[YEAR_ENABLE] FROM [dbo].[TBL_YEAR] order by YEAR_VALUE DESC";

            DataTable dt_data = SqlHelper.ExecuteDataTable(Connection.My_Connection(), CommandType.Text, str_query);

            ddl_year.DataSource = dt_data;
            ddl_year.DataTextField = "YEAR_VALUE";
            ddl_year.DataValueField = "YEAR_VALUE";
            ddl_year.DataBind();
            admissionYear = Convert.ToInt32(dt_data.Rows[0]["YEAR_VALUE"].ToString());
        }
        catch (Exception ee)
        {

        }
    }

    protected void btn_submit_Click(object sender, EventArgs e)
    {
        SearchList();
    }
    protected void SearchList()
    {
        try
        {
            string str_where = " AND R.REGISTRATION_YEAR=" + ddl_year.SelectedValue;
            
            if (ddl_combination.SelectedValue != "0")
            {
                str_where += " AND F.COURSE_NAME = N'" + ddl_combination.SelectedValue + "'";
            }
            if (ddl_admissionclass.SelectedValue != "0")
            {
                str_where += " AND F.COURSE_SHORT_NAME = N'" + ddl_admissionclass.SelectedValue + "'";
            }
            str_where += " AND R.FEES_PAID='YES'";

            string str_query = @"SELECT R.REGISTRATION_ID,R.UNIVERSITY_APPLICATION_NO,R.PERMANENT_REGISTRATION_NO,R.MOBILENO,R.REGISTRATION_YEAR,
            R.ENROLLMENT_NUMBER,R.STUDENT_NAME,R.GENDER,R.PART,R.PARENT_IN_GOVT_JOB,R.STUDY_MEDIUM,R.COLLEGE,R.UNIVERSITY_NAME,R.BOARD12TH,
            R.FATHERNAME,R.COURSE,R.CATEGORY,R.PAID_AMT,R.FEES_PAID,F.COURSE_NAME,F.COURSE_SHORT_NAME
            FROM TBL_REGISTRATION R INNER JOIN TBL_DISTRICT D ON R.DIST_ID = D.DIST_ID
            INNER JOIN TBL_ADMISSION_FEES F ON R.ADMISSION_COURSE_ID = F.ADMISSION_COURSE_ID 
            AND R.COURSE = F.COURSE_ID  WHERE R.REGISTRATION_STATUS = 'C'
            AND R.PART = " + ddl_part.SelectedValue + str_where + @"
            ORDER BY R.STUDENT_NAME, R.FATHERNAME";

            DataTable dt = SqlHelper.ExecuteDataTable(
                Connection.My_Connection(),
                CommandType.Text,
                str_query
            );


            // Add extra column to mark duplicates/missing
            dt.Columns.Add("ROW_COLOR", typeof(string));

            // Find duplicates
            var duplicateGroups = dt.AsEnumerable()
                .Where(row => !string.IsNullOrWhiteSpace(row.Field<string>("UNIVERSITY_APPLICATION_NO")))
                .GroupBy(row => row.Field<string>("UNIVERSITY_APPLICATION_NO").Trim())
                .Where(g => g.Count() > 1)
                .SelectMany(g => g);

            foreach (DataRow row in dt.Rows)
            {
                string admNo = row["UNIVERSITY_APPLICATION_NO"].ToString().Trim();
                int balanceAmt = row["PAID_AMT"] == DBNull.Value
                                ? 0
                                : Convert.ToInt32(row["PAID_AMT"]);

                if (string.IsNullOrEmpty(admNo))
                {
                    row["ROW_COLOR"] = "YELLOW";
                }
                else if (balanceAmt > 0 || duplicateGroups.Contains(row))
                {
                    row["ROW_COLOR"] = "RED";
                }
            }

            gv_admission.DataSource = dt;
            gv_admission.DataBind();

            int totalRecords = dt.Rows.Count;

            int nonEligibleCount = dt.AsEnumerable()
                .Count(r => r["ROW_COLOR"] != DBNull.Value
                         && r["ROW_COLOR"].ToString() == "RED");

            int eligibleCount = totalRecords - nonEligibleCount;

            // Bind text (NO string interpolation)
            lblTotal.Text = "Total Records: " + totalRecords;
            lblEligible.Text = "Eligible to Promote: " + eligibleCount;
            lblNotEligible.Text = "Not Eligible: " + nonEligibleCount;
        }
        catch (Exception ee)
        {
            ScriptManager.RegisterClientScriptBlock(this, this.GetType(), "", "alert('Error in Search')", true);
        }        
    }

    protected void ddl_admissionclass_SelectedIndexChanged(object sender, EventArgs e)
    {
        admissionHelper.setAdmissionAllClass(ddl_combination, ddl_admissionclass.SelectedValue);
        ddl_combination.Items.Insert(0, new ListItem("Select", "0"));
    }

    protected void gv_admission_RowDataBound(object sender, GridViewRowEventArgs e)
    {
        if (e.Row.RowType == DataControlRowType.DataRow)
        {
            string color = Convert.ToString(DataBinder.Eval(e.Row.DataItem, "ROW_COLOR"));

            CheckBox chkPromote = (CheckBox)e.Row.FindControl("chk_promote");

            // Default: checked
            chkPromote.Checked = true; //uncomment on production

            if (color == "YELLOW")
            {
                e.Row.BackColor = System.Drawing.Color.LightYellow;
            }
            else if (color == "RED")
            {
                e.Row.BackColor = System.Drawing.ColorTranslator.FromHtml("#ffcccc");

                // Unchecked checkbox for RED rows
                chkPromote.Checked = false; //uncomment on production
            }
            // Disable Checkbox
            chkPromote.Enabled = false; //uncomment on production
        }
    }



    protected void ddl_admissionclasstype_SelectedIndexChanged(object sender, EventArgs e)
    {
        admissionHelper.setAdmissionAllClass(ddl_admissionclass, ddl_admissionclasstype.SelectedValue);
    }

    protected void gv_registraion_RowDataBound(object sender, GridViewRowEventArgs e)
    {
        if (e.Row.RowType == DataControlRowType.DataRow)
        {
            CheckBox chk = e.Row.FindControl("chk_promote") as CheckBox;
            if (chk != null)
            {
                chk.Checked = true; // ✅ auto select
            }
        }
    }

    protected void btn_promote_Click(object sender, EventArgs e)
    {
        try
        {
            int successCount = 0;
            int failedCount = 0;
            if (gv_admission.Rows.Count == 0)
                return;
            using (SqlConnection con = new SqlConnection(Connection.My_Connection()))
            {
                con.Open();

                foreach (GridViewRow row in gv_admission.Rows)
                {
                    if (row.RowType != DataControlRowType.DataRow)
                        continue;

                    CheckBox chkPromote = (CheckBox)row.FindControl("chk_promote");

                    if (chkPromote != null && chkPromote.Checked)
                    {
                        int registrationId = Convert.ToInt32(
                            gv_admission.DataKeys[row.RowIndex].Value
                        );

                        string gender = ((HiddenField)row.FindControl("hdnGender")).Value;
                        string category = ((HiddenField)row.FindControl("hdnCategory")).Value;
                        string coursename = ((HiddenField)row.FindControl("hdnCOURSE_NAME")).Value;
                        string part = ((HiddenField)row.FindControl("hdnPART")).Value;
                        string govtjob = ((HiddenField)row.FindControl("hdnPARENT_IN_GOVT_JOB")).Value;
                        string course = ((HiddenField)row.FindControl("Hiddencourse")).Value;
                        string regyear = ((HiddenField)row.FindControl("Hiddenregyear")).Value; 
                        SqlTransaction tran = con.BeginTransaction();

                        try
                        {
                            PromoteStudent(registrationId, gender, category, coursename, part, govtjob, course, regyear, tran);
                            tran.Commit();
                            successCount++;
                        }
                        catch (Exception ee)
                        {
                            tran.Rollback();
                            failedCount++;
                            ScriptManager.RegisterClientScriptBlock(this, this.GetType(), "", "alert('Error in optional: log failure " + ee.Message + "')", true);
                            // optional: log failure
                        }
                    }
                }
            }

            ScriptManager.RegisterClientScriptBlock(
                this, this.GetType(), "",
                "alert('Promotion completed. Success: " + successCount +
                ", Failed: " + failedCount + "');",
                true
            );
            SearchList();
        }
        catch (Exception ee)
        {           
            ScriptManager.RegisterClientScriptBlock(this, this.GetType(), "", "alert('Error in optional: log failure " + ee.Message + "')", true);
            // optional: log failure
        }
    }

    private void PromoteStudent(int registrationId, string gender, string category, string coursename ,  string part, string govtjob, string course, string regyear, SqlTransaction tran)
    {
        try
        {
            
           
            int nextSem = Convert.ToInt32(ddl_part.SelectedValue) + 1;
            bool isEvenSem = (nextSem % 2 == 0);


            // -------------------------------------------------
            // 1. Update ADMISSION table
            // -------------------------------------------------
            using (SqlCommand cmdUpd = new SqlCommand(
                @"UPDATE TBL_REGISTRATION
                  SET PART = @PART,
                      ACTION = 'UPDATE',
                      DATETIMESTAMP = GETDATE()
                  WHERE REGISTRATION_ID = @REGISTRATION_ID",
                tran.Connection, tran))
            {
                cmdUpd.Parameters.AddWithValue("@PART", nextSem);
                cmdUpd.Parameters.AddWithValue("@REGISTRATION_ID", registrationId);
                cmdUpd.ExecuteNonQuery();
            }

            // -------------------------------------------------
            // 2. Declare all fee components (default = 0)
            // -------------------------------------------------
            int tf = 0, lab = 0, ad = 0, st = 0, cm = 0, af = 0, dev = 0, id = 0;
            int phy = 0, pw = 0, rc = 0, enroll = 0, saf = 0, cs = 0, labs = 0;
            int unions = 0, lib = 0, iexam = 0, univer = 0, pro = 0, jbs = 0;
            int lex = 0, auto = 0, regfees = 0, migration = 0, self = 0;
            int other = 0, phd = 0;

            // -------------------------------------------------
            // 3. Load fees ONLY for ODD semester
            // -------------------------------------------------
            if (!isEvenSem)
            {
                SqlParameter[] sp = null;
                sp = new SqlParameter[2];
                sp[0] = new SqlParameter("@COURSE_NAME", SqlDbType.VarChar, 50);
                sp[0].Value = coursename;

                sp[1] = new SqlParameter("@PART", SqlDbType.Int);
                sp[1].Value = Convert.ToInt32(part);

                DataTable dtFees = SqlHelper.ExecuteDataTable(Connection.My_Connection(), CommandType.StoredProcedure, "GetAdmissionFees", sp);


                if (dtFees.Rows.Count == 0)
                    throw new Exception("Fees not configured for course");

                DataRow f = dtFees.Rows[0];
                tf = Convert.ToInt32(f["TF"]);
                lab = Convert.ToInt32(f["LAB"]);
                cm = Convert.ToInt32(f["CM"]);
                auto = Convert.ToInt32(f["AUTO"]);
                // ---- Fee rules (ODD sem only)

                //Start gender,category and govtjob Related logic will be here only    
                if (gender == "FEMALE" || category == "SC" || category == "ST" || govtjob == "ST")
                    tf = 0;

                if (gender == "FEMALE")
                    lab = 0;

                if (nextSem != 1)
                {
                    cm = 0;
                    auto = 0;
                }
                //End gender,category and govtjob Related logic will be here only    

                //Start studymedium Related logic will be here only            
                cm = 0;
                //End studymedium Related logic will be here only    

                af = Convert.ToInt32(f["AF"]);
                dev = Convert.ToInt32(f["DEV"]);
                id = Convert.ToInt32(f["ID"]);

                saf = Convert.ToInt32(f["SAF"]);
                pw = Convert.ToInt32(f["PW"]);
                rc = Convert.ToInt32(f["RC"]);
                enroll = Convert.ToInt32(f["ENROLL"]);
                enroll = 0;

                //End Enrollment Related logic will be here only            
                lib = Convert.ToInt32(f["LIB"]);
                cs = Convert.ToInt32(f["CS"]);
                labs = Convert.ToInt32(f["LABS"]);

                unions = Convert.ToInt32(f["UNIONS"]);
                iexam = Convert.ToInt32(f["IEXAM"]);
                univer = Convert.ToInt32(f["UNIVERSITY"]);

                //Migration Related Login Here            
                migration = Convert.ToInt32(f["MIGRATION"]);
                migration = 0;
                

                jbs = Convert.ToInt32(f["JBS"]);
                self = Convert.ToInt32(f["SELF"]);
                regfees = Convert.ToInt32(f["REGFEES"]);
                other = Convert.ToInt32(f["OTHER"]);
                phd = Convert.ToInt32(f["PHD"]);
            }

            // -------------------------------------------------
            // 4. Calculate TOTAL (EVEN sem => 0)
            // -------------------------------------------------
            int total = tf + lab + ad + st + cm + af + dev + id + phy + pw + rc +
                        enroll + saf + cs + labs + unions + lib + iexam + univer + pro +
                        jbs + lex + auto + regfees + migration + self + other + phd;

            // -------------------------------------------------
            // 5. Insert REGISTER_SEMESTER
            // -------------------------------------------------


            // -------------------------------------------------
            // GENERTAE ID REGISTER_SEMESTER

            int regSemId = admissionHelper.getId(
                "TBL_REGISTRATIONSEMESTER",
                "REGISTRATION_SEMESTER_ID");
            // -------------------------------------------------


            using (SqlCommand cmdSem = new SqlCommand(
                "SP_INSERT_REGISTRATION_SEMESTER",
                tran.Connection, tran))
            {
                cmdSem.CommandType = CommandType.StoredProcedure;

                cmdSem.Parameters.AddWithValue("@REGISTRATION_SEMESTER_ID", regSemId);
                cmdSem.Parameters.AddWithValue("@REGISTRATION_ID", registrationId);
                cmdSem.Parameters.AddWithValue("@SEMESTER", nextSem);
                cmdSem.Parameters.AddWithValue("@COURSE", course);

                cmdSem.Parameters.AddWithValue("@REGISTRATION_YEAR", regyear);
                cmdSem.Parameters.AddWithValue("@REGISTRATION_STATUS", "C");


                // Fee-related fields
                cmdSem.Parameters.AddWithValue("@TF", tf);
                cmdSem.Parameters.AddWithValue("@LAB", lab);
                cmdSem.Parameters.AddWithValue("@AD", ad);
                cmdSem.Parameters.AddWithValue("@ST", st);

                cmdSem.Parameters.AddWithValue("@CM", cm);
                cmdSem.Parameters.AddWithValue("@AF", af);
                cmdSem.Parameters.AddWithValue("@DEV", dev);
                cmdSem.Parameters.AddWithValue("@ID", id);

                cmdSem.Parameters.AddWithValue("@SAF", saf);
                cmdSem.Parameters.AddWithValue("@PW", pw);
                cmdSem.Parameters.AddWithValue("@RC", rc);
                cmdSem.Parameters.AddWithValue("@ENROLL", enroll);

                cmdSem.Parameters.AddWithValue("@LIB", lib);
                cmdSem.Parameters.AddWithValue("@CS", cs);
                cmdSem.Parameters.AddWithValue("@LABS", labs);
                cmdSem.Parameters.AddWithValue("@UNIONS", unions);

                cmdSem.Parameters.AddWithValue("@IEXAM", iexam);
                cmdSem.Parameters.AddWithValue("@UNIVERSITY", univer);
                cmdSem.Parameters.AddWithValue("@MIGRATION", migration);
                cmdSem.Parameters.AddWithValue("@JBS", jbs);

                cmdSem.Parameters.AddWithValue("@SELF", self);
                cmdSem.Parameters.AddWithValue("@REGFEES", regfees);
                cmdSem.Parameters.AddWithValue("@OTHER", other);
                cmdSem.Parameters.AddWithValue("@PHD", phd);

                cmdSem.Parameters.AddWithValue("@TOTAL_FEES", total);
                cmdSem.ExecuteNonQuery();
            }
        }
        catch (Exception ee)
        {
            ScriptManager.RegisterClientScriptBlock(this, this.GetType(), "", "alert('Error in Promot students " + ee.Message + "')", true);
            // optional: log failure
        }
    }
}