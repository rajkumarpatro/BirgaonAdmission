<%@ Page Title="" Language="C#" MasterPageFile="~/Admin.master" AutoEventWireup="true" CodeFile="AdminChangePassword.aspx.cs" Inherits="AdminChangePassword" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="Server">
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="Server">
    <div class="content-wrapper">

        <div class="container-fluid">

            <div class="row">
                <div class="col-sm-12 p-0">
                    <div class="main-header">
                        <h4>CHANGE PASWORD</h4>
                    </div>
                </div>
            </div>

            <div class="row">

                <div class="card">
                    <div class="card-block">
                        <div class="md-card-block">
                            <div class="col-md-3">
                                <div class="md-input-wrapper">
                                    <asp:TextBox ID="txtoldpwd" BorderColor="Black" BorderStyle="Solid" runat="server" class="md-form-control md-static" placeholder="Enter Old Password" ValidationGroup="g1"></asp:TextBox>
                                    <asp:RequiredFieldValidator ID="RequiredFieldValidator1" ForeColor="Red" runat="server" ErrorMessage="Enter Old Password" ControlToValidate="txtoldpwd" ValidationGroup="g1" Display="Dynamic" Text="Enter Old Password"></asp:RequiredFieldValidator>
                                    <label for="txtname">Enter Old Password</label>
                                </div>
                            </div>
                            <div class="col-md-3">
                                <div class="md-input-wrapper">
                                    <asp:TextBox ID="txtnewpwd" BorderColor="Black" BorderStyle="Solid" runat="server" class="md-form-control md-static" placeholder="Enter New Password" ValidationGroup="g1"></asp:TextBox>
                                    <asp:RequiredFieldValidator ID="RequiredFieldValidator2" ForeColor="Red" runat="server" ErrorMessage="Enter New Password" ControlToValidate="txtnewpwd" ValidationGroup="g1" Display="Dynamic" Text="Enter New Password"></asp:RequiredFieldValidator>
                                    <label for="txtplace">Enter New Password</label>
                                </div>
                            </div>
                            <div class="col-md-3">
                                <div class="md-input-wrapper">
                                    <asp:TextBox ID="txtrepwd" BorderColor="Black" BorderStyle="Solid" runat="server" class="md-form-control md-static" placeholder="Enter Re-New Password" ValidationGroup="g1"></asp:TextBox>
                                    <asp:RequiredFieldValidator ID="RequiredFieldValidator3" ForeColor="Red" runat="server" ErrorMessage="Re-Enter New Password" ControlToValidate="txtrepwd" ValidationGroup="g1" Display="Dynamic" Text="Re-Enter New Password"></asp:RequiredFieldValidator>
                                    <label for="txtmobile">Re-Enter New Password</label>
                                </div>
                            </div>
                            <div class="col-md-2">
                                <asp:Button ID="btnSave" runat="server" Text="Change Password" CssClass="btn btn-primary m-t-15 waves-effect" OnClick="btnSave_Click" />
                                <br />
                                <asp:PlaceHolder ID="msg" runat="server"></asp:PlaceHolder>
                            </div>

                        </div>
                    </div>
                </div>

            </div>
        </div>
    </div>



</asp:Content>

