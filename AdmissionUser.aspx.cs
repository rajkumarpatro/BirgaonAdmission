using System;
using System.Data;
using System.Data.SqlClient;
using System.Web.UI;
using System.Web.UI.WebControls;

public partial class AdmissionUser : System.Web.UI.Page
{
    SqlParameter[] sp = null;
    UIHelper uiHelper = new UIHelper();
    sql_operations op = new sql_operations();
    protected void Page_Load(object sender, EventArgs e)
    {
        if (!IsPostBack)
        {
            GetDetails();
            ClearMyPage();
        }
    }

    protected void ClearMyPage()
    {
        GetDetails();
        GetCourse();
        txt_password.Text = "";
        txt_full_name.Text = "";
        txt_mobile_number.Text = "";
        txt_emailid.Text = "";
        btn_submit.Visible = true;
        btn_edit.Visible = false;
    }

    protected void GetCourse()
    {
        try
        {
            DataTable dt_course = SqlHelper.ExecuteDataTable(Connection.My_Connection(), CommandType.Text, @"SELECT COURSEID,COURSENAME FROM TBL_COURSE ORDER BY COURSETYPE DESC, COURSENAME");
            gv_Course.DataSource = dt_course;
            gv_Course.DataBind();
        }
        catch (Exception ee)
        {
            
        }
    }

    protected void GetDetails()
    {
        try
        {
            string str_query = "SELECT [User_id],[User_name],[User_password],[User_fullname],[User_mobile],[User_email],[User_type],[User_status] FROM [dbo].[tbl_User_login] order by User_id";
            DataTable dt_data = SqlHelper.ExecuteDataTable(Connection.My_Connection(), CommandType.Text, str_query);
            gv_user.DataSource = dt_data;
            gv_user.DataBind();
        }
        catch (Exception ee)
        {

        }
    }

    protected void btn_submit_Click(object sender, EventArgs e)
    {
        try
        {
            int user_id = op.generate_id_sql("SELECT ISNULL(MAX(User_id),0) FROM tbl_User_login");
            string str_insert = @"INSERT INTO [dbo].[tbl_User_login] ([User_id],[User_name],[User_password],[User_fullname],[User_mobile],[User_email],[User_type],[User_status])VALUES (@User_id,@User_name,@User_password,@User_fullname,@User_mobile,@User_email,@User_type,@User_status)";

            sp = new SqlParameter[8];

            sp[0] = new SqlParameter("@User_id", SqlDbType.Int);
            sp[0].Value = user_id;

            sp[1] = new SqlParameter("@User_name", SqlDbType.VarChar, 50);            
            sp[1].Value = "";

            sp[2] = new SqlParameter("@User_password", SqlDbType.VarChar, 50);
            sp[2].Value = Server.HtmlEncode(txt_password.Text);

            sp[3] = new SqlParameter("@User_fullname", SqlDbType.VarChar, 100);
            sp[3].Value = Server.HtmlEncode(txt_full_name.Text);

            sp[4] = new SqlParameter("@User_mobile", SqlDbType.VarChar, 50);
            sp[4].Value = Server.HtmlEncode(txt_mobile_number.Text);

            sp[5] = new SqlParameter("@User_email", SqlDbType.VarChar, 200);
            sp[5].Value = Server.HtmlEncode(txt_emailid.Text);

            sp[6] = new SqlParameter("@User_type", SqlDbType.VarChar, 50);
            sp[6].Value = Server.HtmlEncode(ddl_user_type.SelectedValue);

            sp[7] = new SqlParameter("@User_status", SqlDbType.VarChar, 50);
            sp[7].Value = Server.HtmlEncode(ddl_user_status.SelectedValue);

            SqlHelper.ExecuteNonQuery(Connection.My_Connection(), CommandType.Text, str_insert, sp);            
          
            foreach (GridViewRow row in gv_Course.Rows)
            {
                if (row.RowType == DataControlRowType.DataRow)
                {
                    CheckBox chkRow = (row.Cells[0].FindControl("chk_course") as CheckBox);
                    if (chkRow.Checked)
                    {
                        string courseid = gv_Course.DataKeys[row.RowIndex].Values["CourseId"].ToString();

                        string str_insert_course = @"INSERT INTO [tbl_User_Course] ([User_id] ,[CourseId]) VALUES (@User_id ,@CourseId)";

                        SqlParameter[] sp1 = new SqlParameter[2];

                        sp1[0] = new SqlParameter("@User_id", SqlDbType.Int);
                        sp1[0].Value = Convert.ToInt32(user_id);

                        sp1[1] = new SqlParameter("@CourseId", SqlDbType.Int);
                        sp1[1].Value = Convert.ToInt32(courseid);

                        SqlHelper.ExecuteNonQuery(Connection.My_Connection(), CommandType.Text, str_insert_course, sp1);
                    }
                }
            }
            ScriptManager.RegisterClientScriptBlock(this, this.GetType(), "", "alert('User Added Successfully')", true);
            ClearMyPage();
        }
        catch (Exception ee)
        {

        }
    }

    protected void btn_edit_Click(object sender, EventArgs e)
    {
        try
        {
            string str_update = @"UPDATE [dbo].[tbl_User_login] SET  [User_name]=@User_name,[User_password]=@User_password,[User_fullname]=@User_fullname,[User_mobile]=@User_mobile,[User_email]=@User_email,[User_type]=@User_type,[User_status]=@User_status  WHERE [User_id] = @User_id";
            
            sp = new SqlParameter[8];

            sp[0] = new SqlParameter("@User_name", SqlDbType.VarChar, 50);
            sp[0].Value = "";

            sp[1] = new SqlParameter("@User_password", SqlDbType.VarChar, 50);
            sp[1].Value = Server.HtmlEncode(txt_password.Text);

            sp[2] = new SqlParameter("@User_fullname", SqlDbType.VarChar, 100);
            sp[2].Value = Server.HtmlEncode(txt_full_name.Text);

            sp[3] = new SqlParameter("@User_mobile", SqlDbType.VarChar, 50);
            sp[3].Value = Server.HtmlEncode(txt_mobile_number.Text);

            sp[4] = new SqlParameter("@User_email", SqlDbType.VarChar, 200);
            sp[4].Value = Server.HtmlEncode(txt_emailid.Text);

            sp[5] = new SqlParameter("@User_type", SqlDbType.VarChar, 50);
            sp[5].Value = Server.HtmlEncode(ddl_user_type.SelectedValue);

            sp[6] = new SqlParameter("@User_status", SqlDbType.VarChar, 50);
            sp[6].Value = Server.HtmlEncode(ddl_user_status.SelectedValue);

            sp[7] = new SqlParameter("@User_id", SqlDbType.Int);
            sp[7].Value = Convert.ToInt32(lbl_id.Text);

            SqlHelper.ExecuteNonQuery(Connection.My_Connection(), CommandType.Text, str_update, sp);

            

            SqlHelper.ExecuteNonQuery(Connection.My_Connection(), CommandType.Text, "delete from tbl_User_Course where User_id=" + lbl_id.Text + "");

            foreach (GridViewRow row in gv_Course.Rows)
            {
                if (row.RowType == DataControlRowType.DataRow)
                {
                    CheckBox chkRow = (row.Cells[0].FindControl("chk_course") as CheckBox);
                    if (chkRow.Checked)
                    {
                        string courseid = gv_Course.DataKeys[row.RowIndex].Values["CourseId"].ToString();

                        string str_insert_course = @"INSERT INTO [tbl_User_Course] ([CourseId] ,[User_id]) VALUES (@CourseId ,@User_id)";

                        SqlParameter[] sp1 = new SqlParameter[2];

                        sp1[0] = new SqlParameter("@CourseId", SqlDbType.Int);
                        sp1[0].Value = Convert.ToInt32(courseid);

                        sp1[1] = new SqlParameter("@User_id", SqlDbType.Int);
                        sp1[1].Value = Convert.ToInt32(lbl_id.Text);

                        SqlHelper.ExecuteNonQuery(Connection.My_Connection(), CommandType.Text, str_insert_course, sp1);
                    }
                }
            }

            ScriptManager.RegisterClientScriptBlock(this, this.GetType(), "", "alert('User Details Updated Successfully')", true);
            ClearMyPage();

        }
        catch (Exception ee)
        {

        }
    }

    protected void imgbtn_edit_Click(object sender, ImageClickEventArgs e)
    {
        ImageButton btnedit = sender as ImageButton;
        GridViewRow gvrow = (GridViewRow)btnedit.NamingContainer;
        ClearMyPage();
        lbl_id.Text = gv_user.DataKeys[gvrow.RowIndex].Values["User_id"].ToString();
        txt_password.Text = gv_user.DataKeys[gvrow.RowIndex].Values["User_password"].ToString();
        txt_full_name.Text = gv_user.DataKeys[gvrow.RowIndex].Values["User_fullname"].ToString();
        txt_mobile_number.Text = gv_user.DataKeys[gvrow.RowIndex].Values["User_mobile"].ToString();
        txt_emailid.Text = gv_user.DataKeys[gvrow.RowIndex].Values["User_email"].ToString();
        ddl_user_type.SelectedValue = gv_user.DataKeys[gvrow.RowIndex].Values["User_type"].ToString();
        ddl_user_status.SelectedValue = gv_user.DataKeys[gvrow.RowIndex].Values["User_status"].ToString();
        
        DataTable dt_course = SqlHelper.ExecuteDataTable(Connection.My_Connection(), CommandType.Text, "SELECT [CourseId] ,[User_id] FROM [tbl_User_Course] WHERE [User_id]=" + lbl_id.Text + "");

        foreach (GridViewRow row in gv_Course.Rows)
        {
            if (row.RowType == DataControlRowType.DataRow)
            {
                CheckBox chkRow = (row.Cells[0].FindControl("chk_course") as CheckBox);

                for (int i = 0; i < dt_course.Rows.Count; i++)
                {
                    string courseid = gv_Course.DataKeys[row.RowIndex].Values["CourseId"].ToString();

                    if (courseid == dt_course.Rows[i]["CourseId"].ToString())
                    {
                        chkRow.Checked = true;
                    }
                }
            }
        }
        btn_edit.Visible = true;
        btn_submit.Visible = false;
    }
}