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

public partial class EditApplication : System.Web.UI.Page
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
            //uiHelper.setReligion(ddl_religion);
            //uiHelper.setCategory(ddl_category);
            //uiHelper.setYesNo(ddl_ph);
            uiHelper.setAdmissionAllClass(ddl_admissionclass);
            ddl_admissionclass.Items.RemoveAt(0);
            ddl_admissionclass.Items.Insert(0, new ListItem("All", "0"));
            //ddl_religion.Items.Insert(0, new ListItem("All", "0"));
            //ddl_category.Items.Insert(0, new ListItem("All", "0"));
            //ddl_ph.Items.Insert(0, new ListItem("All", "0"));
            ddl_part.Items.Insert(0, new ListItem("All", "0"));
            //ddl_part.Items.Clear();
            //ddl_part.Items.Insert(0, new ListItem("1", "1"));
            //ddl_part.Items.Insert(1, new ListItem("2", "2"));
            //ddl_part.Items.Insert(2, new ListItem("3", "3"));
        }
    }

    protected void ddl_admissionclass_SelectedIndexChanged(object sender, EventArgs e)
    {
        uiHelper.setEnabledAdmissionPart(ddl_part, ddl_admissionclass.SelectedItem.Text.Trim(),false);
    }

    protected void btn_submit_Click(object sender, EventArgs e)
    {
        SearchList();
    }

    protected void SearchList()
    {
        try
        {
            string str_where = " and REGISTRATION_YEAR=" + sql_operations.EnabledYear() + "";
            if (ddl_admissionclass.SelectedValue != "0")
            {
                str_where += " and dbo.TBL_REGISTRATION.COURSE=" + ddl_admissionclass.SelectedValue + "";
            }
            if (ddl_part.SelectedValue != "0")
            {
                str_where += " and dbo.TBL_REGISTRATION.PART=" + ddl_part.SelectedValue;
            }
            if (txt_searchname.Text != "")
            {
                int result = 0;
                if (int.TryParse(txt_searchname.Text, out result))
                {
                    str_where += " and dbo.TBL_REGISTRATION.REGISTRATION_ID =" + txt_searchname.Text;
                }
                else {
                    str_where += " and dbo.TBL_REGISTRATION.STUDENT_NAME like '%" + txt_searchname.Text + "%'";
                }
            }

            //str_where += " and dbo.TBL_REGISTRATION.REGISTRATION_DATE between '" + DateTime.ParseExact(txt_from.Text, "dd-MM-yyyy", System.Globalization.CultureInfo.InvariantCulture) + "' and '" + DateTime.ParseExact(txt_to.Text, "dd-MM-yyyy", System.Globalization.CultureInfo.InvariantCulture) + "'";

            string str_query = "";



            str_query = @"SELECT dbo.TBL_REGISTRATION.REGISTRATION_ID,
                        dbo.TBL_REGISTRATION.STUDENT_NAME,dbo.TBL_REGISTRATION.FATHERNAME,
                        dbo.TBL_REGISTRATION.MOTHERNAME,CONVERT(varchar(10), dbo.TBL_REGISTRATION.DOB, 105) AS DOB
                        FROM dbo.TBL_REGISTRATION INNER JOIN dbo.tbl_Course ON dbo.TBL_REGISTRATION.COURSE = dbo.tbl_Course.CourseId
                        WHERE 1=1 " + str_where + @" ORDER BY dbo.TBL_REGISTRATION.STUDENT_NAME";


            DataTable dt_admission = SqlHelper.ExecuteDataTable(Connection.My_Connection(), CommandType.Text, str_query);
            gv_admission.DataSource = dt_admission;
            gv_admission.DataBind();
        }
        catch (Exception ee)
        {
            ScriptManager.RegisterClientScriptBlock(this, this.GetType(), "", "alert(Error in Search)", true);
        }
    }
    protected void lnk_edit_Click(object sender, EventArgs e)
    {
        try
        {
            LinkButton btnedit = sender as LinkButton;
            GridViewRow gvrow = (GridViewRow)btnedit.NamingContainer;

            string regid = gv_admission.DataKeys[gvrow.RowIndex].Values["REGISTRATION_ID"].ToString();
            Response.Redirect("StudentRegistration.aspx?editbyadmin=yes&rid=" + uiHelper.encrypt(regid));
        }
        catch (Exception ee)
        {
            ScriptManager.RegisterClientScriptBlock(this, this.GetType(), "", "alert('Error in Edit " + ee.Message + "')", true);
        }
    }
}