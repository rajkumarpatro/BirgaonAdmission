<%@ Page Title="" Language="C#" MasterPageFile="~/Admin.master" AutoEventWireup="true" CodeFile="ApplicationStatus.aspx.cs" Inherits="ApplicationStatus" %>

<%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit" TagPrefix="asp" %>
<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="Server">
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="Server">

    <%--<asp:UpdatePanel ID="UpdatePanel1" runat="server">
        <ContentTemplate>--%>
    <div class="pcoded-main-container">
        <div class="pcoded-content">
            <div class="page-wrapper">

                <!-- [ Main Content ] start -->
                <div class="row">
                    <!-- [ horizontal-layout ] start -->
                    <div class="col-sm-12">
                        <div class="card">
                            <div class="card-header">
                                <h5>Application Status</h5>
                            </div>
                            <div class="card-body">
                                <%--<asp:UpdatePanel ID="UpdatePanel1" runat="server">
                                    <ContentTemplate>--%>
                                        <asp:UpdateProgress ID="UpdateProgress1" runat="server">
                                            <ProgressTemplate>
                                                <img src="assets/images/loading.gif" style="left: 50%; top: 10%; position: absolute;" alt="Loading..." />
                                            </ProgressTemplate>
                                        </asp:UpdateProgress>
                                        <asp:ToolkitScriptManager ID="ToolkitScriptManager1" runat="server"></asp:ToolkitScriptManager>
                                        <div class="row">
                                            <div class="col-sm-2">
                                                <div class="form-group fill">
                                                    <label>Select Year<span class="text-danger"></span></label>
                                                    <asp:DropDownList ID="ddl_session" class="form-control" runat="server" ClientIDMode="Static"></asp:DropDownList>
                                                </div>
                                            </div>
                                            <div class="col-md-2">
                                                <div class="form-group fill">
                                                    <label>कक्षा<span class="text-danger">*</span></label>
                                                    <asp:DropDownList ID="ddl_admissionclass" runat="server" CssClass="form-control"></asp:DropDownList>


                                                </div>
                                            </div>
                                            <div class="col-md-2">
                                                <div class="form-group fill">
                                                    <label>सेमेस्टर<span class="text-danger">*</span></label>
                                                    <asp:DropDownList ID="ddl_part" runat="server" CssClass="form-control">
                                                    </asp:DropDownList>


                                                </div>
                                            </div>

                                            <div class="col-sm-2">
                                                <div class="form-group fill">
                                                    <label>Verified<span class="text-danger">*</span></label>
                                                    <asp:DropDownList ID="ddl_searchverify" runat="server" CssClass="form-control">
                                                        <asp:ListItem Value="Registered">Registered</asp:ListItem>
                                                        <asp:ListItem Value="Verified">Verified</asp:ListItem>
                                                        <asp:ListItem Value="Unpaid">Unpaid</asp:ListItem>
                                                    </asp:DropDownList>

                                                </div>

                                            </div>

                                            <div class="col-sm-1">

                                                <asp:Button ID="btn_submit" ValidationGroup="g1" runat="server" Text="Search" class="btn btn-success btn-sm mt-3 has-ripple" OnClick="btn_submit_Click" />
                                                <asp:Button ID="btn_download" runat="server" Text="Download Excel" class="btn btn-primary btn-sm mt-3 has-ripple" OnClick="btn_download_Click" />
                                            </div>

                                        </div>
                                        <div style="overflow: auto; height: 1000px;">
                                            <asp:GridView runat="server" EnableModelValidation="True" ID="gv_admission" BackColor="White" BorderColor="#999999"
                                                BorderStyle="Solid" BorderWidth="1px" CellPadding="3" ForeColor="Black" GridLines="Vertical" CssClass="text-uppercase"
                                                AutoGenerateColumns="False" Width="100%" DataKeyNames="REGISTRATION_ID,MOBILENO,TOTAL_FEES,PASSWORD">
                                                <AlternatingRowStyle BackColor="#CCCCCC" />

                                                <Columns>
                                                    <asp:TemplateField HeaderText="SN">
                                                        <ItemTemplate>
                                                            <%# Container.DataItemIndex + 1 %>
                                                        </ItemTemplate>
                                                        <HeaderStyle HorizontalAlign="Left" />
                                                    </asp:TemplateField>
                                                    <asp:BoundField DataField="PERMANENT_REGISTRATION_NO" HeaderText="REG_ID"></asp:BoundField>
                                                    <asp:BoundField DataField="STUDENT_NAME" HeaderText="STUDENT_NAME"></asp:BoundField>
                                                    <asp:BoundField DataField="GENDER" HeaderText="GENDER"></asp:BoundField>
                                                    <asp:BoundField DataField="FATHERNAME" HeaderText="FATHERNAME"></asp:BoundField>
                                                    <%--<asp:BoundField DataField="MOTHERNAME" HeaderText="MOTHERNAME"></asp:BoundField>--%>
                                                    <asp:BoundField DataField="CATEGORY" HeaderText="CATEGORY"></asp:BoundField>
                                                    <%--<asp:BoundField DataField="STUDY_MEDIUM" HeaderText="STUDY"></asp:BoundField>--%>
                                                    <asp:BoundField DataField="TOTAL_FEES" HeaderText="FEES"></asp:BoundField>
                                                    <asp:BoundField DataField="MOBILENO" HeaderText="MOBILENO"></asp:BoundField>
                                                </Columns>

                                                <FooterStyle BackColor="#CCCCCC" />
                                                <HeaderStyle BackColor="Black" Font-Bold="True" ForeColor="White" />
                                                <PagerStyle BackColor="#999999" ForeColor="Black" HorizontalAlign="Center" />
                                                <SelectedRowStyle BackColor="#000099" Font-Bold="True" ForeColor="White" />
                                            </asp:GridView>
                                        </div>
                                    <%--</ContentTemplate>
                                </asp:UpdatePanel>--%>
                            </div>
                        </div>
                    </div>
                </div>
            </div>
        </div>
    </div>
    <%--</ContentTemplate>
    </asp:UpdatePanel>--%>
</asp:Content>

