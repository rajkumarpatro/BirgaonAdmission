<%@ Page Title="" Language="C#" MasterPageFile="~/AnualExam.master" EnableEventValidation="false" AutoEventWireup="true" CodeFile="AnualExamRegistration.aspx.cs" Inherits="AnualExamRegistration" %>

<%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit" TagPrefix="asp" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="Server">
    <style type="text/css">
        .blinking {
            font-size: 16px;
            animation: blinkingText 0.9s infinite;
        }

        @keyframes blinkingText {
            0%,25%,50%,75%,100% {
                color: #f00;
            }

            49%,99% {
                color: transparent;
            }
        }

        .fee-details {
            padding: 10px 15px;
            margin-bottom: 12px;
            border: 1px solid #f1caca;
            border-radius: 5px;
            background: #fffafa;
            line-height: 2;
        }

        .fee-total {
            font-size: 18px;
            font-weight: bold;
            color: #dc3545;
        }
    </style>
</asp:Content>

<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="Server">

    <asp:ToolkitScriptManager ID="ToolkitScriptManager1" runat="server"></asp:ToolkitScriptManager>

    <asp:UpdatePanel ID="UpdatePanel1" runat="server">
        <Triggers>
            <asp:AsyncPostBackTrigger ControlID="ddl_admissionclasstype" />
            <asp:AsyncPostBackTrigger ControlID="ddl_admissionclass" />
            <asp:AsyncPostBackTrigger ControlID="ddl_YEAR" />
            <asp:AsyncPostBackTrigger ControlID="ddl_gender" />
            <asp:AsyncPostBackTrigger ControlID="ddl_category" />
        </Triggers>

        <ContentTemplate>

            <!-- FEES DETAILS -->
            <div class="row" runat="server" id="dv_feesdetails">


                <div class="col-sm-12">
                    <div class="fee-details text-danger">
                        <strong>Course ID:
                           
                            <asp:Label ID="lbl_course_id" runat="server"></asp:Label>
                            &nbsp; |Course Name:
                            
                            <asp:Label ID="lbl_coursename" runat="server"></asp:Label>
                            &nbsp; | Admission Course ID:
                           
                            <asp:Label ID="lbl_admission_course_id" runat="server"></asp:Label>
                            <br />

                            Fees Done:
                           
                            <asp:Label ID="lbl_fees_done" runat="server"></asp:Label>
                            <br />

                            JBS:
                           
                            <asp:Label ID="JBS_CYL" runat="server" Text="0"></asp:Label>
                            &nbsp; + &nbsp;

                            ENV:
                           
                            <asp:Label ID="ENV" runat="server" Text="0"></asp:Label>
                            &nbsp; + &nbsp;

                            FORWARDING:
                           
                            <asp:Label ID="FORWARDING_FEES" runat="server" Text="0"></asp:Label>
                            &nbsp; + &nbsp;

                            PRACTICAL:
                           
                            <asp:Label ID="PRACTICAL" runat="server" Text="0"></asp:Label>
                            &nbsp; = &nbsp;

                            TOTAL:
                           
                            <asp:Label ID="TOTAL1" runat="server" Text="0"></asp:Label>
                        </strong>
                    </div>
                </div>
            </div>

            <div class="row">
                <div class="col-sm-12">
                    <asp:Label ID="lbl_feesdetails" runat="server" Font-Size="18px"></asp:Label>
                </div>
            </div>

            <div class="row">
                <div class="col-sm-12">
                    <asp:Label ID="lbl_id" runat="server" Visible="false"></asp:Label>
                </div>
            </div>

            <span class="blinking font-weight-bold">परीक्षार्थी विश्वविद्यालय आवेदन क्र. में अपने रोल नंबर की प्रविष्टि करें।
            </span>
            <span class="text-danger">*</span>
            <br />

            <span class="blinking font-weight-bold">कृपया छात्र का प्रकार चुनें: नियमित (REGULAR), पूर्व नियमित (Ex-REGULAR),
                प्राइवेट (Private) या पूरक (Supplementary), उसके बाद आगे बढ़ें।
            </span>
            <span class="text-danger">*</span>

            <br />
            <br />

            <!-- EXAM CLASS DETAILS -->
            <h6 class="text-primary">Exam Class Details</h6>

            <div class="row">

                <div class="col-sm-2">
                    <div class="form-group fill">
                        <label>कक्षा का स्तर (Class Type)<span class="text-danger">*</span></label>
                        <asp:DropDownList ID="ddl_admissionclasstype" runat="server"
                            CssClass="form-control" ClientIDMode="Static"
                            AutoPostBack="true"
                            OnSelectedIndexChanged="ddl_admissionclasstype_SelectedIndexChanged">
                        </asp:DropDownList>
                    </div>
                </div>

                <div class="col-sm-2">
                    <div class="form-group fill">
                        <label>कक्षा (Class)<span class="text-danger">*</span></label>
                        <asp:DropDownList ID="ddl_admissionclass" runat="server"
                            AutoPostBack="true"
                            OnSelectedIndexChanged="ddl_admissionclass_SelectedIndexChanged"
                            CssClass="form-control" ClientIDMode="Static">
                        </asp:DropDownList>

                        <asp:RequiredFieldValidator ID="RequiredFieldValidator5" runat="server"
                            ForeColor="Red" ErrorMessage="कृपया पाठ्यक्रम / कक्षा चुनिये"
                            ControlToValidate="ddl_admissionclass" ValidationGroup="g1"
                            Display="Dynamic" InitialValue="0">
                        </asp:RequiredFieldValidator>
                    </div>
                </div>

                <div class="col-sm-2">
                    <div class="form-group fill">
                        <label>वर्ष (Year)<span class="text-danger">*</span></label>
                        <asp:DropDownList ID="ddl_YEAR" runat="server"
                            AutoPostBack="true"
                            OnSelectedIndexChanged="ddl_YEAR_SelectedIndexChanged"
                            CssClass="form-control" ClientIDMode="Static">
                        </asp:DropDownList>
                    </div>
                </div>

                <div class="col-sm-3">
                    <div class="form-group fill">
                        <label>छात्र का प्रकार चुनें<span class="text-danger">*</span></label>
                        <asp:DropDownList ID="ddl_StudentType" runat="server" CssClass="form-control">
                        </asp:DropDownList>
                    </div>
                </div>

                <div class="col-sm-3">
                    <div class="form-group fill">
                        <label>
                            विश्वविद्यालय आवेदन क्र. (University Application No.)
                           
                            <span class="text-danger">*</span>
                        </label>

                        <asp:TextBox ID="txt_university_application" runat="server" CssClass="form-control">
                        </asp:TextBox>

                        <asp:FilteredTextBoxExtender ID="FilteredTextBoxExtender2" runat="server"
                            Enabled="true" TargetControlID="txt_university_application"
                            ValidChars="abcdefghijklmnopqrstuvwxyz ABCDEFGHIJKLMNOPQRSTUVWXYZ0123456789/.-+">
                        </asp:FilteredTextBoxExtender>

                        <asp:RequiredFieldValidator ID="RequiredFieldValidator12" runat="server"
                            ForeColor="Red" ErrorMessage="कृपया विश्वविद्यालय आवेदन क्र. प्रविष्ट करें"
                            ControlToValidate="txt_university_application"
                            ValidationGroup="g1" Display="Dynamic">
                        </asp:RequiredFieldValidator>
                    </div>
                </div>

            </div>

            <div class="row">
                <div class="col-sm-12">
                    <h4 class="fee-total">Fees to be paid Rs.
                       
                        <asp:Label ID="TOTAL" runat="server" Text="0" ForeColor="Red"></asp:Label>/-
                    </h4>
                </div>
            </div>
            <!-- PERSONAL DETAILS -->
            <br />
            <h6 class="text-primary">Personal Details</h6>

            <div class="row">

                <div class="col-sm-3">
                    <div class="form-group fill">
                        <label>
                            आवेदक का नाम (Name of the Candidate)
                           
                            <span class="text-danger">*</span>
                        </label>

                        <asp:TextBox ID="txt_name" runat="server" CssClass="form-control">
                        </asp:TextBox>

                        <asp:FilteredTextBoxExtender ID="txt_name_FilteredTextBoxExtender"
                            runat="server" Enabled="true" TargetControlID="txt_name"
                            ValidChars="abcdefghijklmnopqrstuvwxyz. ABCDEFGHIJKLMNOPQRSTUVWXYZ">
                        </asp:FilteredTextBoxExtender>

                        <asp:RequiredFieldValidator ID="RequiredFieldValidator17" runat="server"
                            ForeColor="Red" ErrorMessage="कृपया आवेदक का नाम प्रविष्ट करें"
                            ControlToValidate="txt_name" ValidationGroup="g1" Display="Dynamic">
                        </asp:RequiredFieldValidator>
                    </div>
                </div>

                <div class="col-sm-2">
                    <div class="form-group fill">
                        <label>जन्मतिथि (DOB)<span class="text-danger">*</span> (DD-MM-YYYY)</label>

                        <asp:TextBox ID="txt_dob" runat="server" CssClass="form-control date2"
                            data-mask="99-99-9999" MaxLength="10" autocomplete="off">
                        </asp:TextBox>

                        <asp:FilteredTextBoxExtender ID="FilteredTextBoxExtender1" runat="server"
                            Enabled="true" TargetControlID="txt_dob" ValidChars="0123456789-">
                        </asp:FilteredTextBoxExtender>

                        <asp:RequiredFieldValidator ID="RequiredFieldValidator3" runat="server"
                            ForeColor="Red" ErrorMessage="कृपया जन्मतिथि प्रविष्ट करें"
                            ControlToValidate="txt_dob" ValidationGroup="g1" Display="Dynamic">
                        </asp:RequiredFieldValidator>
                    </div>
                </div>

                <div class="col-sm-2">
                    <div class="form-group fill">
                        <label>लिंग (Gender)<span class="text-danger">*</span></label>

                        <asp:DropDownList ID="ddl_gender" runat="server"
                            CssClass="form-control" ClientIDMode="Static">
                        </asp:DropDownList>

                        <asp:RequiredFieldValidator ID="RequiredFieldValidator4" runat="server"
                            ForeColor="Red" ErrorMessage="कृपया लिंग चुनिये"
                            ControlToValidate="ddl_gender" ValidationGroup="g1"
                            Display="Dynamic" InitialValue="0">
                        </asp:RequiredFieldValidator>
                    </div>
                </div>

                <div class="col-sm-2">
                    <div class="form-group fill">
                        <label>वर्ग (Category)<span class="text-danger">*</span></label>

                        <asp:DropDownList ID="ddl_category" runat="server"
                            CssClass="form-control" ClientIDMode="Static">
                        </asp:DropDownList>

                        <asp:RequiredFieldValidator ID="RequiredFieldValidator7" runat="server"
                            ForeColor="Red" ErrorMessage="कृपया वर्ग चुनिये"
                            ControlToValidate="ddl_category" ValidationGroup="g1"
                            Display="Dynamic" InitialValue="Select">
                        </asp:RequiredFieldValidator>
                    </div>
                </div>

                <div class="col-sm-3">
                    <div class="form-group fill">
                        <label>
                            पिता/पति का नाम (Father/Husband name)
                           
                            <span class="text-danger">*</span>
                        </label>

                        <asp:TextBox ID="txt_father" runat="server" CssClass="form-control">
                        </asp:TextBox>

                        <asp:FilteredTextBoxExtender ID="FilteredTextBoxExtender3" runat="server"
                            Enabled="true" TargetControlID="txt_father"
                            ValidChars="abcdefghijklmnopqrstuvwxyz . ABCDEFGHIJKLMNOPQRSTUVWXYZ">
                        </asp:FilteredTextBoxExtender>

                        <asp:RequiredFieldValidator ID="RequiredFieldValidator8" runat="server"
                            ForeColor="Red" ErrorMessage="कृपया पिता का नाम प्रविष्ट करें"
                            ControlToValidate="txt_father" ValidationGroup="g1" Display="Dynamic">
                        </asp:RequiredFieldValidator>
                    </div>
                </div>

            </div>

            <div class="row">

                <div class="col-sm-2">
                    <div class="form-group fill">
                        <label>ई-मेल (E-mail)<span class="text-danger">*</span></label>

                        <asp:TextBox ID="txt_emailid" runat="server"
                            CssClass="form-control" ClientIDMode="Static">
                        </asp:TextBox>

                        <asp:RegularExpressionValidator ID="RegularExpressionValidator1" runat="server"
                            ControlToValidate="txt_emailid"
                            ErrorMessage="कृपया सही ई-मेल प्रविष्ट करें"
                            ValidationExpression="\w+([-+.']\w+)*@\w+([-.]\w+)*\.\w+([-.]\w+)*"
                            Display="Dynamic" ValidationGroup="g1">
                        </asp:RegularExpressionValidator>

                        <asp:RequiredFieldValidator ID="RequiredFieldValidator11" runat="server"
                            ForeColor="Red" ErrorMessage="कृपया ई-मेल प्रविष्ट करें"
                            ControlToValidate="txt_emailid" ValidationGroup="g1" Display="Dynamic">
                        </asp:RequiredFieldValidator>
                    </div>
                </div>

                <div class="col-sm-2">
                    <div class="form-group fill">
                        <label>माता का नाम (Mother's Name)<span class="text-danger">*</span></label>

                        <asp:TextBox ID="txt_mother" runat="server" CssClass="form-control">
                        </asp:TextBox>

                        <asp:FilteredTextBoxExtender ID="FilteredTextBoxExtender4" runat="server"
                            Enabled="true" TargetControlID="txt_mother"
                            ValidChars="abcdefghijklmnopqrstuvwxyz . ABCDEFGHIJKLMNOPQRSTUVWXYZ">
                        </asp:FilteredTextBoxExtender>

                        <asp:RequiredFieldValidator ID="RequiredFieldValidator9" runat="server"
                            ForeColor="Red" ErrorMessage="कृपया माता का नाम प्रविष्ट करें"
                            ControlToValidate="txt_mother" ValidationGroup="g1" Display="Dynamic">
                        </asp:RequiredFieldValidator>
                    </div>
                </div>

                <div class="col-sm-3">
                    <div class="form-group fill">
                        <label>
                            10 अंको का मोबाइल नं. (Whatsapp Mobile No.)
                           
                            <span class="text-danger">*</span>
                        </label>

                        <asp:TextBox ID="txt_mobile" runat="server"
                            CssClass="form-control" MaxLength="10">
                        </asp:TextBox>

                        <asp:FilteredTextBoxExtender ID="FilteredTextBoxExtender8" runat="server"
                            Enabled="true" TargetControlID="txt_mobile" ValidChars="0123456789">
                        </asp:FilteredTextBoxExtender>

                        <asp:RegularExpressionValidator ID="RegularExpressionValidator2" runat="server"
                            ErrorMessage="कृपया 10 अंको का मोबाइल नं. प्रविष्ट करें"
                            ControlToValidate="txt_mobile" ValidationExpression="\d{10}"
                            ValidationGroup="g1" Display="Dynamic">
                        </asp:RegularExpressionValidator>

                        <asp:RequiredFieldValidator ID="RequiredFieldValidator13" runat="server"
                            ForeColor="Red" ErrorMessage="कृपया मोबाईल नंबर प्रविष्ट करें"
                            ControlToValidate="txt_mobile" ValidationGroup="g1" Display="Dynamic">
                        </asp:RequiredFieldValidator>
                    </div>
                </div>

                <div class="col-sm-2">
                    <div class="form-group fill">
                        <label>Password<span class="text-danger">*</span></label>

                        <asp:Label ID="lbl_password" runat="server"
                            Font-Bold="true" ForeColor="Green">
                        </asp:Label>

                        <asp:TextBox ID="txt_password" runat="server"
                            TextMode="Password" CssClass="form-control">
                        </asp:TextBox>

                        <asp:RequiredFieldValidator ID="RequiredFieldValidator1" runat="server"
                            ForeColor="Red" ErrorMessage="कृपया पासवर्ड प्रविष्ट करें"
                            ControlToValidate="txt_password" ValidationGroup="g1" Display="Dynamic">
                        </asp:RequiredFieldValidator>
                    </div>
                </div>

                <div class="col-sm-2">
                    <div class="form-group fill">
                        <label>Re-enter Password<span class="text-danger">*</span></label>

                        <asp:TextBox ID="txt_repassword" runat="server"
                            TextMode="Password" CssClass="form-control">
                        </asp:TextBox>

                        <asp:RequiredFieldValidator ID="RequiredFieldValidator2" runat="server"
                            ForeColor="Red" ErrorMessage="कृपया पासवर्ड दोबारा प्रविष्ट करें"
                            ControlToValidate="txt_repassword" ValidationGroup="g1" Display="Dynamic">
                        </asp:RequiredFieldValidator>

                        <asp:CompareValidator ID="CompareValidator1" runat="server"
                            ForeColor="Red" ErrorMessage="Both Password are not Same"
                            ControlToValidate="txt_repassword" ControlToCompare="txt_password"
                            ValidationGroup="g1" Display="Dynamic">
                        </asp:CompareValidator>
                    </div>
                </div>

                <div class="col-sm-2">
                    <div class="form-group fill">

                        <asp:Button ID="btn_submit" runat="server" Text="Submit"
                            CssClass="btn btn-primary btn-sm mt-3 has-ripple"
                            ValidationGroup="g1" OnClick="btn_submit_Click" />

                        <asp:ValidationSummary ID="ValidationSummary1" runat="server"
                            ShowMessageBox="true" ShowSummary="false" ValidationGroup="g1" />

                        <asp:UpdateProgress ID="UpdateProgress1" runat="server">
                            <ProgressTemplate>
                                <img src="assets/images/loading.gif"
                                    style="left: 50%; top: 50%; position: absolute;"
                                    alt="Loading..." />
                            </ProgressTemplate>
                        </asp:UpdateProgress>

                        <asp:Label ID="lbl_msg" runat="server" ForeColor="Red"></asp:Label>

                    </div>
                </div>

            </div>

        </ContentTemplate>
    </asp:UpdatePanel>

</asp:Content>
