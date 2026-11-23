<%@ Page Title="" Language="C#" MasterPageFile="~/Admin.master" AutoEventWireup="true" CodeFile="PVTDownloadMeritList.aspx.cs" Inherits="PVTDownloadMeritList" %>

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
                                <h5>Download Private Admission Application List</h5>
                            </div>
                            <div class="card-body">
                                <asp:ToolkitScriptManager ID="ToolkitScriptManager1" runat="server"></asp:ToolkitScriptManager>
                                <div class="row">
                                    <div class="col-md-2">
                                        <div class="form-group fill">
                                            <label>कक्षा<span class="text-danger">*</span></label>
                                            <asp:DropDownList ID="ddl_admissionclass" AutoPostBack="True" OnSelectedIndexChanged="ddl_admissionclass_SelectedIndexChanged" runat="server" CssClass="form-control"></asp:DropDownList>


                                        </div>
                                    </div>
                                    <div class="col-md-1">
                                        <div class="form-group fill">
                                            <label>सेमेस्टर<span class="text-danger">*</span></label>
                                            <asp:DropDownList ID="ddl_part" runat="server" CssClass="form-control"></asp:DropDownList>


                                        </div>
                                    </div>
                                    <div class="col-md-2">
                                        <div class="form-group fill">
                                            <label>अल्पसंख्यक<span class="text-danger">*</span></label>
                                            <asp:DropDownList ID="ddl_religion" runat="server" CssClass="form-control"></asp:DropDownList>

                                        </div>
                                    </div>
                                    <div class="col-md-1">
                                        <div class="form-group fill">
                                            <label>वर्ग <span class="text-danger">*</span></label>
                                            <asp:DropDownList ID="ddl_category" runat="server" CssClass="form-control"></asp:DropDownList>
                                        </div>
                                    </div>
                                    <div class="col-sm-2">
                                        <div class="form-group fill">
                                            <label>विकलांगता<span class="text-danger">*</span></label>
                                            <asp:DropDownList ID="ddl_ph" runat="server" CssClass="form-control"></asp:DropDownList>
                                        </div>
                                    </div>
                                    <div class="col-sm-2">
                                        <div class="form-group fill">
                                            <label>माध्यम <span class="text-danger">*</span></label>
                                            <asp:DropDownList ID="ddl_studymedium" runat="server" CssClass="form-control" ClientIDMode="Static">
                                                <asp:ListItem Value="0" Text="All"></asp:ListItem>
                                                <asp:ListItem Value="Regular" Text="Regular"></asp:ListItem>
                                                <asp:ListItem Value="Ex-Regular" Text="Ex-Regular"></asp:ListItem>
                                                <asp:ListItem Value="Private" Text="Private"></asp:ListItem>
                                            </asp:DropDownList>
                                        </div>
                                    </div>
                                    <div class="col-md-2">
                                        <div class="form-group fill">
                                            <label>Year <span class="text-danger">*</span></label>
                                            <asp:DropDownList ID="ddl_year" runat="server" CssClass="form-control"></asp:DropDownList>
                                        </div>
                                    </div>
                                    <div class="col-sm-2">
                                        <asp:Button ID="btn_submit" ValidationGroup="g1" runat="server" Text="Search" class="btn btn-success btn-sm mt-3 has-ripple" OnClick="btn_submit_Click" />
                                        <asp:Button ID="btn_download" runat="server" Text="Download" class="btn btn-danger btn-sm mt-3 has-ripple" OnClick="btn_download_Click" />
                                    </div>
                                </div>
                                <div class="row">

                                    <div class="col-md-4">
                                        <div class="form-group fill">
                                            <%--<asp:TextBox ID="txt_from" runat="server" CssClass="form-control" MaxLength="10"></asp:TextBox>

                                                <asp:FilteredTextBoxExtender ID="txt_from_FilteredTextBoxExtender" ValidChars="0987654321-" runat="server" Enabled="True" TargetControlID="txt_from">
                                                </asp:FilteredTextBoxExtender>
                                                <asp:CalendarExtender ID="txt_from_CalendarExtender" Format="dd-MM-yyyy" runat="server" Enabled="True" TargetControlID="txt_from">
                                                </asp:CalendarExtender>
                                                <asp:RequiredFieldValidator ID="RequiredFieldValidator3" ForeColor="Red" runat="server" ErrorMessage="Please Select Registration Date From" ControlToValidate="txt_from" ValidationGroup="g1" Display="Dynamic" Text="Please Select Registration Date From"></asp:RequiredFieldValidator>
                                                <label>Registration From<span class="text-danger">*</span>(Excluding)</label>--%>
                                        </div>
                                    </div>
                                    <div class="col-md-4">
                                        <div class="form-group fill">
                                            <%--<asp:TextBox ID="txt_to" runat="server" CssClass="form-control" MaxLength="10"></asp:TextBox>

                                                <asp:FilteredTextBoxExtender ID="FilteredTextBoxExtender1" ValidChars="0987654321-" runat="server" Enabled="True" TargetControlID="txt_to">
                                                </asp:FilteredTextBoxExtender>
                                                <asp:CalendarExtender ID="CalendarExtender1" Format="dd-MM-yyyy" runat="server" Enabled="True" TargetControlID="txt_to">
                                                </asp:CalendarExtender>
                                                <asp:RequiredFieldValidator ID="RequiredFieldValidator1" ForeColor="Red" runat="server" ErrorMessage="Please Select Registration Date From" ControlToValidate="txt_to" ValidationGroup="g1" Display="Dynamic" Text="Please Select Registration Date To"></asp:RequiredFieldValidator>
                                                <label>To<span class="text-danger">*</span> (Excluding)</label>--%>
                                        </div>
                                    </div>

                                </div>
                                <div style="overflow: auto; height: 1000px; font-size: 12px;">
                                    <asp:GridView runat="server" EnableModelValidation="True" ID="gv_admission" BackColor="White" BorderColor="#999999" BorderStyle="Solid" BorderWidth="1px" CellPadding="3" ForeColor="Black" GridLines="Vertical" CssClass="text-uppercase">
                                        <AlternatingRowStyle BackColor="#CCCCCC" />

                                        <FooterStyle BackColor="#CCCCCC" />
                                        <HeaderStyle BackColor="Black" Font-Bold="True" ForeColor="White" />
                                        <PagerStyle BackColor="#999999" ForeColor="Black" HorizontalAlign="Center" />
                                        <SelectedRowStyle BackColor="#000099" Font-Bold="True" ForeColor="White" />
                                    </asp:GridView>
                                </div>
                            </div>
                        </div>
                    </div>

                    <!-- [ horizontal-layout ] end -->
                </div>
                <!-- [ Main Content ] end -->
            </div>
        </div>
    </div>
</asp:Content>

