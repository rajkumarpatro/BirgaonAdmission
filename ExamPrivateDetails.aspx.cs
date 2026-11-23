using System;
using System.Data;
using System.Data.SqlClient;
using System.IO;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

public partial class ExamPrivateDetails : System.Web.UI.Page
{
    SqlParameter[] sp = null;
    UIHelper uiHelper = new UIHelper();
    sql_operations op = new sql_operations();
    SendMsg msg = new SendMsg();

    protected void Page_Load(object sender, EventArgs e)
    {
        if (!IsPostBack)
        {
            uiHelper.setPrivateExamAdmissionAllClass(ddl_admissionclass);
            ddl_part.Items.Clear();
            ddl_part.Items.Insert(0, new ListItem("1", "1"));
            ddl_part.Items.Insert(1, new ListItem("2", "2"));
            ddl_part.Items.Insert(2, new ListItem("3", "3"));
            GetYear();
            string course = Request.QueryString["c"].ToString();
            string cls = SqlHelper.ExecuteScalar(Connection.My_Connection(), CommandType.Text, "SELECT COURSE_NAME FROM TBL_EXAM_FEES WHERE EXAM_COURSE_ID=" + course + "").ToString();
            string regyear = Request.QueryString["y"].ToString();
            string part = Request.QueryString["p"].ToString();

            //ddl_admissionclass.SelectedValue = cls;

            ddl_admissionclass.SelectedValue = course;
            ddl_session.SelectedValue = regyear;
            ddl_part.SelectedValue = part;

            SearchList();
        }
    }

    protected void btn_all_Click(object sender, EventArgs e)
    {
        try
        {
            string str_where = " and REGISTRATION_YEAR=" + ddl_session.SelectedValue + "";            

            if (ddl_part.SelectedValue != "0")
            {
                str_where += " and TBL_EXAM_REGISTRATION.PART='" + ddl_part.SelectedValue + "'";
            }

            string str_query = @"SELECT        dbo.TBL_EXAM_REGISTRATION.REGISTRATION_ID, dbo.TBL_EXAM_REGISTRATION.EXAM_COURSE_ID, dbo.TBL_EXAM_REGISTRATION.UNIVERSITY_APPILICATION_NO, dbo.TBL_EXAM_REGISTRATION.STUDENT_STATUS, 
                         dbo.TBL_EXAM_REGISTRATION.REGISTRATION_TYPE,dbo.TBL_EXAM_REGISTRATION.GEC_SUBJECT_ID,dbo.TBL_EXAM_REGISTRATION.VAC_SUBJECT_ID, dbo.TBL_EXAM_REGISTRATION.CATEGORY, dbo.TBL_EXAM_REGISTRATION.GENDER, dbo.TBL_EXAM_REGISTRATION.COURSE, dbo.TBL_EXAM_REGISTRATION.PART, 
                         dbo.TBL_EXAM_REGISTRATION.STUDENT_NAME, dbo.TBL_EXAM_REGISTRATION.FATHERNAME, dbo.TBL_EXAM_REGISTRATION.MOBILENO, dbo.TBL_EXAM_REGISTRATION.PAID_AMT, 
                         dbo.TBL_EXAM_FEES.COURSE_NAME
FROM            dbo.TBL_EXAM_REGISTRATION INNER JOIN
                         dbo.TBL_EXAM_FEES ON dbo.TBL_EXAM_REGISTRATION.EXAM_COURSE_ID = dbo.TBL_EXAM_FEES.EXAM_COURSE_ID 
						 AND dbo.TBL_EXAM_REGISTRATION.COURSE = dbo.TBL_EXAM_FEES.COURSE_ID
						 WHERE dbo.TBL_EXAM_REGISTRATION.FEES_PAID='Yes' " + str_where + " ORDER BY STUDENT_NAME";
            DataTable dt_admission = SqlHelper.ExecuteDataTable(Connection.My_Connection(), CommandType.Text, str_query);
            gv_admission.DataSource = dt_admission;
            gv_admission.DataBind();
        }
        catch (Exception ee)
        {
            ScriptManager.RegisterClientScriptBlock(this, this.GetType(), "", "alert(Error in Search)", true);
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
            string str_where = " and REGISTRATION_YEAR=" + ddl_session.SelectedValue + "";
            if (ddl_admissionclass.SelectedValue != "0")
            {
                str_where += " and TBL_EXAM_FEES.EXAM_COURSE_ID=" + ddl_admissionclass.SelectedValue + "";
            }

            if (ddl_part.SelectedValue != "0")
            {
                str_where += " and TBL_EXAM_REGISTRATION.PART=" + ddl_part.SelectedValue + "";
            }

            string str_query = @"SELECT        dbo.TBL_EXAM_REGISTRATION.REGISTRATION_ID, dbo.TBL_EXAM_REGISTRATION.EXAM_COURSE_ID, dbo.TBL_EXAM_REGISTRATION.UNIVERSITY_APPILICATION_NO, dbo.TBL_EXAM_REGISTRATION.STUDENT_STATUS, 
                         dbo.TBL_EXAM_REGISTRATION.REGISTRATION_TYPE,dbo.TBL_EXAM_REGISTRATION.GEC_SUBJECT_ID,dbo.TBL_EXAM_REGISTRATION.VAC_SUBJECT_ID, dbo.TBL_EXAM_REGISTRATION.CATEGORY, dbo.TBL_EXAM_REGISTRATION.GENDER, dbo.TBL_EXAM_REGISTRATION.COURSE, dbo.TBL_EXAM_REGISTRATION.PART, 
                         dbo.TBL_EXAM_REGISTRATION.STUDENT_NAME, dbo.TBL_EXAM_REGISTRATION.FATHERNAME, dbo.TBL_EXAM_REGISTRATION.MOBILENO, dbo.TBL_EXAM_REGISTRATION.PAID_AMT, 
                         dbo.TBL_EXAM_FEES.COURSE_NAME
FROM            dbo.TBL_EXAM_REGISTRATION INNER JOIN
                         dbo.TBL_EXAM_FEES ON dbo.TBL_EXAM_REGISTRATION.EXAM_COURSE_ID = dbo.TBL_EXAM_FEES.EXAM_COURSE_ID 
						 AND dbo.TBL_EXAM_REGISTRATION.COURSE = dbo.TBL_EXAM_FEES.COURSE_ID
						 WHERE dbo.TBL_EXAM_REGISTRATION.FEES_PAID='Yes' " + str_where + " ORDER BY STUDENT_NAME";
            DataTable dt_admission = SqlHelper.ExecuteDataTable(Connection.My_Connection(), CommandType.Text, str_query);
            gv_admission.DataSource = dt_admission;
            gv_admission.DataBind();
        }
        catch (Exception ee)
        {
            ScriptManager.RegisterClientScriptBlock(this, this.GetType(), "", "alert(Error in Search)", true);
        }
    }
    protected void imgbtn_save_Click(object sender, ImageClickEventArgs e)
    {
        try
        {
            ImageButton btnsave = sender as ImageButton;
            GridViewRow gvrow = (GridViewRow)btnsave.NamingContainer;

            TextBox txtdate = gvrow.FindControl("txt_verifydate") as TextBox;
            TextBox txtreason = gvrow.FindControl("txt_reason") as TextBox;
            DropDownList ddlverify = gvrow.FindControl("ddl_verify") as DropDownList;

            string reg_id = HttpUtility.HtmlEncode(gv_admission.DataKeys[gvrow.RowIndex].Values["REGISTRATION_ID"].ToString());
            string MOBILENO = HttpUtility.HtmlEncode(gv_admission.DataKeys[gvrow.RowIndex].Values["MOBILENO"].ToString());
            string TOTAL_FEES = HttpUtility.HtmlEncode(gv_admission.DataKeys[gvrow.RowIndex].Values["TOTAL_FEES"].ToString());
            string PASSWORD = HttpUtility.HtmlEncode(gv_admission.DataKeys[gvrow.RowIndex].Values["PASSWORD"].ToString());

            string str_update = @"UPDATE [dbo].[TBL_REGISTRATION] SET [DOCUMENT_VERIFICATION] = 'Yes'
                                  ,[DOCUMENT_ACCEPT] = @DOCUMENT_ACCEPT
                                  ,[DOCUMENT_REASON] = @DOCUMENT_REASON
                                  ,[DOCUMENT_VERIFY_DATE] = @DOCUMENT_VERIFY_DATE 
                                    WHERE [REGISTRATION_ID] = @REGISTRATION_ID";

            SqlParameter[] sp1 = new SqlParameter[4];

            sp1[0] = new SqlParameter("@DOCUMENT_ACCEPT", SqlDbType.VarChar, 3);
            sp1[0].Value = ddlverify.SelectedValue;

            sp1[1] = new SqlParameter("@DOCUMENT_REASON", SqlDbType.NVarChar, 300);
            sp1[1].Value = txtreason.Text;

            sp1[2] = new SqlParameter("@DOCUMENT_VERIFY_DATE", SqlDbType.DateTime);
            sp1[2].Value = DateTime.ParseExact(txtdate.Text, "dd-MM-yyyy", System.Globalization.CultureInfo.InvariantCulture);

            sp1[3] = new SqlParameter("@REGISTRATION_ID", SqlDbType.Int);
            sp1[3].Value = reg_id;

            SqlHelper.ExecuteNonQuery(Connection.My_Connection(), CommandType.Text, str_update, sp1);

            if (ddlverify.SelectedValue == "Yes")
            {
                string str_msg = "Your Login Id : " + MOBILENO + " and Password : " + PASSWORD + ". Now you can login in to your application. Document Verified Pay Rs-" + TOTAL_FEES + " TTCODE";
                msg.Send(MOBILENO, str_msg, "1507165208196339984");
                ScriptManager.RegisterClientScriptBlock(this, this.GetType(), "", "Document Verified Successfully, Pay Rs-" + TOTAL_FEES + "", true);
            }
            else
            {
                ScriptManager.RegisterClientScriptBlock(this, this.GetType(), "", "Document Verified Rejected, Reason-" + txtreason.Text + "", true);
            }

            SearchList();
        }
        catch (Exception ee)
        {
            ScriptManager.RegisterClientScriptBlock(this, this.GetType(), "", "alert(Error in update)", true);
        }
    }

    protected void GetYear()
    {
        try
        {
            string str_query = "SELECT [YEAR_ID],[YEAR_VALUE],[YEAR_ENABLE] FROM [dbo].[TBL_YEAR] order by YEAR_ID DESC";

            DataTable dt_data = SqlHelper.ExecuteDataTable(Connection.My_Connection(), CommandType.Text, str_query);

            ddl_session.DataSource = dt_data;
            ddl_session.DataTextField = "YEAR_VALUE";
            ddl_session.DataValueField = "YEAR_VALUE";
            ddl_session.DataBind();
        }
        catch (Exception ee)
        {

        }
    }

    public override void VerifyRenderingInServerForm(Control control)
    {
        //required to avoid the runtime error "  
        //Control 'GridView1' of type 'GridView' must be placed inside a form tag with runat=server."  
    }

    protected void btn_download_Click(object sender, EventArgs e)
    {
        Response.Clear();
        Response.Buffer = true;
        Response.ClearContent();
        Response.ClearHeaders();
        Response.Charset = "";
        string FileName = "PrivateExaminee Application Status-" + Request.QueryString["c"].ToString() + ".xls";
        StringWriter strwritter = new StringWriter();
        HtmlTextWriter htmltextwrtter = new HtmlTextWriter(strwritter);
        Response.Cache.SetCacheability(HttpCacheability.NoCache);
        Response.ContentType = "application/vnd.ms-excel";
        Response.AddHeader("Content-Disposition", "attachment;filename=" + FileName);
        gv_admission.GridLines = GridLines.Both;
        gv_admission.HeaderStyle.Font.Bold = true;
        gv_admission.RenderControl(htmltextwrtter);
        Response.Write(strwritter.ToString());
        Response.End();
    }
}