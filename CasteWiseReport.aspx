<%@ Page Title="" Language="C#" MasterPageFile="~/Admin.master" AutoEventWireup="true" CodeFile="CasteWiseReport.aspx.cs" Inherits="DownloadMeritList" %>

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
                                <h5>Caste Wise Admission List Report</h5>
                            </div>
                            <div class="card-body">
                                <asp:ToolkitScriptManager ID="ToolkitScriptManager1" runat="server"></asp:ToolkitScriptManager>
                                <div class="row">
                                    <div class="col-md-2">
                                        <label>Select<span class="text-danger">*</span></label>
                                        <div class="form-group fill">
                                            <asp:DropDownList ID="ddl_admissionclasstype" runat="server" CssClass="form-control">
                                                <asp:ListItem Value="UG">UG</asp:ListItem>
                                                <asp:ListItem Value="PG">PG</asp:ListItem>
                                            </asp:DropDownList>

                                            
                                        </div>
                                    </div>
                                    <div class="col-md-2">
                                        <div class="form-group fill">
                                            <label>Year <span class="text-danger">*</span></label>
                                            <asp:DropDownList ID="ddl_year" runat="server" CssClass="form-control"></asp:DropDownList>
                                        </div>
                                    </div>
                                    <div class="col-sm-4">

                                        <asp:Button ID="btn_submit" ValidationGroup="g1" runat="server" Text="Search" class="btn btn-success btn-sm mt-3 has-ripple" OnClick="btn_submit_Click" />&nbsp;
                                            
        <asp:Button ID="btn_download" runat="server" Text="Download" class="btn btn-danger btn-sm mt-3 has-ripple" Visible="false" />

                                    </div>
                                </div>
                                <div class="row">
                                    <div class="col-md-12">
                                        <table class="table table-hover text-uppercase">
                                            <thead>
                                                <tr>

                                                    <th>Class</th>
                                                    <th>Part</th>
                                                    <th>Gen(M)</th>
                                                    <th>Gen(F)</th>
                                                    <th>SC(M)</th>
                                                    <th>SC(F)</th>
                                                    <th>ST(M)</th>
                                                    <th>ST(F)</th>
                                                    <th>OBC(M)</th>
                                                    <th>OBC(F)</th>
                                                    <th>Mino.(M)</th>
                                                    <th>Mino.(F)</th>
                                                    <th>PH(M)</th>
                                                    <th>PH(F)</th>
                                                    <th>Total</th>
                                                </tr>
                                                <tbody>
                                                    <asp:PlaceHolder ID="CasteTable" runat="server"></asp:PlaceHolder>
                                                </tbody>
                                            </thead>
                                        </table>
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

