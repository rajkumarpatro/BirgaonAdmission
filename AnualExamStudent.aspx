<%@ Page Title="" Language="C#" MasterPageFile="~/AnualExam.master" AutoEventWireup="true" CodeFile="AnualExamStudent.aspx.cs" Inherits="AnualExamStudent" %>
<%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit" TagPrefix="asp" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="Server">
</asp:Content>

<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="Server">
    <asp:ToolkitScriptManager ID="ToolkitScriptManager1" runat="server"></asp:ToolkitScriptManager>
    <asp:UpdatePanel ID="UpdatePanel1" runat="server">
        <ContentTemplate>
            <asp:Label ID="lbl_regid" runat="server" Visible="false"></asp:Label>
            <div class="row">
                <div class="col-md-6">
                    <div class="row">
                        <div class="col-md-6">
                            <asp:Button ID="btn_edit" runat="server" Text="Edit Application Form" class="btn btn-primary btn-sm mt-3 has-ripple mb-3" OnClick="btn_edit_Click" />
                        </div>
                        <div class="col-md-6">
                            <asp:Button ID="btn_print" runat="server" Text="Print Your Application" class="btn btn-primary btn-sm mt-3 has-ripple mb-3" OnClick="btn_print_Click" />
                        </div>
                    </div>
                </div>
            </div>
            <div class="row">
                <div class="col-md-12">
                    <div class="border border-primary p-10" style="font-size:14px;line-height:1.6em;">
                        <div class="row">
                            <div class="col-md-2">Student Name</div>
                            <div class="col-md-4"><strong>: <%= studentName %></strong></div>
                            <div class="col-md-2">Registration No.</div>
                            <div class="col-md-4"><strong>: <%= registrationid %></strong></div>
                        </div>
                        <div class="row">
                            <div class="col-md-2">DOB</div>
                            <div class="col-md-4"><strong>: <%= dob %></strong></div>
                            <div class="col-md-2">University Application No.</div>
                            <div class="col-md-4"><strong>: <%= universityApplicationNo %></strong></div>
                        </div>
                        <div class="row">
                            <div class="col-md-2">Gender</div>
                            <div class="col-md-4"><strong>: <%= gender %></strong></div>
                            <div class="col-md-2">Student Type</div>
                            <div class="col-md-4"><strong>: <%= studentStatus %></strong></div>
                        </div>
                        <div class="row">
                            <div class="col-md-2">Father's Name</div>
                            <div class="col-md-4"><strong>: <%= fathersName %></strong></div>
                            <div class="col-md-2">Class</div>
                            <div class="col-md-4"><strong>: <%= studentClass %></strong> Part <strong>: <%= studentPart %> - (<%= classshortname %>)</strong></div>
                        </div>
                        <div class="row">
                            <div class="col-md-2">Mother Name</div>
                            <div class="col-md-4"><strong>: <%= mothername %></strong></div>
                        </div>
                        <div class="row">
                            <div class="col-md-2">Category</div>
                            <div class="col-md-4"><strong>: <%= category %></strong></div>
                        </div>
                        <div class="row">
                            <div class="col-md-2">Mobile No.</div>
                            <div class="col-md-4"><strong>: <%= mobileNumber %></strong></div>
                            <div class="col-md-6">
                                <div style="padding-top:10px;">
                                    <h5 class="text-success">
                                        <asp:Label ID="lbl_verify_padding" runat="server" style="font-weight:700;text-transform:capitalize;color:#ff0000;"></asp:Label>
                                    </h5>
                                </div>
                                <div runat="server" id="dv_reciept" visible="false">
                                    <h5 class="text-success">Fees Paid: <%= feesTobePaid %></h5>
                                    <% UIHelper uiHelper = new UIHelper(); string encriptid = uiHelper.encrypt(registrationid); %>
                                    <a class="btn btn-success btn-sm mt-3 has-ripple" href="AnualExamFormReciept.aspx?rid=<%= encriptid %>">Payment Receipt</a>
                                </div>
                                <div runat="server" id="dv_fees" visible="false">
                                    <h5 class="text-danger">Fees to be paid: <%= feesTobePaid %></h5>
                                    <button type="button" id="rzp-button1" class="btn btn-success btn-sm mt-3 has-ripple">Pay with Razorpay</button>
                                    <script src="https://checkout.razorpay.com/v1/checkout.js"></script>
                                    <script type="text/javascript">
                                        var orderId = "<%= orderId %>";
                                        var options = {
                                            "key": "<%= Connection.paymentKey() %>",
                                            "amount": "<%= Convert.ToInt32(feesTobePaid) * 100 %>",
                                            "currency": "INR",
                                            "name": "<%= studentName %>",
                                            "description": "<%= studentClass + " YEAR- " + studentPart %>",
                                            "order_id": orderId,
                                            "image": "https://www.gdckohka.ac.in/images/logo.png",
                                            "prefill": {
                                                "name": "<%= studentName %>",
                                                "email": "<%= emailId %>",
                                                "contact": "<%= mobileNumber %>"
                                            },
                                            "theme": { "color": "#5d89e5", "image_padding": false },
                                            "handler": function (response) {
                                                var form = document.createElement("form");
                                                form.method = "POST";
                                                form.action = window.location.pathname + window.location.search;
                                                var fields = {
                                                    "razorpay_payment_id": response.razorpay_payment_id,
                                                    "razorpay_order_id": response.razorpay_order_id || orderId,
                                                    "razorpay_signature": response.razorpay_signature
                                                };
                                                for (var key in fields) {
                                                    var input = document.createElement("input");
                                                    input.type = "hidden";
                                                    input.name = key;
                                                    input.value = fields[key];
                                                    form.appendChild(input);
                                                }
                                                document.body.appendChild(form);
                                                form.submit();
                                            },
                                            "modal": {
                                                "ondismiss": function () { console.log("Payment window closed."); },
                                                "escape": true,
                                                "backdropclose": false
                                            }
                                        };
                                        var rzp = new Razorpay(options);
                                        rzp.on('payment.failed', function (response) {
                                            alert("Payment Failed: " + response.error.description);
                                        });
                                        document.getElementById('rzp-button1').onclick = function (e) {
                                            e.preventDefault();
                                            if (!orderId) {
                                                alert("Razorpay Order ID not found.");
                                                return;
                                            }
                                            rzp.open();
                                        };
                                    </script>
                                </div>
                            </div>
                        </div>
                    </div>
                </div>
            </div>
        </ContentTemplate>
    </asp:UpdatePanel>
</asp:Content>
