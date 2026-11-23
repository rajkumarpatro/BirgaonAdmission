<%@ Page Title="" Language="C#" MasterPageFile="~/Admin.master" AutoEventWireup="true" CodeFile="ExamPrivateDetails.aspx.cs" Inherits="ExamPrivateDetails" %>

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
                                <h5 style="color:#ff0000;font-weight:700;">Private Examinee Application Status</h5>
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

                                            <div class="col-sm-4">
                                                <asp:Button ID="btn_all" ValidationGroup="g1" runat="server" Text="All" class="btn btn-danger btn-sm mt-3 has-ripple" OnClick="btn_all_Click" />
                                                <asp:Button ID="btn_submit" ValidationGroup="g1" runat="server" Text="Search" class="btn btn-success btn-sm mt-3 has-ripple" OnClick="btn_submit_Click" />
                                                <asp:Button ID="btn_download" runat="server" Text="Download Excel" class="btn btn-primary btn-sm mt-3 has-ripple" OnClick="btn_download_Click" />
                                            </div>

                                        </div>
                                        <div style="overflow: auto; height: 1000px;">
                                            <asp:GridView runat="server" EnableModelValidation="True" ID="gv_admission" BackColor="White" BorderColor="#999999"
                                                BorderStyle="Solid" BorderWidth="1px" CellPadding="3" ForeColor="Black" GridLines="Vertical" CssClass="text-uppercase"
                                                AutoGenerateColumns="False" Width="100%" DataKeyNames="REGISTRATION_ID,MOBILENO,PAID_AMT">
                                                <AlternatingRowStyle BackColor="#CCCCCC" />

                                                <Columns>
                                                    <asp:TemplateField HeaderText="SN">
                                                        <ItemTemplate>
                                                            <%# Container.DataItemIndex + 1 %>
                                                        </ItemTemplate>
                                                        <HeaderStyle HorizontalAlign="Left" />
                                                    </asp:TemplateField>
                                                    <asp:BoundField DataField="REGISTRATION_ID" HeaderText="REG_ID"></asp:BoundField>
                                                    <asp:BoundField DataField="UNIVERSITY_APPILICATION_NO" HeaderText="UNI_APP_NO"></asp:BoundField>
                                                    <asp:BoundField DataField="STUDENT_NAME" HeaderText="STUDENT_NAME"></asp:BoundField>
                                                    <asp:BoundField DataField="GENDER" HeaderText="GENDER"></asp:BoundField>
                                                    <asp:BoundField DataField="FATHERNAME" HeaderText="FATHERNAME"></asp:BoundField>
                                                    <asp:BoundField DataField="CATEGORY" HeaderText="CATEGORY"></asp:BoundField>
                                                    <asp:BoundField DataField="PAID_AMT" HeaderText="FEES"></asp:BoundField>
                                                    <asp:BoundField DataField="MOBILENO" HeaderText="MOBILENO"></asp:BoundField>
                                                    <asp:BoundField DataField="COURSE_NAME" HeaderText="COURSE"></asp:BoundField>
                                                    <asp:BoundField DataField="VAC_SUBJECT_ID" HeaderText="VEC"></asp:BoundField>                                                    
                                                    <asp:BoundField DataField="GEC_SUBJECT_ID" HeaderText="GEC"></asp:BoundField>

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

