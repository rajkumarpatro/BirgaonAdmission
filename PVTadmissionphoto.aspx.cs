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

public partial class PVTadmissionphoto : System.Web.UI.Page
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
                Response.Redirect("PVTadmissionindex.aspx");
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

            string str_query = "select REGISTRATION_ID,PHOTOPATH,SIGNPATH from TBL_PVT_REGISTRATION where REGISTRATION_ID=@REGISTRATION_ID";

            DataTable dt_exist = SqlHelper.ExecuteDataTable(Connection.My_Connection(), CommandType.Text, str_query, sp);

            if (dt_exist.Rows.Count > 0)
            {
                //uncomment if photo and sign both required
                //if (dt_exist.Rows[0]["PHOTOPATH"].ToString() != "" && dt_exist.Rows[0]["SIGNPATH"].ToString() != "")
                if (dt_exist.Rows[0]["PHOTOPATH"].ToString() != "")
                    {
                    btn_next.Visible = true;
                }
                else
                {
                    btn_next.Visible = false;
                }

                if (dt_exist.Rows[0]["PHOTOPATH"].ToString() != "")
                {
                    fileuploadphoto.Visible = false;
                    img_photo.ImageUrl = dt_exist.Rows[0]["PHOTOPATH"].ToString();
                    btn_submitphoto.Visible = false;
                    btn_submitsign.Visible = true;
                    img_photo.Visible = true;
                    btn_changephoto.Visible = true;
                }
                else
                {
                    fileuploadphoto.Visible = true;
                    img_photo.Visible = false;
                    btn_submitphoto.Visible = true;
                    btn_submitsign.Visible = false;
                    btn_changephoto.Visible = false;
                }

                if (dt_exist.Rows[0]["SIGNPATH"].ToString() != "")
                {
                    fileuploadsign.Visible = false;
                    img_sign.ImageUrl = dt_exist.Rows[0]["SIGNPATH"].ToString();
                    btn_submitsign.Visible = false;
                    img_sign.Visible = true;
                    btn_changesign.Visible = true;
                }
                else
                {
                    fileuploadsign.Visible = true;
                    img_sign.Visible = false;
                    if (btn_submitphoto.Visible == true)
                    {
                        btn_submitsign.Visible = false;
                    }
                    else
                    {
                        btn_submitsign.Visible = true;
                    }

                    btn_changesign.Visible = false;
                }
            }
            else
            {
                Response.Redirect("PVTadmissionindex.aspx");
            }
        }
        catch (Exception ee)
        {
            Response.Redirect("PVTadmissionindex.aspx");
        }
    }

    protected int ValidatePhotoSubmit()
    {
        if (!fileuploadphoto.HasFile)
        {
            ScriptManager.RegisterClientScriptBlock(this, this.GetType(), "", "alert('First Choose Passport Photo then Click on Upload Photo')", true);
            return (0);
        }
        else
        {
            return (1);
        }
    }

    protected int ValidateSignSubmit()
    {
        if (!fileuploadsign.HasFile)
        {
            ScriptManager.RegisterClientScriptBlock(this, this.GetType(), "", "alert('First Choose Signature Photo then Click on Upload Sign')", true);
            return (0);
        }

        else
        {
            return (1);
        }
    }

    protected void btn_submitphoto_Click(object sender, EventArgs e)
    {
        if (ValidatePhotoSubmit() == 1)
        {
            try
            {
                string rid = uiHelper.Decrypt(Request.QueryString["rid"]);

                string picname = System.IO.Path.GetFileName(fileuploadphoto.PostedFile.FileName);
                string picext = System.IO.Path.GetExtension(fileuploadphoto.PostedFile.FileName).ToLower();
                int filesize = fileuploadphoto.PostedFile.ContentLength;

                if ((filesize / 1024) > 200)
                {
                    ScriptManager.RegisterClientScriptBlock(this, this.GetType(), "", "alert('File size exceeds 200KB')", true);
                }
                else
                {
                    string saveLocation = sql_operations.EnabledYear().ToString() + "/" + rid +"_Photo" + picext;
                    fileuploadphoto.PostedFile.SaveAs(MapPath(saveLocation));

                    string str_photo = "UPDATE [dbo].[TBL_PVT_REGISTRATION] SET[PHOTOPATH] = @PHOTOPATH WHERE [REGISTRATION_ID] = @REGISTRATION_ID";

                    sp = new SqlParameter[2];
                    sp[0] = new SqlParameter("@PHOTOPATH", SqlDbType.VarChar, 50);
                    sp[0].Value = Server.HtmlEncode(saveLocation);

                    sp[1] = new SqlParameter("@REGISTRATION_ID", SqlDbType.Int);
                    sp[1].Value = Convert.ToInt32(rid);

                    SqlHelper.ExecuteNonQuery(Connection.My_Connection(), CommandType.Text, str_photo, sp);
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
    protected void btn_submitsign_Click(object sender, EventArgs e)
    {
        if (ValidateSignSubmit() == 1)
        {
            try
            {
                string rid = uiHelper.Decrypt(Request.QueryString["rid"]);

                string picname = System.IO.Path.GetFileName(fileuploadsign.PostedFile.FileName);
                string picext = System.IO.Path.GetExtension(fileuploadsign.PostedFile.FileName).ToLower();
                int filesize = fileuploadsign.PostedFile.ContentLength;

                if ((filesize / 1024) > 200)
                {
                    ScriptManager.RegisterClientScriptBlock(this, this.GetType(), "", "alert('File size exceeds 200KB')", true);
                }
                else
                {
                    string saveLocation = sql_operations.EnabledYear().ToString() + "/" + rid + "_Sign" + picext;
                    fileuploadsign.PostedFile.SaveAs(MapPath(saveLocation));

                    string str_photo = "UPDATE [dbo].[TBL_PVT_REGISTRATION] SET [SIGNPATH] = @SIGNPATH WHERE [REGISTRATION_ID] = @REGISTRATION_ID";

                    sp = new SqlParameter[2];
                    sp[0] = new SqlParameter("@SIGNPATH", SqlDbType.VarChar, 50);
                    sp[0].Value = Server.HtmlEncode(saveLocation);

                    sp[1] = new SqlParameter("@REGISTRATION_ID", SqlDbType.Int);
                    sp[1].Value = Convert.ToInt32(rid);

                    SqlHelper.ExecuteNonQuery(Connection.My_Connection(), CommandType.Text, str_photo, sp);
                    CheckExist(rid);
                }
            }
            catch (Exception ee)
            {
                Console.Write("Error on Uploading Sign " + ee.Message + "");
                ScriptManager.RegisterClientScriptBlock(this, this.GetType(), "", "alert('Error on Uploading Sign " + ee.Message + "')", true);
            }
        }
    }

    protected void btn_next_Click(object sender, EventArgs e)
    {
        string rid = uiHelper.Decrypt(Request.QueryString["rid"]);
        sp = new SqlParameter[1];
        sp[0] = new SqlParameter("@REGISTRATION_ID", SqlDbType.Int);
        sp[0].Value = Convert.ToInt32(rid);

        SqlHelper.ExecuteNonQuery(Connection.My_Connection(), CommandType.Text, "UPDATE [dbo].[TBL_PVT_REGISTRATION] SET REGISTRATION_STATUS='C' WHERE [REGISTRATION_ID] = @REGISTRATION_ID", sp);
        Response.Redirect("PVTadmissionform_print.aspx?rid=" + (uiHelper.encrypt(uiHelper.Decrypt(Request.QueryString["rid"]))));
    }

    protected void btn_changephoto_Click(object sender, EventArgs e)
    {
        fileuploadphoto.Visible = true;
        img_photo.Visible = false;
        btn_submitphoto.Visible = true;
        btn_changephoto.Visible = false;
    }
    protected void btn_changesign_Click(object sender, EventArgs e)
    {
        fileuploadsign.Visible = true;
        img_sign.Visible = false;
        btn_submitsign.Visible = true;
        btn_changesign.Visible = false;
    }
}