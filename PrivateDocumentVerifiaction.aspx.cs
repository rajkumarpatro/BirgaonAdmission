using System;
using System.Data;
using System.Data.SqlClient;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

public partial class PrivateDocumentVerifiaction : System.Web.UI.Page
{
    SqlParameter[] sp = null;
    UIHelper uiHelper = new UIHelper();
    sql_operations op = new sql_operations();
    SendMsg msg = new SendMsg();

    protected void Page_Load(object sender, EventArgs e)
    {
        if (!IsPostBack)
        {
            //Response.Redirect("admissionphoto.aspx?rid="+(uiHelper.encrypt("11001")));
            GetYear();
            uiHelper.setPrivateAdmissionAllClass(ddl_admissionclass);
            ddl_admissionclass.Items.RemoveAt(0);
            ddl_admissionclass.Items.Insert(0, new ListItem("All", "0"));
            ddl_part.Items.Insert(0, new ListItem("All", "0"));
        }
    }

    protected void ddl_admissionclass_SelectedIndexChanged(object sender, EventArgs e)
    {
        uiHelper.setEnabledPrivateAdmissionPart(ddl_part, ddl_admissionclass.SelectedItem.Text.Trim());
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
            if (ddl_admissionclass.SelectedValue != "0")
            {
                str_where += " and dbo.TBL_EXAM_REGISTRATION.COURSE=" + ddl_admissionclass.SelectedValue + "";
            }

            if (ddl_part.SelectedValue != "0")
            {
                str_where += " and dbo.TBL_REGISTRATION.PART=" + ddl_part.SelectedValue;
            }

            if (ddl_searchverify.SelectedValue != "0")
            {
                str_where += " and ISNULL(dbo.TBL_EXAM_REGISTRATION.DOCUMENT_ACCEPT,'No')='" + ddl_searchverify.SelectedValue + "'";
            }

            if (txt_searchname.Text != "")
            {
                str_where += " and dbo.TBL_EXAM_REGISTRATION.STUDENT_NAME like '%" + txt_searchname.Text + "%'";
            }

            //str_where += " and dbo.TBL_EXAM_REGISTRATION.REGISTRATION_DATE between '" + DateTime.ParseExact(txt_from.Text, "dd-MM-yyyy", System.Globalization.CultureInfo.InvariantCulture) + "' and '" + DateTime.ParseExact(txt_to.Text, "dd-MM-yyyy", System.Globalization.CultureInfo.InvariantCulture) + "'";

            string str_query = "";

            str_query = @"SELECT dbo.TBL_EXAM_REGISTRATION.REGISTRATION_ID, dbo.TBL_EXAM_REGISTRATION.STUDENT_NAME, dbo.TBL_EXAM_REGISTRATION.FATHERNAME, dbo.TBL_EXAM_REGISTRATION.MOTHERNAME, CONVERT(varchar(10), 
                         dbo.TBL_EXAM_REGISTRATION.DOB, 105) AS DOB, dbo.TBL_EXAM_REGISTRATION.MOBILENO, dbo.TBL_EXAM_FEES.COURSE_NAME, dbo.TBL_EXAM_REGISTRATION.PART, CONVERT(varchar(10), dbo.TBL_EXAM_REGISTRATION.REGISTRATION_DATE, 105) AS REGDATE, 
                         dbo.TBL_EXAM_REGISTRATION.DOCUMENT_ACCEPT, dbo.TBL_EXAM_REGISTRATION.DOCUMENT_REASON, CONVERT(VARCHAR(10), dbo.TBL_EXAM_REGISTRATION.DOCUMENT_VERIFY_DATE, 105) AS DOCUMENT_VERIFY_DATE, 
                         dbo.TBL_EXAM_REGISTRATION.DOCUMENT_VERIFICATION, dbo.TBL_EXAM_REGISTRATION.TOTAL_FEES, dbo.TBL_EXAM_REGISTRATION.REGISTRATION_YEAR,dbo.TBL_EXAM_REGISTRATION.STUDENT_STATUS,
                        dbo.TBL_EXAM_REGISTRATION.FEES_PAID, dbo.TBL_EXAM_REGISTRATION.PASSWORD 
                        FROM dbo.TBL_EXAM_REGISTRATION INNER JOIN dbo.TBL_EXAM_FEES ON dbo.TBL_EXAM_REGISTRATION.COURSE = dbo.TBL_EXAM_FEES.EXAM_COURSE_ID
                        WHERE  dbo.TBL_EXAM_REGISTRATION.REGISTRATION_YEAR="+ddl_session.SelectedValue+"  " + str_where + @" ORDER BY dbo.TBL_EXAM_REGISTRATION.STUDENT_NAME";

            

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
            string father = HttpUtility.HtmlEncode(gv_admission.DataKeys[gvrow.RowIndex].Values["FATHERNAME"].ToString());            
            string studentName = HttpUtility.HtmlEncode(gv_admission.DataKeys[gvrow.RowIndex].Values["STUDENT_NAME"].ToString());

            string str_update = @"UPDATE [dbo].[TBL_EXAM_REGISTRATION] SET [DOCUMENT_VERIFICATION] = 'Yes'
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
                //string str_msg = "Your Login Id : " + MOBILENO + " and Password : " + PASSWORD + ". Now you can login in to your application. Document Verified Pay Rs-" + TOTAL_FEES+" TTCODE";
                //msg.Send(MOBILENO, str_msg, "1507165208196339984");
                //ScriptManager.RegisterClientScriptBlock(this, this.GetType(), "", "Document Verified Successfully, Pay Rs-" + TOTAL_FEES + "", true);
                lbl_msg.Text = "Applicant- " + studentName + ", Father-" + father + " Document Verified Successfully";
            }
            else
            {
                //ScriptManager.RegisterClientScriptBlock(this, this.GetType(), "", "Document Verified Rejected, Reason-" + txtreason.Text + "", true);
                lbl_msg.Text = "Applicant- " + studentName + ", Father-" + father + " Document Verified Rejected, Reason-" + txtreason.Text + "";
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
            ScriptManager.RegisterClientScriptBlock(this, this.GetType(), "", "alert(Error in Year)", true);
        }
    }

    protected void gv_admission_RowDataBound(object sender, GridViewRowEventArgs e)
    {
        if (e.Row.RowType == DataControlRowType.DataRow)
        {
            //Find the TextBox in the Row
            TextBox txtdate = (e.Row.FindControl("txt_verifydate") as TextBox);
            txtdate.Text = DateTime.Now.ToString("dd-MM-yyyy");
            txtdate.Font.Size = 10;
            txtdate.Width = 80;

            Label lblverify = (e.Row.FindControl("lbl_verify") as Label);

            if (lblverify.Text != "")
            {
                DropDownList ddlverify = e.Row.FindControl("ddl_verify") as DropDownList;
                ddlverify.SelectedValue = lblverify.Text;
            }
        }
    }
}