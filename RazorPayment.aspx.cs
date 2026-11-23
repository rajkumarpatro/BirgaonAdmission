using Razorpay.Api;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

public partial class RazorPayment : System.Web.UI.Page
{
    public string orderId;
    public string studentName;
    public string description;
    protected void Page_Load(object sender, EventArgs e)
    {
        Dictionary<string, object> input = new Dictionary<string, object>();
        input.Add("amount", 100); // this amount should be same as transaction amount
        input.Add("currency", "INR");
        input.Add("receipt", "12121");
        input.Add("payment_capture", 1);

        //test Mode
        string key = "rzp_test_xwUpKAV6m71kUq";
        string secret = "ShgMXDprdXc8Uf13e2pzsUWq";

        ////live Mode
        //string key = "rzp_live_xNKurYUrLVeRiV";
        //string secret = "FVbpiZdqltIPCTEn6gWnSm57";

        System.Net.ServicePointManager.SecurityProtocol = System.Net.SecurityProtocolType.Tls12;
        RazorpayClient client = new RazorpayClient(key, secret);

        Razorpay.Api.Order order = client.Order.Create(input);
        orderId = order["id"].ToString();
        studentName = "Rajkumar";
        description = "testing";


    }
}