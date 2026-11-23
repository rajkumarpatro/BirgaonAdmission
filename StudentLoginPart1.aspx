<%@ Page Title="" Language="C#" MasterPageFile="~/Home.master" AutoEventWireup="true" CodeFile="StudentLoginPart1.aspx.cs" Inherits="StudentLoginPart1" %>

<%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit" TagPrefix="asp" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="Server">
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="Server">
    <asp:ToolkitScriptManager ID="ToolkitScriptManager1" runat="server"></asp:ToolkitScriptManager>
    <asp:UpdatePanel ID="UpdatePanel1" runat="server">
        <ContentTemplate>
            <div class="row">
                
                <div class="col-sm-6">
                    <div class="form-group fill">
                        <div class="row">
                            <div class="col-sm-12">
                                <h6 class="text-danger">Online Payment Login only for 1st Year/Semester Students</h6>
                                <p>
                                    लॉग इन करने के लिए विश्वविद्यालय से प्राप्त एप्लीकेशन नंबर एवं पंजीकृत मोबाइल नंबर प्रविष्ट करें|
                                </p>
                            </div>
                        </div>
                        <hr />
                        <div class="row">
                            <div class="col-sm-12">
                                <div class="form-group fill">
                                    <labe>Enter Your Registered Mobile No. <span class="text-danger">*</span></label>
                                    <asp:TextBox ID="txt_mobile" runat="server" CssClass="form-control" MaxLength="10" placeholder="Mobile No."></asp:TextBox>
                                    <asp:FilteredTextBoxExtender ID="txt_name_FilteredTextBoxExtender" runat="server" Enabled="True" TargetControlID="txt_mobile" ValidChars="0987654321">
                                    </asp:FilteredTextBoxExtender>
                                    <asp:RequiredFieldValidator ID="RequiredFieldValidator17" ForeColor="Red" runat="server" ErrorMessage="Please Enter Your Registration No." ControlToValidate="txt_mobile" ValidationGroup="g1" Display="Dynamic" Text="Please Enter Your Registration No."></asp:RequiredFieldValidator>
                                </div>
                            </div>
                        </div>
                        <div class="row">
                            <div class="col-sm-12">
                                <div class="form-group fill">
                                    <label>Enter Your University Application No. <span class="text-danger">*</span></label>
                                    <asp:TextBox ID="txt_password" runat="server" CssClass="form-control" placeholder="University Application No"></asp:TextBox>
                                    <asp:RequiredFieldValidator ID="RequiredFieldValidator1" ForeColor="Red" runat="server" ErrorMessage="Please Enter Your University Application No" ControlToValidate="txt_password" ValidationGroup="g1" Display="Dynamic" Text="Please Enter Your University Application No"></asp:RequiredFieldValidator>
                                </div>
                            </div>
                        </div>
                        
                        <br />
                        <div class="row">
                            <div class="col-sm-12">
                                <asp:Button ID="btn_login" ValidationGroup="g1" runat="server" Text="Login" OnClick="btn_login_Click" class="btn btn-success btn-sm mt-3 has-ripple" />
                                
                            </div>
                        </div>
                        
                        <div class="row">
                            <div class="col-sm-12">
                                <asp:Label ID="lbl_msg" runat="server"></asp:Label>
                            </div>
                        </div>
                    </div>
                </div>
                <div class="col-sm-6">
                    
                </div>
            </div>
        </ContentTemplate>
    </asp:UpdatePanel>
</asp:Content>
