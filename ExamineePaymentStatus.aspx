<%@ Page Title="" Language="C#" MasterPageFile="~/Admin.master" AutoEventWireup="true" CodeFile="ExamineePaymentStatus.aspx.cs" Inherits="ExamineePaymentStatus" %>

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
                                <h5>Examinee Private Payment Status</h5>
                            </div>
                            <div class="card-body">

                                <asp:ToolkitScriptManager ID="ToolkitScriptManager1" runat="server"></asp:ToolkitScriptManager>
                                <div class="row">
                                    <div class="col-md-2">
                                        <div class="form-group fill">
                                            <label>Year <span class="text-danger">*</span></label>
                                            <asp:DropDownList ID="ddl_year" runat="server" CssClass="form-control"></asp:DropDownList>
                                        </div>
                                    </div>
                                    <div class="col-sm-4">
                                        <div class="md-input-wrapper">
                                            <label for="txtname">Registration No.</label>
                                            <input type="text" name="invityname" id="txt_registration" runat="server" class="form-control" placeholder="Enter Registration Number" minlength="3" validationgroup="g1">
                                        </div>
                                    </div>
                                    <div class="col-md-2">
                                        <div class="md-input-wrapper">
                                            <asp:Button ID="btn_check" runat="server" Text="Check" CssClass="btn btn-sm btn-success" OnClick="btn_check_Click" />
                                        </div>
                                    </div>

                                </div>
                                <div class="row">
                                    <div class="col-sm-3">
                                        Name:
                                                <asp:Label ID="lbl_name" Font-Bold="true" ForeColor="Black" runat="server" Text="-"></asp:Label>
                                    </div>

                                    <div class="col-md-3">
                                        Course:
                                                <asp:Label ID="lbl_course" Font-Bold="true" ForeColor="Black" runat="server" Text="-"></asp:Label>
                                    </div>
                                    <div class="col-sm-1">
                                        Part:
                                                <asp:Label ID="lbl_part" Font-Bold="true" ForeColor="Black" runat="server" Text="-"></asp:Label>
                                    </div>
                                    <div class="col-sm-1">
                                        Paid Status:
                                                <asp:Label ID="lbl_paid" Font-Bold="true" runat="server" Text="-"></asp:Label>
                                    </div>
                                    <div class="col-sm-1">
                                        Amount:
                                                <asp:Label ID="lbl_amt" Font-Bold="true" ForeColor="Black" runat="server" Text="-"></asp:Label>
                                    </div>
                                </div>
                                <div class="row">
                                    <div class="col-md-12">&nbsp;</div>
                                </div>
                                <div class="row">
                                    <div class="col-sm-2">
                                        <div class="md-input-wrapper">
                                            <label for="txtname">Transaction ID</label>
                                            <input type="text" name="invityname" id="txt_transaction_id" runat="server" class="form-control" placeholder="Enter Transaction ID" minlength="3">
                                            <asp:RequiredFieldValidator ID="RequiredFieldValidator1" runat="server" ErrorMessage="Please Enter Transaction Id" ControlToValidate="txt_transaction_id" Display="Dynamic" ValidationGroup="g1"></asp:RequiredFieldValidator>

                                        </div>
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
                                        <asp:Button ID="btn_submit" runat="server" Text="Submit" CssClass="btn btn-sm btn-success" OnClick="btn_submit_Click" ValidationGroup="g1" />
                                    </div>
                                </div>
                                <br />


                            </div>
                        </div>
                    </div>
                </div>
            </div>
        </div>
    </div>



</asp:Content>

