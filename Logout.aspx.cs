using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

public partial class Logout : System.Web.UI.Page
{
    
   

    protected void Page_Load(object sender, EventArgs e)
    {
        if (Session["userdetails"] != null)
        {
            Session["userdetails"] = null;
            Session["DateRange"] = null;
            Session["DataBy"] = null;
            Session["DataByRecord"] = null;
            Response.Redirect("~/Login.aspx?CheckLogout=Logout");
        }
    }
   
}