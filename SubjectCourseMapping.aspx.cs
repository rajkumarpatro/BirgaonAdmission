using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;

public partial class Dashboard : System.Web.UI.Page
{
    SqlParameter[] sp = null;
    UIHelper uiHelper = new UIHelper();
    sql_operations op = new sql_operations();

    protected void Page_Load(object sender, EventArgs e)
    {
        if (!IsPostBack)
        {
            uiHelper.setAdmissionClassType(ddl_admissionclasstype);
            uiHelper.setAdmissionClass(ddl_admissionclass, ddl_admissionclasstype.SelectedValue);
            
        }
    }

    protected void ddl_admissionclasstype_SelectedIndexChanged(object sender, EventArgs e)
    {
        uiHelper.setAdmissionClass(ddl_admissionclass, ddl_admissionclasstype.SelectedValue);
        GetAllSubject();
        GetCourseSubject();
       
        
    }

    //protected void CheckClassType()
    //{
    //    if (ddl_admissionclasstype.SelectedValue == "PG")
    //    {
    //        ddl_part.Items.Clear();
    //        ddl_part.Items.Insert(0, new ListItem("1", "1"));
    //        ddl_part.Items.Insert(1, new ListItem("2", "2"));
    //        ddl_part.Items.Insert(2, new ListItem("3", "3"));
    //        ddl_part.Items.Insert(3, new ListItem("4", "4"));
    //        ddl_part.Items.Insert(4, new ListItem("5", "5"));
    //        ddl_part.Items.Insert(5, new ListItem("6", "6"));
    //    }
    //    else
    //    {
    //        ddl_part.Items.Clear();
    //        ddl_part.Items.Insert(0, new ListItem("1", "1"));
    //        ddl_part.Items.Insert(1, new ListItem("2", "2"));
    //        ddl_part.Items.Insert(2, new ListItem("3", "3"));
    //    }
    //}

    protected void GetAllSubject()
    {
        try
        {
            sp = new SqlParameter[1];
            sp[0] = new SqlParameter("@COURSEID", SqlDbType.Int);
            sp[0].Value = Convert.ToInt32(ddl_admissionclass.SelectedValue);

            string str_query = "SELECT SUBJECTID,SUBJECTNAME FROM TBL_SUBJECT WHERE SUBJECTID NOT IN (SELECT SUBJECTID FROM tbl_CourseSubject WHERE COURSEID=@COURSEID)";

            DataTable dt_data = SqlHelper.ExecuteDataTable(Connection.My_Connection(), CommandType.Text, str_query, sp);

            gv_allsubjects.DataSource = dt_data;
            gv_allsubjects.DataBind();
        }
        catch (Exception ee)
        {
 
        }
    }

    protected void GetCourseSubject()
    {
        try
        {
            sp = new SqlParameter[1];
            sp[0] = new SqlParameter("@COURSEID", SqlDbType.Int);
            sp[0].Value = Convert.ToInt32(ddl_admissionclass.SelectedValue);

            string str_query = "SELECT SUBJECTID,SUBJECTNAME FROM TBL_SUBJECT WHERE SUBJECTID IN (SELECT SUBJECTID FROM tbl_CourseSubject WHERE COURSEID=@COURSEID)";

            DataTable dt_data = SqlHelper.ExecuteDataTable(Connection.My_Connection(), CommandType.Text, str_query, sp);

            gv_coursesubject.DataSource = dt_data;
            gv_coursesubject.DataBind();
        }
        catch (Exception ee)
        {

        }
    }

    protected void ddl_admissionclass_SelectedIndexChanged(object sender, EventArgs e)
    {
        GetAllSubject();
        GetCourseSubject();
    }

    protected void img_add_Click(object sender, ImageClickEventArgs e)
    {
        try
        {
            ImageButton btnsave = sender as ImageButton;
            GridViewRow gvrow = (GridViewRow)btnsave.NamingContainer;

            string sub_id = HttpUtility.HtmlEncode(gv_allsubjects.DataKeys[gvrow.RowIndex].Values["SubjectId"].ToString());

            sp = new SqlParameter[2];

            sp[0] = new SqlParameter("@CourseId", SqlDbType.Int);
            sp[0].Value = Convert.ToInt32(ddl_admissionclass.SelectedValue);

            sp[1] = new SqlParameter("@SubjectId", SqlDbType.Int);
            sp[1].Value = Convert.ToInt32(sub_id);

            string str_query = "INSERT INTO [dbo].[tbl_CourseSubject] ([CourseId] ,[SubjectId]) VALUES (@CourseId ,@SubjectId)";

            SqlHelper.ExecuteNonQuery(Connection.My_Connection(), CommandType.Text, str_query, sp);
            GetAllSubject();
            GetCourseSubject();

            
        }
        catch (Exception ee)
        {
            
        }
    }

    protected void img_remove_Click(object sender, ImageClickEventArgs e)
    {
        try
        {
            ImageButton btnsave = sender as ImageButton;
            GridViewRow gvrow = (GridViewRow)btnsave.NamingContainer;

            string sub_id = HttpUtility.HtmlEncode(gv_coursesubject.DataKeys[gvrow.RowIndex].Values["SubjectId"].ToString());

            sp = new SqlParameter[2];

            sp[0] = new SqlParameter("@CourseId", SqlDbType.Int);
            sp[0].Value = Convert.ToInt32(ddl_admissionclass.SelectedValue);

            sp[1] = new SqlParameter("@SubjectId", SqlDbType.Int);
            sp[1].Value = Convert.ToInt32(sub_id);

            string str_query = "DELETE FROM tbl_CourseSubject WHERE CourseId=@CourseId and SubjectId=@SubjectId";

            SqlHelper.ExecuteNonQuery(Connection.My_Connection(), CommandType.Text, str_query, sp);
            GetAllSubject();
            GetCourseSubject();


        }
        catch (Exception ee)
        {

        }
    }
}