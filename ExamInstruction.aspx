<%@ Page Title="" Language="C#" MasterPageFile="~/Admin.master" AutoEventWireup="true" CodeFile="ExamInstruction.aspx.cs" Inherits="ExamInstruction" %>
<%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit" TagPrefix="asp" %>
<%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit.HTMLEditor" TagPrefix="cc1" %>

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
                                    <div class="col-md-6">
                                        <h5>Instructions</h5>
                                    </div>
                                    <div class="col-md-6">
                                        <asp:Button ID="btn_update" ValidationGroup="g1" runat="server" Text="Update" class="btn btn-primary btn-sm mt-3 has-ripple" OnClick="btn_update_Click" />
                                        <asp:Button ID="btn_done" runat="server" Text="Done" class="btn btn-success btn-sm mt-3 has-ripple" OnClick="btn_done_Click" /><br />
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
                                    <div class="col-md-12">
                                        <span runat="server" id="span_ins"></span>
                                        <cc1:Editor runat="server" ID="txt_ins" Height="500px" Width="100%"></cc1:Editor>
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

