using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Security.Cryptography;
using System.Text;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

public partial class uploadphoto : System.Web.UI.Page
{
    SqlParameter[] sp = null;
    UIHelper uiHelper = new UIHelper();
    sql_operations op = new sql_operations();
    SendMsg msg = new SendMsg();
    string saveLocation;
    protected void Page_Load(object sender, EventArgs e)
    {
        if (!IsPostBack)
        {
            if (Request.QueryString["rid"] != null)
            {
                string rid = uiHelper.Decrypt(Request.QueryString["rid"]);
                lbl_id.Text = rid;
                CheckExist(rid);
            }
            else
            {
                Response.Redirect("Dashboard.aspx");
            }

            //lbl_id.Text = "1001";
            //CheckExist(lbl_id.Text);
        }
    }

    protected void btn_changephoto_Click(object sender, EventArgs e)
    {
        fileuploadphoto.Visible = true;

        string filePath = Server.MapPath(imgCropped.ImageUrl);

        //Check if file exists on the path i.e. in the UploadedImages folder.
        if (File.Exists(filePath))
        {
            File.Delete(filePath);
        }

        imgCropped.ImageUrl = "";
        btnUpload.Visible = true;
        btn_rotateleft.Visible = true;
        btn_changephoto.Visible = false;
    }
    protected void CheckExist(string rid)
    {
        try
        {
            sp = new SqlParameter[1];
            sp[0] = new SqlParameter("@REGISTRATION_ID", SqlDbType.Int);
            sp[0].Value = Convert.ToInt32(rid);

            string str_query = "select REGISTRATION_ID,PHOTOPATH from TBL_REGISTRATION where REGISTRATION_ID=@REGISTRATION_ID";

            DataTable dt_exist = SqlHelper.ExecuteDataTable(Connection.My_Connection(), CommandType.Text, str_query, sp);

            if (dt_exist.Rows.Count > 0)
            {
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
                    imgCropped.ImageUrl = dt_exist.Rows[0]["PHOTOPATH"].ToString();
                    btnUpload.Visible = false;
                    btn_rotateleft.Visible = false;
                    imgCropped.Visible = true;
                    btn_changephoto.Visible = true;
                }
                else
                {
                    fileuploadphoto.Visible = true;
                    imgCropped.Visible = false;
                    btnUpload.Visible = true;
                    btn_rotateleft.Visible = true;
                    btn_changephoto.Visible = false;
                }
            }
            else
            {
                Response.Redirect("Dashboard.aspx");
            }
        }
        catch (Exception ee)
        {
            Response.Redirect("Dashboard.aspx");
        }
    }

    protected void btn_next_Click(object sender, EventArgs e)
    {
        Response.Redirect("admissionform_print.aspx?rid=" + uiHelper.encrypt(lbl_id.Text));
    }

    protected void btnUpload_Click(object sender, EventArgs e)
    {
        string fileName = string.Empty;
        string filePath = string.Empty;
        string extension = string.Empty;
        try
        {
            //Check if Fileupload control has file in it
            if (fileuploadphoto.HasFile)
            {
                // Get selected image extension
                extension = Path.GetExtension(fileuploadphoto.FileName).ToLower();
                //Check image is of valid type or not
                if (extension == ".jpg" || extension == ".jpeg" || extension == ".png" || extension == ".gif" || extension == ".bmp")
                {


                    int filesize = fileuploadphoto.PostedFile.ContentLength;

                    if ((filesize / 1024) > 1000)
                    {
                        ScriptManager.RegisterClientScriptBlock(this, this.GetType(), "", "alert('File size exceeds 1MB')", true);
                    }
                    else
                    {
                        //Custom Code

                        string rid = lbl_id.Text;

                        string picname = System.IO.Path.GetFileName(fileuploadphoto.PostedFile.FileName);
                        string picext = System.IO.Path.GetExtension(fileuploadphoto.PostedFile.FileName).ToLower();

                        Random rndm = new Random();

                        string saveLocation = "Registration/delete" + rndm.Next() + rid + picext;

                        Stream strm = fileuploadphoto.PostedFile.InputStream;
                        System.Drawing.Image img = System.Drawing.Image.FromStream(strm);
                        int imgheight = img.Height;
                        int imgwidth = img.Width;


                        var targetFile = Server.MapPath(saveLocation);
                        double test = Convert.ToDouble(600) / Convert.ToDouble(imgwidth);
                        double scaleFactor = Math.Round(test, 2);
                        op.GenerateThumbnails(scaleFactor, strm, targetFile);

                        //fileuploadphoto.PostedFile.SaveAs(MapPath(saveLocation));
                        pnlCrop.Visible = true;
                        imgToCrop.ImageUrl = saveLocation;
                    }
                }
                else
                {
                    lblMsg.Text = "Please select jpg, jpeg, png, gif or bmp file only";
                }
            }
            else
            {
                lblMsg.Text = "Please select file to upload";
            }
        }
        catch (Exception ex)
        {
            lblMsg.Text = "Oops!! error occured : " + ex.Message.ToString();
        }
        finally
        {
            extension = string.Empty;
            fileName = string.Empty;
            filePath = string.Empty;
        }
    }

    protected void btn_rotateleft_Click(object sender, EventArgs e)
    {
        try
        {
            string fileext = Path.GetExtension(imgToCrop.ImageUrl);

            Bitmap temp = (Bitmap)Bitmap.FromFile(Server.MapPath(imgToCrop.ImageUrl));
            Bitmap bmap = (Bitmap)temp.Clone();

            bmap.RotateFlip(RotateFlipType.Rotate90FlipNone);

            Bitmap _current = (Bitmap)bmap.Clone();
            Random rndm = new Random();
            string saveLocation = "Registration/delete" + rndm.Next() + lbl_id.Text + fileext;
            Random rnd = new Random();
            int a = rnd.Next();
            _current.Save(Server.MapPath(saveLocation));
            imgToCrop.ImageUrl = saveLocation;
        }
        catch (Exception ee)
        {
            lblMsg.Text = "Oops!! error occured : " + ee.Message.ToString();
        }
    }

    protected void btn_skip_photo_Click(object sender, EventArgs e)
    {
        try
        {
            string PHOTOPATHpath = "";
            string rid = lbl_id.Text;

            if (!fileuploadphoto.HasFile)//check file exsit or not
            {
                PHOTOPATHpath = "images/no_image.png";
            }


            string str_PHOTOPATH = "UPDATE [dbo].[TBL_REGISTRATION] SET[PHOTOPATH] = @PHOTOPATH WHERE [REGISTRATION_ID] = @REGISTRATION_ID";

            sp = new SqlParameter[2];
            sp[0] = new SqlParameter("@PHOTOPATH", SqlDbType.NVarChar, 200);
            sp[0].Value = Server.HtmlEncode(PHOTOPATHpath);

            sp[1] = new SqlParameter("@REGISTRATION_ID", SqlDbType.Int);
            sp[1].Value = Convert.ToInt32(rid);

            SqlHelper.ExecuteNonQuery(Connection.My_Connection(), CommandType.Text, str_PHOTOPATH, sp);

            Response.Redirect("admissionform_print.aspx?rid=" + uiHelper.encrypt(lbl_id.Text));
        }
        catch (Exception ee)
        {
            lblMsg.Text = "Oops!! error occured : " + ee.Message.ToString();
        }
    }



    protected void btnCrop_Click(object sender, EventArgs e)
    {
        string croppedFileName = string.Empty;
        string croppedFilePath = string.Empty;
        //get uploaded image name
        string fileName = Path.GetFileName(imgToCrop.ImageUrl);
        string fileext = Path.GetExtension(imgToCrop.ImageUrl);
        //get uploaded image path
        string filePath = Server.MapPath(imgToCrop.ImageUrl);

        //Check if file exists on the path i.e. in the UploadedImages folder.
        if (File.Exists(filePath))
        {
            //Get the image from UploadedImages folder.
            System.Drawing.Image orgImg = System.Drawing.Image.FromFile(filePath);
            //Get user selected cropped area
            //Convert.ToInt32(String.Format("{0:0.##}", YCoordinate.Value)),

            Rectangle areaToCrop = new Rectangle(
            Convert.ToInt32(XCoordinate.Value),
            Convert.ToInt32(YCoordinate.Value),
            Convert.ToInt32(Width.Value),
            Convert.ToInt32(Height.Value));
            try
            {

                Bitmap bitMap = new Bitmap(areaToCrop.Width, areaToCrop.Height);
                //Create graphics object for alteration
                using (Graphics g = Graphics.FromImage(bitMap))
                {
                    //Draw image to screen
                    g.DrawImage(orgImg, new Rectangle(0, 0, bitMap.Width, bitMap.Height), areaToCrop, GraphicsUnit.Pixel);
                }

                //Custom Code

                string rid = lbl_id.Text;

                Random rndm = new Random();

                //name the cropped image
                croppedFileName = rid + "_PHOTOPATH_" + rndm.Next() + fileext;
                //Create path to store the cropped image
                croppedFilePath = Path.Combine(Server.MapPath("~/Registration"), croppedFileName);
                //save cropped image in folder
                bitMap.Save(croppedFilePath);
                orgImg.Dispose();
                bitMap = null;
                //Now you can delete the original uploaded image from folder                
                File.Delete(filePath);
                //Hide the panel
                pnlCrop.Visible = false;
                //Show success message in label
                lblMsg.ForeColor = Color.Green;
                lblMsg.Text = "Image cropped and saved successfully";

                //Show cropped image
                imgCropped.ImageUrl = "~/Registration/" + croppedFileName;

                //Show Reset button
                //btnReset.Visible = true;

                string saveLocation = "Registration/" + croppedFileName;

                string str_PHOTOPATH = "UPDATE [dbo].[TBL_REGISTRATION] SET[PHOTOPATH] = @PHOTOPATH WHERE [REGISTRATION_ID] = @REGISTRATION_ID";

                sp = new SqlParameter[2];
                sp[0] = new SqlParameter("@PHOTOPATH", SqlDbType.VarChar, 50);
                sp[0].Value = Server.HtmlEncode(saveLocation);

                sp[1] = new SqlParameter("@REGISTRATION_ID", SqlDbType.Int);
                sp[1].Value = Convert.ToInt32(rid);

                SqlHelper.ExecuteNonQuery(Connection.My_Connection(), CommandType.Text, str_PHOTOPATH, sp);
                CheckExist(rid);
            }
            catch (Exception ex)
            {
                lblMsg.Text = "Oops!! error occured : " + ex.Message.ToString();
            }
            finally
            {
                fileName = string.Empty;
                filePath = string.Empty;
                croppedFileName = string.Empty;
                croppedFilePath = string.Empty;
            }
        }

    }
    protected void btnReset_Click(object sender, EventArgs e)
    {
        imgCropped.ImageUrl = "";
        lblMsg.Text = string.Empty;
        btnReset.Visible = false;
    }
}