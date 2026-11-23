<%@ Page Title="TC Summary Report" Language="C#" MasterPageFile="~/Admin.master" AutoEventWireup="true" CodeFile="TcSummary.aspx.cs" Inherits="TcSummary" %>

<%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit" TagPrefix="asp" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="Server">
</asp:Content>

<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="Server">
    <div class="pcoded-main-container">
        <div class="pcoded-content">
            <div class="page-wrapper">

                <!-- [ Main Content ] start -->
                <div class="row">
                    <div class="col-sm-12">
                        <div class="card">
                            <div class="card-header">
                                <div class="row">
                                    <div class="col-sm-6">
                                        <h5>TC/CC Issued Summary</h5>
                                    </div>
                                    <div class="col-sm-2">
                                        <div class="form-group fill">
                                            <label>Session<span class="text-danger">*</span></label>
                                            <asp:DropDownList ID="ddl_year" runat="server" CssClass="form-control"></asp:DropDownList>
                                        </div>
                                    </div>
                                    <div class="col-sm-4">
                                        <div class="main-header pull-right">
                                            <asp:Button ID="btnsearch" runat="server" Text="SEARCH" CssClass="btn btn-success btn-sm mt-3 has-ripple" OnClick="btnsearch_Click" />
                                            &nbsp; 
                                            <asp:Button ID="btn_download" hidden="hidden" runat="server" Text="Download Excel" CssClass="btn btn-primary btn-sm mt-3 has-ripple" OnClick="btn_download_Click" />
                                        </div>
                                    </div>
                                </div>
                            </div>
                            <div class="card-body">
                                <asp:UpdateProgress ID="UpdateProgress1" runat="server">
                                    <ProgressTemplate>
                                        <img src="assets/images/loading.gif" style="left: 50%; top: 10%; position: absolute;" alt="Loading..." />
                                    </ProgressTemplate>
                                </asp:UpdateProgress>
                                
                                <asp:ToolkitScriptManager ID="ToolkitScriptManager1" runat="server"></asp:ToolkitScriptManager>
                                
                                <div class="row">
                                    <div class="col-md-12" style="font-size: 12px; overflow-x: auto; width: 100%;">
<asp:GridView ID="grid_tc_summary" runat="server" Width="100%" AutoGenerateColumns="False" 
    CssClass="table table-bordered text-uppercase" EnableModelValidation="True" ShowFooter="True">
    <Columns>
        <%-- Serial Number --%>
        <asp:TemplateField HeaderText="SN">
            <ItemTemplate>
                <%# Container.DataItemIndex + 1 %>
            </ItemTemplate>
            <HeaderStyle HorizontalAlign="Left" />
        </asp:TemplateField>

        <%-- Course Name --%>
        <asp:BoundField DataField="CourseName" HeaderText="कोर्स / कक्षा">
            <ItemStyle Font-Bold="True" />
        </asp:BoundField>

        <%-- Total TC Issued Count with Fixed Hyperlink --%>
        <asp:TemplateField HeaderText="जारी TC/CC की कुल संख्या">
            <ItemTemplate>
                <a href='<%# "DateWiseTcDetails.aspx?cid=" + Eval("COURSE_ID") + "&sem=" + Eval("SEMESTER") + "&year=" + ddl_year.SelectedValue %>'
                   style="font-weight: bold; font-size: 14px; text-decoration: underline;" target="_blank">
                    <%# Eval("TOTAL_TC_ISSUED") %>
                </a>
            </ItemTemplate>
            <ItemStyle BackColor="#D1E7DD" Font-Bold="True" HorizontalAlign="Center" />
        </asp:TemplateField>
        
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
</asp:Content>