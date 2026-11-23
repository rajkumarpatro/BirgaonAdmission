<%@ Page Title="" Language="C#" MasterPageFile="~/Exam.master" AutoEventWireup="true" CodeFile="PrivateExamStudent.aspx.cs" Inherits="PrivateExamStudent" %>

<%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit" TagPrefix="asp" %>
<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="Server">
    <form action="ExamFormReciept.aspx" method="post" name="razorpayForm">
        <input id="razorpay_payment_id" type="hidden" name="razorpay_payment_id" />
        <input id="razorpay_order_id" type="hidden" name="razorpay_order_id" />
        <input id="razorpay_signature" type="hidden" name="razorpay_signature" />
    </form>
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="Server">
    <asp:ToolkitScriptManager ID="ToolkitScriptManager1" runat="server"></asp:ToolkitScriptManager>

    <asp:UpdatePanel ID="UpdatePanel1" runat="server">
        <ContentTemplate>
            <asp:Label ID="lbl_regid" runat="server" Visible="false"></asp:Label>
            <div class="row">
                <div class="col-md-6">
                    <div class="row" runat="server">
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
                    <div class="border border-primary p-10" style="font-size: 14px; line-height: 1.6em;">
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
                            <div class="col-md-4">
                                <strong>: <%= studentClass %></strong>
                                Part <strong>: <%= studentPart %>&nbsp;-&nbsp;(<%= classshortname %>)</strong>
                            </div>
                        </div>
                        <div class="row">
                            <div class="col-md-2">Mother Name</div>
                            <div class="col-md-4"><strong>: <%= mothername %></strong></div>

                            <%--<div class="col-md-2">Practical Exam?</div>
                            <div class="col-md-4">
                                <strong>: <%= practical %>
                                    <%
                                        if (practical == "YES")
                                        {
                                    %>
                                                 , Practical Registration No.-<%= practicalRegistration %>
                                    <%    
                                        }
                                    %>
                                </strong>
                            </div>--%>
                        </div>
                        <div class="row">
                            <div class="col-md-2">Category</div>
                            <div class="col-md-4"><strong>: <%= category %></strong></div>

                            <div class="col-md-6">
                                <div class="row">
                                    <div class="col-md-4">GEC Subjects</div>
                                    <div class="col-md-8">
                                        <strong>: 
                                         <%= gecsubject %> 
                                        </strong>
                                    </div>
                                    <div class="col-md-4">VAC Subjects</div>
                                    <div class="col-md-8">
                                        <strong>: 
                                         <%= vacsubject %> 
                                        </strong>
                                    </div>
                                </div>
                            </div>
                            <div class="col-md-6">
                                <div class="row">
                                    
                                </div>
                            </div>
                        </div>
                        <div class="row">
                            <div class="col-md-2">Mobile No.</div>
                            <div class="col-md-4"><strong>: <%= mobileNumber %></strong></div>

                            <div class="col-md-6">
                                <div runat="server" style="padding-top:10px;">
                                    <h5 class="text-success">
                                        <asp:Label ID="lbl_verify_padding" style="font-weight:700;text-transform:capitalize;color:#ff0000;" runat="server"></asp:Label>
                                    </h5>                                   
                                </div>
                                <div runat="server" id="dv_reciept" visible="false">
                                    <h5 class="text-success">Fees Paid: <%= feesTobePaid %></h5>
                                    <%
                                        UIHelper uiHelper = new UIHelper();
                                        string encriptid = uiHelper.encrypt(registrationid);
                                    %>
                                    <a class="btn btn-success btn-sm mt-3 has-ripple" href="ExamFormReciept.aspx?rid=<%= encriptid %>">Payment Reciept</a>
                                </div>
                                <div runat="server" id="dv_fees" visible="false">
                                    <h5 class="text-danger">Fees to be paid: <%= feesTobePaid %></h5>
                                    
                                    <button id="rzp-button1" class="btn btn-success btn-sm mt-3 has-ripple">Pay with Razorpay</button>
                                    <script src="https://checkout.razorpay.com/v1/checkout.js"></script>
                                    <script>
                                        var orderId = "<%= orderId %>"

                                        var options = {
                                            "name": "<%= studentName %>",
                                            "description": "<%= studentClass+" Part- "+studentPart %>",
                                            "order_id": orderId,
                                            "image": "https://www.gdckohka.ac.in/images/logo.png",
                                            "prefill": {
                                                "name": "<%= studentName %>",
                                                "email": "<%= emailId %>",
                                                "contact": "<%= mobileNumber %>",
                                            },
                                            "notes": {
                                                "student_name": "<%= studentName %>",
                                                "registration_id": "<%= registrationid %>",
                                                "registration_type": "<%= registration_type %>",

                                                "student_type": "<%= studentStatus %>",
                                                "father_name": "<%= fathersName %>",
                                                "gender": "<%= gender %>",

                                                "category": "<%= category %>",
                                                "registration_year": "<%= registrationYear %>",
                                                "merchant_order_id": "<%= merchant_order_id %>",

                                                "mobile_number": "<%= mobileNumber %>",
                                                "student_class": "<%= studentClass %>",
                                                "student_part": "<%= studentPart %>",

                                                "fees_tobe_paid": "<%= feesTobePaid %>",
                                                "payment_date": "<%= paymentDate %>",
                                                "university_application": "<%= universityApplicationNo %>",
                                            },
                                            "theme": {
                                                "color": "#5d89e5"
                                            }
                                        }
                                        // Boolean whether to show image inside a white frame. (default: true)
                                        options.theme.image_padding = false;
                                        debugger;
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
                                            //alert(response.error.code);
                                            //alert(response.error.description);
                                            //alert(response.error.source);
                                            //alert(response.error.step);
                                            //alert(response.error.reason);
                                            //alert(response.error.metadata.order_id);
                                            //alert(response.error.metadata.payment_id);
                                        });
                                        document.getElementById('rzp-button1').onclick = function (e) {
                                            rzp.open();
                                            e.preventDefault();
                                        }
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
