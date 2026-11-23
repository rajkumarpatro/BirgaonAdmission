using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

public partial class ApplicationStatus : System.Web.UI.Page
{
    SqlParameter[] sp = null;
    UIHelper uiHelper = new UIHelper();
    sql_operations op = new sql_operations();
    SendMsg msg = new SendMsg();

    protected void Page_Load(object sender, EventArgs e)
    {
        if (!IsPostBack)
        {
            uiHelper.setAdmissionAllClass(ddl_admissionclass);
            ddl_part.Items.Clear();
            ddl_part.Items.Insert(0, new ListItem("1", "1"));
            ddl_part.Items.Insert(1, new ListItem("2", "2"));
            ddl_part.Items.Insert(2, new ListItem("3", "3"));
            GetYear();

            string status = Request.QueryString["st"].ToString();
            string regyear = Request.QueryString["y"].ToString();
            string course = Request.QueryString["c"].ToString();
            string part = Request.QueryString["p"].ToString();

            ddl_admissionclass.SelectedValue = course;
            ddl_searchverify.SelectedValue = status;
            ddl_session.SelectedValue = regyear;
            ddl_part.SelectedValue = part;

            SearchList();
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

            string str_where = "";
            if (ddl_searchverify.SelectedValue == "Registered")
            {
                str_where += "";
            }

            else if (ddl_searchverify.SelectedValue == "Verified")
            {
                str_where += " and ISNULL(dbo.TBL_REGISTRATION.DOCUMENT_ACCEPT,'No')='Yes'";
            }

            else if (ddl_searchverify.SelectedValue == "Unpaid")
            {
                str_where += " and ISNULL(dbo.TBL_REGISTRATION.DOCUMENT_ACCEPT,'No')='Yes' AND ISNULL(FEES_PAID,'No')<>'Yes'";
            }

            //str_where += " and dbo.TBL_REGISTRATION.REGISTRATION_DATE between '" + DateTime.ParseExact(txt_from.Text, "dd-MM-yyyy", System.Globalization.CultureInfo.InvariantCulture) + "' and '" + DateTime.ParseExact(txt_to.Text, "dd-MM-yyyy", System.Globalization.CultureInfo.InvariantCulture) + "'";

            string str_query = "";

            str_query = @"SELECT dbo.TBL_REGISTRATION.REGISTRATION_ID, dbo.TBL_REGISTRATION.STUDENT_NAME, dbo.TBL_REGISTRATION.FATHERNAME, dbo.TBL_REGISTRATION.MOTHERNAME, CONVERT(varchar(10), 
                         dbo.TBL_REGISTRATION.DOB, 105) AS DOB, dbo.TBL_REGISTRATION.MOBILENO, dbo.tbl_Course.CourseName, dbo.TBL_REGISTRATION.PART, dbo.TBL_REGISTRATION.CATEGORY, dbo.TBL_REGISTRATION.PHYSICALLY, 
                         dbo.TBL_REGISTRATION.PERMANENT_REGISTRATION_NO, dbo.TBL_REGISTRATION.GENDER, CONVERT(varchar(10), dbo.TBL_REGISTRATION.REGISTRATION_DATE, 105) AS REGDATE, 
                         dbo.TBL_REGISTRATION.DOCUMENT_ACCEPT, dbo.TBL_REGISTRATION.DOCUMENT_REASON, CONVERT(VARCHAR(10), dbo.TBL_REGISTRATION.DOCUMENT_VERIFY_DATE, 105) AS DOCUMENT_VERIFY_DATE, 
                         dbo.TBL_REGISTRATION.DOCUMENT_VERIFICATION, dbo.TBL_REGISTRATION.TOTAL_FEES, dbo.TBL_REGISTRATION.REGISTRATION_YEAR,  
                        dbo.TBL_REGISTRATION.STUDY_MEDIUM, dbo.TBL_REGISTRATION.PASSWORD 
                        FROM dbo.TBL_REGISTRATION INNER JOIN dbo.tbl_Course ON dbo.TBL_REGISTRATION.COURSE = dbo.tbl_Course.CourseId
                        WHERE dbo.TBL_REGISTRATION.REGISTRATION_STATUS = 'C' AND dbo.TBL_REGISTRATION.PART = " + ddl_part.SelectedValue + " and dbo.TBL_REGISTRATION.COURSE=" + ddl_admissionclass.SelectedValue + " AND dbo.TBL_REGISTRATION.REGISTRATION_YEAR=" + ddl_session.SelectedValue+"  " + str_where + " ORDER BY dbo.TBL_REGISTRATION.STUDENT_NAME";

            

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

            sp1[0] = new SqlParameter("@DOCUMENT_ACCEPT", SqlDbType.VarChar,3);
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
                string str_msg = "Your Login Id : " + MOBILENO + " and Password : " + PASSWORD + ". Now you can login in to your application. Document Verified Pay Rs-" + TOTAL_FEES+" TTCODE";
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
        string FileName = "Application Status-" + Request.QueryString["st"].ToString() + ".xls";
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