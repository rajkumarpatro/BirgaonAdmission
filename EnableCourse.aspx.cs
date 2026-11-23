using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

public partial class EnableCourse : System.Web.UI.Page
{
    protected void Page_Load(object sender, EventArgs e)
    {
        if (!IsPostBack)
        {
            GetCourseDetails();
        }
    }

    protected void GetCourseDetails()
    {
        try
        {
            string str_query= @"SELECT [ADMISSION_COURSE_ID] ,[COURSE_ID] ,[COURSE_NAME] ,[COURSE_TYPE] ,[PART] ,[ENABLE] FROM [dbo].[TBL_ADMISSION_FEES] ORDER BY ADMISSION_COURSE_ID";
            DataTable dt_admission = SqlHelper.ExecuteDataTable(Connection.My_Connection(), CommandType.Text, str_query);
            gv_enbale.DataSource = dt_admission;
            gv_enbale.DataBind();
        }
        catch (Exception ee)
        {
 
        }
    }

    protected void btn_enable_all_Click(object sender, EventArgs e)
    {
        enableDisableCourse("Yes");
    }

    protected void enableDisableCourse(string val)
    {
        try
        {
            string str_query = @"UPDATE [dbo].[TBL_ADMISSION_FEES] SET ENABLE='"+val+"' WHERE PART=" + ddl_part.SelectedValue + " AND COURSE_TYPE='" + ddl_admissionclasstype.SelectedValue + "'";
            SqlHelper.ExecuteNonQuery(Connection.My_Connection(), CommandType.Text, str_query);
            ScriptManager.RegisterClientScriptBlock(this, this.GetType(), "", "alert('Course details updated successfully')", true);
            GetCourseDetails();
        }
        catch (Exception ee)
        {
            ScriptManager.RegisterClientScriptBlock(this, this.GetType(), "", "alert('Error:" + ee.Message + "')", true);
        }
    }
    protected void btn_disable_all_Click(object sender, EventArgs e)
    {
        enableDisableCourse("No");
    }
    protected void lnk_enabledisable_Click(object sender, EventArgs e)
    {
        try
        {
            LinkButton lnkupdate = sender as LinkButton;
            GridViewRow gvrow = (GridViewRow)lnkupdate.NamingContainer;
            string str_enabledisable = "";
            if (lnkupdate.Text == "Yes")
            {
                str_enabledisable = "No";
            }
            else
            {
                str_enabledisable = "Yes";
            }

            string str_update = @"UPDATE TBL_ADMISSION_FEES SET ENABLE='" + str_enabledisable + "' WHERE ADMISSION_COURSE_ID=@ADMISSION_COURSE_ID";
            SqlParameter[] sp = new SqlParameter[1];

            sp[0] = new SqlParameter("@ADMISSION_COURSE_ID", SqlDbType.Int);
            sp[0].Value = Convert.ToInt32(gv_enbale.DataKeys[gvrow.RowIndex].Values["ADMISSION_COURSE_ID"].ToString());

            SqlHelper.ExecuteNonQuery(Connection.My_Connection(), CommandType.Text, str_update, sp);

            ScriptManager.RegisterClientScriptBlock(this, this.GetType(), "", "alert('Course details updated successfully')", true);

            GetCourseDetails();
        }
        catch (Exception ee)
        {

        }
    }
}