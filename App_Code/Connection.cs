using System;
using System.Data;
using System.Configuration;
using System.Web;
using System.Web.Security;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Web.UI.WebControls.WebParts;
using System.Web.UI.HtmlControls;

/// <summary>
/// Summary description for Connection
/// </summary>
public class Connection
{
    public Connection()
    {

    }
    public static string My_Connection()
    {
        return ConfigurationManager.AppSettings["connect"].ToString();
    }

    public static string paymentKey()
    {
        return ConfigurationManager.AppSettings["paymentKey"].ToString();
    }

    public static string paymentSecret()
    {
        return ConfigurationManager.AppSettings["paymentSecret"].ToString();
    }

    public static string workMode()
    {
        return ConfigurationManager.AppSettings["workmode"].ToString();
    }
    public static string getDatabase()
    {
        return ConfigurationManager.AppSettings["database"].ToString();
    }
}
