using System;
using System.Data;
using System.Data.SqlClient;
using System.Configuration;
using System.Web.Services;
using System.Web.UI;
using System.Globalization;
using System.Linq; // <-- यह लाइन जोड़ें
public partial class PrintTc : Page
{
    private static string connStr = ConfigurationManager.AppSettings["connect"];

    protected void Page_Load(object sender, EventArgs e)
    {
        if (!IsPostBack)
        {
            BindTcData();
        }
    }

    private void BindTcData()
    {
        string regId = Request.QueryString["ids"]
                    ?? Request.QueryString["RegistrationId"]
                    ?? Request.QueryString["id"];

        if (!string.IsNullOrEmpty(regId))
        {
            string[] rawIds = regId.Split(',');
            System.Collections.Generic.List<string> validIds = new System.Collections.Generic.List<string>();

            foreach (string id in rawIds)
            {
                string cleanId = id.Trim();
                int dummy;
                if (int.TryParse(cleanId, out dummy))
                {
                    validIds.Add(cleanId);
                }
            }

            string cleanRegIds = string.Join(",", validIds.ToArray());

            if (string.IsNullOrEmpty(cleanRegIds)) return;

            using (SqlConnection con = new SqlConnection(connStr))
            {
                con.Open();

                // 1. डेटाबेस से वर्तमान में मौजूद सबसे बड़ा TC_CC_ID निकालें
                int maxTcId = 0;
                using (SqlCommand cmdMax = new SqlCommand("SELECT ISNULL(MAX(TC_CC_ID), 0) FROM dbo.Student_TC_CC_Details", con))
                {
                    object result = cmdMax.ExecuteScalar();
                    if (result != null && result != DBNull.Value)
                    {
                        maxTcId = Convert.ToInt32(result);
                    }
                }

                // 2. स्टूडेंट्स का डेटा फेच करने की SQL Query
                string query = string.Format(@"SELECT 
    ISNULL(TC.TC_CC_ID, 0) AS AUTO_SERIAL_NO,
    R.REGISTRATION_ID, 
    R.COURSE AS COURSE_ID, 
    C.CourseName + ' ' + 
        CASE R.PART 
            WHEN 1 THEN '1st Sem' 
            WHEN 2 THEN '2nd Sem' 
            WHEN 3 THEN '3rd Sem' 
            WHEN 4 THEN '4th Sem' 
            WHEN 5 THEN '5th Sem' 
            WHEN 6 THEN '6th Sem' 
            WHEN 7 THEN '7th Sem' 
            WHEN 8 THEN '8th Sem' 
            ELSE CAST(R.PART AS VARCHAR(5)) + 'th Sem' 
        END AS CourseName, 
    R.PART AS SEMESTER, 
    R.STUDENT_NAME, 
    R.FATHERNAME, 
    CONVERT(VARCHAR(10), R.DOB, 105) AS DOB, 
    R.REGISTRATION_YEAR, 
    CONVERT(VARCHAR(10), R.REGISTRATION_DATE, 105) AS REGISTRATION_DATE, 
    CAST(R.REGISTRATION_YEAR AS VARCHAR(4)) + '-' + RIGHT(CAST(R.REGISTRATION_YEAR + 1 AS VARCHAR(4)), 2) AS SESSION, 
    
    ISNULL(TC.TC_ENROLLMENT_NO, '') AS TC_ENROLLMENT_NO, 
    ISNULL(TC.TC_CASTE, '') AS TC_CASTE, 
    ISNULL(CONVERT(VARCHAR(10), TC.TC_JOIN_DATE, 105), CONVERT(VARCHAR(10), R.REGISTRATION_DATE, 105)) AS TC_JOIN_DATE, 
    ISNULL(CONVERT(VARCHAR(10), TC.TC_LEAVE_DATE, 105), '') AS TC_LEAVE_DATE, 
    ISNULL(CONVERT(VARCHAR(10), TC.TC_RELIEVING_DATE, 105), '') AS TC_RELIEVING_DATE, 
    ISNULL(TC.TC_EXAM_RESULT, '') AS TC_EXAM_RESULT, 
    ISNULL(CONVERT(VARCHAR(10), TC.TC_DUES_PAID_DATE, 105), '') AS TC_DUES_PAID_DATE, 
    
    ISNULL(TC.CC_CASTE, '') AS CC_CASTE, 
    ISNULL(CONVERT(VARCHAR(10), TC.CC_JOIN_DATE, 105), CONVERT(VARCHAR(10), R.REGISTRATION_DATE, 105)) AS CC_JOIN_DATE, 
    ISNULL(CONVERT(VARCHAR(10), TC.CC_LEAVE_DATE, 105), '') AS TC_LEAVE_DATE_CC, 
    ISNULL(TC.CC_DIVISION_RESULT, '') AS CC_DIVISION_RESULT,
    ISNULL(TC.TC_ATTENDANCE_PRESENT, '') AS TC_ATTENDANCE_PRESENT,
    ISNULL(TC.TC_ATTENDANCE_TOTAL, '') AS TC_ATTENDANCE_TOTAL,
    ISNULL(TC.TC_LEAVING_REASON, '') AS TC_LEAVING_REASON,
    ISNULL(TC.TC_FAILED_SUBJECT, '') AS TC_FAILED_SUBJECT,
    ISNULL(TC.TC_CONDUCT, 'उत्तम / अच्छा') AS TC_CONDUCT,
    ISNULL(CONVERT(VARCHAR(10), TC.CC_ISSUE_DATE, 105), CONVERT(VARCHAR(10), GETDATE(), 105)) AS CC_ISSUE_DATE,
    CASE WHEN TC.REGISTRATION_ID IS NOT NULL THEN 'true' ELSE 'false' END AS IS_SAVED

FROM dbo.TBL_REGISTRATION AS R 
INNER JOIN dbo.tbl_Course AS C ON R.COURSE = C.CourseId 
LEFT JOIN dbo.Student_TC_CC_Details AS TC ON R.REGISTRATION_ID = TC.REGISTRATION_ID
WHERE R.REGISTRATION_STATUS = 'C' AND R.REGISTRATION_ID IN ({0})", cleanRegIds);

                using (SqlCommand cmd = new SqlCommand(query, con))
                {
                    SqlDataAdapter da = new SqlDataAdapter(cmd);
                    DataTable dt = new DataTable();
                    da.Fill(dt);

                    if (dt.Rows.Count > 0)
                    {
                        // 3. Unsaved छात्रों के लिए सीरियल नंबर सीक्वेंशियली (2, 3, 4, 5...) बढ़ाएं
                        int nextAutoIncrement = maxTcId;

                        foreach (DataRow row in dt.Rows)
                        {
                            int currentSerial = Convert.ToInt32(row["AUTO_SERIAL_NO"]);

                            // अगर TC_CC_ID 0 है (यानी नया/Unsaved छात्र है)
                            if (currentSerial == 0)
                            {
                                nextAutoIncrement++;
                                row["AUTO_SERIAL_NO"] = nextAutoIncrement;
                            }
                        }

                        rptTc.DataSource = dt;
                        rptTc.DataBind();
                    }
                    else
                    {
                        Response.Write("<h3 style='color:red; text-align:center; margin-top:20px;'>Record Not Found for REGISTRATION_ID: " + regId + "</h3>");
                    }
                }
            }
        }
    }

    public class TcCcDto
    {
        public string regId { get; set; }
        public string tcEnrollmentNo { get; set; }
        public string tcCaste { get; set; }
        public string tcJoinDate { get; set; }
        public string tcLeaveDate { get; set; }
        public string tcRelievingDate { get; set; }
        public string tcExamResult { get; set; }
        public string tcDuesPaidDate { get; set; }
        public string ccCaste { get; set; }
        public string ccJoinDate { get; set; }
        public string ccLeaveDate { get; set; }
        public string ccDivisionResult { get; set; }
        public string ccIssueDate { get; set; }

        // 🔴 नए जोड़े गए Fields
        public string tcAttendancePresent { get; set; }
        public string tcAttendanceTotal { get; set; }
        public string tcLeavingReason { get; set; }
        public string tcFailedSubject { get; set; }
        public string tcConduct { get; set; }
    }

    private static object GetDbDateValue(string dateStr)
    {
        if (string.IsNullOrWhiteSpace(dateStr))
            return DBNull.Value;

        DateTime parsedDate;
        string[] formats = {
            "dd/MM/yyyy", "d/M/yyyy", "dd-MM-yyyy", "d-M-yyyy",
            "yyyy-MM-dd", "yyyy/MM/dd", "dd.MM.yyyy"
        };

        if (DateTime.TryParseExact(dateStr.Trim(), formats, CultureInfo.InvariantCulture, DateTimeStyles.None, out parsedDate))
        {
            if (parsedDate.Year >= 1900 && parsedDate.Year <= 2099)
            {
                return parsedDate;
            }
        }

        return DBNull.Value;
    }

    [WebMethod]
    public static string SaveTcDetails(TcCcDto dto)
    {
        try
        {
            if (dto == null || string.IsNullOrWhiteSpace(dto.regId))
            {
                return "Invalid Registration ID";
            }

            using (SqlConnection con = new SqlConnection(connStr))
            {
                con.Open();

                string checkQuery = "SELECT TC_CC_ID FROM dbo.Student_TC_CC_Details WHERE REGISTRATION_ID = @RegId";
                int nextTcCcId = 0;

                using (SqlCommand checkCmd = new SqlCommand(checkQuery, con))
                {
                    checkCmd.Parameters.AddWithValue("@RegId", dto.regId.Trim());
                    object result = checkCmd.ExecuteScalar();

                    if (result != null && result != DBNull.Value)
                    {
                        nextTcCcId = Convert.ToInt32(result);
                    }
                    else
                    {
                        string maxQuery = "SELECT ISNULL(MAX(TC_CC_ID), 0) + 1 FROM dbo.Student_TC_CC_Details";
                        using (SqlCommand maxCmd = new SqlCommand(maxQuery, con))
                        {
                            nextTcCcId = Convert.ToInt32(maxCmd.ExecuteScalar());
                        }
                    }
                }

                string query = @"
                MERGE INTO dbo.Student_TC_CC_Details AS target
                USING (SELECT @REGISTRATION_ID AS REGISTRATION_ID) AS source
                ON (target.REGISTRATION_ID = source.REGISTRATION_ID)
                WHEN MATCHED THEN
                    UPDATE SET 
                        TC_ENROLLMENT_NO        = @TC_ENROLLMENT_NO,
                        TC_CASTE                = @TC_CASTE,
                        TC_JOIN_DATE            = @TC_JOIN_DATE,
                        TC_LEAVE_DATE           = @TC_LEAVE_DATE,
                        TC_RELIEVING_DATE       = @TC_RELIEVING_DATE,
                        TC_EXAM_RESULT          = @TC_EXAM_RESULT,
                        TC_DUES_PAID_DATE       = @TC_DUES_PAID_DATE,
                        CC_SERIAL_NO            = @CC_SERIAL_NO,
                        CC_CASTE                = @CC_CASTE,
                        CC_JOIN_DATE            = @CC_JOIN_DATE,
                        CC_LEAVE_DATE           = @CC_LEAVE_DATE,
                        CC_DIVISION_RESULT      = @CC_DIVISION_RESULT,
                        CC_ISSUE_DATE           = ISNULL(@CC_ISSUE_DATE, GETDATE()),
                        TC_ATTENDANCE_PRESENT   = @TC_ATTENDANCE_PRESENT,
                        TC_ATTENDANCE_TOTAL     = @TC_ATTENDANCE_TOTAL,
                        TC_LEAVING_REASON       = @TC_LEAVING_REASON,
                        TC_FAILED_SUBJECT       = @TC_FAILED_SUBJECT,
                        TC_CONDUCT              = @TC_CONDUCT,
                        UPDATED_AT              = GETDATE()
                WHEN NOT MATCHED THEN
                    INSERT (
                        TC_CC_ID, REGISTRATION_ID, TC_ENROLLMENT_NO, TC_CASTE, TC_JOIN_DATE, TC_LEAVE_DATE, 
                        TC_RELIEVING_DATE, TC_EXAM_RESULT, TC_DUES_PAID_DATE, 
                        CC_SERIAL_NO, CC_CASTE, CC_JOIN_DATE, CC_LEAVE_DATE, CC_DIVISION_RESULT, 
                        CC_ISSUE_DATE, TC_ATTENDANCE_PRESENT, TC_ATTENDANCE_TOTAL, TC_LEAVING_REASON,
                        TC_FAILED_SUBJECT, TC_CONDUCT, CREATED_AT, UPDATED_AT
                    )
                    VALUES (
                        @TC_CC_ID, @REGISTRATION_ID, @TC_ENROLLMENT_NO, @TC_CASTE, @TC_JOIN_DATE, @TC_LEAVE_DATE, 
                        @TC_RELIEVING_DATE, @TC_EXAM_RESULT, @TC_DUES_PAID_DATE, 
                        @CC_SERIAL_NO, @CC_CASTE, @CC_JOIN_DATE, @CC_LEAVE_DATE, @CC_DIVISION_RESULT, 
                        ISNULL(@CC_ISSUE_DATE, GETDATE()), @TC_ATTENDANCE_PRESENT, @TC_ATTENDANCE_TOTAL, 
                        @TC_LEAVING_REASON, @TC_FAILED_SUBJECT, @TC_CONDUCT, GETDATE(), GETDATE()
                    );";

                using (SqlCommand cmd = new SqlCommand(query, con))
                {
                    cmd.Parameters.AddWithValue("@TC_CC_ID", nextTcCcId);
                    cmd.Parameters.AddWithValue("@CC_SERIAL_NO", nextTcCcId.ToString());
                    cmd.Parameters.AddWithValue("@REGISTRATION_ID", dto.regId.Trim());

                    cmd.Parameters.AddWithValue("@TC_ENROLLMENT_NO", string.IsNullOrWhiteSpace(dto.tcEnrollmentNo) ? (object)DBNull.Value : dto.tcEnrollmentNo.Trim());
                    cmd.Parameters.AddWithValue("@TC_CASTE", string.IsNullOrWhiteSpace(dto.tcCaste) ? (object)DBNull.Value : dto.tcCaste.Trim());
                    cmd.Parameters.AddWithValue("@TC_EXAM_RESULT", string.IsNullOrWhiteSpace(dto.tcExamResult) ? (object)DBNull.Value : dto.tcExamResult.Trim());
                    cmd.Parameters.AddWithValue("@CC_CASTE", string.IsNullOrWhiteSpace(dto.ccCaste) ? (object)DBNull.Value : dto.ccCaste.Trim());
                    cmd.Parameters.AddWithValue("@CC_DIVISION_RESULT", string.IsNullOrWhiteSpace(dto.ccDivisionResult) ? (object)DBNull.Value : dto.ccDivisionResult.Trim());

                    cmd.Parameters.AddWithValue("@TC_JOIN_DATE", GetDbDateValue(dto.tcJoinDate));
                    cmd.Parameters.AddWithValue("@TC_LEAVE_DATE", GetDbDateValue(dto.tcLeaveDate));
                    cmd.Parameters.AddWithValue("@TC_RELIEVING_DATE", GetDbDateValue(dto.tcRelievingDate));
                    cmd.Parameters.AddWithValue("@TC_DUES_PAID_DATE", GetDbDateValue(dto.tcDuesPaidDate));

                    cmd.Parameters.AddWithValue("@CC_JOIN_DATE", GetDbDateValue(dto.ccJoinDate));
                    cmd.Parameters.AddWithValue("@CC_LEAVE_DATE", GetDbDateValue(dto.ccLeaveDate));
                    cmd.Parameters.AddWithValue("@CC_ISSUE_DATE", GetDbDateValue(dto.ccIssueDate));

                    // 🔴 न्यू पैरामीटर्स (New Parameters)
                    cmd.Parameters.AddWithValue("@TC_ATTENDANCE_PRESENT", string.IsNullOrWhiteSpace(dto.tcAttendancePresent) ? (object)DBNull.Value : dto.tcAttendancePresent.Trim());
                    cmd.Parameters.AddWithValue("@TC_ATTENDANCE_TOTAL", string.IsNullOrWhiteSpace(dto.tcAttendanceTotal) ? (object)DBNull.Value : dto.tcAttendanceTotal.Trim());
                    cmd.Parameters.AddWithValue("@TC_LEAVING_REASON", string.IsNullOrWhiteSpace(dto.tcLeavingReason) ? (object)DBNull.Value : dto.tcLeavingReason.Trim());
                    cmd.Parameters.AddWithValue("@TC_FAILED_SUBJECT", string.IsNullOrWhiteSpace(dto.tcFailedSubject) ? (object)DBNull.Value : dto.tcFailedSubject.Trim());
                    cmd.Parameters.AddWithValue("@TC_CONDUCT", string.IsNullOrWhiteSpace(dto.tcConduct) ? (object)DBNull.Value : dto.tcConduct.Trim());

                    cmd.ExecuteNonQuery();
                }
            }

            return "SUCCESS";
        }
        catch (Exception ex)
        {
            return "Error: " + ex.Message;
        }
    }
}