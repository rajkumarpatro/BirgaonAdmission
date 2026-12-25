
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

            string workmode = Connection.workMode();
            dv_feesdetails.Visible = workmode != "Live Mode";

            if (Request.QueryString["rid"] != null)
            {
                lbl_id.Text = uiHelper.Decrypt(Request.QueryString["rid"]);
                GetAnualdetails();
            }
            else
            {
                setAnualYear();
                GetAnualFeesDetails();

                if (ddl_admissionclass.SelectedIndex > 0)
                    lbl_course_id.Text = uiHelper.GetCourseIdFromExamFeesByExamName(ddl_admissionclass.SelectedItem.Text).ToString();
            }
        }
    }

    protected void GetAnualdetails()
    {
        try
        {
            int registrationId;

            if (!int.TryParse(lbl_id.Text, out registrationId) || registrationId <= 0)
            {
                lbl_msg.Text = "Invalid Registration ID.";
                return;
            }

            sp = new SqlParameter[1];
            sp[0] = new SqlParameter("@REGISTRATION_ID", SqlDbType.Int);
            sp[0].Value = registrationId;

            DataTable dt_details = SqlHelper.ExecuteDataTable(
                Connection.My_Connection(),
                CommandType.StoredProcedure,
                "ANUAL_EXAM_DETAILS_BY_REGISTRATION",
                sp
            );

            if (dt_details == null || dt_details.Rows.Count == 0)
            {
                ScriptManager.RegisterStartupScript(this, this.GetType(), "Error", "alert('Application details not found.');", true);
                return;
            }

            DataRow dr = dt_details.Rows[0];

            txt_university_application.Text = dr["UNIVERSITY_APPILICATION_NO"].ToString();

            SetDropDownValue(ddl_admissionclasstype, dr["REGISTRATION_TYPE"].ToString());
            uiHelper.SetAnnualExamsClass(ddl_admissionclass, ddl_admissionclasstype.SelectedValue);
            SetDropDownValue(ddl_admissionclass, dr["COURSE_NAME"].ToString());

            SetDropDownValue(ddl_StudentType, dr["STUDENT_TYPE"].ToString());

            lbl_course_id.Text = dr["COURSE_ID"].ToString();
            lbl_admission_course_id.Text = dr["EXAM_COURSE_ID"].ToString();
            lbl_coursename.Text = dr["COURSE_SHORT_NAME"].ToString();

            txt_emailid.Text = dr["EMAIL"].ToString();
            SetDropDownValue(ddl_gender, dr["GENDER"].ToString());

            uiHelper.setCategory(ddl_category);
            SetDropDownValue(ddl_category, dr["CATEGORY"].ToString());

            setAnualYear();
            SetDropDownValue(ddl_YEAR, dr["YEAR"].ToString());

            txt_name.Text = dr["STUDENT_NAME"].ToString();
            txt_dob.Text = dr["DOB"].ToString();
            txt_father.Text = dr["FATHERNAME"].ToString();
            txt_mother.Text = dr["MOTHERNAME"].ToString();
            txt_mobile.Text = dr["MOBILENO"].ToString();

            if (Request.QueryString["editbyadmin"] != null)
                lbl_password.Text = dr["PASSWORD"].ToString();

            // Load master fee details first
            GetAnualFeesDetails();

            // Then load saved registration fee details
            FORWARDING_FEES.Text = GetIntValue(dr, "FORWARDING_FEES").ToString();
            JBS_CYL.Text = GetIntValue(dr, "JBS_CYL").ToString();
            PRACTICAL.Text = GetIntValue(dr, "PRACTICAL_FEES").ToString();
            TOTAL.Text = GetIntValue(dr, "TOTAL_FEES").ToString();
            TOTAL1.Text = TOTAL.Text;

            lbl_fees_done.Text = dr["FEES_PAID"].ToString();

            if (lbl_fees_done.Text.ToUpper() == "YES")
                btn_submit.Visible = false;

            if (Request.QueryString["editbyadmin"] != null)
            {
                lbl_password.Text = dr["PASSWORD"].ToString();
                btn_submit.Visible = true;
            }
        }
        catch (Exception ee)
        {
            ScriptManager.RegisterClientScriptBlock(
                this,
                this.GetType(),
                "Error",
                "alert('Error in fetching data: " + ee.Message.Replace("'", "\\'") + "');",
                true
            );
        }
    }

    protected void GetAnualFeesDetails()
    {
        try
        {
            if (ddl_YEAR.SelectedValue == "" || ddl_admissionclass.SelectedIndex < 0)
                return;

            sp = new SqlParameter[2];
            sp[0] = new SqlParameter("@COURSE_NAME", SqlDbType.VarChar, 100);
            sp[0].Value = ddl_admissionclass.SelectedItem.Text.Trim();

            sp[1] = new SqlParameter("@YEAR", SqlDbType.Int);
            sp[1].Value = Convert.ToInt32(ddl_YEAR.SelectedValue);

            DataTable dt_fees = SqlHelper.ExecuteDataTable(
                Connection.My_Connection(),
                CommandType.StoredProcedure,
                "GetAnualExamFees",
                sp
            );

            if (dt_fees != null && dt_fees.Rows.Count > 0)
            {
                DataRow row = dt_fees.Rows[0];

                lbl_admission_course_id.Text = row["EXAM_COURSE_ID"].ToString();
                lbl_course_id.Text = row["COURSE_ID"].ToString();

                int l_forwarding = GetIntValue(row, "FORWARDING_FEES");
                int l_jbs = GetIntValue(row, "JBS_CYL");
                int l_practical = GetIntValue(row, "PRACTICAL_FEES");
                int l_total = GetIntValue(row, "TOTAL");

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

                FORWARDING_FEES.Text = "0";
                JBS_CYL.Text = "0";
                PRACTICAL.Text = "0";
                TOTAL.Text = "0";
                TOTAL1.Text = "0";

                lbl_feesdetails.Text = "Total Fees: Rs. 0";
            }
        }
        catch (Exception ee)
        {
            ScriptManager.RegisterClientScriptBlock(
                this,
                this.GetType(),
                "Error",
                "alert('Error while getting fees details: " + ee.Message.Replace("'", "\\'") + "');",
                true
            );
        }
    }

    protected void ddl_admissionclasstype_SelectedIndexChanged(object sender, EventArgs e)
    {
        uiHelper.SetAnnualExamsClass(ddl_admissionclass, ddl_admissionclasstype.SelectedValue);
        setAnualYear();
        GetAnualFeesDetails();
    }

    protected void setAnualYear()
    {
        try
        {
            string query = @"SELECT COURSE_NAME, COURSE_SHORT_NAME, YEAR, ENABLE
                             FROM TBL_ANUAL_EXAM_FEES
                             WHERE COURSE_NAME = @COURSE_NAME AND ENABLE = 'Yes'";

            SqlParameter[] parameters = new SqlParameter[1];
            parameters[0] = new SqlParameter("@COURSE_NAME", SqlDbType.VarChar, 100);
            parameters[0].Value = ddl_admissionclass.SelectedValue;

            DataTable dt_vacsubject = SqlHelper.ExecuteDataTable(
                Connection.My_Connection(),
                CommandType.Text,
                query,
                parameters
            );

            ddl_YEAR.DataSource = dt_vacsubject;
            ddl_YEAR.DataTextField = "YEAR";
            ddl_YEAR.DataValueField = "YEAR";
            ddl_YEAR.DataBind();
            ddl_YEAR.Items.Insert(0, new ListItem("Select YEAR", ""));
        }
        catch (Exception ee)
        {
            ScriptManager.RegisterClientScriptBlock(
                this,
                this.GetType(),
                "Error",
                "alert('Error loading YEAR: " + ee.Message.Replace("'", "\\'") + "');",
                true
            );
        }
    }

    protected bool checkIfUserExists(string paraname, string paravalue)
    {
        if (paraname != "UNIVERSITY_APPILICATION_NO" && paraname != "MOBILENO")
            return false;

        sp = new SqlParameter[1];
        sp[0] = new SqlParameter("@para", SqlDbType.VarChar, 150);
        sp[0].Value = paravalue.Trim();

        string query = "SELECT REGISTRATION_ID FROM TBL_ANUAL_EXAM_REGISTRATION WHERE REGISTRATION_YEAR = " +
                       sql_operations.EnabledYear().ToString() + " AND " + paraname + " = @para";

        DataTable dtTable = SqlHelper.ExecuteDataTable(
            Connection.My_Connection(),
            CommandType.Text,
            query,
            sp
        );

        return dtTable.Rows.Count > 0;
    }

    protected int ValidateMyPage()
    {
        if (checkIfUserExists("UNIVERSITY_APPILICATION_NO", txt_university_application.Text))
        {
            ScriptManager.RegisterClientScriptBlock(
                this,
                this.GetType(),
                "Error",
                "alert('Registration with University Application No. is already done. You can login to update your details or check your University Application No.');",
                true
            );

            return 0;
        }

        return 1;
    }

    protected void btn_submit_Click(object sender, EventArgs e)
    {
        try
        {
            int REGISTRATION_ID;
            int examCourseId, courseId, year, registrationYear;
            int forwardingFees, jbsCyl, practicalFees, totalFees;

            if (Request.QueryString["rid"] != null)
            {
                if (!int.TryParse(lbl_id.Text, out REGISTRATION_ID) || REGISTRATION_ID <= 0)
                {
                    lbl_msg.Text = "Invalid Registration ID.";
                    return;
                }
            }
            else
            {
                if (ValidateMyPage() != 1)
                    return;

                REGISTRATION_ID = op.generate_id_sql(
                    "SELECT ISNULL(MAX(REGISTRATION_ID),1000)+1 FROM TBL_ANUAL_EXAM_REGISTRATION"
                );
            }

            if (!int.TryParse(lbl_admission_course_id.Text, out examCourseId) ||
                !int.TryParse(lbl_course_id.Text, out courseId) ||
                !int.TryParse(ddl_YEAR.SelectedValue, out year))
            {
                lbl_msg.Text = "Please select valid course and year details.";
                return;
            }

            registrationYear = Convert.ToInt32(sql_operations.EnabledYear());

            if (!int.TryParse(string.IsNullOrWhiteSpace(FORWARDING_FEES.Text) ? "0" : FORWARDING_FEES.Text.Trim(), out forwardingFees) ||
                !int.TryParse(string.IsNullOrWhiteSpace(JBS_CYL.Text) ? "0" : JBS_CYL.Text.Trim(), out jbsCyl) ||
                !int.TryParse(string.IsNullOrWhiteSpace(PRACTICAL.Text) ? "0" : PRACTICAL.Text.Trim(), out practicalFees) ||
                !int.TryParse(string.IsNullOrWhiteSpace(TOTAL.Text) ? "0" : TOTAL.Text.Trim(), out totalFees))
            {
                lbl_msg.Text = "Please enter valid numeric fees details.";
                return;
            }

            string action = Request.QueryString["rid"] != null ? "UPDATE" : "INSERT";

            SqlCommand cmd = new SqlCommand("SP_INSERT_UPDATE_ANNUAL_EXAM_REGISTRATION", con);
            cmd.CommandType = CommandType.StoredProcedure;

            cmd.Parameters.Add("@ACTION", SqlDbType.VarChar, 10).Value = action;
            cmd.Parameters.Add("@REGISTRATION_ID", SqlDbType.Int).Value = REGISTRATION_ID;
            cmd.Parameters.Add("@EXAM_COURSE_ID", SqlDbType.Int).Value = examCourseId;
            cmd.Parameters.Add("@EXAM_COURSE_NAME", SqlDbType.NVarChar, 50).Value = lbl_coursename.Text.Trim();
            cmd.Parameters.Add("@UNIVERSITY_APPILICATION_NO", SqlDbType.VarChar, 50).Value = txt_university_application.Text.Trim();
            cmd.Parameters.Add("@STUDENT_STATUS", SqlDbType.VarChar, 50).Value = "";
            cmd.Parameters.Add("@REGISTRATION_TYPE", SqlDbType.VarChar, 10).Value = ddl_admissionclasstype.SelectedValue;
            cmd.Parameters.Add("@STUDENT_TYPE", SqlDbType.VarChar, 50).Value = ddl_StudentType.SelectedValue;
            cmd.Parameters.Add("@CATEGORY", SqlDbType.NVarChar, 50).Value = ddl_category.SelectedValue;
            cmd.Parameters.Add("@GENDER", SqlDbType.NVarChar, 26).Value = ddl_gender.SelectedValue;
            cmd.Parameters.Add("@COURSE_ID", SqlDbType.Int).Value = courseId;
            cmd.Parameters.Add("@YEAR", SqlDbType.Int).Value = year;
            cmd.Parameters.Add("@STUDENT_NAME", SqlDbType.NVarChar, 200).Value = txt_name.Text.Trim();
            cmd.Parameters.Add("@DOB", SqlDbType.NVarChar, 26).Value = txt_dob.Text.Trim();
            cmd.Parameters.Add("@FATHERNAME", SqlDbType.NVarChar, 200).Value = txt_father.Text.Trim();
            cmd.Parameters.Add("@MOTHERNAME", SqlDbType.NVarChar, 200).Value = txt_mother.Text.Trim();
            cmd.Parameters.Add("@MOBILENO", SqlDbType.VarChar, 10).Value = txt_mobile.Text.Trim();
            cmd.Parameters.Add("@REGISTRATION_YEAR", SqlDbType.Int).Value = registrationYear;
            cmd.Parameters.Add("@PASSWORD", SqlDbType.VarChar, 30).Value = txt_password.Text;
            cmd.Parameters.Add("@FORWARDING_FEES", SqlDbType.Int).Value = forwardingFees;
            cmd.Parameters.Add("@JBS_CYL", SqlDbType.Int).Value = jbsCyl;
            cmd.Parameters.Add("@PRACTICAL_FEES", SqlDbType.Int).Value = practicalFees;
            cmd.Parameters.Add("@EMAIL", SqlDbType.NVarChar, 200).Value = Server.HtmlDecode(txt_emailid.Text);
            cmd.Parameters.Add("@TOTAL_FEES", SqlDbType.Int).Value = totalFees;

            con.Open();
            cmd.ExecuteNonQuery();

            Response.Redirect(
                "AnualExamform_print.aspx?rid=" + uiHelper.encrypt(REGISTRATION_ID.ToString()),
                false
            );

            Context.ApplicationInstance.CompleteRequest();
        }
        catch (Exception ee)
        {
            lbl_msg.Text = "Error in registration process: " + Server.HtmlEncode(ee.Message);
        }
        finally
        {
            if (con.State == ConnectionState.Open)
                con.Close();
        }
    }

    protected void ddl_admissionclass_SelectedIndexChanged(object sender, EventArgs e)
    {
        lbl_coursename.Text = ddl_admissionclass.SelectedItem.Text;
        setAnualYear();
        GetAnualFeesDetails();
    }

    protected void ddl_YEAR_SelectedIndexChanged(object sender, EventArgs e)
    {
        GetAnualFeesDetails();
    }

    private int GetIntValue(DataRow row, string columnName)
    {
        int value;
        return int.TryParse(row[columnName] == DBNull.Value ? "0" : row[columnName].ToString(), out value) ? value : 0;
    }

    private void SetDropDownValue(DropDownList ddl, string value)
    {
        if (ddl.Items.FindByValue(value) != null)
            ddl.SelectedValue = value;
    }
}
