using System;

public partial class AdminLogout : System.Web.UI.Page
{
    
   

    protected void Page_Load(object sender, EventArgs e)
    {
        if (Session["admin"] != null)
        {
            Session["admin"] = null;
            Response.Redirect("~/login.aspx?CheckLogout=Logout");
        }
    }
   
}