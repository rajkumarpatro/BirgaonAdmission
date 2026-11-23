<%@ Page Title="" Language="C#" MasterPageFile="~/Admin.master" AutoEventWireup="true" CodeFile="AdminProfile.aspx.cs" Inherits="AdminProfile" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" Runat="Server">
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" Runat="Server">
    <div class="content-wrapper">
        <div class="container-fluid">
            <div class="row">
                <div class="col-sm-12 p-0">
                    <div class="main-header">
                        <h4>View Profile</h4>
                    </div>
                </div>
            </div>

            <div class="row">
                <div class="col-md-12">
                    <div class="card">
                        <div class="card-block">
                            <div class="md-card-block">
                                <div class="row">    
                                     <div class="col-md-3">
                                        <div class="md-input-wrapper"> 
                                            <asp:Label runat="server" ID="lbl_id" Visible="false"></asp:Label>
                                             <asp:TextBox ID="txt_full_name" BorderColor="Black" BorderStyle="Solid" runat="server" class="md-form-control md-static" placeholder="Please Enter Your FullName " ValidationGroup="g1"></asp:TextBox>
                                             <asp:RequiredFieldValidator ID="RequiredFieldValidator3" ForeColor="Red" runat="server" ErrorMessage="Please Enter Your FullName" ControlToValidate="txt_full_name" ValidationGroup="g1" Display="Dynamic" Text="*"></asp:RequiredFieldValidator>
                                            <label>Enter Name</label>
                                        </div>
                                    </div>
                                    <div class="col-md-3">
                                        <div class="md-input-wrapper">                                            
                                             <asp:TextBox ID="txt_mobile_number" BorderColor="Black" BorderStyle="Solid" runat="server" class="md-form-control md-static" placeholder="Please Enter Your Mobile Number " ValidationGroup="g1"></asp:TextBox>
                                             <asp:RequiredFieldValidator ID="RequiredFieldValidator4" ForeColor="Red" runat="server" ErrorMessage="Please Enter Your Mobile Number" ControlToValidate="txt_mobile_number" ValidationGroup="g1" Display="Dynamic" Text="*"></asp:RequiredFieldValidator>
                                            <label>Enter Mobile Number</label>
                                        </div>
                                    </div>
                                    <div class="col-md-3">
                                        <div class="md-input-wrapper">                                            
                                             <asp:TextBox ID="txt_emailid" BorderColor="Black" BorderStyle="Solid" runat="server" class="md-form-control md-static" placeholder="Please Enter Your Email Id " ValidationGroup="g1"></asp:TextBox>
                                             <asp:RequiredFieldValidator ID="RequiredFieldValidator5" ForeColor="Red" runat="server" ErrorMessage="Please Enter Your Email ID" ControlToValidate="txt_emailid" ValidationGroup="g1" Display="Dynamic" Text="*"></asp:RequiredFieldValidator>
                                            <label>Enter Email_ID</label>
                                        </div>
                                    </div>
                                    
                                    <div class="col-md-3">
                                        <div class="md-input-wrapper">                                            
                                            <asp:Button ID="btn_edit" runat="server" Text="Change Profile" CssClass="btn btn-danger" OnClick="btn_edit_Click" />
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

