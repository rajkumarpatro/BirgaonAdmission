<%@ Page Title="" Language="C#" MasterPageFile="~/Admin.master" AutoEventWireup="true" CodeFile="AdmissionSemesterPromotion.aspx.cs" Inherits="AdmissionSemesterPromotion" %>

<%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit" TagPrefix="asp" %>
<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="Server">
    <style type="text/css">
        .text-normal {
            text-transform: none; /* or capitalize or lowercase as needed */
        }
    </style>
    <link rel="stylesheet" href="https://cdnjs.cloudflare.com/ajax/libs/font-awesome/4.7.0/css/font-awesome.min.css" />
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="Server">
    <div class="pcoded-main-container">
        <div class="pcoded-content">
            <div class="page-wrapper">
                <div class="row">
                    <!-- [ horizontal-layout ] start -->
                    <div class="col-sm-12">
                        <div class="card">
                            <div class="card-header">
                                <h5>Admission Semester Promotion <span class="text-danger">(Please be careful while clicking on Promote button)</span><asp:Label runat="server" Font-Size="Large" ID="lbl_message" ForeColor="Red"></asp:Label></h5>
                            </div>
                            <div class="card-body">
                                <div class="content-wrapper">
                                    <div class="container-fluid">
                                        <div class="row">
                                            <div class="col-md-12">
                                                <div class="">
                                                    <asp:UpdateProgress ID="UpdateProgress1" runat="server">
                                                        <ProgressTemplate>
                                                            <img src="assets/images/loading.gif" style="left: 50%; top: 10%; position: absolute;" alt="Loading..." />
                                                        </ProgressTemplate>
                                                    </asp:UpdateProgress>
                                                    <asp:ToolkitScriptManager ID="ToolkitScriptManager1" runat="server"></asp:ToolkitScriptManager>
                                                    <div class="row">
                                                        <div class="col-sm-2">
                                                            <div class="md-input-wrapper">
                                                                <label>Type<span class="text-danger">*</span><asp:Label runat="server" ID="Label1"></asp:Label></label>
                                                                <asp:DropDownList ID="ddl_admissionclasstype" runat="server" class="form-control" AutoPostBack="True" OnSelectedIndexChanged="ddl_admissionclasstype_SelectedIndexChanged">
                                                                    <asp:ListItem Value="UG" Text="UG"></asp:ListItem>
                                                                </asp:DropDownList>
                                                                <asp:RequiredFieldValidator ID="RequiredFieldValidator1" ForeColor="Red" runat="server" ErrorMessage="कृपया पाठ्यक्रम / कक्षा  चुनिये" ControlToValidate="ddl_admissionclasstype" ValidationGroup="g1" Display="Dynamic" Text="कृपया पाठ्यक्रम / कक्षा  चुनिये" InitialValue="0"></asp:RequiredFieldValidator>

                                                            </div>
                                                        </div>
                                                        <div class="col-sm-2">
                                                            <div class="md-input-wrapper">
                                                                <label>Course<span class="text-danger">*</span><asp:Label runat="server" ID="lblRegistrationType"></asp:Label></label>
                                                                <asp:DropDownList ID="ddl_admissionclass" runat="server" class="form-control" AutoPostBack="True" OnSelectedIndexChanged="ddl_admissionclass_SelectedIndexChanged"></asp:DropDownList>
                                                                <asp:RequiredFieldValidator ID="RequiredFieldValidator5" ForeColor="Red" runat="server" ErrorMessage="कृपया पाठ्यक्रम / कक्षा  चुनिये" ControlToValidate="ddl_admissionclass" ValidationGroup="g1" Display="Dynamic" Text="कृपया पाठ्यक्रम / कक्षा  चुनिये" InitialValue="0"></asp:RequiredFieldValidator>

                                                            </div>
                                                        </div>
                                                        <div class="col-sm-2">
                                                            <div class="md-input-wrapper">
                                                                <label>Subject<span class="text-danger"></span></label>
                                                                <asp:DropDownList ID="ddl_combination" runat="server" class="form-control"></asp:DropDownList>
                                                                <%--<asp:RequiredFieldValidator ID="RequiredFieldValidator6" ForeColor="Red" runat="server" ErrorMessage="Select subject Combination" ControlToValidate="ddl_combination" ValidationGroup="g1" Display="Dynamic" Text="Select subject Combination" InitialValue="0"></asp:RequiredFieldValidator>--%>
                                                            </div>
                                                        </div>
                                                        <div class="col-md-2">
                                                            <div class="md-input-wrapper">
                                                                <label>Semester<span class="text-danger">*</span></label>
                                                                <asp:DropDownList ID="ddl_part" runat="server" class="form-control">
                                                                </asp:DropDownList>

                                                            </div>
                                                        </div>
                                                        <div class="col-md-2" hidden="hidden">
                                                            <div class="form-group fill">
                                                                <label>Year <span class="text-danger">*</span></label>
                                                                <asp:DropDownList ID="ddl_year" runat="server" CssClass="form-control"></asp:DropDownList>
                                                            </div>
                                                        </div>

                                                        <div class="col-sm-4">
                                                            <asp:Button ID="btn_submit" ValidationGroup="g1" runat="server" Text="Search" class="btn btn-success btn-sm mt-3 has-ripple" OnClick="btn_submit_Click" />
                                                            &nbsp; 
                                                                    <asp:Button ID="btn_promote" ValidationGroup="g1add" runat="server" Text="Promote to Next Semester" class="btn btn-primary btn-sm mt-3 has-ripple" OnClick="btn_promote_Click" />
                                                        </div>
                                                    </div>
                                                    <div class="row">
                                                        <div class="col-md-12">
                                                            <span class="text-muted text-danger">Note: Those student who have pending balance or have duplicate admission number they are not eligible to promote</span>
                                                            <asp:Label ID="lblTotal" runat="server" CssClass="badge bg-primary"></asp:Label>
                                                            <asp:Label ID="lblEligible" runat="server" CssClass="badge bg-success"></asp:Label>
                                                            <asp:Label ID="lblNotEligible" runat="server" CssClass="badge bg-danger"></asp:Label>

                                                        </div>
                                                    </div>
                                                    <br />
                                                    <div style="overflow: auto; height: 1000px;" class="body table-responsive">
                                                        <asp:GridView runat="server" EnableModelValidation="True" ID="gv_admission" BackColor="White" BorderColor="#999999" BorderStyle="Solid" OnRowDataBound="gv_registraion_RowDataBound"
                                                            BorderWidth="1px" CellPadding="3" ForeColor="Black" GridLines="Vertical" CssClass="text-uppercase" AutoGenerateColumns="False" Width="100%" DataKeyNames="REGISTRATION_ID">
                                                            <AlternatingRowStyle BackColor="#CCCCCC" />
                                                            <Columns>
                                                                 <asp:TemplateField HeaderText="CHOOSE">
                                                                    <ItemTemplate>
                                                                        <asp:CheckBox ID="chk_promote" class="checkbox-inline" runat="server" Text="Choose"></asp:CheckBox>
                                                                    </ItemTemplate>
                                                                    <HeaderStyle HorizontalAlign="Left" />
                                                                </asp:TemplateField>
                                                                <asp:BoundField DataField="UNIVERSITY_APPLICATION_NO" HeaderText="UNI ADM_NO"></asp:BoundField>
                                                                <asp:BoundField DataField="REGISTRATION_ID" HeaderText="REG_ID"></asp:BoundField>
                                                                <asp:BoundField DataField="STUDENT_NAME" HeaderText="STUDENT_NAME"></asp:BoundField>
                                                                <asp:BoundField DataField="GENDER" HeaderText="GENDER"></asp:BoundField>
                                                                <asp:BoundField DataField="FATHERNAME" HeaderText="FATHERNAME"></asp:BoundField>
                                                                <asp:BoundField DataField="CATEGORY" HeaderText="CAT"></asp:BoundField>
                                                                <asp:BoundField DataField="COURSE_NAME" HeaderText="COURSE"></asp:BoundField>
                                                                <asp:BoundField DataField="MOBILENO" HeaderText="Mobile Number"></asp:BoundField>
                                                                <asp:BoundField DataField="PAID_AMT" HeaderText="PAID_AMT" Visible="false"></asp:BoundField>
                                                                <asp:TemplateField >
                                                                    <ItemTemplate>
                                                                        <asp:HiddenField ID="hdnGender" runat="server" Value='<%# Eval("GENDER") %>' />
                                                                        <asp:HiddenField ID="hdnCategory" runat="server" Value='<%# Eval("CATEGORY") %>' />
                                                                        <asp:HiddenField ID="hdnCOURSE_NAME" runat="server" Value='<%# Eval("COURSE_NAME") %>' />
                                                                        <asp:HiddenField ID="hdnPART" runat="server" Value='<%# Eval("PART") %>' />
                                                                        <asp:HiddenField ID="hdnPARENT_IN_GOVT_JOB" runat="server" Value='<%# Eval("PARENT_IN_GOVT_JOB") %>' />
                                                                        <asp:HiddenField ID="Hiddencourse" runat="server" Value='<%# Eval("COURSE") %>' />
                                                                        <asp:HiddenField ID="Hiddenregyear" runat="server" Value='<%# Eval("REGISTRATION_YEAR") %>' />
                                                                    </ItemTemplate>
                                                                </asp:TemplateField>
                                                            </Columns>
                                                            <FooterStyle BackColor="#CCCCCC" />
                                                            <HeaderStyle BackColor="Black" Font-Bold="True" ForeColor="White" />
                                                            <PagerStyle BackColor="#999999" ForeColor="Black" HorizontalAlign="Center" />
                                                            <SelectedRowStyle BackColor="#000099" Font-Bold="True" ForeColor="White" />
                                                        </asp:GridView>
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
            </div>
        </div>
    </div>
</asp:Content>

