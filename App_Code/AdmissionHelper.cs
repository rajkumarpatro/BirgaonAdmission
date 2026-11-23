using System;
using System.Data;
using System.Data.SqlClient;
using System.Net.Mail;
using System.Net;
using System.Web.UI.WebControls;
using System.Globalization;

/// <summary>
/// Summary description for UIHelper
/// </summary>
public class AdmissionHelper
{
    public AdmissionHelper()
    {
        //
        // TODO: Add constructor logic here
        //

    }

    public void SendEmail(string toEmail, string subject, string body)
    {
        /*  admission.sciencecollegedurg@gmail.com
                Sciencecollege@2025
            */
        string fromEmail = "admission.sciencecollegedurg@gmail.com";
        //string appPassword = "xuno jlus fxvr nalz"; // My pc
        string appPassword = "liiz lkwt rrwo siug"; // Server

        try
        {
            MailMessage mail = new MailMessage();
            mail.From = new MailAddress(fromEmail, "Govt. Science College Durg");
            mail.To.Add(toEmail);
            mail.Subject = subject;
            mail.Body = body;
            mail.IsBodyHtml = true; // Set true if sending HTML

            SmtpClient smtp = new SmtpClient("smtp.gmail.com", 587);
            smtp.Credentials = new NetworkCredential(fromEmail, appPassword);
            smtp.EnableSsl = true;

            smtp.Send(mail);
        }
        catch (Exception ex)
        {
            // Log error if needed
            Console.WriteLine("Error sending email: " + ex.Message);
        }
    }
    public int enabledSession()
    {
        return Convert.ToInt32(SqlHelper.ExecuteScalar(Connection.My_Connection(), CommandType.Text, "SELECT [YEAR_ID],[YEAR_VALUE],[YEAR_ENABLE] FROM [dbo].[TBL_YEAR] WHERE YEAR_ENABLE='YES'"));
    }
    public int newRegistrationId()
    {
        return Convert.ToInt32(SqlHelper.ExecuteScalar(Connection.My_Connection(), CommandType.Text, "SELECT ISNULL( MAX(REGISTRATION_ID),10000)+1 FROM ADMISSION"));
    }
    public void setEnabledAdmissionPart(DropDownList part)
    {
        part.Items.Clear();
        part.Items.Insert(0, new ListItem("1", "1"));
    }

    public void setAllAdmissionPart(DropDownList part)
    {
        part.Items.Clear();
        for (int i = 0; i < 8; i++)
        {
            string value = (i + 1).ToString();
            part.Items.Add(new ListItem(value, value));
        }
    }

    public DataTable GetDisciplineSubjects(int courseId)
    {
        DataTable dt = new DataTable();

        string query = @"
        SELECT DISTINCT 
            ASUB.SUBJECT_ID, 
            ASUB.SUBJECT_NAME
        FROM 
            TBL_COMBINATION C
        INNER JOIN 
            ADMISSION_COMBINATION_SUBJECT ACS 
                ON C.COMBINATION_ID = ACS.COMBINATION_ID
        INNER JOIN 
            ADMISSION_SUBJECT ASUB 
                ON ACS.SUBJECT_ID = ASUB.SUBJECT_ID
        WHERE 
            C.COURSE_ID = @COURSE_ID
            AND C.COMBINATION_SUBJECTS IS NOT NULL
        ORDER BY 
            ASUB.SUBJECT_NAME";

        using (SqlConnection con = new SqlConnection(Connection.My_Connection()))
        {
            using (SqlCommand cmd = new SqlCommand(query, con))
            {
                cmd.Parameters.AddWithValue("@COURSE_ID", courseId);

                using (SqlDataAdapter da = new SqlDataAdapter(cmd))
                {
                    da.Fill(dt);
                }
            }
        }

        return dt;
    }


    public DataTable GetActiveDisciplineList()
    {
        DataTable dt = new DataTable();

        string query = @"
        SELECT DISTINCT(A.DISCIPLINE) AS SUBJECT_ID, 
               ADS.SUBJECT_NAME
        FROM ADMISSION A
        INNER JOIN ADMISSION_SUBJECT ADS ON A.DISCIPLINE = ADS.SUBJECT_ID
        WHERE A.SEMESTER = 7 AND A.DISCIPLINE IS NOT NULL
        ORDER BY ADS.SUBJECT_NAME";

        using (SqlConnection con = new SqlConnection(Connection.My_Connection()))
        {
            using (SqlCommand cmd = new SqlCommand(query, con))
            {
                using (SqlDataAdapter da = new SqlDataAdapter(cmd))
                {
                    da.Fill(dt);
                }
            }
        }

        return dt;
    }
    public void setAllSession(DropDownList ddl)
    {
        ddl.Items.Clear();
        string str_query = "SELECT [SESSION_ID],[SESSION_VALUE],[SESSION_ENABLED] FROM [dbo].[ADMISSION_SESSION] order by SESSION_ID DESC";

        DataTable dt_data = SqlHelper.ExecuteDataTable(Connection.My_Connection(), CommandType.Text, str_query);
        ddl.DataSource = dt_data;
        ddl.DataTextField = "SESSION_VALUE";
        ddl.DataValueField = "SESSION_VALUE";
        ddl.DataBind();
    }
    public void setSection(DropDownList examclass)
    {
        DataTable dt_coursetype = SqlHelper.ExecuteDataTable(Connection.My_Connection(), CommandType.Text, "SELECT SECTION_ID,SECTION FROM [dbo].[TBL_SECTION] ORDER BY SECTION");
        examclass.Items.Clear();
        for (int i = 0; i < dt_coursetype.Rows.Count; i++)
        {
            examclass.Items.Add(new ListItem(dt_coursetype.Rows[i]["SECTION"].ToString(), dt_coursetype.Rows[i]["SECTION_ID"].ToString()));
        }
        examclass.Items.Insert(0, new ListItem("None", "NULL"));
    }

    public void setAdmissionClassType(DropDownList ddlDropdown)
    {
        DataTable dt_coursetype = SqlHelper.ExecuteDataTable(Connection.My_Connection(), CommandType.Text, "select distinct(COURSETYPE) from TBL_COURSE where CourseEnable='Yes' order by COURSETYPE desc");
        ddlDropdown.Items.Clear();
        for (int i = 0; i < dt_coursetype.Rows.Count; i++)
        {
            ddlDropdown.Items.Add(new ListItem(dt_coursetype.Rows[i]["COURSETYPE"].ToString(), dt_coursetype.Rows[i]["COURSETYPE"].ToString()));
        }
    }

    public void setAdmissionAllClassType(DropDownList ddlDropdown)
    {
        DataTable dt_coursetype = SqlHelper.ExecuteDataTable(Connection.My_Connection(), CommandType.Text, "select distinct(COURSETYPE) from TBL_COURSE order by COURSETYPE desc");
        ddlDropdown.Items.Clear();
        for (int i = 0; i < dt_coursetype.Rows.Count; i++)
        {
            ddlDropdown.Items.Add(new ListItem(dt_coursetype.Rows[i]["COURSETYPE"].ToString(), dt_coursetype.Rows[i]["COURSETYPE"].ToString()));
        }
    }

    public void setAdmissionEnabledClass(DropDownList ddlDropdown, string CourseType)
    {
        DataTable course = SqlHelper.ExecuteDataTable(Connection.My_Connection(), CommandType.Text, "SELECT CourseId,CourseName FROM tbl_Course where CourseType='"+CourseType+ "' and CourseEnable='Yes' order by CourseId");
        ddlDropdown.Items.Clear();
        for (int i = 0; i < course.Rows.Count; i++)
        {
            ddlDropdown.Items.Add(new ListItem(course.Rows[i]["CourseName"].ToString(), course.Rows[i]["CourseId"].ToString()));
        }
    }

    public DataTable GetAdmissionEnabledClassCourseTypeWise(string CourseType)
    {
        DataTable course = SqlHelper.ExecuteDataTable(Connection.My_Connection(), CommandType.Text, "SELECT CourseId,CourseName FROM tbl_Course where CourseType='" + CourseType + "' and CourseEnable='Yes' order by CourseName");
        return course;
    }

    public DataTable GetAdmissionAllClassCourseTypeWise(string CourseType)
    {
        DataTable course = SqlHelper.ExecuteDataTable(Connection.My_Connection(), CommandType.Text, "SELECT CourseId,CourseName FROM tbl_Course where CourseType='" + CourseType + "' order by CourseName");
        return course;
    }

    public void setAdmissionAllClass(DropDownList ddlDropdown, string CourseType)
    {
        DataTable course = SqlHelper.ExecuteDataTable(Connection.My_Connection(), CommandType.Text, "SELECT CourseId,CourseName FROM tbl_Course where CourseShortname='" + CourseType + "' order by CourseName");
        ddlDropdown.Items.Clear();
        for (int i = 0; i < course.Rows.Count; i++)
        {
            ddlDropdown.Items.Add(new ListItem(course.Rows[i]["CourseName"].ToString(), course.Rows[i]["CourseName"].ToString()));
        }
    }

    public void setAdmissionshortClass(DropDownList ddlDropdown, string CourseType)
    {
        DataTable course = SqlHelper.ExecuteDataTable(Connection.My_Connection(),CommandType.Text,@"SELECT DISTINCT CourseShortname FROM tbl_Course where CourseType='" + CourseType + "' ORDER BY CourseShortname");

        ddlDropdown.Items.Clear();
        ddlDropdown.Items.Insert(0, new ListItem("-- Select Course --", ""));

        for (int i = 0; i < course.Rows.Count; i++)
        {
            ddlDropdown.Items.Add(
                new ListItem(
                    course.Rows[i]["CourseShortname"].ToString(),
                    course.Rows[i]["CourseShortname"].ToString()
                )
            );
        }
    }


    public void setAdmissionAllClassWithoutCourseTypeFilter(DropDownList ddlDropdown)
    {
        DataTable course = SqlHelper.ExecuteDataTable(Connection.My_Connection(), CommandType.Text, "SELECT CourseId,CourseName FROM tbl_Course order by CourseId");
        ddlDropdown.Items.Clear();
        for (int i = 0; i < course.Rows.Count; i++)
        {
            ddlDropdown.Items.Add(new ListItem(course.Rows[i]["CourseName"].ToString(), course.Rows[i]["CourseId"].ToString()));
        }
    }

    public void setCombinationEnabledSubject(DropDownList ddlDropdown, string courseId)
    {
        DataTable course = SqlHelper.ExecuteDataTable(Connection.My_Connection(), CommandType.Text, "SELECT COMBINATION,COMBINATION_SUBJECTS FROM TBL_COMBINATION WHERE COURSE_ID=" + courseId + " AND COMBINATION_SUBJECTS IS NOT NULL AND COMBINATION_ENABLE='YES' ORDER BY COMBINATION_SUBJECTS");
        ddlDropdown.Items.Clear();
        for (int i = 0; i < course.Rows.Count; i++)
        {
            ddlDropdown.Items.Add(new ListItem(course.Rows[i]["COMBINATION_SUBJECTS"].ToString(), course.Rows[i]["COMBINATION"].ToString()));
        }
    }
    public void setCombinationSubject(DropDownList ddlDropdown, string courseId)
    {
        DataTable course = SqlHelper.ExecuteDataTable(Connection.My_Connection(), CommandType.Text, "SELECT COMBINATION,COMBINATION_SUBJECTS FROM TBL_COMBINATION WHERE COURSE_ID="+courseId+" AND COMBINATION_SUBJECTS IS NOT NULL ORDER BY COMBINATION_SUBJECTS");
        ddlDropdown.Items.Clear();
        for (int i = 0; i < course.Rows.Count; i++)
        {
            ddlDropdown.Items.Add(new ListItem(course.Rows[i]["COMBINATION_SUBJECTS"].ToString(), course.Rows[i]["COMBINATION"].ToString()));
        }
    }

    public DataTable GetSubjectsByCourseAndPart(int courseId, int part, string combinationGroup, string combination = null)
    {
        using (SqlConnection conn = new SqlConnection(Connection.My_Connection()))
        using (SqlCommand cmd = new SqlCommand("SP_GET_TYPE_SUBJECTS_BY_COURSE_SEMESTER", conn))
        {
            cmd.CommandType = CommandType.StoredProcedure;
            cmd.Parameters.AddWithValue("@PART", part);
            cmd.Parameters.AddWithValue("@COURSE_ID", courseId);
            cmd.Parameters.AddWithValue("@COMBINATION_GROUP", combinationGroup); // required

            // optional combination filter
            cmd.Parameters.AddWithValue("@COMBINATION",
                string.IsNullOrWhiteSpace(combination) ? DBNull.Value : (object)combination);

            SqlDataAdapter da = new SqlDataAdapter(cmd);
            DataTable dt = new DataTable();
            da.Fill(dt);
            return dt.Rows.Count > 0 ? dt : null;
        }
    }

    public DataTable getSubjectByType(int courseId, int semester, int typeId, string combinationGroup)
    {
        string str_query = @"SELECT 
            dbo.ADMISSION_TYPE_SUBJECT.SUBJECT_ID, 
            dbo.ADMISSION_SUBJECT.SUBJECT_NAME
        FROM 
            dbo.ADMISSION_TYPE_SUBJECT 
        INNER JOIN 
            dbo.ADMISSION_SUBJECT 
            ON dbo.ADMISSION_TYPE_SUBJECT.SUBJECT_ID = dbo.ADMISSION_SUBJECT.SUBJECT_ID
        WHERE 
            dbo.ADMISSION_TYPE_SUBJECT.COURSE_ID = @COURSE_ID AND 
            dbo.ADMISSION_TYPE_SUBJECT.PART = @PART AND
            dbo.ADMISSION_TYPE_SUBJECT.TYPE_ID = @TYPE_ID AND 
            dbo.ADMISSION_TYPE_SUBJECT.COMBINATION_GROUP = @COMBINATION_GROUP
        ORDER BY 
            dbo.ADMISSION_SUBJECT.SUBJECT_NAME";

        SqlParameter[] sp = new SqlParameter[4];

        sp[0] = new SqlParameter("@COURSE_ID", SqlDbType.Int);
        sp[0].Value = courseId;

        sp[1] = new SqlParameter("@PART", SqlDbType.Int);
        sp[1].Value = semester;

        sp[2] = new SqlParameter("@TYPE_ID", SqlDbType.Int);
        sp[2].Value = typeId;

        sp[3] = new SqlParameter("@COMBINATION_GROUP", SqlDbType.VarChar, 50);
        sp[3].Value = combinationGroup;

        DataTable dt = SqlHelper.ExecuteDataTable(Connection.My_Connection(), CommandType.Text, str_query, sp);
        if(dt.Rows.Count>0)
        {
            return dt;
        }
        return null;
    }


    public DataTable getCombinationSubject(int combinationId)
    {
        string query = @"SELECT 
                        s.SUBJECT_ID,
                        s.SUBJECT_NAME,
                        s.SUBJECT_TYPE,
                        s.SELF_FINANCE
                    FROM ADMISSION_COMBINATION_SUBJECT cs
                    INNER JOIN ADMISSION_SUBJECT s ON cs.SUBJECT_ID = s.SUBJECT_ID
                    WHERE cs.COMBINATION_ID = "+combinationId+"";

        DataTable dt = SqlHelper.ExecuteDataTable(Connection.My_Connection(), CommandType.Text, query);
        if (dt.Rows.Count > 0)
        {
            return dt;
        }
        return null;
    }
    public DataRow getCombinationDetail(string combination)
    {
        DataTable dt= SqlHelper.ExecuteDataTable(Connection.My_Connection(),CommandType.Text, "SELECT COMBINATION_ID,COMBINATION_GROUP,SECTION_ID,COMBINATION_SUBJECTS FROM TBL_COMBINATION WHERE COMBINATION='"+combination+"'");
        if(dt.Rows.Count>0)
        {
            return dt.Rows[0];
        }
        return null;
    }

    public DataTable getSection()
    {
        string str_query = "SELECT [SECTION_ID],[SECTION] FROM [dbo].[TBL_SECTION] order by SECTION_ID";
        DataTable dt = SqlHelper.ExecuteDataTable(Connection.My_Connection(), CommandType.Text, str_query);
        if (dt.Rows.Count > 0)
        {
            return dt;
        }
        return null;
    }

    public DataTable getBatchbySection(int sectionId)
    {
        string str_query = @"SELECT dbo.TBL_BATCH.BATCH_ID, dbo.TBL_BATCH.SECTION_ID, dbo.TBL_SECTION.SECTION, dbo.TBL_BATCH.BATCH
            FROM dbo.TBL_BATCH INNER JOIN  dbo.TBL_SECTION ON dbo.TBL_BATCH.SECTION_ID = dbo.TBL_SECTION.SECTION_ID where dbo.TBL_BATCH.SECTION_ID="+sectionId+" order by BATCH_ID";
        DataTable dt = SqlHelper.ExecuteDataTable(Connection.My_Connection(), CommandType.Text, str_query);
        if (dt.Rows.Count > 0)
        {
            return dt;
        }
        return null;
    }

    public bool IsAbcIdAlreadyAdmitted(string abcId)
    {
        string query = "SELECT 1 FROM ADMISSION WHERE ABC_ID = @AbcId AND FEES_PAID IS NOT NULL";

        using (SqlConnection conn = new SqlConnection(Connection.My_Connection()))
        using (SqlCommand cmd = new SqlCommand(query, conn))
        {
            cmd.Parameters.AddWithValue("@AbcId", abcId);

            conn.Open();
            using (SqlDataReader reader = cmd.ExecuteReader())
            {
                return reader.HasRows; // true if at least one row is returned
            }
        }
    }

    public int getId(string tableName, string key)
    {
        return Convert.ToInt32(SqlHelper.ExecuteScalar(Connection.My_Connection(), CommandType.Text, "SELECT ISNULL(MAX("+key+"), 0) + 1 AS NextId FROM "+tableName));
    }

    public int GenerateSemesterFeesId(int registrationSemesterId)
    {
        int nextId = 1;

        using (SqlConnection con = new SqlConnection(Connection.My_Connection()))
        {
            using (SqlCommand cmd = new SqlCommand(
                @"SELECT ISNULL(MAX(REGISTRATION_SEMESTER_FEES_ID), 0) + 1
              FROM ADMISSION_SEMESTER_FEES
              WHERE REGISTRATION_SEMESTER_ID = @REGISTRATION_SEMESTER_ID", con))
            {
                cmd.Parameters.AddWithValue(
                    "@REGISTRATION_SEMESTER_ID",
                    registrationSemesterId);

                con.Open();
                nextId = Convert.ToInt32(cmd.ExecuteScalar());
            }
        }

        return nextId;
    }


    public void UpdateAdmissionPaymentStatus( SqlConnection conn, SqlTransaction transaction, string registrationId,
    string trackId, int paidAmt, string paymentDateTime)
    {
        string admissionNumber=GenerateAdmissionNumber(Convert.ToInt32(registrationId));

        DateTime transactionDate = DateTime.ParseExact(paymentDateTime, "dd-MM-yyyy", CultureInfo.InvariantCulture);
        // 1. Update ADMISSION table
        string str_update = @"UPDATE ADMISSION 
                          SET FEES_PAID = 'YES', ADMISSION_NUMBER = @ADMISSION_NUMBER,  
                              PAID_AMT = @Amt, 
                              FEES_DATE = @Now 
                          WHERE REGISTRATION_ID = @RegId";

        using (SqlCommand cmd1 = new SqlCommand(str_update, conn, transaction))
        {
            cmd1.Parameters.AddWithValue("@ADMISSION_NUMBER", admissionNumber);
            cmd1.Parameters.AddWithValue("@Amt", paidAmt);
            cmd1.Parameters.AddWithValue("@Now", transactionDate);
            cmd1.Parameters.AddWithValue("@RegId", registrationId);
            cmd1.ExecuteNonQuery();
        }

        // 2. Update ADMISSION_SEMESTER table
        string str_updateSemester = @"UPDATE ADMISSION_SEMESTER 
                                  SET TRANSACTIONID = @TrackId, 
                                      FEES_PAID = 'YES', 
                                      FEES_DATE = @Now, 
                                      PAID_AMT = @Amt 
                                  WHERE REGISTRATION_ID = @RegId";

        using (SqlCommand cmd2 = new SqlCommand(str_updateSemester, conn, transaction))
        {
            cmd2.Parameters.AddWithValue("@TrackId", trackId);
            cmd2.Parameters.AddWithValue("@Now", transactionDate);
            cmd2.Parameters.AddWithValue("@Amt", paidAmt);
            cmd2.Parameters.AddWithValue("@RegId", registrationId);
            cmd2.ExecuteNonQuery();
        }

        // 3. Update ADMISSION_TRANSACTION table
        string str_update_transaction = @"UPDATE ADMISSION_TRANSACTION 
                                      SET TRANSACTION_CHECK = 1, 
                                          TRANSACTION_STATUS = 'SUCCESS', 
                                          TRANSACTION_END = @Now, 
                                          TRANSACTION_IN_PROCESS = 1 
                                      WHERE REGISTRATION_ID = @RegId AND TRANSACTIONID = @TrackId";

        using (SqlCommand cmd3 = new SqlCommand(str_update_transaction, conn, transaction))
        {
            cmd3.Parameters.AddWithValue("@Now", transactionDate);
            cmd3.Parameters.AddWithValue("@RegId", registrationId);
            cmd3.Parameters.AddWithValue("@TrackId", trackId);
            cmd3.ExecuteNonQuery();
        }
    }

    public void SendPaymentReceiptEmail(string registrationId, int semester, int registrationYear)
    {
        using (SqlConnection conn = new SqlConnection(Connection.My_Connection()))
        {
            string query = @"SELECT 
                            A.REGISTRATION_ID, A.REGISTRATION_YEAR, A.STUDENT_NAME, A.FATHERNAME, A.MOTHERNAME, 
                            A.GENDER, A.DOB, A.CATEGORY, C.CourseName, A.COMBINATION, A.COMBINATION_SUBJECTS, 
                            A.E_MAIL, A.MOBILENO, A.ADMISSION_NUMBER,  
                            S.TRANSACTIONID, CONVERT(VARCHAR(10),S.FEES_DATE,105) AS FEES_DATE, S.PAID_AMT
                         FROM 
                            ADMISSION A
                         INNER JOIN 
                            ADMISSION_SEMESTER S ON A.REGISTRATION_ID = S.REGISTRATION_ID 
                            AND A.COURSE_ID = S.COURSE_ID 
                            AND A.SEMESTER = S.SEMESTER
                         INNER JOIN 
                            tbl_Course C ON A.COURSE_ID = C.CourseId
                         WHERE 
                            A.REGISTRATION_ID = @regId
                            AND S.REGISTRATION_YEAR = @regYear
                            AND S.SEMESTER = @semester";

            SqlCommand cmd = new SqlCommand(query, conn);
            cmd.Parameters.AddWithValue("@regId", registrationId);
            cmd.Parameters.AddWithValue("@semester", semester);
            cmd.Parameters.AddWithValue("@regYear", registrationYear);
            conn.Open();

            SqlDataReader reader = cmd.ExecuteReader();

            if (reader.Read())
            {
                string regId = reader["REGISTRATION_ID"].ToString();
                string studentName = reader["STUDENT_NAME"].ToString();
                string fatherName = reader["FATHERNAME"].ToString();
                string motherName = reader["MOTHERNAME"].ToString();
                string gender = reader["GENDER"].ToString();
                string category = reader["CATEGORY"].ToString();
                string courseName = reader["CourseName"].ToString();
                string combination = reader["COMBINATION"].ToString();
                string combinationSubject = reader["COMBINATION_SUBJECTS"].ToString();
                string mobile = reader["MOBILENO"].ToString();
                string email = reader["E_MAIL"].ToString();
                string transactionId = reader["TRANSACTIONID"].ToString();
                string transactionDate = reader["FEES_DATE"].ToString();
                string paidAmt = reader["PAID_AMT"].ToString();
                string admissionNumber = reader["ADMISSION_NUMBER"].ToString();

                string mailBody = "<div style='padding:2px; font-size:14px; font-family:Calibri; font-weight:bold; color:black;'>Download your payment receipt through login admission portal</div><br><br>" +
                    "<table width='100%' border='1' cellpadding='0' cellspacing='0' bordercolor='#000000'>" +
                    "<tr><td colspan='4' align='center' style='font-size:14px; font-family:Calibri; font-weight:bold;'><h4>Govt. V.Y.T. PG. Autonomous College, Durg</h4></td></tr>" +
                    "<tr><td colspan='4' align='center' style='font-size:14px; font-family:Calibri; font-weight:bold;'><h6>Payment Receipt for Online Admission Payment</h6></td></tr>" +
                    "<tr><td colspan='4' align='center' style='font-size:14px; font-family:Calibri; font-weight:bold;'><h6>Admission Number - " + admissionNumber + "</h6></td></tr>" +
                    "<tr>" +
                    "<td><b>Registration No:</b><br />" + regId + "</td>" +
                    "<td><b>Name:</b><br />" + studentName + "</td>" +
                    "<td><b>Father Name:</b><br />" + fatherName + "</td>" +
                    "<td><b>Gender:</b><br />" + gender + "</td>" +
                    "</tr>" +
                    "<tr>" +
                    "<td><b>Category:</b><br />" + category + "</td>" +
                    "<td><b>Course Name:</b><br />" + courseName + "</td>" +
                    "<td><b>Combination:</b><br />" + combination + "</td>" +
                    "<td><b>Combination Subject:</b><br />" + combinationSubject + "</td>" +
                    "</tr>" +
                    "<tr>" +
                    "<td><b>Mobile No.:</b><br />" + mobile + "</td>" +
                    "<td><b>Amount Paid:</b><br />Rs. " + paidAmt + " /-</td>" +
                    "<td><b>Transaction Date:</b><br />" + transactionDate + "</td>" +
                    "<td><b>Transaction ID:</b><br />" + transactionId + "</td>" +
                    "</tr>" +
                    "<tr><td colspan='4' align='center' style='font-size:14px; font-family:Calibri; font-weight:bold;'>" +
                    "<h6>Your payment is successful. Take a print of your receipt for future reference.</h6></td></tr>" +
                    "</table>";

                SendEmail(email, "Online Admission Payment Receipt", mailBody);
            }
        }
    }

    public string GetRegistrationTypeByCourseID(int courseId)
    {
        string courseType = string.Empty;
        string query = "SELECT UPPER(CourseType) FROM tbl_Course WHERE CourseId = @CourseId";

        using (SqlConnection conn = new SqlConnection(Connection.My_Connection()))
        using (SqlCommand cmd = new SqlCommand(query, conn))
        {
            cmd.Parameters.AddWithValue("@CourseId", courseId);
            conn.Open();

            object result = cmd.ExecuteScalar();
            if (result != null && result != DBNull.Value)
            {
                courseType = result.ToString();
            }
        }

        return courseType;
    }

    public string GenerateAdmissionNumber(int registrationId)
    {
        using (SqlConnection conn = new SqlConnection(Connection.My_Connection()))
        {
            conn.Open();

            // Step 1: Get basic details from ADMISSION and TBL_COMBINATION
            string query1 = @"
            SELECT 
                A.REGISTRATION_TYPE, 
                A.REGISTRATION_YEAR, 
                A.COMBINATION, 
                C.COMBINATION_CODE_NUMBER
            FROM ADMISSION A
            INNER JOIN TBL_COMBINATION C 
                ON A.COURSE_ID = C.COURSE_ID AND A.COMBINATION = C.COMBINATION
            WHERE A.REGISTRATION_ID = @regId";

            SqlCommand cmd1 = new SqlCommand(query1, conn);
            cmd1.Parameters.AddWithValue("@regId", registrationId);

            string regType = "";
            int regYear = 0;
            string combination = "";
            string codeNumber = "";

            using (SqlDataReader reader1 = cmd1.ExecuteReader())
            {
                if (reader1.Read())
                {
                    regType = reader1["REGISTRATION_TYPE"].ToString();
                    regYear = Convert.ToInt32(reader1["REGISTRATION_YEAR"]);
                    combination = reader1["COMBINATION"].ToString();
                    codeNumber = reader1["COMBINATION_CODE_NUMBER"].ToString();
                }
                else
                {
                    return "Invalid REGISTRATION_ID";
                }
            }

            // Step 2: Get next admission number
            string query2 = @"
            SELECT COUNT(REGISTRATION_ID) AS NEXT_ADMISSION_NUMBER
            FROM ADMISSION 
            WHERE COMBINATION = @combination 
              AND REGISTRATION_YEAR = @regYear 
              AND FEES_PAID = 'YES'";

            SqlCommand cmd2 = new SqlCommand(query2, conn);
            cmd2.Parameters.AddWithValue("@combination", combination);
            cmd2.Parameters.AddWithValue("@regYear", regYear);

            int nextNumber = Convert.ToInt32(cmd2.ExecuteScalar()) + 1; // +1 for next number

            // Step 3: Format and return admission number
            string admissionNumber = regType.ToUpper() + regYear.ToString().Substring(2) + codeNumber + nextNumber.ToString("D3");
            return admissionNumber;
        }
    }


}