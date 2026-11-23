<%@ Page Title="" Language="C#" MasterPageFile="~/Home.master" EnableEventValidation="false" AutoEventWireup="true" CodeFile="StudentRegistration.aspx.cs" Inherits="StudentRegistration" %>

<%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit" TagPrefix="asp" %>
<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="Server">
    <style type="text/css">
        .blinking {
            font-size: 16px;
            animation: blinkingText 0.8s infinite;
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
    <style>
        .fees-card {
            border: none;
            border-radius: 15px;
            overflow: hidden;
            box-shadow: 0 5px 20px rgba(0,0,0,0.15);
            margin-bottom: 20px;
        }

        .fees-header {
            background: linear-gradient(135deg, #007bff, #00c6ff);
            color: #fff;
            padding: 15px;
            font-size: 22px;
            font-weight: 600;
            text-align: center;
        }

        .fees-section {
            padding: 12px;
            margin-bottom: 10px;
            border-radius: 10px;
            color: #000;
            font-weight: 600;
        }

        .govt-fees {
            background: #d9f2ff;
            border-left: 6px solid #0099ff;
        }

        .pd-fees {
            background: #ffe0e0;
            border-left: 6px solid #ff4d4d;
        }

        .af-fees {
            background: #fff4cc;
            border-left: 6px solid #ffcc00;
        }

        .nongovt-fees {
            background: #f5e6ff;
            border-left: 6px solid #9933ff;
        }

        .grand-total {
            background: linear-gradient(135deg,#28a745,#5dd39e);
            color: white;
            text-align: center;
            font-size: 26px;
            font-weight: bold;
            padding: 15px;
            border-radius: 12px;
        }

        .fee-label {
            color: #444;
            font-weight: 600;
        }

        .fee-value {
            color: #000;
            font-weight: bold;
        }

        .total-badge {
            background: #fff;
            color: #000;
            padding: 3px 1px;
            border-radius: 20px;
            font-size: 16px;
            margin-left: 5px;
            font-weight: bold;
        }
    </style>
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="Server">
    <asp:ToolkitScriptManager ID="ToolkitScriptManager1" runat="server"></asp:ToolkitScriptManager>
    <asp:UpdatePanel ID="UpdatePanel1" runat="server">
        <Triggers>
            <asp:AsyncPostBackTrigger ControlID="ddl_admissionclasstype" />
            <asp:AsyncPostBackTrigger ControlID="ddl_admissionclass" />
            <asp:AsyncPostBackTrigger ControlID="ddl_part" />
            <asp:AsyncPostBackTrigger ControlID="ddl_gender" />
            <asp:AsyncPostBackTrigger ControlID="ddl_category" />
            <asp:AsyncPostBackTrigger ControlID="ddl_parentingovtjob" />
            <asp:AsyncPostBackTrigger ControlID="ddl_12thboard" />
            <asp:AsyncPostBackTrigger ControlID="ddl_studymedium" />
            <asp:AsyncPostBackTrigger ControlID="ddl_college" />
            <asp:AsyncPostBackTrigger ControlID="ddl_university" />
        </Triggers>
        <ContentTemplate>

            <div class="row" runat="server" id="dv_feesdetails">
                <div class="col-sm-12">
                    <div class="card fees-card">
                        <div class="card-body">

                            <div class="text-center mb-3">
                                <h5>Course ID :
                            <asp:Label ID="lbl_course_id" runat="server" CssClass="text-primary"></asp:Label>

                                    |
                            Admission Course ID :
                            <asp:Label ID="lbl_admission_course_id" runat="server" CssClass="text-success"></asp:Label>
                                </h5>
                            </div>
                           <div class="row">
    <div class="col-sm-3">
        <div class="fees-section govt-fees">
            <h5>🏛 Government Fees</h5>
            TF = <asp:Label ID="TF" runat="server" Text="0" CssClass="fee-value" /> +
            LAB = <asp:Label ID="LAB" runat="server" Text="0" CssClass="fee-value" /> +
            AD = <asp:Label ID="AD" runat="server" Text="0" CssClass="fee-value" /> +
            ST = <asp:Label ID="ST" runat="server" Text="0" CssClass="fee-value" />

            <span class="total-badge">TOTAL =
                <asp:Label ID="GOVT" Text="0" runat="server" />
            </span>
        </div>
    </div>

    <div class="col-sm-9">
        <div class="fees-section pd-fees">
            <h5>📚 Personal Development Fees</h5>
            CS = <asp:Label ID="CS" Text="0" runat="server" /> +
            CM = <asp:Label ID="CM" Text="0" runat="server" /> +
            LIB = <asp:Label ID="LIB" Text="0" runat="server" /> +
            PW = <asp:Label ID="PW" Text="0" runat="server" /> +
            BS = <asp:Label ID="BS" Text="0" runat="server" /> +
            DEV = <asp:Label ID="DEV" Text="0" runat="server" /> +
            ID = <asp:Label ID="ID" Text="0" runat="server" /> +
            RC = <asp:Label ID="RC" Text="0" runat="server" /> +
            MAG = <asp:Label ID="MAG" Text="0" runat="server" /> +
            IE = <asp:Label ID="IE" Text="0" runat="server" /> +
            ENROLL = <asp:Label ID="ENROLL" Text="0" runat="server" /> +
            USPS = <asp:Label ID="USPS" Text="0" runat="server" /> +
            OP = <asp:Label ID="OP" Text="0" runat="server" /> + 

            <span class="total-badge">TOTAL PD =
                <asp:Label ID="TOTAL_PD" Text="0" runat="server" />
            </span>
        </div>
    </div>
</div>

<div class="row">
    <div class="col-sm-4">
        <div class="fees-section af-fees">
            <h5>🏫 Additional Fees</h5>
            INFRA = <asp:Label ID="INFRA" Text="0" runat="server" /> +
            SU = <asp:Label ID="SU" Text="0" runat="server" /> +
            SHS = <asp:Label ID="SHS" Text="0" runat="server" /> +
            PD = <asp:Label ID="PD" Text="0" runat="server" /> +
            SS = <asp:Label ID="SS" Text="0" runat="server" />

            <span class="total-badge">TOTAL AF =
                <asp:Label ID="TOTAL_AF" Text="0" runat="server" />
            </span>
        </div>
    </div>

    <div class="col-sm-8">
        <div class="fees-section nongovt-fees">
            <h5>📄 Other Charges</h5>
            MIGRATION = <asp:Label ID="MIGRATION" Text="0" runat="server" /> +
            FORWARDING = <asp:Label ID="FORWARDINGFEES" Text="0" runat="server" /> +
            DCF = <asp:Label ID="DCF" Text="0" runat="server" /> +
            PDF = <asp:Label ID="PDF" Text="0" runat="server" />

            <span class="total-badge">NON GOVT =
                <asp:Label ID="TOTAL_NON_GOVT" Text="0" runat="server" />
            </span>
            +
            JBS = <asp:Label ID="JBS" Text="0" runat="server" />

            <span class="total-badge" style="background: linear-gradient(135deg, #28a745, #5dd39e); color: white; text-align: center; font-size: 26px; font-weight: bold; padding: 15px; border-radius: 12px; margin-top: 10px; display: block;">₹ GRAND TOTAL :
                <asp:Label ID="TOTAL" Text="0" runat="server" />
            </span>
        </div>
    </div>
</div>

<%-- Hidden structural elements for control values alignment --%>
<asp:Label ID="Label2" runat="server" Visible="false" Text="0" />
<asp:Label ID="Label3" runat="server" Visible="false" Text="0" />
<asp:Label ID="Label4" runat="server" Visible="false" />
    

                            <!-- GRAND TOTAL -->


                            <div class="text-center mt-3">
                                <strong>Form Status Done:</strong>
                                <asp:Label runat="server" ID="Label1"></asp:Label><asp:Label runat="server" ID="lbl_form_done"></asp:Label>
                                |
                            <strong>Fees Status Done:</strong>
                                <asp:Label runat="server" ID="lbl_fees_done"></asp:Label>
                            </div>

                        </div>
                    </div>
                </div>
            </div>
            <%--<h5 class="blinking">छात्र/ छात्रा स्वयं का नाम, पिता का नाम, माता का नाम एवं जन्म तिथि विगत परीक्षा अंकसूची के अनुसार ही भरें, किसी भी प्रकार की त्रुटी पाये जाने पर छात्र/ छात्रा स्वयं जिम्मेदार होंगे|</h5>--%>
            <div class="row">
                <div class="col-sm-12">
                    <asp:Label ID="lbl_feesdetails" runat="server" CssClass="text-danger" Font-Size="18px" Font-Bold="true"></asp:Label>
                </div>
            </div>
            <div class="row">
                <div class="col-sm-12">
                    <asp:Label runat="server" ID="lbl_id" Visible="false"></asp:Label>
                    <h6 class="text-primary">Student Registration (Part-1)</h6>
                </div>
            </div>
            <h6 class="text-primary">Admission Class Details</h6>
            <div class="row">
                <div class="col-sm-2">
                    <div class="form-group fill">
                        <label>प्रवेश कक्षा का स्तर (Class Type)<span class="text-danger">*</span></label>
                        <asp:DropDownList ID="ddl_admissionclasstype" runat="server" CssClass="form-control" ClientIDMode="Static" AutoPostBack="True" OnSelectedIndexChanged="ddl_admissionclasstype_SelectedIndexChanged"></asp:DropDownList>
                    </div>
                </div>
                <div class="col-sm-3">
                    <div class="form-group fill">
                        <label>कक्षा (Class)<span class="text-danger">*</span></label>
                        <asp:DropDownList ID="ddl_admissionclass" runat="server" CssClass="form-control" ClientIDMode="Static" AutoPostBack="True" OnSelectedIndexChanged="ddl_admissionclass_SelectedIndexChanged"></asp:DropDownList>
                        <asp:RequiredFieldValidator ID="RequiredFieldValidator5" ForeColor="Red" runat="server" ErrorMessage="कृपया पाठ्यक्रम / कक्षा  चुनिये" ControlToValidate="ddl_admissionclass" ValidationGroup="g1" Display="Dynamic" Text="कृपया पाठ्यक्रम / कक्षा  चुनिये" InitialValue="0"></asp:RequiredFieldValidator>

                    </div>
                </div>

                <div class="col-sm-2">
                    <div class="form-group fill">
                        <label>सेमेस्टर (Semester)<span class="text-danger">*</span></label>
                        <asp:DropDownList ID="ddl_part" runat="server" CssClass="form-control" ClientIDMode="Static" AutoPostBack="True" OnSelectedIndexChanged="ddl_part_SelectedIndexChanged">
                        </asp:DropDownList>

                    </div>
                </div>
                <div class="col-sm-3">
                    <div class="form-group fill">
                        <label>विश्वविद्यालय आवेदन क्र. (University Application No.) <span class="text-danger">*</span></label>
                        <asp:TextBox ID="txt_university_application" runat="server" class="form-control text-uppercase"></asp:TextBox>

                        <asp:FilteredTextBoxExtender ID="FilteredTextBoxExtender2" runat="server" Enabled="True" TargetControlID="txt_university_application" ValidChars="abcdefghijklmnopqrstuvwxyz ABCDEFGHIJKLMNOPQRSTUVWXYZ0123456789/.-+">
                        </asp:FilteredTextBoxExtender>
                        <asp:RequiredFieldValidator ID="RequiredFieldValidator12" ForeColor="Red" runat="server" ErrorMessage="कृपया विश्वविद्यालय आवेदन क्र. प्रविष्ट करें" ControlToValidate="txt_university_application" ValidationGroup="g1" Display="Dynamic" Text="कृपया विश्वविद्यालय आवेदन क्र. प्रविष्ट करें"></asp:RequiredFieldValidator>

                    </div>
                </div>
                <div class="col-sm-2">
                    <div class="form-group fill">
                        <label>ABC ID/APAAR ID No.<span class="text-danger">*</span></label>
                        <asp:TextBox ID="txt_abcid" runat="server" class="form-control text-uppercase"></asp:TextBox>

                        <asp:FilteredTextBoxExtender ID="FilteredTextBoxExtender6" runat="server" Enabled="True" TargetControlID="txt_abcid" ValidChars="abcdefghijklmnopqrstuvwxyz ABCDEFGHIJKLMNOPQRSTUVWXYZ0123456789/.-+">
                        </asp:FilteredTextBoxExtender>
                        <asp:RequiredFieldValidator ID="RequiredFieldValidator14" ForeColor="Red" runat="server" ErrorMessage="Please Enter ABC ID/APAAR ID No." ControlToValidate="txt_abcid" ValidationGroup="g1" Display="Dynamic" Text="Please Enter ABC ID/APAAR ID No."></asp:RequiredFieldValidator>

                    </div>
                </div>
                <div class="col-sm-2">
                    <div class="form-group fill">
                        <label>Enrollment Number<span class="text-danger"></span></label>
                        <asp:TextBox ID="txt_enrollmentnumber" runat="server" class="form-control text-uppercase"></asp:TextBox>
                        <asp:FilteredTextBoxExtender ID="FilteredTextBoxExtender7" runat="server" Enabled="True" TargetControlID="txt_enrollmentnumber" ValidChars="abcdefghijklmnopqrstuvwxyz ABCDEFGHIJKLMNOPQRSTUVWXYZ0123456789/.-+">
                        </asp:FilteredTextBoxExtender>

                    </div>
                </div>
                <div class="col-sm-2" runat="server" id="dv_12thboard">
                    <div class="form-group fill">
                        <label>12वीं बोर्ड (12th Board)<span class="text-danger">*</span></label>
                        <asp:DropDownList ID="ddl_12thboard" runat="server" CssClass="form-control" ClientIDMode="Static" AutoPostBack="True" OnSelectedIndexChanged="ddl_12thboard_SelectedIndexChanged">
                            <asp:ListItem Value="CG Board" Text="CG Board"></asp:ListItem>
                            <asp:ListItem Value="CG Open Board" Text="CG Open Board"></asp:ListItem>
                            <asp:ListItem Value="CBSE Board" Text="CBSE Board"></asp:ListItem>
                            <asp:ListItem Value="Other Board" Text="Other Board"></asp:ListItem>
                        </asp:DropDownList>

                    </div>
                </div>
                <div class="col-sm-2">
                    <div class="position-relative form-group">
                        <label>Mode of Study of Last Year<span class="text-danger">*</span></label>
                        <asp:DropDownList ID="ddl_studymedium" AutoPostBack="true" runat="server" CssClass="form-control" ClientIDMode="Static" OnSelectedIndexChanged="ddl_studymedium_SelectedIndexChanged">
                            <asp:ListItem Value="Regular" Text="Regular"></asp:ListItem>
                            <asp:ListItem Value="Private" Text="Private"></asp:ListItem>
                        </asp:DropDownList>
                    </div>
                </div> 
                <div class="col-sm-2" runat="server" id="dv_college">
                    <div class="position-relative form-group">
                        <label>Select College<span class="text-danger">*</span></label>
                        <asp:DropDownList ID="ddl_college" AutoPostBack="true" runat="server" CssClass="form-control" ClientIDMode="Static" OnSelectedIndexChanged="ddl_college_SelectedIndexChanged">
                            <asp:ListItem Value="Shaheed Nandkumar Patel Shaskiya Mahavidyalaya Birgaon, Raipur Chhattisgarh" Text="Shaheed Nandkumar Patel Shaskiya Mahavidyalaya Birgaon, Raipur Chhattisgarh"></asp:ListItem>
                            <asp:ListItem Value="Other College" Text="Other College"></asp:ListItem>
                        </asp:DropDownList>
                    </div>
                </div> 
                <div class="col-sm-2" runat="server" id="dv_university">
                    <div class="position-relative form-group">
                        <label>Select University<span class="text-danger">*</span></label>
                        <asp:DropDownList ID="ddl_university" AutoPostBack="true" runat="server" CssClass="form-control" ClientIDMode="Static" OnSelectedIndexChanged="ddl_university_SelectedIndexChanged">
                            <asp:ListItem Value="Pt. Ravishankar Shukla University, Raipur" Text="Pt. Ravishankar Shukla University, Raipur"></asp:ListItem>
                            <asp:ListItem Value="Other University" Text="Other University"></asp:ListItem>
                        </asp:DropDownList>
                    </div>
                </div>
                  <div class="col-sm-2">
                    <div class="position-relative form-group">
                        <label>पिछले वर्ष गैप है? (Gap Last Year?) <span class="text-danger">*</span></label>
                        <asp:DropDownList ID="ddl_gap" AutoPostBack="true" runat="server" CssClass="form-control" ClientIDMode="Static" OnSelectedIndexChanged="ddl_gap_SelectedIndexChanged">
                        </asp:DropDownList>
                    </div>
                </div> 
            </div>
            <h6 class="text-primary">Personal Details</h6>
            <div class="blinking">छात्र/ छात्रा स्वयं का नाम, पिता का नाम, माता का नाम एवं जन्म तिथि विगत परीक्षा अंकसूची के अनुसार ही भरें, किसी भी प्रकार की त्रुटी पाये जाने पर छात्र/ छात्रा स्वयं जिम्मेदार होंगे|</div>
            <div class="row">
                <div class="col-sm-3">
                    <div class="form-group fill">
                        <label>आवेदक का नाम (Name of the Candidate) <span class="text-danger">*</span></label>
                        <asp:TextBox ID="txt_name" runat="server" class="form-control text-uppercase"></asp:TextBox>

                        <asp:FilteredTextBoxExtender ID="txt_name_FilteredTextBoxExtender" runat="server" Enabled="True" TargetControlID="txt_name" ValidChars="abcdefghijklmnopqrstuvwxyz ABCDEFGHIJKLMNOPQRSTUVWXYZ">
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
                        <asp:DropDownList ID="ddl_gender" runat="server" CssClass="form-control" ClientIDMode="Static" AutoPostBack="true" OnSelectedIndexChanged="ddl_gender_SelectedIndexChanged"></asp:DropDownList>
                        <asp:RequiredFieldValidator ID="RequiredFieldValidator4" ForeColor="Red" runat="server" ErrorMessage="कृपया लिंग चुनिये" ControlToValidate="ddl_gender" ValidationGroup="g1" Display="Dynamic" Text="कृपया लिंग चुनिये" InitialValue="0"></asp:RequiredFieldValidator>

                    </div>
                </div>
                <div class="col-sm-3">
                    <div class="form-group fill">
                        <label>पिता/पति का नाम (Father/Husband name) <span class="text-danger">*</span></label>
                        <asp:TextBox ID="txt_father" runat="server" class="form-control text-uppercase"></asp:TextBox>

                        <asp:FilteredTextBoxExtender ID="FilteredTextBoxExtender3" runat="server" Enabled="True" TargetControlID="txt_father" ValidChars="abcdefghijklmnopqrstuvwxyz . ABCDEFGHIJKLMNOPQRSTUVWXYZ">
                        </asp:FilteredTextBoxExtender>
                        <asp:RequiredFieldValidator ID="RequiredFieldValidator8" ForeColor="Red" runat="server" ErrorMessage="कृपया पिता का नाम प्रविष्ट करें" ControlToValidate="txt_father" ValidationGroup="g1" Display="Dynamic" Text="कृपया पिता का नाम प्रविष्ट करें"></asp:RequiredFieldValidator>
                    </div>
                </div>
                <div class="col-sm-2">
                    <div class="form-group fill">
                        <label>माता का नाम (Mother's Name)<span class="text-danger">*</span></label>
                        <asp:TextBox ID="txt_mother" runat="server" class="form-control text-uppercase"></asp:TextBox>

                        <asp:FilteredTextBoxExtender ID="FilteredTextBoxExtender4" runat="server" Enabled="True" TargetControlID="txt_mother" ValidChars="abcdefghijklmnopqrstuvwxyz . ABCDEFGHIJKLMNOPQRSTUVWXYZ">
                        </asp:FilteredTextBoxExtender>
                        <asp:RequiredFieldValidator ID="RequiredFieldValidator9" ForeColor="Red" runat="server" ErrorMessage="कृपया माता का नाम प्रविष्ट करें" ControlToValidate="txt_mother" ValidationGroup="g1" Display="Dynamic" Text="कृपया माता का नाम  प्रविष्ट करें"></asp:RequiredFieldValidator>
                    </div>
                </div>
                
                </div>
            <div class="row">
                <div class="col-sm-3">
                    <div class="form-group fill">
                        <label>अभिभावक का नाम (Guardian's Name) <span class="text-danger">Optional</span></label>
                        <asp:TextBox ID="txt_guardian" runat="server" class="form-control text-uppercase"></asp:TextBox>
                        <asp:FilteredTextBoxExtender ID="FilteredTextBoxExtender5" runat="server" Enabled="True" TargetControlID="txt_guardian" ValidChars="abcdefghijklmnopqrstuvwxyz . ABCDEFGHIJKLMNOPQRSTUVWXYZ">
                        </asp:FilteredTextBoxExtender>
                        
                </div>
            </div>
                    <div class="col-sm-2">
                    <div class="form-group fill">
                        <label>ब्लड ग्रुप (Blood Group) <span class="text-danger">*</span></label>
                        <asp:DropDownList ID="ddl_bloodgroup" runat="server" CssClass="form-control" ClientIDMode="Static"></asp:DropDownList>
                        <asp:RequiredFieldValidator ID="RequiredFieldValidator11" ForeColor="Red" runat="server" ErrorMessage="कृपया ब्लड ग्रुप चुनिये" ControlToValidate="ddl_bloodgroup" ValidationGroup="g1" Display="Dynamic" Text="कृपया ब्लड ग्रुप चुनिये" InitialValue="Select"></asp:RequiredFieldValidator>
                    </div>
                </div>
                 <div class="col-sm-2">
                    <div class="form-group fill">
                        <label>पिता का व्यवसाय<span class="text-danger">*</span></label>
                        <asp:DropDownList ID="ddl_father_occ" runat="server" CssClass="form-control" ClientIDMode="Static"></asp:DropDownList>
                        <asp:RequiredFieldValidator ID="RequiredFieldValidator10" ForeColor="Red" runat="server" ErrorMessage="कृपया पिता का व्यवसाय चुनिये" ControlToValidate="ddl_father_occ" ValidationGroup="g1" Display="Dynamic" Text="कृपया पिता का व्यवसाय चुनिये" InitialValue="Select"></asp:RequiredFieldValidator>
                    </div>
                </div>
                <div class="col-sm-2">
                    <div class="form-group fill">
                        <label>माता का व्यवसाय<span class="text-danger">*</span></label>
                        <asp:DropDownList ID="ddl_mother_occ" runat="server" CssClass="form-control" ClientIDMode="Static"></asp:DropDownList>
                        <asp:RequiredFieldValidator ID="RequiredFieldValidator20" ForeColor="Red" runat="server" ErrorMessage="कृपया माता का व्यवसाय चुनिये" ControlToValidate="ddl_mother_occ" ValidationGroup="g1" Display="Dynamic" Text="कृपया माता का व्यवसाय चुनिये" InitialValue="Select"></asp:RequiredFieldValidator>
                    </div>
                </div>
                <div class="col-sm-2">
                    <div class="form-group fill">
                        <label>धर्म (Religion)<span class="text-danger">*</span></label>
                        <asp:DropDownList ID="ddl_religion" runat="server" CssClass="form-control" ClientIDMode="Static"></asp:DropDownList>
                        <asp:RequiredFieldValidator ID="RequiredFieldValidator6" ForeColor="Red" runat="server" ErrorMessage="कृपया धर्म चुनिये" ControlToValidate="ddl_religion" ValidationGroup="g1" Display="Dynamic" Text="कृपया धर्म चुनिये" InitialValue="Select"></asp:RequiredFieldValidator>


                    </div>
                </div>

                </div>
            <div class="row">
                <div class="col-sm-2">
                    <div class="form-group fill">
                        <label>अल्पसंख्यक (Minority) <span class="text-danger">*</span></label>
                        <asp:DropDownList ID="ddl_minority" runat="server" CssClass="form-control" ClientIDMode="Static"></asp:DropDownList>

                    </div>
                </div>

                <div class="col-sm-2">
                    <div class="form-group fill">
                        <label>वर्ग (Category)<span class="text-danger">*</span></label>
                        <asp:DropDownList ID="ddl_category" runat="server" CssClass="form-control" ClientIDMode="Static" AutoPostBack="true" OnSelectedIndexChanged="ddl_category_SelectedIndexChanged"></asp:DropDownList>
                        <asp:RequiredFieldValidator ID="RequiredFieldValidator7" ForeColor="Red" runat="server" ErrorMessage="कृपया वर्ग चुनिये" ControlToValidate="ddl_category" ValidationGroup="g1" Display="Dynamic" Text="कृपया वर्ग चुनिये" InitialValue="Select"></asp:RequiredFieldValidator>
                    </div>
                </div>

                <div class="col-sm-2">
                    <div class="form-group fill">
                        <label>Divyang (दिव्यांग)<span class="text-danger">*</span></label>
                        <asp:DropDownList ID="ddl_ph" runat="server" CssClass="form-control" ClientIDMode="Static"></asp:DropDownList>

                    </div>
                </div>
                
                     <div class="col-sm-2">
                    <div class="form-group fill">
                        <label>वैवाहिक स्थिति<span class="text-danger">*</span></label>
                        <asp:DropDownList ID="ddl_marital" runat="server" CssClass="form-control" ClientIDMode="Static"></asp:DropDownList>


                    </div>
                </div>
                <div class="col-sm-2" runat="server">
                    <div class="form-group fill">
                        <label>पिता या माता शासकीय कर्मचारी है?<span class="text-danger">*</span></label>
                        <asp:DropDownList ID="ddl_parentingovtjob" runat="server" CssClass="form-control" ClientIDMode="Static" AutoPostBack="True" OnSelectedIndexChanged="ddl_parentingovtjob_SelectedIndexChanged">
                        </asp:DropDownList>
                    </div>
                </div>
                <div class="col-sm-2">
                    <div class="form-group fill">
                        <label>आर्थिक रूप से पिछड़ा (EWS)? <span class="text-danger">*</span></label>
                        <asp:DropDownList ID="ddl_bpl" runat="server" CssClass="form-control" ClientIDMode="Static"></asp:DropDownList>

                    </div>
                </div>
            </div>
                

            <div class="row">
                

           
                
                <div class="col-sm-2" id="dv_bplnumber">
                    <div class="form-group fill">
                        <label>बी.पी.एल. कार्ड नं. <span class="text-danger">*</span></label>
                        <asp:TextBox ID="txt_bplno" runat="server" class="form-control text-uppercase"></asp:TextBox>
                    </div>
                </div>
                <div class="col-sm-2">
                    <div class="form-group fill">
                        <label>Interested in Sports?<span class="text-danger"></span></label>
                        <asp:DropDownList ID="ddl_sports" runat="server" CssClass="form-control" ClientIDMode="Static"></asp:DropDownList>
                    </div>
                </div>
                <div class="col-sm-2">
                    <div class="form-group fill">
                        <label>Interested in NSS?<span class="text-danger"></span></label>
                        <asp:DropDownList ID="ddl_nss" runat="server" CssClass="form-control" ClientIDMode="Static"></asp:DropDownList>
                    </div>
                </div>
                <div class="col-sm-2">
                    <div class="form-group fill">
                        <label>Interested in Red Ribbon Club?<span class="text-danger"></span></label>
                        <asp:DropDownList ID="ddl_redribbon" runat="server" CssClass="form-control" ClientIDMode="Static"></asp:DropDownList>
                    </div>
                </div>
            </div>

            <div class="row">
                <div class="col-sm-2">
                    <div class="form-group fill">
                        <label>Password<span class="text-danger">*</span></label>
                        <asp:Label ID="lbl_password" runat="server" Font-Bold="true" ForeColor="Green"></asp:Label>
                        <asp:TextBox ID="txt_password" runat="server" CssClass="form-control"></asp:TextBox>

                        <asp:RequiredFieldValidator ID="txtpassword_Validator" ForeColor="Red" runat="server" ErrorMessage="कृपया पासवर्ड प्रविष्ट करें" ControlToValidate="txt_password" ValidationGroup="g1" Display="Dynamic" Text="कृपया पासवर्ड प्रविष्ट करें"></asp:RequiredFieldValidator>
                    </div>
                </div>
                <div class="col-sm-2">
                    <div class="form-group fill">
                        <label>Re-enter Password<span class="text-danger">*</span></label>
                        <asp:TextBox ID="txt_repassword" runat="server"  CssClass="form-control"></asp:TextBox>

                        <asp:RequiredFieldValidator ID="retxtpassword_Validator" ForeColor="Red" runat="server" ErrorMessage="कृपया पासवर्ड दोबारा प्रविष्ट करें" ControlToValidate="txt_repassword" ValidationGroup="g1" Display="Dynamic" Text="कृपया पासवर्ड दोबारा प्रविष्ट करें"></asp:RequiredFieldValidator>
                        <asp:CompareValidator ID="CompareValidator1" runat="server" ForeColor="Red" ErrorMessage="Both Password are not Same" ControlToValidate="txt_repassword" ControlToCompare="txt_password" ValidationGroup="g1" Display="Dynamic" Text="Both Password are not Same"></asp:CompareValidator>
                    </div>
                </div>
                <div class="col-sm-3">
                    <div class="form-group fill">
                        <label>10 अंको का मोबाइल नं. (Whatsapp Mobile No.) <span class="text-danger">*</span></label>
                        <asp:TextBox ID="txt_mobile" runat="server" class="form-control text-uppercase" MaxLength="10"></asp:TextBox>

                        <asp:FilteredTextBoxExtender ID="FilteredTextBoxExtender8" runat="server" Enabled="True" TargetControlID="txt_mobile" ValidChars="0123456789">
                        </asp:FilteredTextBoxExtender>
                        <asp:RegularExpressionValidator ID="RegularExpressionValidator2" runat="server" ErrorMessage="कृपया 10 अंको का मोबाइल नं. प्रविष्ट करें" ControlToValidate="txt_mobile" ValidationExpression="\d{10}" ValidationGroup="g1" Display="Dynamic"></asp:RegularExpressionValidator>
                        <asp:RequiredFieldValidator ID="RequiredFieldValidator13" ForeColor="Red" runat="server" ErrorMessage="कृपया मोबाईल नंबर प्रविष्ट करें" ControlToValidate="txt_mobile" ValidationGroup="g1" Display="Dynamic" Text="कृपया मोबाईल नंबर प्रविष्ट करें"></asp:RequiredFieldValidator>
                    </div>
                </div>
                <div class="col-sm-5">
                    <div class="form-group fill">
                        <asp:Button ID="btn_submit" runat="server" Text="Next" class="btn btn-primary btn-sm mt-3 has-ripple" ValidationGroup="g1" OnClick="btn_submit_Click" />
                        <asp:UpdateProgress ID="UpdateProgress1" runat="server">
                            <ProgressTemplate>
                                <img src="assets/images/loading.gif" style="left: 50%; top: 50%; position: absolute;" alt="Loading..." />
                            </ProgressTemplate>
                        </asp:UpdateProgress>
                        &nbsp;
                    Already Registered? <a href="admissionindex.aspx">Back to Login</a>
                        <asp:Label runat="server" ID="lbl_msg" ForeColor="Red"></asp:Label>

                    </div>
                </div>
            </div>



        </ContentTemplate>
    </asp:UpdatePanel>

    <script>
        $(document).ready(function () {

            var bpl = $('#ddl_bpl option:selected').text();

            if (bpl == 'NO') {
                $('#dv_bplnumber').hide();
            }
            else {
                $('#dv_bplnumber').show();
            }

            $(document).on('change', '#ddl_bpl', function () {
                var bpl = $('#ddl_bpl option:selected').text();

                if (bpl == 'NO') {
                    $('#dv_bplnumber').hide();
                }
                else {
                    $('#dv_bplnumber').show();
                }
            });

            var parameter = Sys.WebForms.PageRequestManager.getInstance();

            parameter.add_endRequest(function () {
                //jquery code again for working after postback

                var bpl = $('#ddl_bpl option:selected').text();

                if (bpl == 'NO') {
                    $('#dv_bplnumber').hide();
                }
                else {
                    $('#dv_bplnumber').show();
                }
            });
        });
    </script>

</asp:Content>

