using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.IO;
using System.Linq;
using System.Security.Cryptography;
using System.Text;
using System.Web;
using System.Web.UI.HtmlControls;
using System.Web.UI.WebControls;
using System.Web.UI;
using System.Data;
using System.Globalization;

/// <summary>
/// Summary description for Utilities
/// </summary>
/// 

public enum MessageType
{
    Success=1,
    Info=2,
    Warning=3,
    Danger=4
}
public class Utilities
{
    public Utilities()
    {
        //
        // TODO: Add constructor logic here
        //
    }
    public static string DataSourceToTable(DataTable dt,string[] actionColumns)
    {
        string table = @"  <table class='table table-bordered table-striped table-hover js-basic-example dataTable'>
                                <thead>
                                    <tr>";
        foreach (DataColumn column in dt.Columns)
        {       
            table += @"<th>" + column.ColumnName + "</th>";
        }
        if (actionColumns.Length < 0)
        {

        }
        table += "</tr></thead>";
        table += "<tbody>";
        foreach (DataRow dr in dt.Rows)
        {
            table += "<tr>";
            foreach (DataColumn dc in dt.Columns)
            {
                table += "<td>" + dr[dc] + "</td>";
            }
            table += "</tr>";
        }
        return table;
    }

    public static string getSqlServerCompatibleDate(DateTime date)
    {
        string sysUIFormat = CultureInfo.CurrentCulture.DateTimeFormat.ShortDatePattern;
        DateTime dt = DateTime.ParseExact(date.ToShortDateString(), sysUIFormat, CultureInfo.InvariantCulture);

        int year = dt.Year;
        int month = dt.Month;
        int day = dt.Day;
        return year + "-" + month.ToString("D2") + "-" + day.ToString("D2");
    }

    public static string SaveFileUpload(FileUpload fileupload,string location,string filename)
    {
        Page page = HttpContext.Current.Handler as Page;
        string savefolder = page.ResolveUrl("~/" + location) ;
        CreateFolderIfNotExists(savefolder, page);
        string saveLocation = savefolder +"/"+ filename;
        fileupload.PostedFile.SaveAs(page.MapPath(saveLocation));
        return saveLocation;
    }

    private static void CreateFolderIfNotExists(string folder,Page page)
    {
        if (!Directory.Exists(page.MapPath(folder)))
        {
            Directory.CreateDirectory(page.MapPath(folder));
        }
    }

    public static object getNextId(string tableName,string columnID)
    {       
        string sql = "select isnull(max("+columnID+"),0)+1 from "+tableName;
        return SqlHelper.ExecuteScalar(Connection.My_Connection(), System.Data.CommandType.Text, sql);
    }

    public static void ShowMessage(string msg, PlaceHolder placeholder,MessageType mt)
    {
        string classname = "";
        string msgtypetitle = "";
        if (mt == MessageType.Danger) {
            classname = "danger";
            msgtypetitle = "Error!";
        }
        if (mt == MessageType.Info) {
            classname = "info";
            msgtypetitle = "Heads up!";
        }
        if (mt == MessageType.Success) {
            classname = "success";
            msgtypetitle = "Success!";
        }
        if (mt == MessageType.Warning) {
            classname = "warning";
            msgtypetitle = "Warning!";
        }
        HtmlGenericControl control = new HtmlGenericControl();
        control.InnerHtml = @"<div class='alert alert-" + classname + @"'>
                                <strong>" + msgtypetitle + "</ strong > " + msg + @".
                            </ div > ";
        placeholder.Controls.Clear();
        placeholder.Controls.Add(control);
    }

    public static string Encrypt(string clearText)
    {
        string EncryptionKey = "MAKV2SPBNI99212";
        byte[] clearBytes = Encoding.Unicode.GetBytes(clearText);
        using (Aes encryptor = Aes.Create())
        {
            Rfc2898DeriveBytes pdb = new Rfc2898DeriveBytes(EncryptionKey, new byte[] { 0x49, 0x76, 0x61, 0x6e, 0x20, 0x4d, 0x65, 0x64, 0x76, 0x65, 0x64, 0x65, 0x76 });
            encryptor.Key = pdb.GetBytes(32);
            encryptor.IV = pdb.GetBytes(16);
            using (MemoryStream ms = new MemoryStream())
            {
                using (CryptoStream cs = new CryptoStream(ms, encryptor.CreateEncryptor(), CryptoStreamMode.Write))
                {
                    cs.Write(clearBytes, 0, clearBytes.Length);
                    cs.Close();
                }
                clearText = Convert.ToBase64String(ms.ToArray());
            }
        }
        return clearText;
    }

    public static void FillBrand(object id,ListBox lb)
    {
        DataTable dt = SqlHelper.ExecuteDataTable(Connection.My_Connection(), CommandType.Text, "select TyreBrandId,TyreBrandName from tbl_TyreBrand where UserId is null or UserId = " + id);
        lb.DataSource = dt;
        lb.DataValueField = "TyreBrandId";
        lb.DataTextField = "TyreBrandName";
        lb.DataBind();
    }
    

    public static string Decrypt(string cipherText)
    {
        string EncryptionKey = "MAKV2SPBNI99212";
        byte[] cipherBytes = Convert.FromBase64String(cipherText);
        using (Aes encryptor = Aes.Create())
        {
            Rfc2898DeriveBytes pdb = new Rfc2898DeriveBytes(EncryptionKey, new byte[] { 0x49, 0x76, 0x61, 0x6e, 0x20, 0x4d, 0x65, 0x64, 0x76, 0x65, 0x64, 0x65, 0x76 });
            encryptor.Key = pdb.GetBytes(32);
            encryptor.IV = pdb.GetBytes(16);
            using (MemoryStream ms = new MemoryStream())
            {
                using (CryptoStream cs = new CryptoStream(ms, encryptor.CreateDecryptor(), CryptoStreamMode.Write))
                {
                    cs.Write(cipherBytes, 0, cipherBytes.Length);
                    cs.Close();
                }
                cipherText = Encoding.Unicode.GetString(ms.ToArray());
            }
        }
        return cipherText;
    }
}