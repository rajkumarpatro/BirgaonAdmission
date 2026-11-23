<%@ Page Title="" Language="C#" MasterPageFile="~/PVTHome.master" AutoEventWireup="true" CodeFile="PVT_UG_admissionform_Details.aspx.cs" Inherits="PVT_UG_admissionform_Details" %>

<%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit.HTMLEditor" TagPrefix="cc1" %>

<%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit" TagPrefix="asp" %>
<%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit.HTMLEditor" TagPrefix="cc1" %>

<%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit" TagPrefix="asp" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="Server">
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="Server">
    <asp:ToolkitScriptManager ID="ToolkitScriptManager1" runat="server"></asp:ToolkitScriptManager>
    <%--<asp:UpdatePanel ID="UpdatePanel1" runat="server">
        <Triggers>
            <asp:PostBackTrigger ControlID="btn_submit10th" />
            <asp:PostBackTrigger ControlID="btn_submit12th" />
            <asp:PostBackTrigger ControlID="btn_submitth" />
            <asp:PostBackTrigger ControlID="btn_submit2nd" />
            <asp:PostBackTrigger ControlID="btn_submit3rd" />
        </Triggers>
        <ContentTemplate>--%>


    <asp:Label runat="server" ID="lbl_id" Visible="false"></asp:Label>
    <asp:Label runat="server" ID="lbl_classtype" Visible="false"></asp:Label>
    <%--<asp:Label runat="server" ID="lbl_category" Visible="false"></asp:Label>--%>
    <%--<asp:Label runat="server" ID="lbl_ph" Visible="false"></asp:Label>--%>
    <h6 class="text-danger">Registration No:
                <asp:Label runat="server" ID="lbl_permanent_reg_no"></asp:Label><br />
        Name:
                <asp:Label runat="server" ID="lbl_name" CssClass="text-uppercase"></asp:Label><br />
        Class:
                <asp:Label runat="server" ID="lbl_class"></asp:Label>, Part-
                <asp:Label runat="server" ID="lbl_part"></asp:Label>
    </h6>
    <br />

    <h6 class="text-primary">Contact Details</h6>
    <div class="row">
        <div class="col-sm-5">
            <div class="form-group fill">
                <label>पत्र व्यव्हार का पूर्ण पता (Address) <span class="text-danger">*</span></label>
                <asp:TextBox ID="txt_address" runat="server" class="form-control text-uppercase"></asp:TextBox>

                <asp:FilteredTextBoxExtender ID="FilteredTextBoxExtender6" runat="server" Enabled="True" TargetControlID="txt_address" ValidChars="abcdefghijklmnopqrstuvwxyz ABCDEFGHIJKLMNOPQRSTUVWXYZ -/.,()[] 0123456789">
                </asp:FilteredTextBoxExtender>
                <asp:RequiredFieldValidator ID="RequiredFieldValidator11" ForeColor="Red" runat="server" ErrorMessage="कृपया पत्र व्यव्हार का पूर्ण पता प्रविष्ट करें" ControlToValidate="txt_address" ValidationGroup="g1" Display="Dynamic" Text="कृपया पत्र व्यव्हार का पूर्ण पता प्रविष्ट करें"></asp:RequiredFieldValidator>
            </div>
        </div>
        <div class="col-sm-2">
            <div class="form-group fill">
                <label>जिला (District)  <span class="text-danger">*</span></label>
                <asp:DropDownList ID="ddl_district" runat="server" CssClass="form-control" ClientIDMode="Static"></asp:DropDownList>

                <asp:RequiredFieldValidator ID="RequiredFieldValidator34" ForeColor="Red" runat="server" ErrorMessage="कृपया ग्रामीण / शहरी क्षेत्र चुनिये" ControlToValidate="ddl_district" ValidationGroup="g1" Display="Dynamic" Text="कृपया ग्रामीण / शहरी क्षेत्र चुनिये" InitialValue="0"></asp:RequiredFieldValidator>

            </div>
        </div>
        <div class="col-sm-2">
            <div class="form-group fill">
                <label>पिन कोड (Pin Code) <span class="text-danger"></span></label>
                <asp:TextBox ID="txt_pincode" runat="server" class="form-control text-uppercase" MaxLength="6"></asp:TextBox>

                <%--                                                <asp:FilteredTextBoxExtender ID="FilteredTextBoxExtender7" runat="server" Enabled="True" TargetControlID="txt_pincode" ValidChars="0123456789">
                                                </asp:FilteredTextBoxExtender>
                                                <asp:RequiredFieldValidator ID="RequiredFieldValidator12" ForeColor="Red" runat="server" ErrorMessage="कृपया पिन कोड प्रविष्ट करें" ControlToValidate="txt_pincode" ValidationGroup="g1" Display="Dynamic" Text="कृपया पिन कोड प्रविष्ट करें"></asp:RequiredFieldValidator>--%>
            </div>

        </div>
        <div class="col-sm-3">
            <div class="form-group fill">
                <label>ई-मेल (E-mail) <span class="text-danger">*</span></label>
                <asp:TextBox ID="txt_emailid" runat="server" CssClass="form-control" ClientIDMode="Static"></asp:TextBox>
                <asp:RegularExpressionValidator ControlToValidate="txt_emailid" runat="server" ErrorMessage="कृपया सही ई-मेल प्रविष्ट करें" ValidationExpression="\w+([-+.']\w+)*@\w+([-.]\w+)*\.\w+([-.]\w+)*" Display="Dynamic" ValidationGroup="g1"></asp:RegularExpressionValidator>
                <asp:RequiredFieldValidator ID="RequiredFieldValidator6" ForeColor="Red" runat="server" ErrorMessage="कृपया ई-मेल प्रविष्ट करें" ControlToValidate="txt_emailid" ValidationGroup="g1" Display="Dynamic" Text="कृपया ई-मेल प्रविष्ट करें"></asp:RequiredFieldValidator>

            </div>
        </div>

    </div>

    <div class="row">

        <div class="col-sm-3">
            <div class="form-group fill">
                <label>दूसरा मोबाइल नंबर (Alternate Mobile No.) <span class="text-danger"></span></label>
                <asp:TextBox ID="txt_alternatemobile" runat="server" class="form-control text-uppercase" MaxLength="10"></asp:TextBox>

                <asp:FilteredTextBoxExtender ID="FilteredTextBoxExtender8" runat="server" Enabled="True" TargetControlID="txt_alternatemobile" ValidChars="0123456789">
                </asp:FilteredTextBoxExtender>
                <%--<asp:RegularExpressionValidator ID="RegularExpressionValidator2" runat="server" ErrorMessage="कृपया 10 अंको का मोबाइल नं. प्रविष्ट करें" ControlToValidate="txt_alternatemobile" ValidationExpression="\d{10}" ValidationGroup="g1" Display="Dynamic"></asp:RegularExpressionValidator>
                <asp:RequiredFieldValidator ID="RequiredFieldValidator13" ForeColor="Red" runat="server" ErrorMessage="कृपया मोबाईल नंबर प्रविष्ट करें" ControlToValidate="txt_alternatemobile" ValidationGroup="g1" Display="Dynamic" Text="कृपया मोबाईल नंबर प्रविष्ट करें"></asp:RequiredFieldValidator>--%>
            </div>
        </div>
        <div class="col-sm-3">
            <div class="form-group fill">
                <label>12 अंको का आधार नंबर (Aadhar No.) <span class="text-danger">*</span></label>
                <asp:TextBox ID="txt_aadharnumber" runat="server" class="form-control text-uppercase" MaxLength="12"></asp:TextBox>

                <asp:FilteredTextBoxExtender ID="FilteredTextBoxExtender9" runat="server" Enabled="True" TargetControlID="txt_aadharnumber" ValidChars="0123456789">
                </asp:FilteredTextBoxExtender>
                <asp:RegularExpressionValidator ID="RegularExpressionValidator3" runat="server" ErrorMessage="कृपया 12 अंको का आधार नं. प्रविष्ट करें" ControlToValidate="txt_aadharnumber" ValidationExpression="\d{12}" ValidationGroup="g1" Display="Dynamic"></asp:RegularExpressionValidator>
                <asp:RequiredFieldValidator ID="RequiredFieldValidator14" ForeColor="Red" runat="server" ErrorMessage="कृपया आधार नंबर प्रविष्ट करें" ControlToValidate="txt_aadharnumber" ValidationGroup="g1" Display="Dynamic" Text="कृपया आधार नंबर प्रविष्ट करें"></asp:RequiredFieldValidator>
            </div>
        </div>
        <div class="col-sm-3" hidden="hidden">
            <div class="form-group fill">
                <label>अभिभावक का मोबाइल नंबर (Parent's Mobile No.) <span class="text-danger"></span></label>
                <asp:TextBox ID="txt_local_guardian_details" runat="server" class="form-control text-uppercase" MaxLength="10"></asp:TextBox>

                <asp:FilteredTextBoxExtender ID="FilteredTextBoxExtender1" runat="server" Enabled="True" TargetControlID="txt_local_guardian_details" ValidChars="0123456789">
                </asp:FilteredTextBoxExtender>
                <%--<asp:RegularExpressionValidator ID="RegularExpressionValidator1" runat="server" ErrorMessage="कृपया 10 अंको का मोबाइल नं. प्रविष्ट करें" ControlToValidate="txt_local_guardian_details" ValidationExpression="\d{10}" ValidationGroup="g1" Display="Dynamic"></asp:RegularExpressionValidator>
                <asp:RequiredFieldValidator ID="RequiredFieldValidator1" ForeColor="Red" runat="server" ErrorMessage="कृपया मोबाईल नंबर प्रविष्ट करें" ControlToValidate="txt_local_guardian_details" ValidationGroup="g1" Display="Dynamic" Text="कृपया मोबाईल नंबर प्रविष्ट करें"></asp:RequiredFieldValidator>--%>
            </div>
        </div>
    </div>

    <br />
    <h6 class="text-primary" hidden="hidden">Bank Details</h6>
    <h6 style="color: red; font-size: 12px;" hidden="hidden">आवेदक का ही बैंक विवरण मान्य होगा| बैंक सम्बंधित विवरण देना अनिवार्य है, बैंक सम्बंधित जानकारी त्रुटिपूर्ण होने पर आवेदन स्वतः निरस्त माना जायेगा</h6>
    <div class="row" hidden="hidden">
        <div class="col-sm-3">
            <div class="form-group fill">
                <label>बैंक चुनिये (Select Bank) <span class="text-danger"></span></label>
                <asp:DropDownList ID="ddl_bank" runat="server" CssClass="form-control" ClientIDMode="Static"></asp:DropDownList>

                <%--<asp:RequiredFieldValidator ID="RequiredFieldValidator16" ForeColor="Red" runat="server" ErrorMessage="कृपया बैंक चुनिये" ControlToValidate="ddl_bank" ValidationGroup="g1" Display="Dynamic" Text="कृपया बैंक चुनिये" InitialValue="Select Your Bank"></asp:RequiredFieldValidator>--%>
            </div>
        </div>
        <div class="col-sm-3">
            <div class="form-group fill">
                <label>शाखा (Branch) <span class="text-danger"></span></label>
                <asp:TextBox ID="txt_bankbranch" runat="server" class="form-control text-uppercase"></asp:TextBox>

                <%--<asp:FilteredTextBoxExtender ID="FilteredTextBoxExdtender11" runat="server" Enabled="True" TargetControlID="txt_bankbranch" ValidChars="abcdefghijklmnopqrstuvwxyz ABCDEFGHIJKLMNOPQRSTUVWXYZ 0123456789 @!#$%^&*()~-_">
                                                </asp:FilteredTextBoxExtender>
                                                <asp:RequiredFieldValidator ID="RequiredFieldValidatord18" ForeColor="Red" runat="server" ErrorMessage="कृपया शाखा प्रविष्ट करें" ControlToValidate="txt_bankbranch" ValidationGroup="g1" Display="Dynamic" Text="कृपया शाखा प्रविष्ट करें"></asp:RequiredFieldValidator>--%>
            </div>
        </div>
        <div class="col-sm-3">
            <div class="form-group fill">
                <label>बैंक एकाउंट नंबर (Bank A/c) <span class="text-danger"></span></label>
                <asp:TextBox ID="txt_bankacno" runat="server" class="form-control text-uppercase"></asp:TextBox>

                <%--<asp:FilteredTextBoxExtender ID="FilteredTextBoxExdtender12" runat="server" Enabled="True" TargetControlID="txt_bankacno" ValidChars="0123456789">
                                                </asp:FilteredTextBoxExtender>
                                                <asp:RequiredFieldValidator ID="RequiredFieldValidator19d" ForeColor="Red" runat="server" ErrorMessage="कृपया बैंक एकाउंट नंबर प्रविष्ट करें" ControlToValidate="txt_bankacno" ValidationGroup="g1" Display="Dynamic" Text="कृपया बैंक एकाउंट नंबर प्रविष्ट करें"></asp:RequiredFieldValidator>--%>
            </div>
        </div>
        <div class="col-sm-3">
            <div class="form-group fill">
                <label>आई.एफ.एस.सी. कोड (IFSC Code) <span class="text-danger"></span></label>
                <asp:TextBox ID="txt_ifsc" runat="server" class="form-control text-uppercase"></asp:TextBox>

                <%-- <asp:FilteredTextBoxExtender ID="FilteredTextBdoxExtender2" runat="server" Enabled="True" TargetControlID="txt_ifsc" ValidChars="abcdefghijklmnopqrstuvwxyz ABCDEFGHIJKLMNOPQRSTUVWXYZ 0123456789 @!#$%^&*()~-_">
                                                </asp:FilteredTextBoxExtender>
                                                <asp:RequiredFieldValidator ID="RequiredFdieldVaslidator6" ForeColor="Red" runat="server" ErrorMessage="कृपया आई.एफ.एस.सी. कोड(IFSC Code) प्रविष्ट करें" ControlToValidate="txt_ifsc" ValidationGroup="g1" Display="Dynamic" Text="कृपया आई.एफ.एस.सी. कोड(IFSC Code) प्रविष्ट करें"></asp:RequiredFieldValidator>--%>
            </div>
        </div>
    </div>

    <br />
    <h6 class="text-primary" hidden="hidden">Past Academic Details</h6>
    <div class="row" hidden="hidden">
        <div class="col-sm-2">
            <div class="position-relative form-group">
                <label>पिछले वर्ष गैप है? (Gap Last Year?) <span class="text-danger">*</span></label>
                <asp:DropDownList ID="ddl_gap" runat="server" CssClass="form-control" ClientIDMode="Static">
                </asp:DropDownList>
            </div>
        </div>

    </div>
    <p>अंतिम परीक्षा जिसके आधार पर आवेदक प्रवेश लेना चाहते हैं: <span class="text-danger">*</span></p>

    <div id="dv_exam_1st" runat="server">
        <hr />
        <div class="row" style="background-color: #fef2aa; border-width: 1px; border-style: solid; border-color: #e4c300; font-weight: bold;">
            <div class="col-sm-1">
                <div class="form-group fill">
                    <label>Exam<span class="text-danger"></span></label>
                    <asp:TextBox ID="txt_passingexam" Enabled="false" class="form-control text-uppercase" runat="server" ClientIDMode="Static">1st Year</asp:TextBox>

                    <asp:FilteredTextBoxExtender ID="FilteredTextBoxExtender10" runat="server" Enabled="True" TargetControlID="txt_passingexam" ValidChars="abcdefghijklmnopqrstuvwxyz ABCDEFGHIJKLMNOPQRSTUVWXYZ 0123456789">
                    </asp:FilteredTextBoxExtender>
                    <asp:RequiredFieldValidator ID="RequiredFieldValidator5" ForeColor="Red" runat="server" ErrorMessage="Please enter exam name" ControlToValidate="txt_passingexam" ValidationGroup="g1" Display="Dynamic" Text="Please enter exam name"></asp:RequiredFieldValidator>
                </div>
            </div>
            <div class="col-sm-1">
                <div class="form-group fill">
                    <label>Pass Year<span class="text-danger"></span></label>
                    <asp:DropDownList ID="ddl_passing_year" class="form-control" runat="server" ClientIDMode="Static"></asp:DropDownList>
                    <%--<asp:RequiredFieldValidator ID="RequiredFieldValidator30" ForeColor="Red" runat="server" ErrorMessage="कृपया उतीर्ण होने का वर्ष चुनिये" ControlToValidate="ddl_passing_year" ValidationGroup="g1" Display="Dynamic" Text="कृपया उतीर्ण होने का वर्ष चुनिये" InitialValue="Select Your Bank"></asp:RequiredFieldValidator>--%>
                </div>
            </div>
            <div class="col-sm-6">
                <div class="row">
                    <div class="col-sm-4">
                        <div class="form-group fill">
                            <asp:Label runat="server" ID="lblBoardUniversityCaption"></asp:Label><span class="text-danger">*</span>
                            <asp:DropDownList ID="ddl_boardUniversity" class="form-control" runat="server" ClientIDMode="Static"></asp:DropDownList>
                        </div>
                    </div>
                    <div class="col-sm-4">
                        <div class="form-group fill">
                            <asp:Label runat="server" ID="lblSchoolCollegeCaption"></asp:Label><span class="text-danger">*</span>
                            <asp:TextBox ID="txt_school_college" runat="server" class="form-control text-uppercase" ClientIDMode="Static"></asp:TextBox>
                            <asp:FilteredTextBoxExtender ID="FilteredTextBoxExtender14" runat="server" Enabled="True" TargetControlID="txt_school_college" ValidChars="abcdefghijklmnopqrstuvwxyz ABCDEFGHIJKLMNOPQRSTUVWXYZ 0123456789 ">
                            </asp:FilteredTextBoxExtender>
                            <asp:RequiredFieldValidator ID="RequiredFieldValidator8" ForeColor="Red" runat="server" ErrorMessage="Please Enter School/College Name" ControlToValidate="txt_school_college" ValidationGroup="g1" Display="Dynamic" Text="Please Enter Board/University Name"></asp:RequiredFieldValidator>
                        </div>
                    </div>
                    <div class="col-sm-4">
                        <div class="form-group fill">
                            <label>Roll No.<span class="text-danger">*</span></label>
                            <asp:TextBox ID="txt_rollno" runat="server" class="form-control" ClientIDMode="Static"></asp:TextBox>
                            <asp:FilteredTextBoxExtender ID="FilteredTextBoxExtender15" runat="server" Enabled="True" TargetControlID="txt_rollno" ValidChars="abcdefghijklmnopqrstuvwxyz- ABCDEFGHIJKLMNOPQRSTUVWXYZ 0123456789 ">
                            </asp:FilteredTextBoxExtender>
                            <asp:RequiredFieldValidator ID="RequiredFieldValidator25" ForeColor="Red" runat="server" ErrorMessage="Please Enter Roll No." ControlToValidate="txt_rollno" ValidationGroup="g1" Display="Dynamic" Text="Please Enter Roll No."></asp:RequiredFieldValidator>
                        </div>
                    </div>
                </div>
            </div>
            <div class="col-sm-4">
                <div class="row">
                    <div class="col-sm-4">
                        <div class="form-group fill">
                            <label>Marks<span class="text-danger">*</span></label>
                            <asp:TextBox ID="txt_marks_obtained" runat="server" class="form-control" ClientIDMode="Static" MaxLenght="5"></asp:TextBox>
                            <asp:FilteredTextBoxExtender ID="FilteredTextBoxExtender16" runat="server" Enabled="True" TargetControlID="txt_marks_obtained" ValidChars=".0123456789">
                            </asp:FilteredTextBoxExtender>
                            <asp:RequiredFieldValidator ID="RequiredFieldValidator26" ForeColor="Red" runat="server" ErrorMessage="Please Enter Marks Obtained" ControlToValidate="txt_marks_obtained" ValidationGroup="g1" Display="Dynamic" Text="Please Enter Marks Obtained"></asp:RequiredFieldValidator>
                        </div>
                    </div>
                    <div class="col-sm-4">
                        <div class="form-group fill">
                            <label>Total<span class="text-danger">*</span></label>
                            <asp:TextBox ID="txt_total_marks" runat="server" class="form-control" ClientIDMode="Static"></asp:TextBox>
                            <asp:FilteredTextBoxExtender ID="FilteredTextBoxExtender17" runat="server" Enabled="True" TargetControlID="txt_total_marks" ValidChars=".0123456789">
                            </asp:FilteredTextBoxExtender>
                            <asp:RequiredFieldValidator ID="RequiredFieldValidator27" ForeColor="Red" runat="server" ErrorMessage="Please Enter Total Marks" ControlToValidate="txt_total_marks" ValidationGroup="g1" Display="Dynamic" Text="Please Enter Total Marks"></asp:RequiredFieldValidator>
                        </div>
                    </div>
                    <div class="col-sm-4">
                        <div class="form-group fill">
                            <label>Percentage<span class="text-danger">*</span></label>
                            <asp:TextBox ID="txt_percentage" runat="server" class="form-control" ClientIDMode="Static" Enabled="false"></asp:TextBox>
                            <asp:FilteredTextBoxExtender ID="FilteredTextBoxExtender18" runat="server" TargetControlID="txt_percentage" ValidChars=".0123456789">
                            </asp:FilteredTextBoxExtender>
                            <asp:RequiredFieldValidator ID="RequiredFieldValidator35" ForeColor="Red" runat="server" ErrorMessage="कृपया प्रतिशत प्रविष्ट करें" ControlToValidate="txt_percentage" ValidationGroup="g1" Display="Dynamic" Text="कृपया प्रतिशत प्रविष्ट करें"></asp:RequiredFieldValidator>
                        </div>
                    </div>
                </div>
            </div>
        </div>
    </div>
    <div class="row">
        <div class="col-sm-12">
            <div class="text-center">
                <asp:Button ID="btn_back" runat="server" Text="Back" Width="100" class="btn btn-dark btn-sm mt-3 has-ripple" OnClick="btn_back_Click" />
                &nbsp; &nbsp;
                <asp:Button ID="btn_submit" runat="server" Text="Next" Width="150" class="btn btn-primary btn-sm mt-3 has-ripple" ValidationGroup="g1" OnClick="btn_submit_Click" />
            </div>
        </div>
    </div>

    <%--</ContentTemplate>
    </asp:UpdatePanel>--%>

    <!-- datatable Js -->
    <script src="assets/js/plugins/jquery.dataTables.min.js"></script>
    <script src="assets/js/plugins/dataTables.bootstrap4.min.js"></script>
    <script src="assets/js/plugins/dataTables.colReorder.min.js"></script>
    <script src="assets/js/pages/data-reorder-custom.js"></script>

    <script>
        $(document).ready(function () {
            debugger;


            $(document).on('focusout', '#txt_total_marks', function () {
                var marks = $('#txt_marks_obtained').val();
                var total = $('#txt_total_marks').val();
                var per = 0;

                if (marks != "" && total != "" && total != 0) {
                    per = ((marks * 100) / total);
                    //alert(per10.toFixed(2));
                    if (per > 100) {
                        alert("Percentage can not be more than 100");
                        $('#txt_percentage').val('');
                    }
                    else {
                        $('#txt_percentage').val(per.toFixed(2));
                    }

                }
            });

            $(document).on('focusout', '#txt_total_marks2nd', function () {
                var marks2nd = $('#txt_marks_obtained2nd').val();
                var total2nd = $('#txt_total_marks2nd').val();
                var per2nd = 0;

                if (marks2nd != "" && total2nd != "" && total2nd != 0) {
                    per2nd = ((marks2nd * 100) / total2nd);
                    //alert(per2nd.toFixed(2));
                    if (per2nd > 100) {
                        alert("Percentage can not be more than 100");
                        $('#txt_percentage2nd').val('');
                    }
                    else {
                        $('#txt_percentage2nd').val(per2nd.toFixed(2));
                    }

                }

            });

            $(document).on('focusout', '#txt_total_marks3rd', function () {
                var marks3rd = $('#txt_marks_obtained3rd').val();
                var total3rd = $('#txt_total_marks3rd').val();
                var per3rd = 0;

                if (marks3rd != "" && total3rd != "" && total3rd != 0) {
                    per3rd = ((marks3rd * 100) / total3rd);
                    //alert(per3rd.toFixed(2));
                    if (per3rd > 100) {
                        alert("Percentage can not be more than 100");
                        $('#txt_percentage3rd').val('');
                    }
                    else {
                        $('#txt_percentage3rd').val(per3rd.toFixed(2));
                    }

                }

            });

            $(document).on('focusout', '#txt_total_marksmore', function () {
                var marksmore = $('#txt_marks_obtainedmore').val();
                var totalmore = $('#txt_total_marksmore').val();
                var permore = 0;

                if (marksmore != "" && totalmore != "" && totalmore != 0) {
                    permore = ((marksmore * 100) / totalmore);
                    //alert(permore.toFixed(2));
                    if (permore > 100) {
                        alert("Percentage can not be more than 100");
                        $('#txt_percentagemore').val('');
                    }
                    else {
                        $('#txt_percentagemore').val(permore.toFixed(2));
                    }

                }

            });

            $(document).on('focusout', '#txt_total_marks12', function () {
                var marks12 = $('#txt_marks_obtained12').val();
                var total12 = $('#txt_total_marks12').val();
                var per12 = 0;

                if (marks12 != "" && total12 != "" && total12 != 0) {
                    per12 = ((marks12 * 100) / total12);
                    //alert(per10.toFixed(2));
                    if (per12 > 100) {
                        alert("Percentage can not be more than 100");
                        $('#txt_percentage12').val('');
                    }
                    else {
                        $('#txt_percentage12').val(per12.toFixed(2));
                    }

                }

            });

            $(document).on('focusout', '#txt_total_marks10', function () {
                var marks10 = $('#txt_marks_obtained10').val();
                var total10 = $('#txt_total_marks10').val();
                var per10 = 0;

                if (marks10 != "" && total10 != "" && total10 != 0) {
                    per10 = ((marks10 * 100) / total10);
                    //alert(per10.toFixed(2));
                    if (per10 > 100) {
                        alert("Percentage can not be more than 100");
                        $('#txt_percentage10').val('');
                    }
                    else {
                        $('#txt_percentage10').val(per10.toFixed(2));
                    }

                }

            });

            var parameter = Sys.WebForms.PageRequestManager.getInstance();

            parameter.add_endRequest(function () {
                //jquery code again for working after postback

                var cert = $('#ddl_morecertificate option:selected').text();

                if (cert == 'NO') {
                    $('#dv_exam_more').hide();
                }
                else {
                    $('#dv_exam_more').show();
                }

            });
        });
    </script>

</asp:Content>
