<%@ Page Title="" Language="C#" MasterPageFile="~/Admin.master" AutoEventWireup="true" CodeFile="PVTOtherfeesstatusSummary.aspx.cs" Inherits="PVTOtherfeesstatusSummary" %>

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
                                        <h5>Class Wise Fees Summary</h5>
                                    </div> 
                                </div>
                                <div class="row">
                                    <div class="col-sm-2">
                                        <div class="form-group fill">
                                            <label>course<span class="text-danger">*</span></label>
                                            <asp:DropDownList ID="ddl_course" runat="server" class="form-control"></asp:DropDownList>

                                        </div>
                                    </div>
                                    <div class="col-sm-2">
                                        <div class="form-group fill">
                                            <label>Part<span class="text-danger">*</span></label>
                                            <asp:DropDownList ID="ddl_Part" runat="server" class="form-control"></asp:DropDownList>

                                        </div>
                                    </div>

                                    <div class="col-sm-4">
                                        <div class="main-header pull-right">
                                            <asp:Button ID="btnsearch" runat="server" Text="SEARCH" CssClass="btn btn-success btn-sm mt-3 has-ripple" OnClick="btnsearch_Click" />
                                            &nbsp; 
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
                                <asp:ToolkitScriptManager ID="ToolkitScriptManager1" runat="server"></asp:ToolkitScriptManager>
                                <div class="row">
                                    <div class="col-md-12" style="font-size: 12px; overflow-x: scroll; width: 100%;">
                                        
                                       <asp:GridView runat="server"
    ID="grid_product"
    ClientIDMode="Static"
    Width="100%" 
    AutoGenerateColumns="False"
    CssClass="text-uppercase fees-grid table table-bordered table-striped" 
    OnRowDataBound="grid_product_RowDataBound" 
    EnableModelValidation="True" 
    ShowFooter="True">
    
    <Columns>
        <asp:BoundField DataField="REGISTRATION_ID" HeaderText="Reg ID" />
        <asp:BoundField DataField="STUDENT_TYPE" HeaderText="Student Type" />
        <asp:BoundField DataField="STUDENT_NAME" HeaderText="Student Name" />
        <asp:BoundField DataField="MOBILENO" HeaderText="Mobile No" />
        <asp:BoundField DataField="PART" HeaderText="Part" />
        <asp:BoundField DataField="CourseName" HeaderText="Course" />
        <asp:BoundField DataField="FEES_PAID" HeaderText="Fees Paid" />
        <asp:BoundField DataField="FEES_DATE" HeaderText="Fees Date" DataFormatString="{0:dd-MM-yyyy}" />
        <asp:BoundField DataField="PAID_AMT" HeaderText="Paid Amount" DataFormatString="{0:N2}" ItemStyle-HorizontalAlign="Right" FooterStyle-HorizontalAlign="Right" />
    </Columns>

    <HeaderStyle Height="45px" />
    <RowStyle Height="35px" ForeColor="Black" />
    <AlternatingRowStyle BackColor="#F8FBFF" />
</asp:GridView>
                                    </div>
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
</asp:Content>

