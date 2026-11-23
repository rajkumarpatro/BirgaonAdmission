<%@ Page Title="" Language="C#" MasterPageFile="~/Admin.master" AutoEventWireup="true" CodeFile="Otherfeesstatus.aspx.cs" Inherits="Otherfeesstatus" %>

<%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit" TagPrefix="asp" %>


<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="Server"> 
</asp:Content> 
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="Server">
     
        <div class="pcoded-main-container">
    <div class="pcoded-content">
        <div class="page-wrapper">
           <asp:ToolkitScriptManager ID="ToolkitScriptManager1" runat="server"></asp:ToolkitScriptManager>
            <!-- [ Main Content ] start -->
            <div class="row">
                <div class="col-sm-12">
                    <div class="card">
                        <div class="card-header">
                            <h5>Regular Student Update Other Fees Status</h5>
                        </div>
                        <div class="card-body">
                            
                            <!-- Search Section -->
                            <div class="row g-3 align-items-end mb-4">
                                <div class="col-md-4">
                                    <label class="form-label fw-bold">Registration ID:</label>
                                    <asp:TextBox ID="txtSearchRegId" runat="server" CssClass="form-control" placeholder="Enter Reg ID"></asp:TextBox>
                                </div>
                              
                                <div class="col-md-2">
                                    <asp:Button ID="btnSearch" runat="server" Text="Search Student" CssClass="btn btn-primary w-100 mt-3 has-ripple" OnClick="btnSearch_Click" />
                                </div>
                            </div>

                            <hr />

                            <!-- Details & Update Form Section -->
                            <asp:Panel ID="pnlDetails" runat="server" Visible="false">
                                <div class="alert alert-info">
                                    <strong>Student Name:</strong> <asp:Label ID="lblStudentName" runat="server" /><br />
                                    <strong>Father Name:</strong> <asp:Label ID="lblFatherName" runat="server" /><br />
                                    <strong>Mobile No:</strong> <asp:Label ID="lblMobileNo" runat="server" /><br />
                                    <strong>Part:</strong> <asp:Label ID="lblPart" runat="server" /><br />
                                    <strong>Current Fees Status:</strong> <asp:Label ID="lblFeesStatus" runat="server" CssClass="fw-bold" />
                                </div>

                                <div class="row g-3">
                                    <div class="col-md-3 mb-3">
                                        <label class="form-label fw-bold">Razorpay Order ID:</label>
                                        <asp:TextBox ID="txtOrderId" runat="server" CssClass="form-control" placeholder="order_xxxxxxxx"></asp:TextBox>
                                    </div>
                                    <div class="col-sm-2">
                                        <div class="md-input-wrapper">
                                            <label for="txtname">Tr. Date (DD-MM-YYYY)</label>
                                            <asp:TextBox ID="txt_transaction_date" runat="server" class="form-control" placeholder="Enter Transaction Date" minlength="3"></asp:TextBox>
                                            <asp:CalendarExtender ID="txt_transaction_date_CalendarExtender" runat="server" Enabled="True" TargetControlID="txt_transaction_date" Format="dd-MM-yyyy">
                                            </asp:CalendarExtender>
                                            <asp:RequiredFieldValidator ID="RequiredFieldValidator2" runat="server" ErrorMessage="Please Enter Transaction Date" ControlToValidate="txt_transaction_date" Display="Dynamic" ValidationGroup="g1"></asp:RequiredFieldValidator>
                                        </div>
                                    </div>
                                    <div class="col-md-2 mb-3">
                                        <label class="form-label fw-bold">Paid Amount (AMT):</label>
                                        <asp:TextBox ID="txtPaidAmt" runat="server" CssClass="form-control" placeholder="40 / 80 / 120"></asp:TextBox>
                                    </div>
                                    <div class="col-md-2">
                                        <div class="md-input-wrapper">
                                            <label>Fees Paid<span class="text-danger">*</span></label>
                                            <asp:DropDownList ID="ddl_feespaid" runat="server" class="form-control">
                                                <asp:ListItem Value="YES">YES</asp:ListItem>
                                                <asp:ListItem Value="NO">NO</asp:ListItem>
                                            </asp:DropDownList>

                                        </div>
                                    </div>
                                    <div class="col-md-2">
                                        <div class="md-input-wrapper">
                                            <label>Fees Paid<span class="text-danger">*</span></label>
                                            <asp:DropDownList ID="ddl_Atkt" runat="server" class="form-control"> 
                                                <asp:ListItem Value="NO">NO</asp:ListItem>
                                                <asp:ListItem Value="ATKT in 1st">ATKT in 1st</asp:ListItem>
                                                <asp:ListItem Value="ATKT in 3rd">ATKT in 3rd</asp:ListItem>
                                                <asp:ListItem Value="ATKT in 1st and 3rd">ATKT in 1st and 3rd</asp:ListItem>
                                            </asp:DropDownList>

                                        </div>
                                    </div> 
                                    
                                </div>
                                <div class="row g-3 justify-content-center my-3">
                                    <div class="col-md-2 d-flex align-items-center mb-3">
                                        <asp:Button ID="btnUpdateFees" runat="server" Text="Update Fees to YES" CssClass="btn btn-success w-100 fw-bold has-ripple" OnClick="btnUpdateFees_Click" />
                                    </div>
                                </div>
                            </asp:Panel>

                        </div>
                    </div>
                </div>
            </div>
            <!-- [ Main Content ] end -->

        </div>
    </div>
</div>
</asp:Content>