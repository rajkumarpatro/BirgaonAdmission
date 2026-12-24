<%@ Page Title="" Language="C#" MasterPageFile="~/AnualExam.master" EnableEventValidation="false" AutoEventWireup="true" CodeFile="AnualExamRegistration.aspx.cs" Inherits="AnualExamRegistration" %>

<%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit" TagPrefix="asp" %>
<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="Server">
    <style type="text/css">
        .blinking {
            font-size: 16px;
            animation: blinkingText 0.9s infinite;
        }

        @keyframes blinkingText {
            0% {
                color: #f00;
            }

            25% {
                color: #f00;
            }

            49% {
                color: transparent;
            }

            50% {
                color: #f00;
            }

            99% {
                color: transparent;
            }

            75% {
                color: #f00;
            }

            100% {
                color: #f00;
            }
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

            <div class="row" runat="server" id="dv_feesdetails">
                <asp:Label ID="lbl_coursename" runat="server" Visible="false"></asp:Label>
                <div class="col-sm-12 text-danger">
                    <strong>CourseID- <asp:Label ID="lbl_course_id" runat="server"></asp:Label>,AdmissionCourseId-
                        <asp:Label ID="lbl_admission_course_id" runat="server"></asp:Label>,<br />
                    ,Fees Done-<asp:Label runat="server" ID="lbl_fees_done"></asp:Label><br />JBS
                    <asp:Label ID="JBS_CYL" runat="server" Text="0"></asp:Label>
                         + 
                                            ENV-
                    <asp:Label ID="ENV" runat="server" Text="0"></asp:Label>
                        
                        +                         FORWARDING-
<asp:Label ID="FORWARDING_FEES" runat="server" Text="0"></asp:Label>
                        + 
                                            PRACTICAL-
                    <asp:Label ID="PRACTICAL" runat="server" Text="0"></asp:Label>= TOTAL- <asp:Label ID="TOTAL1" runat="server" Text="0"></asp:Label><br /></strong>
                </div>
            </div>
            <%--<h5 class="blinking">छात्र/ छात्रा स्वयं का नाम, पिता का नाम, माता का नाम एवं जन्म तिथि कक्षा 10वीं के प्रमाण पत्र के अनुसार ही भरें, किसी भी प्रकार की त्रुटी पाये जाने पर छात्र/ छात्रा स्वयं जिम्मेदार होंगे|</h5>--%>
            <div class="row">
                <div class="col-sm-12">
                    <asp:Label ID="lbl_feesdetails" runat="server" Font-Size="18px"></asp:Label>
                </div>
            </div>
            <div class="row">
                <div class="col-sm-12">
                    <asp:Label runat="server" ID="lbl_id" Visible="false"></asp:Label>
                </div>
            </div>
            <span class="blinking font-weight-bold"> परीक्षार्थी विश्वविद्यालय आवेदन क्र. में अपने रोल नंबर की प्रविष्टि करें।</span> <span class="text-danger">*</span><br/></br/>
            <span class="blinking font-weight-bold"> कृपया छात्र का प्रकार चुनें: नियमित (REGULAR .), पूर्व नियमित (Ex-REGULAR.), प्राइवेट (Private) या पूरक (Supplementary), उसके बाद आगे बढ़ें।</span> <span class="text-danger">*</span><br/></br/>
            <h6 class="text-primary">Exam Class Details</h6>
            <div class="row">
                <div class="col-sm-2">
                    <div class="form-group fill">
                        <label>कक्षा का स्तर (Class Type)<span class="text-danger">*</span></label>
                        <asp:DropDownList ID="ddl_admissionclasstype" runat="server" CssClass="form-control" ClientIDMode="Static" AutoPostBack="True" OnSelectedIndexChanged="ddl_admissionclasstype_SelectedIndexChanged"></asp:DropDownList>
                    </div>
                </div>
                <div class="col-sm-2">
                    <div class="form-group fill">
                        <label>कक्षा (Class)<span class="text-danger">*</span></label>
                        <asp:DropDownList ID="ddl_admissionclass" runat="server" AutoPostBack="true" OnSelectedIndexChanged="ddl_admissionclass_SelectedIndexChanged" CssClass="form-control" ClientIDMode="Static"></asp:DropDownList>
                        <asp:RequiredFieldValidator ID="RequiredFieldValidator5" ForeColor="Red" runat="server" ErrorMessage="कृपया पाठ्यक्रम / कक्षा  चुनिये" ControlToValidate="ddl_admissionclass" ValidationGroup="g1" Display="Dynamic" Text="कृपया पाठ्यक्रम / कक्षा  चुनिये" InitialValue="0"></asp:RequiredFieldValidator>

                    </div>
                </div>

                <div class="col-sm-2">
                    <div class="form-group fill">
                        <label>वर्ष (Year)<span class="text-danger">*</span></label>
                        <asp:DropDownList ID="ddl_YEAR" runat="server" AutoPostBack="true" OnSelectedIndexChanged="ddl_YEAR_SelectedIndexChanged" CssClass="form-control" ClientIDMode="Static">
                        </asp:DropDownList>

                    </div>
                </div>
                <div class="col-sm-3">
                    <div class="form-group fill">
                        <label>छात्र का प्रकार चुनें<span class="text-danger">*</span></label>
                        <asp:DropDownList ID="ddl_StudentType" runat="server" CssClass="form-control"></asp:DropDownList>
                    </div>
                </div>
                <div class="col-sm-3">
                    <div class="form-group fill">
                        <label>विश्वविद्यालय आवेदन क्र. (University Application No.) <span class="text-danger">*</span></label>
                        <asp:TextBox ID="txt_university_application" runat="server" class="form-control"></asp:TextBox>

                        <asp:FilteredTextBoxExtender ID="FilteredTextBoxExtender2" runat="server" Enabled="True" TargetControlID="txt_university_application" ValidChars="abcdefghijklmnopqrstuvwxyz ABCDEFGHIJKLMNOPQRSTUVWXYZ0123456789/.-+">
                        </asp:FilteredTextBoxExtender>
                        <asp:RequiredFieldValidator ID="RequiredFieldValidator12" ForeColor="Red" runat="server" ErrorMessage="कृपया विश्वविद्यालय आवेदन क्र. प्रविष्ट करें" ControlToValidate="txt_university_application" ValidationGroup="g1" Display="Dynamic" Text="कृपया विश्वविद्यालय आवेदन क्र. प्रविष्ट करें"></asp:RequiredFieldValidator>
                    </div>
                </div>
                             
            </div>
            <div class="row">   
                <div class="col-sm-3">
                    <h4>Fees to be paid Rs <asp:Label ID="TOTAL" runat="server" Text="0" ForeColor="Red"></asp:Label>/-</h4>
                </div>
            </div>
            <div runat="server" hidden="hidden">
                <div class="row">
                    <div class="col-sm-12">
                        <h6 class="text-primary">विश्वविद्यालय परीक्षा फॉर्म में भरे गए विषय अनुसार ही विषय भरें (Enter Subject Names as per University Application Form)</h6>
                    </div>
                </div>
                
            <div runat="server" id="dv_3rdsem" hidden="hidden">
                <h6 class="text-primary">Select Subject</h6>
                <div class="row">
                    <div class="col-md-6">
                        <div class="border rounded p-2 mb-4 bg-light">
                            <h5 class="text-primary mb-3">
                                <i class="fa fa-book"></i>&nbsp;1st Semester Subjects
                            </h5>

                            <div class="row">
                                <!-- GE Subject -->
                                <div class="col-md-6">
                                    <div class="form-group fill">
                                        <label class="font-weight-bold">
                                            GE Subject <span class="text-danger">*</span>
                                        </label>
                                        <asp:DropDownList ID="ddl_ge_sem1" runat="server" CssClass="form-control" ClientIDMode="Static"></asp:DropDownList>
                                        
                                    </div>
                                </div>

                                <!-- VAC Subject -->
                                <div class="col-md-6">
                                    <div class="form-group fill">
                                        <label class="font-weight-bold">
                                            VAC Subject <span class="text-danger">*</span>
                                        </label>
                                        <asp:DropDownList ID="ddl_vac_sem1" runat="server" CssClass="form-control" ClientIDMode="Static"></asp:DropDownList>
                                        
                                    </div>
                                </div>
                            </div>
                        </div>
                    </div>
                    <div class="col-md-6">
                        <div class="border rounded p-2 bg-light">
                            <h5 class="text-primary mb-3">
                                <i class="fa fa-book"></i>&nbsp;2nd Semester Subjects
                            </h5>

                            <div class="row">
                                <!-- GE Subject -->
                                <div class="col-md-6">
                                    <div class="form-group fill">
                                        <label class="font-weight-bold">
                                            GE Subject <span class="text-danger">*</span>
                                        </label>
                                        <asp:DropDownList ID="ddl_ge_sem2" runat="server" CssClass="form-control" ClientIDMode="Static"></asp:DropDownList>
                                        
                                    </div>
                                </div>

                                <!-- SEC Subject -->
                                <div class="col-md-6">
                                    <div class="form-group fill">
                                        <label class="font-weight-bold">
                                            SEC Subject <span class="text-danger">*</span>
                                        </label>

                                        <asp:DropDownList ID="ddl_sec_sem2" runat="server" CssClass="form-control" ClientIDMode="Static"></asp:DropDownList>
                                        
                                    </div>
                                </div>
                            </div>
                        </div>
                    </div>
                </div>
            </div>

            <div runat="server" id="dv_5thsemm" hidden="hidden">
                
                <div class="row">
                    
                    <div class="col-md-6">
                        <div class="border rounded p-2 bg-light">
                            <h5 class="text-primary mb-3">
                                <i class="fa fa-book"></i>&nbsp;3rd Semester Subjects
                            </h5>

                            <div class="row">
                                <!-- GE Subject -->
                                <div class="col-md-6">
                                    <div class="form-group fill">
                                        <label class="font-weight-bold">
                                            DSE Subject <span class="text-danger">*</span>
                                        </label>

                                       <asp:DropDownList ID="ddl_dse_sem3rd_5th" runat="server" CssClass="form-control" ClientIDMode="Static"></asp:DropDownList>
                                        
                                    </div>
                                </div>

                                <!-- SEC Subject -->
                                <div class="col-md-6">
                                    <div class="form-group fill">
                                        <label class="font-weight-bold">
                                            VAC Subject <span class="text-danger">*</span>
                                        </label>

                                       <asp:DropDownList ID="ddl_vac_sem3rd_5th" runat="server" CssClass="form-control" ClientIDMode="Static"></asp:DropDownList>
                                        
                                    </div>
                                </div>
                            </div>
                        </div>
                    </div>

                    <div class="col-md-6">
                        <div class="border rounded p-2 bg-light">
                            <h5 class="text-primary mb-3">
                                <i class="fa fa-book"></i>&nbsp;4th Semester Subjects
                            </h5>

                            <div class="row">
                                <!-- GE Subject -->
                                <div class="col-md-6">
                                    <div class="form-group fill">
                                        <label class="font-weight-bold">
                                            DSE Subject <span class="text-danger">*</span>
                                        </label>

                                        <asp:DropDownList ID="ddl_dse_sem4th_5th" runat="server" CssClass="form-control" ClientIDMode="Static"></asp:DropDownList>
                                        
                                    </div>
                                </div>

                                <!-- SEC Subject -->
                                <div class="col-md-6">
                                    <div class="form-group fill">
                                        <label class="font-weight-bold">
                                            SEC Subject <span class="text-danger">*</span>
                                        </label>
                                        <asp:DropDownList ID="ddl_sec_sem4th_5th" runat="server" CssClass="form-control" ClientIDMode="Static"></asp:DropDownList>
                                        
                                    </div>
                                </div>
                            </div>
                        </div>
                    </div>
                </div>
            </div>
            </div>


            <br />
            <h6 class="text-primary">Personal Details</h6>
            <div class="row">
                <div class="col-sm-3">
                    <div class="form-group fill">
                        <label>आवेदक का नाम (Name of the Candidate) <span class="text-danger">*</span></label>
                        <asp:TextBox ID="txt_name" runat="server" class="form-control"></asp:TextBox>

                        <asp:FilteredTextBoxExtender ID="txt_name_FilteredTextBoxExtender" runat="server" Enabled="True" TargetControlID="txt_name" ValidChars="abcdefghijklmnopqrstuvwxyz. ABCDEFGHIJKLMNOPQRSTUVWXYZ">
                        </asp:FilteredTextBoxExtender>
                        <asp:RequiredFieldValidator ID="RequiredFieldValidator17" ForeColor="Red" runat="server" ErrorMessage="कृपया आवेदक का नाम प्रविष्ट करें" ControlToValidate="txt_name" ValidationGroup="g1" Display="Dynamic" Text="कृपया आवेदक का नाम प्रविष्ट करें"></asp:RequiredFieldValidator>

                    </div>
                </div>
                <div class="col-sm-2">
                    <div class="form-group fill">
                        <label>जन्मतिथि (DOB)<span class="text-danger">*</span> (DD-MM-YYYY)</label>
                        <asp:TextBox ID="txt_dob" runat="server" CssClass="form-control date2" data-mask="99-99-9999" MaxLength="10" autocomplete="off"></asp:TextBox>


                        <asp:FilteredTextBoxExtender ID="FilteredTextBoxExtender1" runat="server" Enabled="True" TargetControlID="txt_dob" ValidChars="0123456789-">
                        </asp:FilteredTextBoxExtender>
                        <asp:RequiredFieldValidator ID="RequiredFieldValidator3" ForeColor="Red" runat="server" ErrorMessage="कृपया जन्मतिथि प्रविष्ट करें" ControlToValidate="txt_dob" ValidationGroup="g1" Display="Dynamic" Text="कृपया जन्मतिथि प्रविष्ट करें"></asp:RequiredFieldValidator>


                    </div>
                </div>


                <div class="col-sm-2">
                    <div class="form-group fill">
                        <label>लिंग (Gender)<span class="text-danger">*</span></label>
                        <asp:DropDownList ID="ddl_gender" runat="server" CssClass="form-control" ClientIDMode="Static"></asp:DropDownList>
                        <asp:RequiredFieldValidator ID="RequiredFieldValidator4" ForeColor="Red" runat="server" ErrorMessage="कृपया लिंग चुनिये" ControlToValidate="ddl_gender" ValidationGroup="g1" Display="Dynamic" Text="कृपया लिंग चुनिये" InitialValue="0"></asp:RequiredFieldValidator>

                    </div>
                </div>
                <div class="col-sm-2">
                    <div class="form-group fill">
                        <label>वर्ग (Category)<span class="text-danger">*</span></label>
                        <asp:DropDownList ID="ddl_category" runat="server" CssClass="form-control" ClientIDMode="Static"></asp:DropDownList>
                        <asp:RequiredFieldValidator ID="RequiredFieldValidator7" ForeColor="Red" runat="server" ErrorMessage="कृपया वर्ग चुनिये" ControlToValidate="ddl_category" ValidationGroup="g1" Display="Dynamic" Text="कृपया वर्ग चुनिये" InitialValue="Select"></asp:RequiredFieldValidator>
                    </div>
                </div>
                <div class="col-sm-3">
                    <div class="form-group fill">
                        <label>पिता/पति का नाम (Father/Husband name) <span class="text-danger">*</span></label>
                        <asp:TextBox ID="txt_father" runat="server" class="form-control"></asp:TextBox>

                        <asp:FilteredTextBoxExtender ID="FilteredTextBoxExtender3" runat="server" Enabled="True" TargetControlID="txt_father" ValidChars="abcdefghijklmnopqrstuvwxyz . ABCDEFGHIJKLMNOPQRSTUVWXYZ">
                        </asp:FilteredTextBoxExtender>
                        <asp:RequiredFieldValidator ID="RequiredFieldValidator8" ForeColor="Red" runat="server" ErrorMessage="कृपया पिता का नाम प्रविष्ट करें" ControlToValidate="txt_father" ValidationGroup="g1" Display="Dynamic" Text="कृपया पिता का नाम प्रविष्ट करें"></asp:RequiredFieldValidator>
                    </div>
                </div>
                
            </div>

            <div class="row">
                <div class="col-sm-2">
                    <div class="form-group fill">
                        <label>ई-मेल (E-mail) <span class="text-danger">*</span></label>
                        <asp:TextBox ID="txt_emailid" runat="server" CssClass="form-control" ClientIDMode="Static"></asp:TextBox>
                        <asp:RegularExpressionValidator ControlToValidate="txt_emailid" runat="server" ErrorMessage="कृपया सही ई-मेल प्रविष्ट करें" ValidationExpression="\w+([-+.']\w+)*@\w+([-.]\w+)*\.\w+([-.]\w+)*" Display="Dynamic" ValidationGroup="g1"></asp:RegularExpressionValidator>
                        <asp:RequiredFieldValidator ID="RequiredFieldValidator11" ForeColor="Red" runat="server" ErrorMessage="कृपया ई-मेल प्रविष्ट करें" ControlToValidate="txt_emailid" ValidationGroup="g1" Display="Dynamic" Text="कृपया ई-मेल प्रविष्ट करें"></asp:RequiredFieldValidator>
                    </div>
                </div>
                <div class="col-sm-2">
                    <div class="form-group fill">
                        <label>माता का नाम (Mother's Name)<span class="text-danger">*</span></label>
                        <asp:TextBox ID="txt_mother" runat="server" class="form-control"></asp:TextBox>

                        <asp:FilteredTextBoxExtender ID="FilteredTextBoxExtender4" runat="server" Enabled="True" TargetControlID="txt_mother" ValidChars="abcdefghijklmnopqrstuvwxyz . ABCDEFGHIJKLMNOPQRSTUVWXYZ">
                        </asp:FilteredTextBoxExtender>
                        <asp:RequiredFieldValidator ID="RequiredFieldValidator9" ForeColor="Red" runat="server" ErrorMessage="कृपया माता का नाम प्रविष्ट करें" ControlToValidate="txt_mother" ValidationGroup="g1" Display="Dynamic" Text="कृपया माता का नाम  प्रविष्ट करें"></asp:RequiredFieldValidator>
                    </div>
                </div>
                <div class="col-sm-3">
                <div class="form-group fill">
                    <label>10 अंको का मोबाइल नं. (Whatsapp Mobile No.) <span class="text-danger">*</span></label>
                    <asp:TextBox ID="txt_mobile" runat="server" class="form-control" MaxLength="10"></asp:TextBox>

                    <asp:FilteredTextBoxExtender ID="FilteredTextBoxExtender8" runat="server" Enabled="True" TargetControlID="txt_mobile" ValidChars="0123456789">
                    </asp:FilteredTextBoxExtender>
                    <asp:RegularExpressionValidator ID="RegularExpressionValidator2" runat="server" ErrorMessage="कृपया 10 अंको का मोबाइल नं. प्रविष्ट करें" ControlToValidate="txt_mobile" ValidationExpression="\d{10}" ValidationGroup="g1" Display="Dynamic"></asp:RegularExpressionValidator>
                    <asp:RequiredFieldValidator ID="RequiredFieldValidator13" ForeColor="Red" runat="server" ErrorMessage="कृपया मोबाईल नंबर प्रविष्ट करें" ControlToValidate="txt_mobile" ValidationGroup="g1" Display="Dynamic" Text="कृपया मोबाईल नंबर प्रविष्ट करें"></asp:RequiredFieldValidator>
                </div>
            </div>
                <div class="col-sm-2">
                    <div class="form-group fill">
                        <label>Password<span class="text-danger">*</span></label>
                        <asp:Label ID="lbl_password" runat="server" Font-Bold="true" ForeColor="Green"></asp:Label>
                        <asp:TextBox ID="txt_password" runat="server" TextMode="Password" CssClass="form-control"></asp:TextBox>

                        <asp:RequiredFieldValidator ID="RequiredFieldValidator1" ForeColor="Red" runat="server" ErrorMessage="कृपया पासवर्ड प्रविष्ट करें" ControlToValidate="txt_password" ValidationGroup="g1" Display="Dynamic" Text="कृपया पासवर्ड प्रविष्ट करें"></asp:RequiredFieldValidator>
                    </div>
                </div>
                <div class="col-sm-2">
                    <div class="form-group fill">
                        <label>Re-enter Password<span class="text-danger">*</span></label>
                        <asp:TextBox ID="txt_repassword" runat="server" TextMode="Password" CssClass="form-control"></asp:TextBox>

                        <asp:RequiredFieldValidator ID="RequiredFieldValidator2" ForeColor="Red" runat="server" ErrorMessage="कृपया पासवर्ड दोबारा प्रविष्ट करें" ControlToValidate="txt_repassword" ValidationGroup="g1" Display="Dynamic" Text="कृपया पासवर्ड दोबारा प्रविष्ट करें"></asp:RequiredFieldValidator>
                        <asp:CompareValidator ID="CompareValidator1" runat="server" ForeColor="Red" ErrorMessage="Both Password are not Same" ControlToValidate="txt_repassword" ControlToCompare="txt_password" ValidationGroup="g1" Display="Dynamic" Text="Both Password are not Same"></asp:CompareValidator>
                    </div>
                </div>

                <div class="col-sm-2">
                    <div class="form-group fill">
                        <asp:Button ID="btn_submit" runat="server" Text="Submit" class="btn btn-primary btn-sm mt-3 has-ripple" ValidationGroup="g1" OnClick="btn_submit_Click" />
                        <asp:ValidationSummary ID="ValidationSummary1" runat="server" ShowMessageBox="True" ShowSummary="False" ValidationGroup="g1" />
                        <asp:UpdateProgress ID="UpdateProgress1" runat="server">
                            <ProgressTemplate>
                                <img src="assets/images/loading.gif" style="left: 50%; top: 50%; position: absolute;" alt="Loading..." />
                            </ProgressTemplate>
                        </asp:UpdateProgress>
                        &nbsp;
                    
                        <asp:Label runat="server" ID="lbl_msg" ForeColor="Red"></asp:Label>

                    </div>
                </div>
            </div>
            


            <div class="row">
                
            </div>



        </ContentTemplate>
    </asp:UpdatePanel>

    

</asp:Content>

