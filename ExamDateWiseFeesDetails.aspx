<%@ Page Title="" Language="C#" MasterPageFile="~/Admin.master" AutoEventWireup="true" CodeFile="ExamDateWiseFeesDetails.aspx.cs" Inherits="ExamDateWiseFeesDetails" %>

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
                                <div class="row">
                                <div class="col-sm-6">
                                <h5>Fees Details of Date- <%= Request.QueryString["dt"].ToString() %></h5>
                                </div>
                                <div class="col-sm-6">
                                    <div class="main-header pull-right">
                        <asp:Button ID="btn_download" runat="server" Text="Download Excel" class="btn btn-primary btn-sm mt-3 has-ripple" OnClick="btn_download_Click" />
                                    </div>
                                </div>
                                    </div>
                            </div>
                            <div class="card-body">
                                <%--<asp:UpdatePanel ID="UpdatePanel1" runat="server">
                                    <ContentTemplate>--%>
                                        <asp:UpdateProgress ID="UpdateProgress1" runat="server">
                                            <ProgressTemplate>
                                                <img src="assets/images/loading.gif" style="left: 50%; top: 10%; position: absolute;" alt="Loading..." />
                                            </ProgressTemplate>
                                        </asp:UpdateProgress>
                                        <asp:ToolkitScriptManager ID="ToolkitScriptManager2" runat="server"></asp:ToolkitScriptManager>

            

            <div class="row">
                <div class="col-md-12">
                    <div class="col-md-12" style="font-size:12px; overflow-x:scroll; width:100%; overflow-y:scroll; height:800px;">
                                   
                                    <asp:GridView ID="grid_product" runat="server" DataKeyNames="REGISTRATION_ID" Width="100%" AutoGenerateColumns="False" CssClass="text-uppercase" EnableModelValidation="True" ShowFooter="True">
                                        <Columns>
                                            <asp:TemplateField HeaderText="SN">
                                                <ItemTemplate>
                                                    <%# Container.DataItemIndex + 1 %>
                                                </ItemTemplate>
                                                <HeaderStyle HorizontalAlign="Left" />
                                            </asp:TemplateField>
                                            
                                            <asp:BoundField DataField="COURSE" HeaderText="COURSE" />
                                            <asp:BoundField DataField="PART" HeaderText="PART" />
                                            <asp:BoundField DataField="STUDENT_NAME" HeaderText="STUDENT_NAME" />
                                            <asp:BoundField DataField="TRANSACTIONID" HeaderText="RECEIPT_NO" />
                                            <asp:BoundField DataField="GENDER" HeaderText="GENDER" />
                                            <asp:BoundField DataField="CATEGORY" HeaderText="CATEGORY" />

                                           
                                                <asp:BoundField DataField="TOTAL_FEES" HeaderText="TOTAL" />
                                        </Columns>
                                        <FooterStyle BackColor="Maroon" Font-Bold="True" ForeColor="White" />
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
</asp:Content>

