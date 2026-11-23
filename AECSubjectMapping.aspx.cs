using System;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Data;
using System.Data.SqlClient;

public partial class AECSubjectMapping : System.Web.UI.Page
{
    SqlParameter[] sp = null;
    UIHelper uiHelper = new UIHelper();
    sql_operations op = new sql_operations();
    protected void Page_Load(object sender, EventArgs e)
    {
        if (!IsPostBack)
        {                      
            
        }
    }

    protected void ddl_admissionclass_SelectedIndexChanged(object sender, EventArgs e)
    {
        
        GetAllSubject();
        GetCourseSubject(); 
    }

    protected void ddl_semester_SelectedIndexChanged(object sender, EventArgs e)
    {

        GetAllSubject();
        GetCourseSubject();
    }

    protected void GetAllSubject()
    {
        try
        {
            sp = new SqlParameter[2];
            sp[0] = new SqlParameter("@COURSE", SqlDbType.VarChar, 10);
            sp[0].Value = Server.HtmlDecode(ddl_admissionclass.SelectedValue);

            sp[1] = new SqlParameter("@Semester", SqlDbType.Int);
            sp[1].Value = Convert.ToInt32(ddl_part.SelectedValue);

            string str_query = "SELECT SUBJECTID,SUBJECTNAME FROM tbl_Subject WHERE SUBJECTID NOT IN (SELECT SUBJECTID FROM TBL_AEC_SUBJECT_MAPPING WHERE COURSE=@COURSE AND Semester=@Semester)";

            DataTable dt_data = SqlHelper.ExecuteDataTable(Connection.My_Connection(), CommandType.Text, str_query,sp);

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
            sp = new SqlParameter[2];
            sp[0] = new SqlParameter("@COURSE", SqlDbType.VarChar,10);
            sp[0].Value = Server.HtmlDecode(ddl_admissionclass.SelectedValue);

            sp[1] = new SqlParameter("@Semester", SqlDbType.Int);
            sp[1].Value = Convert.ToInt32(ddl_part.SelectedValue); 

            string str_query = "SELECT SUBJECTID,SUBJECTNAME FROM tbl_Subject WHERE SUBJECTID IN (SELECT SUBJECTID FROM TBL_AEC_SUBJECT_MAPPING WHERE COURSE=@COURSE AND Semester=@Semester)";

            DataTable dt_data = SqlHelper.ExecuteDataTable(Connection.My_Connection(), CommandType.Text, str_query, sp);

            gv_coursesubject.DataSource = dt_data;
            gv_coursesubject.DataBind();
        }
        catch (Exception ee)
        {

        }
    }

   

    protected void img_add_Click(object sender, ImageClickEventArgs e)
    {
        try
        {
            ImageButton btnsave = sender as ImageButton;
            GridViewRow gvrow = (GridViewRow)btnsave.NamingContainer;

            string sub_id = HttpUtility.HtmlEncode(gv_allsubjects.DataKeys[gvrow.RowIndex].Values["SubjectId"].ToString());

            sp = new SqlParameter[3];

            sp[0] = new SqlParameter("@COURSE", SqlDbType.VarChar,10);
            sp[0].Value = Server.HtmlDecode(ddl_admissionclass.SelectedValue);

            sp[1] = new SqlParameter("@SubjectId", SqlDbType.Int);
            sp[1].Value = Convert.ToInt32(sub_id);

            sp[2] = new SqlParameter("@Semester", SqlDbType.Int); 
            sp[2].Value = Convert.ToInt32(ddl_part.SelectedValue);

            string str_query = "INSERT INTO [dbo].[TBL_AEC_SUBJECT_MAPPING] ([COURSE] ,[SubjectId],[Semester]) VALUES (@COURSE ,@SubjectId,@Semester)";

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

            sp = new SqlParameter[3];

            sp[0] = new SqlParameter("@COURSE", SqlDbType.VarChar,10);
            sp[0].Value = Server.HtmlDecode(ddl_admissionclass.SelectedValue);

            sp[1] = new SqlParameter("@SubjectId", SqlDbType.Int);
            sp[1].Value = Convert.ToInt32(sub_id);

            sp[2] = new SqlParameter("@Semester", SqlDbType.Int);
            sp[2].Value = Convert.ToInt32(ddl_part.SelectedValue);

            string str_query = "DELETE FROM TBL_AEC_SUBJECT_MAPPING WHERE COURSE=@COURSE and SubjectId=@SubjectId and Semester=@Semester";

            SqlHelper.ExecuteNonQuery(Connection.My_Connection(), CommandType.Text, str_query, sp);
            GetAllSubject();
            GetCourseSubject();


        }
        catch (Exception ee)
        {

        }
    }
}