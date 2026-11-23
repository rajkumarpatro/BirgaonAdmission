<%@ Page Language="C#" AutoEventWireup="true" CodeFile="RazorPayment.aspx.cs" Inherits="RazorPayment" %>

<!DOCTYPE html>

<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
        <title>Razorpay .Net Sample App</title>
        <form action="RazorCharge.aspx" method="post" name="razorpayForm">
            <input id="razorpay_payment_id" type="hidden" name="razorpay_payment_id" />
            <input id="razorpay_order_id" type="hidden" name="razorpay_order_id" />
            <input id="razorpay_signature" type="hidden" name="razorpay_signature" />
        </form>
    </head>

    <body>
        <button id="rzp-button1">Pay with Razorpay</button>
        <script src="https://checkout.razorpay.com/v1/checkout.js"></script>
        <script>
            var orderId = "<%= orderId %>"
            
            var options = {
                "name": "<%= studentName %>",
                "description": "<%= description %>",
                "order_id": orderId,
                "image": "https://www.snkp.ac.in/images/onlylogo.png",
                "prefill": {
                    "name": "Daft Punk",
                    "email": "customer@merchant.com",
                    "contact": "+919999999999",
                },
                "notes": {
                    "address": "Hello World",
                    "merchant_order_id": "12312321",
                    "class": "B.A. 1st Year",
                },
                "theme": {
                    "color": "#5d89e5"
                }
            }
            // Boolean whether to show image inside a white frame. (default: true)
            options.theme.image_padding = false;
            options.handler = function (response) {
                document.getElementById('razorpay_payment_id').value = response.razorpay_payment_id;
                document.getElementById('razorpay_order_id').value = orderId;
                document.getElementById('razorpay_signature').value = response.razorpay_signature;
                document.razorpayForm.submit();
            };
            options.modal = {
                ondismiss: function () {
                    console.log("This code runs when the popup is closed");
                },
                // Boolean indicating whether pressing escape key 
                // should close the checkout form. (default: true)
                escape: true,
                // Boolean indicating whether clicking translucent blank
                // space outside checkout form should close the form. (default: false)
                backdropclose: false
            };
            var rzp = new Razorpay(options);
            rzp.on('payment.failed', function (response) {
                alert(response.error.code);
                alert(response.error.description);
                alert(response.error.source);
                alert(response.error.step);
                alert(response.error.reason);
                alert(response.error.metadata.order_id);
                alert(response.error.metadata.payment_id);
            });
            document.getElementById('rzp-button1').onclick = function (e) {
                rzp.open();
                e.preventDefault();
            }
        </script>
    </body>
</html>
