using System;
using System.Data;
using System.IO;
using System.Linq;
using System.Security.Cryptography;
using System.Text;
using System.Web.UI.WebControls;

/// <summary>
/// Summary description for UIHelper
/// </summary>
public class UIHelper
{
    static string[] MONTHS = { "JAN", "FEB", "MAR", "APR", "MAY", "JUNE", "JULY", "AUG", "SEPT", "OCT", "NOV", "DEC" };

    static string[] BLOOD_GROUPS = { "Select", "Not Known", "A+", "B+", "A-", "B-", "AB+", "AB-", "O+", "O-", };
    static string[] STATES = { "Chhattisgarh", "Andhra Pradesh", "Madhya Pradesh", "Telangana" };

    //static string[] GENDER = { "MALE (पुरुष)", "FEMALE (महिला)","तृतीय लिंग (Third Gender)" };
    static string[] GENDER = { "MALE","FEMALE" };
    static string[] RELIGION = { "Select", "Hindu", "Muslim", "Sikh", "Christn.", "Boudh", "Parsi", "Jain" };
    static string[] CATEGORY = { "Select", "GENERAL", "SC", "ST", "OBC"};
    static string[] YESNO = { "NO", "YES" };
    static string[] MARITALSTATUS = { "UNMARRIED", "MARRIED" };
    static string[] RURALURBAN = { "Rural (ग्रामीण)", "Urban (शहरी)" };
    static string[] QUALIFICATION = { "5th", "8th", "10th", "12th", "ITI", "Diploma", "Graduate", "Post Graduate", "Ph.D", "None" };
    static string[] OCCUPATION = { "Goverment Job", "Private Job", "Farmer", "Labour", "Self Employee", "Business", "House Wife", "None" };
    static string[] EXAM_PG_STATUS = { "PRIVATE", "EX STUDENT", "SUPPLEMENTARY" };
    static string[] EXAM_UG_STATUS = { "REGULAR", "PRIVATE", "EX STUDENT", "SUPPLEMENTARY" };
    static string[] EXAM_CLASS_TYPE = { "UG", "PG"};
    static string[] MINORITY = { "No", "Bauddha", "Jain", "Muslim", "Sikh" };
    static string[] BOARD = { "CG Board", "CG Open Board", "CBSE Board", "Other Board" };
    static string[] UNIVERSITY = { "Pt. Ravishankar Shukla University, Raipur", "Atal Bihari Vajpayee University, Bilaspur", "Shaheed Mahendra Karma University, Bastar", "Hemchand Yadav University, Durg", "Shaheed Nandakumar Patel University, Raigarh", "Sant Gahira Guru University, Sarguja", "Other University" };



    private static Random random = new Random();
    public static string RandomString(int length)
    {
        const string chars = "ABCDEFGHIJKLMNOPQRSTUVWXYZ0123456789";
        return new string(Enumerable.Repeat(chars, length)
          .Select(s => s[random.Next(s.Length)]).ToArray());
    }

    public UIHelper()
    {
        //
        // TODO: Add constructor logic here
        //

    }

    public string encrypt(string encryptString)
    {
        try
        {
            string EncryptionKey = "ravisolutions89";
            byte[] clearBytes = Encoding.Unicode.GetBytes(encryptString);
            using (Aes encryptor = Aes.Create())
            {
                Rfc2898DeriveBytes pdb = new Rfc2898DeriveBytes(EncryptionKey, new byte[] {  
            0x49, 0x76, 0x61, 0x6e, 0x20, 0x4d, 0x65, 0x64, 0x76, 0x65, 0x64, 0x65, 0x76  
        });
                encryptor.Key = pdb.GetBytes(32);
                encryptor.IV = pdb.GetBytes(16);
                using (MemoryStream ms = new MemoryStream())
                {
                    using (CryptoStream cs = new CryptoStream(ms, encryptor.CreateEncryptor(), CryptoStreamMode.Write))
                    {
                        cs.Write(clearBytes, 0, clearBytes.Length);
                        cs.Close();
                    }
                    encryptString = Convert.ToBase64String(ms.ToArray());
                }
            }
            return encryptString;
        }
        catch (Exception ee)
        {
            return ("");
        }
    }

    public string Decrypt(string cipherText)
    {
        try
        {
            string EncryptionKey = "ravisolutions89";
            cipherText = cipherText.Replace(" ", "+");
            byte[] cipherBytes = Convert.FromBase64String(cipherText);
            using (Aes encryptor = Aes.Create())
            {
                Rfc2898DeriveBytes pdb = new Rfc2898DeriveBytes(EncryptionKey, new byte[] {  
            0x49, 0x76, 0x61, 0x6e, 0x20, 0x4d, 0x65, 0x64, 0x76, 0x65, 0x64, 0x65, 0x76  
        });
                encryptor.Key = pdb.GetBytes(32);
                encryptor.IV = pdb.GetBytes(16);
                using (MemoryStream ms = new MemoryStream())
                {
                    using (CryptoStream cs = new CryptoStream(ms, encryptor.CreateDecryptor(), CryptoStreamMode.Write))
                    {
                        cs.Write(cipherBytes, 0, cipherBytes.Length);
                        cs.Close();
                    }
                    cipherText = Encoding.Unicode.GetString(ms.ToArray());
                }
            }
            return cipherText;
        }
        catch (Exception ee)
        {
            return ("");
        }
    }

    public void setDate(DropDownList day, DropDownList month, DropDownList year)
    {
        /** Set Day */
        for (int i = 1; i <= 31; i++)
        {
            day.Items.Add(new ListItem("" + i, "" + i));
        }

        /** Set Month */
        for (int i = 0; i < UIHelper.MONTHS.Length; i++)
        {
            month.Items.Add(new ListItem(UIHelper.MONTHS[i], "" + (i + 1)));
        }

        /** Set Year */
        for (int i = 1930; i <= DateTime.Now.Year; i++)
        {
            year.Items.Add(new ListItem("" + i, "" + i));
        }
    }
  public void setPrivateAdmissionAllClass(DropDownList admissionclass)
    {
        DataTable dt_coursetype = SqlHelper.ExecuteDataTable(Connection.My_Connection(), CommandType.Text, "select distinct(COURSE_NAME) as COURSE_NAME,COURSE_ID from TBL_EXAM_FEES order by COURSE_NAME");
        admissionclass.Items.Clear();
        for (int i = 0; i < dt_coursetype.Rows.Count; i++)
        {
            admissionclass.Items.Add(new ListItem(dt_coursetype.Rows[i]["COURSE_NAME"].ToString(), dt_coursetype.Rows[i]["COURSE_ID"].ToString()));
        }
        admissionclass.Items.Insert(0, new ListItem("Select", "0"));
    }
    public void setCategory(DropDownList category)
    {
        /** Set Relationship */
        for (int i = 0; i < UIHelper.CATEGORY.Length; i++)
        {
            category.Items.Add(new ListItem(UIHelper.CATEGORY[i], UIHelper.CATEGORY[i]));
        }
    }

    public void setPassingYear(DropDownList year)
    {
        /** Set Relationship */
        for (int i = DateTime.Now.Year; i >=2000;  i--)
        {
            year.Items.Add(new ListItem("" + i, "" + i));
        }
    }

    public void setAge(DropDownList age)
    {
        /** Set Relationship */
        for (int i = 15; i <= 40; i++)
        {
            age.Items.Add(new ListItem("" + i, "" + i));
        }

        age.Items.Insert(0, new ListItem("Select", "0"));
    }

    public void setMonth(DropDownList months)
    {
        /** Set Relationship */
        for (int i = 1; i <= 11; i++)
        {
            months.Items.Add(new ListItem("" + i, "" + i));
        }

        months.Items.Insert(0, new ListItem("Select", "0"));
    }

    public void setDays(DropDownList dayss)
    {
        /** Set Relationship */
        for (int i = 1; i <= 30; i++)
        {
            dayss.Items.Add(new ListItem("" + i, "" + i));
        }

        dayss.Items.Insert(0, new ListItem("Select", "0"));
    }

    public void GetDistrict(DropDownList district)
    {
        DataTable dt_dist = SqlHelper.ExecuteDataTable(Connection.My_Connection(), CommandType.Text, "SELECT [DIST_ID] ,[DIST_NAME] FROM [dbo].[TBL_DISTRICT]");
        district.DataSource = dt_dist;
        district.DataTextField = "DIST_NAME";
        district.DataValueField = "DIST_ID";
        district.DataBind();
    }

    public void setReligion(DropDownList religion)
    {
        /** Set Relationship */
        for (int i = 0; i < UIHelper.RELIGION.Length; i++)
        {
            religion.Items.Add(new ListItem(UIHelper.RELIGION[i], UIHelper.RELIGION[i]));
        }
    }

    public void setBoard(DropDownList ddl)
    {
        /** Set Relationship */
        ddl.Items.Clear();
        for (int i = 0; i < UIHelper.BOARD.Length; i++)
        {
            ddl.Items.Add(new ListItem(UIHelper.BOARD[i], UIHelper.BOARD[i]));
        }
    }

    public void setUniversity(DropDownList ddl)
    {
        /** Set Relationship */
        ddl.Items.Clear();
        for (int i = 0; i < UIHelper.UNIVERSITY.Length; i++)
        {
            ddl.Items.Add(new ListItem(UIHelper.UNIVERSITY[i], UIHelper.UNIVERSITY[i]));
        }
    }
    public void setMinority(DropDownList ddl)
    {
        /** Set Relationship */
        ddl.Items.Clear();
        for (int i = 0; i < UIHelper.MINORITY.Length; i++)
        {
            ddl.Items.Add(new ListItem(UIHelper.MINORITY[i], UIHelper.MINORITY[i]));
        }
    }

    public void setBloodGroup(DropDownList bloodGroup)
    {
        /** Set Blood Group */
        for (int i = 0; i < UIHelper.BLOOD_GROUPS.Length; i++)
        {
            bloodGroup.Items.Add(new ListItem(UIHelper.BLOOD_GROUPS[i], UIHelper.BLOOD_GROUPS[i]));
        }
    }

    public void setMaritalStatus(DropDownList marital)
    {
        /** Set Blood Group */
        for (int i = 0; i < UIHelper.MARITALSTATUS.Length; i++)
        {
            marital.Items.Add(new ListItem(UIHelper.MARITALSTATUS[i], UIHelper.MARITALSTATUS[i]));
        }
    }

    public void setBankName(DropDownList bankname)
    {
        //Get Data From Database           
        DataTable dt_bank = SqlHelper.ExecuteDataTable(Connection.My_Connection(), CommandType.Text, "SELECT BANK_ID,BANK_NAME FROM [dbo].TBL_BANK ");
        bankname.DataSource = dt_bank;
        bankname.DataTextField = "BANK_NAME";
        bankname.DataValueField = "BANK_NAME";
        bankname.DataBind();
        bankname.Items.Insert(0, new ListItem("Select", "0"));
    }

    public void setRuralUrban(DropDownList ruralurban)
    {
        /** Set Blood Group */
        for (int i = 0; i < UIHelper.RURALURBAN.Length; i++)
        {
            ruralurban.Items.Add(new ListItem(UIHelper.RURALURBAN[i], UIHelper.RURALURBAN[i]));
        }
    }

    public void setExamClassType(DropDownList examtype)
    {
        /** Set Blood Group */
        for (int i = 0; i < UIHelper.EXAM_CLASS_TYPE.Length; i++)
        {
            examtype.Items.Add(new ListItem(UIHelper.EXAM_CLASS_TYPE[i], UIHelper.EXAM_CLASS_TYPE[i]));
        }
    }

    public void setExamStatus(DropDownList status,string type)
    {
        status.Items.Clear();
        if (type=="UG")
        {
            for (int i = 0; i < UIHelper.EXAM_UG_STATUS.Length; i++)
            {
                status.Items.Add(new ListItem(UIHelper.EXAM_UG_STATUS[i], UIHelper.EXAM_UG_STATUS[i]));
            }
        }
        else
        {
            for (int i = 0; i < UIHelper.EXAM_PG_STATUS.Length; i++)
            {
                status.Items.Add(new ListItem(UIHelper.EXAM_PG_STATUS[i], UIHelper.EXAM_PG_STATUS[i]));
            }
        }
        
    }
  public void setPrivateExamAdmissionAllClass(DropDownList admissionclass)
    {
        DataTable dt_coursetype = SqlHelper.ExecuteDataTable(Connection.My_Connection(), CommandType.Text, "select distinct(COURSE_NAME) as COURSE_NAME,EXAM_COURSE_ID from TBL_EXAM_FEES order by COURSE_NAME");
        admissionclass.Items.Clear();
        for (int i = 0; i < dt_coursetype.Rows.Count; i++)
        {
            admissionclass.Items.Add(new ListItem(dt_coursetype.Rows[i]["COURSE_NAME"].ToString(), dt_coursetype.Rows[i]["EXAM_COURSE_ID"].ToString()));
        }
        admissionclass.Items.Insert(0, new ListItem("All", "0"));
    }
    public void setAdmissionAllClass(DropDownList admissionclass)
    {
        DataTable dt_coursetype = SqlHelper.ExecuteDataTable(Connection.My_Connection(), CommandType.Text, "select CourseId,CourseName from tbl_Course order by CourseId");
        admissionclass.Items.Clear();
        for (int i = 0; i < dt_coursetype.Rows.Count; i++)
        {
            admissionclass.Items.Add(new ListItem(dt_coursetype.Rows[i]["CourseName"].ToString(), dt_coursetype.Rows[i]["CourseId"].ToString()));
        }
    }

    public void setYear(DropDownList ddl)
    {
        string str_query = "SELECT [YEAR_ID],[YEAR_VALUE],[YEAR_ENABLE] FROM [dbo].[TBL_YEAR] order by YEAR_ENABLE DESC";

        DataTable dt_data = SqlHelper.ExecuteDataTable(Connection.My_Connection(), CommandType.Text, str_query);
        ddl.Items.Clear();
        for (int i = 0; i < dt_data.Rows.Count; i++)
        {
            ddl.Items.Add(new ListItem(dt_data.Rows[i]["YEAR_VALUE"].ToString(), dt_data.Rows[i]["YEAR_VALUE"].ToString()));
        }
    }

    public void setAdmissionAllClasssemester(DropDownList admissionclass)
    {
        DataTable dt_coursetype = SqlHelper.ExecuteDataTable(Connection.My_Connection(), CommandType.Text, "select CourseId,CourseName from tbl_Course order by CourseId");
        admissionclass.Items.Clear();
        for (int i = 0; i < dt_coursetype.Rows.Count; i++)
        {
            admissionclass.Items.Add(new ListItem(dt_coursetype.Rows[i]["CourseName"].ToString(), dt_coursetype.Rows[i]["CourseId"].ToString()));
        }
        admissionclass.Items.Insert(0, new ListItem("All", "0"));
    }

    public void setExamAllClass(DropDownList examclass, string CourseType)
    {
        DataTable dt_coursetype = SqlHelper.ExecuteDataTable(Connection.My_Connection(), CommandType.Text, "select distinct(COURSE_NAME) as COURSE_NAME from TBL_ADMISSION_FEES where COURSE_TYPE='" + CourseType + "' order by COURSE_NAME");
        examclass.Items.Clear();
        for (int i = 0; i < dt_coursetype.Rows.Count; i++)
        {
            examclass.Items.Add(new ListItem(dt_coursetype.Rows[i]["COURSE_NAME"].ToString(), dt_coursetype.Rows[i]["COURSE_NAME"].ToString()));
        }
        examclass.Items.Insert(0, new ListItem("Select", "0"));
    }

    public void setExamAllClass(DropDownList examclass)
    {
        DataTable dt_coursetype = SqlHelper.ExecuteDataTable(Connection.My_Connection(), CommandType.Text, "select CourseId,CourseName from TBL_EXAM_COURSE order by CourseId");
        examclass.Items.Clear();
        for (int i = 0; i < dt_coursetype.Rows.Count; i++)
        {
            examclass.Items.Add(new ListItem(dt_coursetype.Rows[i]["CourseName"].ToString(), dt_coursetype.Rows[i]["CourseId"].ToString()));
        }
        examclass.Items.Insert(0, new ListItem("Select", "0"));
    }

    public void setAdmissionClass(DropDownList admissionclass, string CourseType)
    {
        DataTable dt_coursetype = SqlHelper.ExecuteDataTable(Connection.My_Connection(), CommandType.Text, "select CourseId,CourseName from tbl_Course where CourseType='" + CourseType + "'");
        admissionclass.Items.Clear();
        for (int i = 0; i < dt_coursetype.Rows.Count; i++)
        {
            admissionclass.Items.Add(new ListItem(dt_coursetype.Rows[i]["CourseName"].ToString(), dt_coursetype.Rows[i]["CourseId"].ToString()));
        }
        admissionclass.Items.Insert(0, new ListItem("Select", "0"));
    }

public void setPrivateEnabledClass(DropDownList admissionclass, string CourseType)
    {
        DataTable dt_coursetype = SqlHelper.ExecuteDataTable(Connection.My_Connection(), CommandType.Text, "select distinct(COURSE_NAME) as COURSE_NAME from TBL_EXAM_FEES where ENABLE='Yes' and COURSE_TYPE='" + CourseType + "' order by COURSE_NAME");
        admissionclass.Items.Clear();
        for (int i = 0; i < dt_coursetype.Rows.Count; i++)
        {
            admissionclass.Items.Add(new ListItem(dt_coursetype.Rows[i]["COURSE_NAME"].ToString(), dt_coursetype.Rows[i]["COURSE_NAME"].ToString()));
        }
        admissionclass.Items.Insert(0, new ListItem("Select", "0"));
    }

    public void SetAnnualExamsClass(DropDownList admissionclass, string CourseType)
    {
        DataTable dt_coursetype = SqlHelper.ExecuteDataTable(Connection.My_Connection(), CommandType.Text, "select distinct(COURSE_NAME) as COURSE_NAME from TBL_ANUAL_EXAM_FEES where ENABLE='Yes' and COURSE_TYPE='" + CourseType + "' order by COURSE_NAME");
        admissionclass.Items.Clear();
        for (int i = 0; i < dt_coursetype.Rows.Count; i++)
        {
            admissionclass.Items.Add(new ListItem(dt_coursetype.Rows[i]["COURSE_NAME"].ToString(), dt_coursetype.Rows[i]["COURSE_NAME"].ToString()));
        }
        admissionclass.Items.Insert(0, new ListItem("Select", "0"));
    }
     
    public int GetCourseIdFromExamFeesByExamName(string course)
    {
        string str_query = @"SELECT DISTINCT(COURSE_ID) FROM TBL_EXAM_FEES WHERE COURSE_NAME='" + course + "'";
        return Convert.ToInt32(SqlHelper.ExecuteScalar(Connection.My_Connection(), CommandType.Text, str_query));

    }

    public void setEnabledExamClass(DropDownList admissionclass, string CourseType)
    {
        DataTable dt_coursetype = SqlHelper.ExecuteDataTable(Connection.My_Connection(), CommandType.Text, "select CourseId,CourseName from TBL_EXAM_COURSE where CourseType='" + CourseType + "' and CourseEnable='YES'");
        admissionclass.Items.Clear();
        for (int i = 0; i < dt_coursetype.Rows.Count; i++)
        {
            admissionclass.Items.Add(new ListItem(dt_coursetype.Rows[i]["CourseName"].ToString(), dt_coursetype.Rows[i]["CourseId"].ToString()));
        }
    }


    public void setPreCourse(DropDownList admissionclass)
    {
        string str_query = @"SELECT PRESUBJECT_ID, PRESUBJECT_NAME FROM tbl_pre_subject ORDER BY PRESUBJECT_NAME";
        DataTable dt_coursetype = SqlHelper.ExecuteDataTable(Connection.My_Connection(), CommandType.Text, str_query);
        for (int i = 0; i < dt_coursetype.Rows.Count; i++)
        {
            admissionclass.Items.Add(new ListItem(dt_coursetype.Rows[i]["PRESUBJECT_NAME"].ToString(), dt_coursetype.Rows[i]["PRESUBJECT_NAME"].ToString()));
        }
    }

    public void setStates(DropDownList states)
    {
        /** Set States */
        for (int i = 0; i < UIHelper.STATES.Length; i++)
        {
            states.Items.Add(new ListItem(UIHelper.STATES[i], UIHelper.STATES[i]));
        }
    }

    public void setQualification(DropDownList qualifications)
    {
        /** Set Qualifications */
        for (int i = 0; i < UIHelper.QUALIFICATION.Length; i++)
        {
            qualifications.Items.Add(new ListItem(UIHelper.QUALIFICATION[i], UIHelper.QUALIFICATION[i]));
        }
    }

    public void setSessionYear(DropDownList year)
    {
        /** Set Relationship */
        for (int i = DateTime.Now.Year; i >= 2021; i--)
        {
            string yeartext = i.ToString() + "-" + (Convert.ToInt32(i.ToString().Substring(2, 2)) + 1).ToString();
            year.Items.Add(new ListItem(yeartext, "" + i));
        }
    }

    public void setGroup(DropDownList group)
    {
        DataTable dt_group = SqlHelper.ExecuteDataTable(Connection.My_Connection(), CommandType.Text, "select [GROUP_ID],[GROUP_NAME] from TBL_LIB_GROUPS");
        group.Items.Clear();
        for (int i = 0; i < dt_group.Rows.Count; i++)
        {
            group.Items.Add(new ListItem(dt_group.Rows[i]["GROUP_NAME"].ToString(), dt_group.Rows[i]["GROUP_ID"].ToString()));
        }
        group.Items.Insert(0, new ListItem("Select", "0"));
    }
    public void setGender(DropDownList gender)
    {
        /** Set Gender */
        for (int i = 0; i < UIHelper.GENDER.Length; i++)
        {
            gender.Items.Add(new ListItem(UIHelper.GENDER[i], UIHelper.GENDER[i]));
        }
    }

    public void BindStudentType(DropDownList ddl)
    {
        ddl.Items.Clear();
        ddl.Items.Add(new ListItem("-- छात्र का प्रकार चुनें --", ""));
        ddl.Items.Add(new ListItem("नियमित (Regular)", "REGULAR"));
        ddl.Items.Add(new ListItem("पूर्व नियमित (Ex-Regular)", "EX-REGULAR"));
        ddl.Items.Add(new ListItem("प्राइवेट (Private)", "PRIVATE"));
        ddl.Items.Add(new ListItem("पूरक (Supplementary)", "SUPPLYMENTRY"));
    }



    public void setYesNo(DropDownList yesno)
    {
        /** Set Gender */
        for (int i = 0; i < UIHelper.YESNO.Length; i++)
        {
            yesno.Items.Add(new ListItem(UIHelper.YESNO[i], UIHelper.YESNO[i]));
        }
    }

    public void setOccupation(DropDownList occupation)
    {
        /** Set Occupation */
        for (int i = 0; i < UIHelper.OCCUPATION.Length; i++)
        {
            occupation.Items.Add(new ListItem(UIHelper.OCCUPATION[i], UIHelper.OCCUPATION[i]));
        }
    }

    public void setAdmissionClassType(DropDownList admissionclass)
    {
        DataTable dt_coursetype = SqlHelper.ExecuteDataTable(Connection.My_Connection(), CommandType.Text, "select distinct(COURSE_TYPE) from TBL_ADMISSION_FEES where ENABLE='Yes' order by COURSE_TYPE desc");
        for (int i = 0; i < dt_coursetype.Rows.Count; i++)
        {
            admissionclass.Items.Add(new ListItem(dt_coursetype.Rows[i]["COURSE_TYPE"].ToString(), dt_coursetype.Rows[i]["COURSE_TYPE"].ToString()));
        }
    }

    public void setAdmissionEnabledClass(DropDownList admissionclass, string CourseType)
    {
        DataTable dataTable = SqlHelper.ExecuteDataTable(Connection.My_Connection(), CommandType.Text, "select distinct(COURSE_NAME) as COURSE_NAME from TBL_ADMISSION_FEES where ENABLE='Yes' and COURSE_TYPE='" + CourseType + "' order by COURSE_NAME");
        admissionclass.Items.Clear();
        for (int i = 0; i < dataTable.Rows.Count; i++)
        {
            admissionclass.Items.Add(new ListItem(dataTable.Rows[i]["COURSE_NAME"].ToString(), dataTable.Rows[i]["COURSE_NAME"].ToString()));
        }

        admissionclass.Items.Insert(0, new ListItem("Select", "0"));
    }

    public void setAdmissionAllClass(DropDownList admissionclass, string CourseType)
    {
        DataTable dt_coursetype = SqlHelper.ExecuteDataTable(Connection.My_Connection(), CommandType.Text, "select distinct(COURSE_NAME) as COURSE_NAME from TBL_ADMISSION_FEES where COURSE_TYPE='" + CourseType + "' order by COURSE_NAME");
        admissionclass.Items.Clear();
        for (int i = 0; i < dt_coursetype.Rows.Count; i++)
        {
            admissionclass.Items.Add(new ListItem(dt_coursetype.Rows[i]["COURSE_NAME"].ToString(), dt_coursetype.Rows[i]["COURSE_NAME"].ToString()));
        }
        admissionclass.Items.Insert(0, new ListItem("Select", "0"));
    }

    public void setEnabledAdmissionPart(DropDownList part, string course, bool enabled)
    {
        string str_enabled = enabled == true ? " AND ENABLE='Yes'" : "";
        DataTable dt_coursetype = SqlHelper.ExecuteDataTable(Connection.My_Connection(), CommandType.Text, "SELECT PART FROM TBL_ADMISSION_FEES WHERE COURSE_NAME='" + course + "' "+str_enabled+" ORDER BY PART");
        part.Items.Clear();
        for (int i = 0; i < dt_coursetype.Rows.Count; i++)
        {
            part.Items.Add(new ListItem(dt_coursetype.Rows[i]["PART"].ToString(), dt_coursetype.Rows[i]["PART"].ToString()));
        }
        //admissionclass.Items.Insert(0, new ListItem("Select", "0"));
    }

    public void setEnabledPrivateAdmissionPart(DropDownList part, string course)
    {
        DataTable dt_coursetype = SqlHelper.ExecuteDataTable(Connection.My_Connection(), CommandType.Text, "SELECT PART FROM TBL_EXAM_FEES WHERE COURSE_NAME='" + course + "' AND ENABLE='Yes' ORDER BY PART");
        part.Items.Clear();
        for (int i = 0; i < dt_coursetype.Rows.Count; i++)
        {
            part.Items.Add(new ListItem(dt_coursetype.Rows[i]["PART"].ToString(), dt_coursetype.Rows[i]["PART"].ToString()));
        }
        //admissionclass.Items.Insert(0, new ListItem("Select", "0"));
    }

}