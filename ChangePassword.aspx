<%@ Page Title="" Language="C#" MasterPageFile="~/Admin.master" AutoEventWireup="true" CodeFile="ChangePassword.aspx.cs" Inherits="ChangePassword" %>

<%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit" TagPrefix="asp" %>
<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="Server">
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="Server">
    <div class="pcoded-main-container">
        <div class="pcoded-content">
            <div class="page-wrapper">

                <!-- [ Main Content ] start -->
                <div class="row">
                    <!-- [ horizontal-layout ] start -->
                    <div class="col-sm-12">
                        <div class="card">
                            <div class="card-header">
                                <h5>Change Password</h5>
                                <asp:ToolkitScriptManager ID="ToolkitScriptManager1" runat="server"></asp:ToolkitScriptManager>
                            </div>
                            <div class="card-body">
                                <div class="row">
                                    <div class="col-md-3">
                                        <div class="form-group fill">
                                            <label for="txtname">Enter Old Password</label>
                                             <asp:TextBox ID="txtoldpwd" placeholder="Enter Old Password" runat="server" CssClass="form-control" autocomplete="off"></asp:TextBox>
                                             <asp:RequiredFieldValidator ID="RequiredFieldValidator17" ForeColor="Red" runat="server" ErrorMessage="Please Enter Old Password" ControlToValidate="txtoldpwd" ValidationGroup="g1" Display="Dynamic" Text="Please Enter Old Password"></asp:RequiredFieldValidator>
                                        </div>
                                    </div>
                                    <div class="col-md-3">
                                        <div class="form-group fill">
                                            <label for="txtplace">Enter New Password</label>
                                            <asp:TextBox ID="txtnewpwd" placeholder="Enter Old Password" runat="server" CssClass="form-control" autocomplete="off"></asp:TextBox>
                                            <asp:RequiredFieldValidator ID="RequiredFieldValidator1" ForeColor="Red" runat="server" ErrorMessage="Please Enter New Password" ControlToValidate="txtnewpwd" ValidationGroup="g1" Display="Dynamic" Text="Please Enter New Password"></asp:RequiredFieldValidator>                                            
                                        </div>
                                    </div>
                                    <div class="col-md-3">
                                        <div class="form-group fill">
                                            <label for="txtmobile">Re-Enter New Password</label>
                                            <asp:TextBox ID="txtrepwd" placeholder="Enter Old Password" runat="server" CssClass="form-control" autocomplete="off"></asp:TextBox>
                                            <asp:RequiredFieldValidator ID="RequiredFieldValidator2" ForeColor="Red" runat="server" ErrorMessage="Please Re-Enter New Password" ControlToValidate="txtrepwd" ValidationGroup="g1" Display="Dynamic" Text="Please Re-Enter New Password"></asp:RequiredFieldValidator>                                                                                        
                                        </div>
                                    </div>
                                    <div class="col-md-3">
                                        <asp:Button ID="btnSave" ValidationGroup="g1" runat="server" Text="Change Password" CssClass="btn btn-primary btn-sm mt-3 has-ripple" OnClick="btnSave_Click" />
                                    </div>
                                    <br />
                                    <asp:PlaceHolder ID="msg" runat="server"></asp:PlaceHolder>


                                </div>
                            </div>
                        </div>
                    </div>
                </div>
            </div>
        </div>
    </div>
</asp:Content>

