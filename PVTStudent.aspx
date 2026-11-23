<%@ Page Title="" Language="C#" MasterPageFile="~/Home.master" AutoEventWireup="true" CodeFile="PVTStudent.aspx.cs" Inherits="PVTStudent" %>

<%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit" TagPrefix="asp" %>
<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="Server">
    <style>
        .roll-row {
            display: flex;
            align-items: center;
            padding: 10px 0;
            border-bottom: 1px dashed #e0e0e0;
            margin-bottom: 6px;
            background-color: #f8f9fa;
        }

        .roll-label {
            width: 20%;
            font-weight: 600;
            color: #c10000;
            font-size: 14px;
        }

        .roll-value {
            width: 55%;
            font-size: 15px;
            font-weight: 700;
            color: #0d6efd; /* bootstrap primary */
            letter-spacing: 0.5px;
        }

        .roll-input {
            width: 26%;
        }

        .roll-textbox {
            height: 38px;
            font-weight: 600;
            letter-spacing: 1px;
        }

        /* subtle hover effect */
        .roll-row:hover {
            background: #f8f9fa;
        }
    </style>
    <form action="PVTPaymentReciept.aspx" method="post" name="razorpayForm">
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
            <asp:Label ID="lbl_regsubjectid" runat="server" Visible="false"></asp:Label>
            <div class="row">
                <div class="col-md-6">
                    <div class="row" runat="server">
                        <div class="col-md-4">
                            <asp:Button ID="btn_edit" runat="server" Text="Edit Application Form" class="btn btn-primary btn-sm mt-3 has-ripple mb-3" OnClick="btn_edit_Click" />
                        </div>

                        <div class="col-md-4">
                            <asp:Button ID="btn_print" runat="server" Text="Print Your Application" class="btn btn-primary btn-sm mt-3 has-ripple mb-3" OnClick="btn_print_Click" />

                        </div>
                    </div>
                </div>
                <div class="col-md-6">
                    <h6 class="text-right">
                        <asp:LinkButton ID="lnk_logout" runat="server" OnClick="lnk_logout_Click" Font-Bold="True">Log Out</asp:LinkButton></h6>
                </div>
            </div>

            <div class="row">
                <div class="col-md-12">
                    <div class="border border-primary p-10" style="font-size: 14px; line-height: 1.6em;">
                        <div class="row">
                            <div class="col-md-2">Application Status</div>
                            <div class="col-md-4"><strong>: <%= registrationStatus %></strong></div>

                            <div class="col-md-2">Registration No.</div>
                            <div class="col-md-4"><strong>: <%= permanentregistrationNumber %></strong></div>
                        </div>
                        <div class="row">
                            <div class="col-md-2">Student Name</div>
                            <div class="col-md-4"><strong>: <%= studentName %></strong></div>

                            <div class="col-md-2">Gender</div>
                            <div class="col-md-4"><strong>: <%= gender %></strong></div>
                        </div>
                        <div class="row">


                            <div class="col-md-2">Father's Name</div>
                            <div class="col-md-4"><strong>: <%= fathersName %></strong></div>

                            <div class="col-md-2">Category</div>
                            <div class="col-md-4"><strong>: <%= category %></strong></div>
                        </div>
                        <div class="row">


                            <div class="col-md-2">Mobile No.</div>
                            <div class="col-md-4"><strong>: <%= mobileNumber %></strong></div>

                            <div class="col-md-2">Class</div>
                            <div class="col-md-4">
                                <strong>: <%= studentClass %></strong>
                                Semester <strong>: <%= studentPart %></strong>
                            </div>
                        </div>
                        <div class="row">
                            <div class="col-md-6" runat="server" id="dv_applicationnumber">
                                <div class="row">
                                    <div class="col-md-4">University Application No.</div>
                                    <div class="col-md-8"><strong>: <%= universityApplicationNo %></strong></div>
                                </div>

                            </div>
                            <div class="col-md-6">
                                <div runat="server" id="dv_reciept">
                                    <h5 class="text-success">Fees Paid: <%= feesTobePaid %></h5>
                                    <%
                                        UIHelper uiHelper = new UIHelper();
                                        string encriptid = uiHelper.encrypt(registrationid);
                                    %>
                                    <a class="btn btn-success btn-sm mt-3 has-ripple" href="PVTPaymentReciept.aspx?rid=<%= encriptid %>">Payment Reciept</a>
                                </div>
                                <div runat="server" id="dv_fees">
                                    <h5 class="text-danger">Fees to be paid: <%= feesTobePaid %></h5>
                                    <button id="rzp-button1" class="btn btn-success btn-sm mt-3 has-ripple">Pay with Razorpay</button>
                                    <script src="https://checkout.razorpay.com/v1/checkout.js"></script>
                                    <script>
                                        var orderId = "<%= orderId %>"

                                        var options = {
                                            "key": "<%= key %>", // Razorpay API Key ID
                                            "name": "<%= studentName %>",
                                            "description": "<%= studentClass+" Sem- "+studentPart %>",
                                            "order_id": orderId,
                                            "image": "https://online.snkp.ac.in/assets/images/favicon.png",
                                            "prefill": {
                                                "name": "<%= studentName %>",
                                                "email": "<%= emailId %>",
                                                "contact": "<%= mobileNumber %>",
                                            },
                                            "notes": {
                                                "student_name": "<%= studentName %>",
                                                "permanent_registration_number": "<%= permanentregistrationNumber %>",
                                                "registration_id": "<%= registrationid %>",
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
                        <hr />
                        <div class="row" hidden="hidden">
                            <div class="col-md-12">
                                <div class="row" runat="server">
                                    <div class="col-md-6">
                                        <span runat="server" id="btn_subject" style="font-weight: 700; color: #000000; text-transform: capitalize; text-underline-position;"></span>
                                    </div>
                                </div>
                                <%
                                    if (!string.IsNullOrWhiteSpace(RollNo)
                                        && RollNo.Trim() != "0"
                                        && studentPart != "1"
                                        && studentPart == "3")
                                    {
                                %>
                                <div class="roll-row">
                                    <div class="roll-label">University Semester Exam Roll No.</div>
                                    <div class="roll-value">: <%= RollNo %></div>
                                </div>
                                <%
                                    }
                                    else if (studentPart != "1" && studentPart != "3")
                                    {
                                %>
                                <div class="roll-row">
                                    <div class="roll-label">University Semester Exam Roll No.</div>
                                    <div class="roll-input">
                                        <asp:TextBox ID="txt_rollno" MaxLength="10" runat="server" CssClass="form-control roll-textbox"></asp:TextBox>
                                        <asp:FilteredTextBoxExtender ID="FilteredTextBoxExtender2" runat="server" Enabled="True" TargetControlID="txt_rollno" ValidChars="0123456789"></asp:FilteredTextBoxExtender>
                                        <asp:RegularExpressionValidator ID="RegularExpressionValidator2" runat="server" ErrorMessage="कृपया 10 अंको का रोल नंबर प्रविष्ट करें" ControlToValidate="txt_rollno" ValidationExpression="\d{10}" ValidationGroup="g1" Display="Dynamic"></asp:RegularExpressionValidator>
                                        <asp:RequiredFieldValidator ID="RequiredFieldValidator13" ForeColor="Red" runat="server" ErrorMessage="कृपया मोबाईल रोल नंबर प्रविष्ट करें" ControlToValidate="txt_rollno" ValidationGroup="g1" Display="Dynamic" Text="कृपया रोल नंबर प्रविष्ट करें"></asp:RequiredFieldValidator>
                                    </div>
                                </div>
                                <%
                                    }
                                %>
                            </div>

                        </div>
                    </div>
                </div>
            </div>

                        <!-- FROWNING FEES SECTION -->
            <div class="row justify-content-center my-3">
                <div class="col-lg-10">
                    <div class="card border border-warning shadow-sm p-4 bg-light">
                        <div class="row justify-content-center   g-3">

                            <!-- Left Side: ATKT Section -->
                            <div class="col-md-7 align-items-center" id="div_atkt" runat="server" >
                                <div class="mb-3 p-3 bg-warning bg-opacity-10 border border-warning rounded" id="div_atktmsg" runat="server">
                                    <strong class="text-danger fw-bold fst-italic d-block">If you have ATKT in any semester, please select the respective semester; otherwise, select NO.
    </strong>

                                    <strong class="text-dark fw-bold fst-italic d-block mt-2">यदि किसी भी सेमेस्टर में ATKT है, तो संबंधित सेमेस्टर चुनें, अन्यथा NO चुनें।
    </strong>
                                </div>

                                <div class="row g-3">
                                    <!-- Semester 1 ATKT -->
                                    <div class="col-md-6">
                                        <div class="card h-100 border-0 shadow-sm p-3 bg-white" id="div_ATKT_1" runat="server" visible="false">
                                            <label class="form-label font-weight-bold text-secondary small text-uppercase">
                                                <i class="fas fa-graduation-cap me-1"></i>ATKT Semester 1
                                            </label>
                                            <asp:DropDownList ID="ddl_ATKT_1" runat="server" CssClass="form-select form-control custom-select" onchange="calculateTotalFees()">
                                                <asp:ListItem Text="-- Select --" Value="" />
                                                <asp:ListItem Text="Yes" Value="Yes" />
                                                <asp:ListItem Text="No" Value="No" />
                                            </asp:DropDownList> </div>
                                    </div>

                                    <!-- Semester 3 ATKT -->
                                    <div class="col-md-6">
                                        <div class="card h-100 border-0 shadow-sm p-3 bg-white" id="div_ATKT_3" runat="server" visible="false">
                                            <label class="form-label font-weight-bold text-secondary small text-uppercase">
                                                <i class="fas fa-graduation-cap me-1"></i>ATKT Semester 3
                                            </label>
                                            <asp:DropDownList ID="ddl_ATKT_3" runat="server" CssClass="form-select form-control custom-select" onchange="calculateTotalFees()">
                                                <asp:ListItem Text="-- Select --" Value="" />
                                                <asp:ListItem Text="Yes" Value="Yes" />
                                                <asp:ListItem Text="No" Value="No" />
                                            </asp:DropDownList> </div>
                                    </div>
                                </div>
                            </div>
                             
                            <!-- Right Side: College Other Fees Alert / Receipt Card -->
                            <div class="col-md-5 align-items-center">
                                <div class="card h-100 border-start border-4 border-warning shadow-sm bg-white" id="pnl_OtherFees" runat="server" visible="false">
                                    <div class="card-body d-flex flex-column justify-content-between p-3">
                                        <div>
                                            <div class="d-flex align-items-center mb-1">
                                                <i class="fas fa-exclamation-circle text-warning me-2 fs-5"></i>
                                                <h6 class="text-danger font-weight-bold mb-0">FROWNING FEES</h6>
                                            </div>

                                            <!-- Case 1: Payment Pending (jab fees paid na ho) -->
                                            <div id="dv_OtherFeesPending" runat="server">
                                                <p class="text-muted small mb-1">Fees to be paid: ₹<span id="lbl_FrowningFees"><%= baseFeesAmount %></span></p>
                                                <asp:Label ID="lbl_FrowningFees_Server" runat="server" CssClass="d-none" Text="40"></asp:Label>

                                                <div class="mt-3">
                                                    <button id="rzp-button-other" type="button" style="display:none;" class="btn btn-warning text-white fw-bold w-100 shadow-sm">Pay Fees</button>

                                                    <asp:HiddenField ID="hf_razorpay_payment_id" runat="server" />
                                                    <asp:HiddenField ID="hf_razorpay_order_id" runat="server" />
                                                    <asp:HiddenField ID="hf_razorpay_signature" runat="server" />
                                                    <asp:HiddenField ID="hf_final_amount" runat="server" Value="40" />
                                                    <asp:Button ID="btnCreateOtherOrder" runat="server" OnClick="btnCreateOtherOrder_Click" Style="display:none;" />
                                                    <asp:Button ID="btnVerifyOtherFees" runat="server" OnClick="btnVerifyOtherFees_Click" Style="display: none;" />
                                                </div>
                                            </div>

                                            <!-- Case 2: Payment Done (jab fees paid ho chuki ho) -->
                                            <div id="dv_OtherFeesReceipt" runat="server" visible="false">
                                                <p class="text-success small mb-1 font-weight-bold">Payment Status: Paid Successfully</p>
                                                <div class="mt-3">
                                                    <asp:Button ID="btn_OtherFeesReceipt" runat="server"  Enabled="false"  Text="Other Fees Receipt" CssClass="btn btn-success fw-bold w-100 shadow-sm" OnClick="btn_OtherFeesReceipt_Click" />
                                                </div>
                                            </div>

                                        </div>
                                    </div>
                                </div>
                            </div>

                        </div>
                    </div>
                </div>
            </div>

            <!-- JavaScript for Dynamic Fee Calculation & AJAX UpdatePanel compatibility -->
            <script src="https://checkout.razorpay.com/v1/checkout.js"></script>
<script>
var baseAmount = 40;

function calculateTotalFees() {
    var total = baseAmount;
    var ddl1 = document.getElementById('<%= ddl_ATKT_1.ClientID %>');
    var ddl3 = document.getElementById('<%= ddl_ATKT_3.ClientID %>');

    if (ddl1 && ddl1.value === "Yes") total += 40;
    if (ddl3 && ddl3.value === "Yes") total += 40;

    var lbl = document.getElementById('lbl_FrowningFees');
    if (lbl) lbl.innerText = total;

    var hf = document.getElementById('<%= hf_final_amount.ClientID %>');
    if (hf) hf.value = total;

    return total;
}

function initRazorpayButton() {
    var payBtn = document.getElementById('rzp-button-other');
    if (!payBtn) return;

    payBtn.onclick = function(e) {
        e.preventDefault();

        var semester = "<%= studentPart %>".trim();
        var ddl1 = document.getElementById('<%= ddl_ATKT_1.ClientID %>');
        var ddl3 = document.getElementById('<%= ddl_ATKT_3.ClientID %>');

        if ((semester === "3" || semester === "5") && ddl1 && ddl1.value !== "Yes" && ddl1.value !== "No") {
            alert("Please select ATKT Semester 1.");
            ddl1.focus();
            return false;
        }

        if (semester === "5" && ddl3 && ddl3.value !== "Yes" && ddl3.value !== "No") {
            alert("Please select ATKT Semester 3.");
            ddl3.focus();
            return false;
        }

        var total = calculateTotalFees();
        if (!total || total < 40) return false;

        payBtn.disabled = true;

        // Create new Order in C#
        __doPostBack('<%= btnCreateOtherOrder.UniqueID %>', '');
        return false;
    };
}

// Open Razorpay using newly created Order
function openRazorpayPayment(orderId, key, amountInPaise) {
    var optionsOther = {
        "key": key,
        "amount": amountInPaise,
        "currency": "INR",
        "name": "<%= studentName %>",
        "description": "College Other / ATKT Fees",
        "order_id": orderId,
        "image": "https://online.snkp.ac.in/assets/images/favicon.png",
        "prefill": {
            "name": "<%= studentName %>",
            "email": "<%= emailId %>",
            "contact": "<%= mobileNumber %>"
        },
        "handler": function(response) {
            document.getElementById('<%= hf_razorpay_payment_id.ClientID %>').value = response.razorpay_payment_id;
            document.getElementById('<%= hf_razorpay_order_id.ClientID %>').value = response.razorpay_order_id;
            document.getElementById('<%= hf_razorpay_signature.ClientID %>').value = response.razorpay_signature;

            __doPostBack('<%= btnVerifyOtherFees.UniqueID %>', '');
        },
        "modal": {
            "ondismiss": function() {
                var btn = document.getElementById('rzp-button-other');
                if (btn) btn.disabled = false;
            }
        },
        "theme": {
            "color": "#f0ad4e"
        }
    };

    var rzpOther = new Razorpay(optionsOther);
    rzpOther.open();
}

document.addEventListener("DOMContentLoaded", function() {
    calculateTotalFees();
    initRazorpayButton();
});

if (typeof Sys !== 'undefined' && Sys.WebForms && Sys.WebForms.PageRequestManager) {
    Sys.WebForms.PageRequestManager.getInstance().add_endRequest(function() {
        calculateTotalFees();
        initRazorpayButton();
    });
}
</script>
                     
        </ContentTemplate>
    </asp:UpdatePanel>
</asp:Content>
