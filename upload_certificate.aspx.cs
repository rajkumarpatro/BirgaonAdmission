using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.IO;
using System.Linq;
using System.Security.Cryptography;
using System.Text;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

public partial class upload_certificate : System.Web.UI.Page
{
    SqlParameter[] sp = null;
    UIHelper uiHelper = new UIHelper();
    sql_operations op = new sql_operations();
    SendMsg msg = new SendMsg();

    protected void Page_Load(object sender, EventArgs e)
    {
        if (!IsPostBack)
        {
            if (Request.QueryString["rid"] != null)
            {
                string rid =uiHelper.Decrypt(Request.QueryString["rid"]);

                CheckExist(rid);
            }
            else
            {               
                Response.Redirect("admissionindex.aspx");
            }
        }
    }

    protected void CheckExist(string rid)
    {
        try
        {
            sp = new SqlParameter[1];
            sp[0] = new SqlParameter("@REGISTRATION_ID", SqlDbType.Int);
            sp[0].Value = Convert.ToInt32(rid);

            string str_query = "SELECT STUDENT_NAME,HANDICAPPED_CERTIFICATE,CASTE_CERTIFICATE,GAP_CERTIFICATE,CATEGORY,GAP,PHYSICALLY,SPORTS,SPORTS_CERTIFICATE FROM TBL_REGISTRATION WHERE REGISTRATION_ID=@REGISTRATION_ID";

            DataTable dt_exist = SqlHelper.ExecuteDataTable(Connection.My_Connection(), CommandType.Text, str_query, sp);

            if (dt_exist.Rows.Count > 0)
            {
                lbl_name.Text = dt_exist.Rows[0]["STUDENT_NAME"].ToString();
                string str_handi="<h6><a href='"+dt_exist.Rows[0]["HANDICAPPED_CERTIFICATE"].ToString()+"' target='_blank'>File Uploaded</a></h6>";
                span_handi.InnerHtml=str_handi;

                string str_category="<h6><a href='"+dt_exist.Rows[0]["CASTE_CERTIFICATE"].ToString()+"' target='_blank'>File Uploaded</a></h6>";
                span_category.InnerHtml=str_category;

                string str_sports="<h6><a href='"+dt_exist.Rows[0]["GAP_CERTIFICATE"].ToString()+"' target='_blank'>File Uploaded</a></h6>";
                span_sports.InnerHtml=str_sports;

                if (dt_exist.Rows[0]["PHYSICALLY"].ToString() != "NO")
                {
                    dv_handicapped.Visible = true;

                    if (dt_exist.Rows[0]["HANDICAPPED_CERTIFICATE"].ToString() != "")
                    {
                        span_handi.Visible = true;
                        file_handi.Visible = false;
                        btn_submit_handicapped.Visible = false;
                        btn_change_handicapped.Visible = true;
                    }
                    else
                    {
                        span_handi.Visible = false;
                        file_handi.Visible = true;
                        btn_submit_handicapped.Visible = true;
                        btn_change_handicapped.Visible = false;
                    }
                }
                else
                {
                    dv_handicapped.Visible = false;
                }

                if (dt_exist.Rows[0]["CATEGORY"].ToString() != "GENERAL")
                {
                    dv_category.Visible = true;

                    if (dt_exist.Rows[0]["CASTE_CERTIFICATE"].ToString() != "")
                    {
                        span_category.Visible = true;
                        file_cast.Visible = false;
                        btn_submit_cast.Visible = false;
                        btn_change_cast.Visible = true;
                    }
                    else
                    {
                        span_category.Visible = false;
                        file_cast.Visible = true;
                        btn_submit_cast.Visible = true;
                        btn_change_cast.Visible = false;
                    }
                }
                else
                {
                    dv_category.Visible = false;
                }

                if (dt_exist.Rows[0]["SPORTS"].ToString() == "YES")
                {
                    dv_sports.Visible = true;
                    if (dt_exist.Rows[0]["SPORTS_CERTIFICATE"].ToString() != "")
                    {
                        span_sports.Visible = true;
                        file_sports.Visible = false;
                        btn_submit_sports.Visible = false;
                        btn_change_sports.Visible = true;
                    }
                    else
                    {
                        span_sports.Visible = false;
                        file_sports.Visible = true;
                        btn_submit_sports.Visible = true;
                        btn_change_sports.Visible = false;
                    }

                    dv_sports.Visible = false; //Additional Code to visible false
                }
                else
                {
                    dv_sports.Visible = false;
                }

                if (dt_exist.Rows[0]["GAP"].ToString() == "YES")
                {
                    dv_gap.Visible = true;
                    if (dt_exist.Rows[0]["GAP_CERTIFICATE"].ToString() != "")
                    {
                        span_gap.Visible = true;
                        file_gap.Visible = false;
                        btn_submit_gap.Visible = false;
                        btn_change_gap.Visible = true;
                    }
                    else
                    {
                        span_gap.Visible = false;
                        file_gap.Visible = true;
                        btn_submit_gap.Visible = true;
                        btn_change_gap.Visible = false;
                    }

                    dv_gap.Visible = false; //Additional Code to visible false
                }
                else
                {
                    dv_gap.Visible = false;
                }

                int flag = 1;
                if (dv_handicapped.Visible==true)
                {
                    if (span_handi.Visible == true)
                    {
                        flag = 1;
                    }
                    else
                    {
                        flag = 0;
                    }
                }

                if (dv_category.Visible == true && flag==1)
                {
                    if (span_category.Visible == true)
                    {
                        flag = 1;
                    }
                    else
                    {
                        flag = 0;
                    }
                }

                if (dv_sports.Visible == true && flag == 1)
                {
                    if (span_sports.Visible == true)
                    {
                        flag = 1;
                    }
                    else
                    {
                        flag = 0;
                    }
                }

                if (dv_gap.Visible == true && flag == 1)
                {
                    if (span_gap.Visible == true)
                    {
                        flag = 1;
                    }
                    else
                    {
                        flag = 0;
                    }
                }

                if (flag == 1)
                {
                    btn_next.Visible = true;
                    //ScriptManager.RegisterClientScriptBlock(this, this.GetType(), "", "alert('Now click on Submit Your Application Button')", true);
                }
                else
                {
                    btn_next.Visible = false;
                }


            }
            else
            {
                Response.Redirect("admissionindex.aspx");
            }
        }
        catch (Exception ee)
        {
            ScriptManager.RegisterClientScriptBlock(this, this.GetType(), "", "alert('Error On Load "+ee.Message+"')", true);
        }
    }

    protected int ValidateHandiSubmit()
    {
        if (!file_handi.HasFile)
        {
            ScriptManager.RegisterClientScriptBlock(this, this.GetType(), "", "alert('Your Handicapped Certificate Please Upload then Click on Submit')", true);
            return (0);
        }
        else
        {
            return (1);
        }
    }

    protected int ValidateCastSubmit()
    {
        if (!file_cast.HasFile)
        {
            ScriptManager.RegisterClientScriptBlock(this, this.GetType(), "", "alert('Your Cast Certificate Please Upload then Click on Submit')", true);
            return (0);
        }

        else
        {
            return (1);
        }
    }
    protected int ValidateSportsSubmit()
    {
        if (!file_sports.HasFile)
        {
            ScriptManager.RegisterClientScriptBlock(this, this.GetType(), "", "alert('Your NCC/NSS/SPORTS/OTHER Certificate Please Upload then Click on Submit')", true);
            return (0);
        }

        else
        {
            return (1);
        }
    }

    protected int ValidateGapSubmit()
    {
        if (!file_gap.HasFile)
        {
            ScriptManager.RegisterClientScriptBlock(this, this.GetType(), "", "alert('Your Gap Certificate Please Upload then Click on Submit')", true);
            return (0);
        }

        else
        {
            return (1);
        }
    }
    protected void btn_change_handicapped_Click(object sender, EventArgs e)
    {
        try
        {
            string rid = uiHelper.Decrypt(Request.QueryString["rid"]);
            string str_handi = "UPDATE [dbo].[TBL_REGISTRATION] SET [HANDICAPPED_CERTIFICATE] = @HANDICAPPED_CERTIFICATE WHERE [REGISTRATION_ID] = @REGISTRATION_ID";

            sp = new SqlParameter[2];
            sp[0] = new SqlParameter("@HANDICAPPED_CERTIFICATE", SqlDbType.VarChar, 200);
            sp[0].Value = "";

            sp[1] = new SqlParameter("@REGISTRATION_ID", SqlDbType.Int);
            sp[1].Value = Convert.ToInt32(rid);

            SqlHelper.ExecuteNonQuery(Connection.My_Connection(), CommandType.Text, str_handi, sp);
            CheckExist(rid);
        }
        catch (Exception ee)
        {
            ScriptManager.RegisterClientScriptBlock(this, this.GetType(), "", "alert('Error on Change Handicapped Certificate" + ee.Message + "')", true);
        }
    }

    protected void btn_submit_handicapped_Click(object sender, EventArgs e)
    {
        if (ValidateHandiSubmit() == 1)
        {
            try
            {
                string rid = uiHelper.Decrypt(Request.QueryString["rid"]);

                string picname = System.IO.Path.GetFileName(file_handi.PostedFile.FileName);
                string picext = System.IO.Path.GetExtension(file_handi.PostedFile.FileName).ToLower();
                int filesize = file_handi.PostedFile.ContentLength;

                if ((filesize / 1024) > 1000)
                {
                    ScriptManager.RegisterClientScriptBlock(this, this.GetType(), "", "alert('File size exceeds 1MB')", true);
                }
                else
                {
                    string saveLocation = sql_operations.EnabledYear().ToString()+"/" + rid+"H" + picext;
                    file_handi.PostedFile.SaveAs(MapPath(saveLocation));

                    string str_handi = "UPDATE [dbo].[TBL_REGISTRATION] SET [HANDICAPPED_CERTIFICATE] = @HANDICAPPED_CERTIFICATE WHERE [REGISTRATION_ID] = @REGISTRATION_ID";

                    sp = new SqlParameter[2];
                    sp[0] = new SqlParameter("@HANDICAPPED_CERTIFICATE", SqlDbType.VarChar, 200);
                    sp[0].Value = Server.HtmlEncode(saveLocation);

                    sp[1] = new SqlParameter("@REGISTRATION_ID", SqlDbType.Int);
                    sp[1].Value = Convert.ToInt32(rid);

                    SqlHelper.ExecuteNonQuery(Connection.My_Connection(), CommandType.Text, str_handi, sp);
                    ScriptManager.RegisterClientScriptBlock(this, this.GetType(), "", "alert('File Uploaded Successfully')", true);
                    CheckExist(rid);
                }
            }
            catch (Exception ee)
            {
                Console.Write("Error on Uploading Photo " + ee.Message + "");
                ScriptManager.RegisterClientScriptBlock(this, this.GetType(), "", "alert('Error on Uploading Photo "+ee.Message+"')", true);
            }
        }
    }
    protected void btn_change_cast_Click(object sender, EventArgs e)
    {
        try
        {
            string rid = uiHelper.Decrypt(Request.QueryString["rid"]);
            string str_handi = "UPDATE [dbo].[TBL_REGISTRATION] SET [CASTE_CERTIFICATE] = @CASTE_CERTIFICATE WHERE [REGISTRATION_ID] = @REGISTRATION_ID";

            sp = new SqlParameter[2];
            sp[0] = new SqlParameter("@CASTE_CERTIFICATE", SqlDbType.VarChar, 200);
            sp[0].Value = "";

            sp[1] = new SqlParameter("@REGISTRATION_ID", SqlDbType.Int);
            sp[1].Value = Convert.ToInt32(rid);

            SqlHelper.ExecuteNonQuery(Connection.My_Connection(), CommandType.Text, str_handi, sp);
            CheckExist(rid);
        }
        catch (Exception ee)
        {
            ScriptManager.RegisterClientScriptBlock(this, this.GetType(), "", "alert('Error on Change Cast Certificate" + ee.Message + "')", true);
        }
    }
    protected void btn_submit_cast_Click(object sender, EventArgs e)
    {
        if (ValidateCastSubmit() == 1)
        {
            try
            {
                string rid = uiHelper.Decrypt(Request.QueryString["rid"]);

                string picname = System.IO.Path.GetFileName(file_cast.PostedFile.FileName);
                string picext = System.IO.Path.GetExtension(file_cast.PostedFile.FileName).ToLower();
                int filesize = file_cast.PostedFile.ContentLength;

                if ((filesize / 1024) > 1000)
                {
                    ScriptManager.RegisterClientScriptBlock(this, this.GetType(), "", "alert('File size exceeds 1MB')", true);
                }
                else
                {
                    string saveLocation = sql_operations.EnabledYear().ToString()+"/" + rid + "C" + picext;
                    file_cast.PostedFile.SaveAs(MapPath(saveLocation));

                    string str_handi = "UPDATE [dbo].[TBL_REGISTRATION] SET [CASTE_CERTIFICATE] = @CASTE_CERTIFICATE WHERE [REGISTRATION_ID] = @REGISTRATION_ID";

                    sp = new SqlParameter[2];
                    sp[0] = new SqlParameter("@CASTE_CERTIFICATE", SqlDbType.VarChar, 200);
                    sp[0].Value = Server.HtmlEncode(saveLocation);

                    sp[1] = new SqlParameter("@REGISTRATION_ID", SqlDbType.Int);
                    sp[1].Value = Convert.ToInt32(rid);

                    SqlHelper.ExecuteNonQuery(Connection.My_Connection(), CommandType.Text, str_handi, sp);
                    ScriptManager.RegisterClientScriptBlock(this, this.GetType(), "", "alert('File Uploaded Successfully')", true);
                    CheckExist(rid);
                }
            }
            catch (Exception ee)
            {
                Console.Write("Error on Cast Certificate " + ee.Message + "");
                ScriptManager.RegisterClientScriptBlock(this, this.GetType(), "", "alert('Error on Cast Certificate " + ee.Message + "')", true);
            }
        }
    }
    protected void btn_change_sports_Click(object sender, EventArgs e)
    {
        try
        {
            string rid = uiHelper.Decrypt(Request.QueryString["rid"]);
            string str_handi = "UPDATE [dbo].[TBL_REGISTRATION] SET [SPORTS_CERTIFICATE] = @SPORTS_CERTIFICATE WHERE [REGISTRATION_ID] = @REGISTRATION_ID";

            sp = new SqlParameter[2];
            sp[0] = new SqlParameter("@SPORTS_CERTIFICATE", SqlDbType.VarChar, 200);
            sp[0].Value = "";

            sp[1] = new SqlParameter("@REGISTRATION_ID", SqlDbType.Int);
            sp[1].Value = Convert.ToInt32(rid);

            SqlHelper.ExecuteNonQuery(Connection.My_Connection(), CommandType.Text, str_handi, sp);
            
            CheckExist(rid);
        }
        catch (Exception ee)
        {
            ScriptManager.RegisterClientScriptBlock(this, this.GetType(), "", "alert('Error on Change NCC/NSS/SPORTS/OTHER Certificate" + ee.Message + "')", true);
        }
    }
    protected void btn_submit_sports_Click(object sender, EventArgs e)
    {
        if (ValidateSportsSubmit() == 1)
        {
            try
            {
                string rid = uiHelper.Decrypt(Request.QueryString["rid"]);

                string picname = System.IO.Path.GetFileName(file_sports.PostedFile.FileName);
                string picext = System.IO.Path.GetExtension(file_sports.PostedFile.FileName).ToLower();
                int filesize = file_sports.PostedFile.ContentLength;

                if ((filesize / 1024) > 1000)
                {
                    ScriptManager.RegisterClientScriptBlock(this, this.GetType(), "", "alert('File size exceeds 1MB')", true);
                }
                else
                {
                    string saveLocation = sql_operations.EnabledYear().ToString()+"/" + rid + "S" + picext;
                    file_sports.PostedFile.SaveAs(MapPath(saveLocation));

                    string str_handi = "UPDATE [dbo].[TBL_REGISTRATION] SET [SPORTS_CERTIFICATE] = @SPORTS_CERTIFICATE WHERE [REGISTRATION_ID] = @REGISTRATION_ID";

                    sp = new SqlParameter[2];
                    sp[0] = new SqlParameter("@SPORTS_CERTIFICATE", SqlDbType.VarChar, 200);
                    sp[0].Value = Server.HtmlEncode(saveLocation);

                    sp[1] = new SqlParameter("@REGISTRATION_ID", SqlDbType.Int);
                    sp[1].Value = Convert.ToInt32(rid);

                    SqlHelper.ExecuteNonQuery(Connection.My_Connection(), CommandType.Text, str_handi, sp);
                    ScriptManager.RegisterClientScriptBlock(this, this.GetType(), "", "alert('File Uploaded Successfully')", true);
                    CheckExist(rid);
                }
            }
            catch (Exception ee)
            {
                Console.Write("Error on NCC/NSS/SPORTS/OTHER Certificate " + ee.Message + "");
                ScriptManager.RegisterClientScriptBlock(this, this.GetType(), "", "alert('Error on NCC/NSS/SPORTS/OTHER Certificate " + ee.Message + "')", true);
            }
        }
    }

    protected void btn_change_gap_Click(object sender, EventArgs e)
    {
        try
        {
            string rid = uiHelper.Decrypt(Request.QueryString["rid"]);
            string str_handi = "UPDATE [dbo].[TBL_REGISTRATION] SET [GAP_CERTIFICATE] = @GAP_CERTIFICATE WHERE [REGISTRATION_ID] = @REGISTRATION_ID";

            sp = new SqlParameter[2];
            sp[0] = new SqlParameter("@GAP_CERTIFICATE", SqlDbType.VarChar, 200);
            sp[0].Value = "";

            sp[1] = new SqlParameter("@REGISTRATION_ID", SqlDbType.Int);
            sp[1].Value = Convert.ToInt32(rid);

            SqlHelper.ExecuteNonQuery(Connection.My_Connection(), CommandType.Text, str_handi, sp);

            CheckExist(rid);
        }
        catch (Exception ee)
        {
            ScriptManager.RegisterClientScriptBlock(this, this.GetType(), "", "alert('Error on Change Gap Certificate" + ee.Message + "')", true);
        }
    }
    protected void btn_submit_gap_Click(object sender, EventArgs e)
    {
        if (ValidateGapSubmit() == 1)
        {
            try
            {
                string rid = uiHelper.Decrypt(Request.QueryString["rid"]);

                string picname = System.IO.Path.GetFileName(file_gap.PostedFile.FileName);
                string picext = System.IO.Path.GetExtension(file_gap.PostedFile.FileName).ToLower();
                int filesize = file_gap.PostedFile.ContentLength;

                if ((filesize / 1024) > 1000)
                {
                    ScriptManager.RegisterClientScriptBlock(this, this.GetType(), "", "alert('File size exceeds 1MB')", true);
                }
                else
                {
                    string saveLocation = sql_operations.EnabledYear().ToString() + "/" + rid + "G" + picext;
                    file_gap.PostedFile.SaveAs(MapPath(saveLocation));

                    string str_handi = "UPDATE [dbo].[TBL_REGISTRATION] SET [GAP_CERTIFICATE] = @GAP_CERTIFICATE WHERE [REGISTRATION_ID] = @REGISTRATION_ID";

                    sp = new SqlParameter[2];
                    sp[0] = new SqlParameter("@GAP_CERTIFICATE", SqlDbType.VarChar, 200);
                    sp[0].Value = Server.HtmlEncode(saveLocation);

                    sp[1] = new SqlParameter("@REGISTRATION_ID", SqlDbType.Int);
                    sp[1].Value = Convert.ToInt32(rid);

                    SqlHelper.ExecuteNonQuery(Connection.My_Connection(), CommandType.Text, str_handi, sp);
                    ScriptManager.RegisterClientScriptBlock(this, this.GetType(), "", "alert('File Uploaded Successfully')", true);
                    CheckExist(rid);
                }
            }
            catch (Exception ee)
            {
                Console.Write("Error on NCC/NSS/gap/OTHER Certificate " + ee.Message + "");
                ScriptManager.RegisterClientScriptBlock(this, this.GetType(), "", "alert('Error on NCC/NSS/gap/OTHER Certificate " + ee.Message + "')", true);
            }
        }
    }
    protected void btn_next_Click(object sender, EventArgs e)
    {
        Response.Redirect("uploadphoto.aspx?rid=" + (uiHelper.encrypt(uiHelper.Decrypt(Request.QueryString["rid"]))));
        
    }
    protected void btn_back_Click(object sender, EventArgs e)
    {
        Response.Redirect("UG_admissionform_Details.aspx?rid=" + (uiHelper.encrypt(uiHelper.Decrypt(Request.QueryString["rid"]))));        
    }
    
   
}