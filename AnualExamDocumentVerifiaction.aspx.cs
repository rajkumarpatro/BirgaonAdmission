using System;
using System.Data;
using System.Data.SqlClient;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

public partial class AnualExamDocumentVerifiaction : System.Web.UI.Page
{
    UIHelper uiHelper = new UIHelper();
    protected void Page_Load(object sender, EventArgs e)
    {
        if (!IsPostBack)
        {
            uiHelper.setYear(ddl_session);
            uiHelper.setExamClassType(ddl_admissionclasstype);
            SetAnnualExamsClass(ddl_admissionclass, ddl_admissionclasstype.SelectedValue); 
        }
    }

    

    protected void btn_submit_Click(object sender, EventArgs e)
    {
        SearchList();
    } 

    protected void ddl_admissionclasstype_SelectedIndexChanged(object sender, EventArgs e)
    {
        uiHelper.SetAnnualExamsClass(ddl_admissionclass, ddl_admissionclasstype.SelectedValue); 
    }

    private void SetAnnualExamsClass(DropDownList admissionclass, string CourseType)
    {
        DataTable dt_coursetype = SqlHelper.ExecuteDataTable(Connection.My_Connection(), CommandType.Text, "SELECT DISTINCT COURSE_NAME FROM TBL_ANUAL_EXAM_FEES WHERE ENABLE='Yes' AND COURSE_TYPE='" + CourseType + "' ORDER BY COURSE_NAME");

        admissionclass.Items.Clear();

        for (int i = 0; i < dt_coursetype.Rows.Count; i++)
        {
            admissionclass.Items.Add(new ListItem(
                dt_coursetype.Rows[i]["COURSE_NAME"].ToString(),
                dt_coursetype.Rows[i]["COURSE_NAME"].ToString()));
        }

        admissionclass.Items.Insert(0, new ListItem("All", "0"));
    }

    protected void SearchList()
    {
        try
        {
            SqlParameter[] param = {
            new SqlParameter("@REGISTRATION_YEAR",Convert.ToInt32(ddl_session.SelectedValue)),
            new SqlParameter("@COURSE",ddl_admissionclass.SelectedValue),
            new SqlParameter("@DOCUMENT_ACCEPT",ddl_searchverify.SelectedValue),
            new SqlParameter("@YEAR",Convert.ToInt32(ddl_YEAR.SelectedValue)),
            new SqlParameter("@STUDENT_NAME",txt_searchname.Text.Trim())
        };

            DataTable dt_admission = SqlHelper.ExecuteDataTable(Connection.My_Connection(), CommandType.StoredProcedure, "SP_ANNUAL_EXAM_REGISTRATION_LIST", param);

            gv_admission.DataSource = dt_admission;
            gv_admission.DataBind();
        }
        catch (Exception ee)
        {
            ScriptManager.RegisterStartupScript(this, this.GetType(), "error","alert('Error in Search: " + ee.Message.Replace("'", "") + "');", true);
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

            int reg_id = Convert.ToInt32(gv_admission.DataKeys[gvrow.RowIndex].Values["REGISTRATION_ID"]);

            string studentName = gv_admission.DataKeys[gvrow.RowIndex].Values["STUDENT_NAME"].ToString();
            string father = gv_admission.DataKeys[gvrow.RowIndex].Values["FATHERNAME"].ToString();

            string str_update = @"UPDATE [dbo].[TBL_ANUAL_EXAM_REGISTRATION]
                              SET [DOCUMENT_VERIFICATION] = 'Yes',
                                  [DOCUMENT_ACCEPT] = @DOCUMENT_ACCEPT,
                                  [DOCUMENT_REASON] = @DOCUMENT_REASON,
                                  [DOCUMENT_VERIFY_DATE] = @DOCUMENT_VERIFY_DATE
                              WHERE [REGISTRATION_ID] = @REGISTRATION_ID";

            SqlParameter[] sp1 = new SqlParameter[4];

            sp1[0] = new SqlParameter("@DOCUMENT_ACCEPT", SqlDbType.VarChar, 3);
            sp1[0].Value = ddlverify.SelectedValue;

            sp1[1] = new SqlParameter("@DOCUMENT_REASON", SqlDbType.NVarChar, 300);
            sp1[1].Value = txtreason.Text.Trim();

            sp1[2] = new SqlParameter("@DOCUMENT_VERIFY_DATE", SqlDbType.DateTime);
            sp1[2].Value = DateTime.ParseExact(txtdate.Text, "dd-MM-yyyy", System.Globalization.CultureInfo.InvariantCulture);

            sp1[3] = new SqlParameter("@REGISTRATION_ID", SqlDbType.Int);
            sp1[3].Value = reg_id;

            SqlHelper.ExecuteNonQuery(Connection.My_Connection(), CommandType.Text, str_update, sp1);

            if (ddlverify.SelectedValue == "Yes")
            {
                lbl_msg.Text = "Applicant- " + studentName + ", Father- " + father + " Document Verified Successfully.";
            }
            else
            {
                lbl_msg.Text = "Applicant- " + studentName + ", Father- " + father + " Document Verification Rejected, Reason- " + txtreason.Text;
            }

            SearchList();
        }
        catch (Exception ee)
        {
            ScriptManager.RegisterClientScriptBlock(this, this.GetType(), "", "alert('Error in update: " + ee.Message.Replace("'", "") + "');", true);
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