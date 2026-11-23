<%@ Page Title="" Language="C#" MasterPageFile="~/Admin.master" AutoEventWireup="true" CodeFile="Govt.aspx.cs" Inherits="Govt" %>

<%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit" TagPrefix="asp" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="Server">
    <style>
        .fees-grid {
            width: 100%;
            border-collapse: collapse;
            font-family: 'Segoe UI',Tahoma,Arial,sans-serif;
            font-size: 12px;
            background: #fff;
        }

            .fees-grid th {
                background: #dfe3e8;
                color: #2c3e50;
                font-size: 12px;
                font-weight: 600;
                text-transform: uppercase;
                padding: 8px 6px;
                border: 1px solid #d4d9df;
                white-space: nowrap;
                text-align: center;
            }

            .fees-grid td {
                border: 1px solid #e6e9ed;
                padding: 6px 5px;
                text-align: center;
                transition: .20s;
            }

            .fees-grid tr {
                height: 32px;
            }

                .fees-grid tr:nth-child(even) {
                    background: #fafcff;
                }

                .fees-grid tr:hover td {
                    cursor: pointer;
                }

            /* COURSE COLUMN */

            .fees-grid td:first-child {
                text-align: left;
                padding-left: 12px;
            }

                .fees-grid td:first-child a {
                    color: #2c3e50;
                    text-decoration: none;
                    font-weight: 500;
                }

                    .fees-grid td:first-child a:hover {
                        color: #0d6efd;
                        text-decoration: underline;
                    }

            /* PART COLUMN */

            .fees-grid td:nth-child(2) {
                font-weight: 600;
                color: #495057;
            }

        /* GOVT FEES */

        .blue-fee {
            background: #eef7ff;
            color: #0a58ca;
            font-weight: 600;
        }

        .fees-grid tr:hover .blue-fee {
            background: #dceeff !important;
        }

        /* NON GOVT FEES */

        .pink-fee {
            background: #fff1f5;
            color: #c2185b;
            font-weight: 600;
        }

        .fees-grid tr:hover .pink-fee {
            background: #ffe3ed !important;
        }

        /* AF FEES */

        .yellow-fee {
            background: #fff9e6;
            color: #a66b00;
            font-weight: 600;
        }

        .fees-grid tr:hover .yellow-fee {
            background: #fff2c7 !important;
        }

        /* JBS */

        .orange-fee {
            background: #fff3e6;
            color: #d35400;
            font-weight: 700;
        }



        /* GRAND TOTAL */

        .total-column {
            background: #e8f5e9 !important;
            color: #1b5e20 !important;
            font-weight: 700 !important;
            font-size: 13px;
        }

        /* FOOTER */

        .fees-grid tfoot td,
        .fees-grid .footer-style {
            background: #d9dee4 !important;
            color: #000;
            font-weight: 700;
            font-size: 13px;
        }

        /* HEADER STICK LOOK */

        .fees-grid th:hover {
            background: #d5dae0;
        }

        .fees-grid tr:not(.total-footer-row):hover td {
            /*background: #eef6ff !important;*/
        }

        /* TOTAL Header */
        .total-header {
            background: #198754 !important;
            color: #fff !important;
            font-weight: 700 !important;
            text-align: center;
        }

        /* TOTAL Data */
        .total-column {
            background: #d1e7dd !important;
            color: #000 !important;
            font-weight: bold !important;
            border-left: 2px solid #198754 !important;
            border-right: 2px solid #198754 !important;
        }

        /* TOTAL Footer */
        .total-footer-row td {
            background: #dc3545 !important;
            color: #fff !important;
            font-weight: bold !important;
            border: 1px solid #b02a37 !important;
            text-align: center;
        }

            .total-footer-row td a {
                color: #fff !important;
            }
    </style>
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
                                    <div class="col-sm-4">
                                        <h5>Fund : Govt. Fees Details of Date- <%= Request.QueryString["dt"].ToString() %></h5>
                                    </div>
                                    <div class="col-sm-2">
                                        <div class="main-header pull-right">
                                            <asp:Button ID="btn_download" runat="server" Text="Download Excel" class="btn btn-primary btn-sm mt-3 has-ripple" OnClick="btn_download_Click" />
                                        </div>
                                    </div>
                                    <div class="col-sm-2">
                                        <div class="main-header pull-right">
                                            <asp:Button ID="btn_nongovtpd" runat="server" Text="Non-Govt. (P.D.)" class="btn btn-dark btn-sm mt-3 has-ripple" OnClick="btn_nongovtpd_Click" />
                                        </div>
                                    </div>
                                    <div class="col-sm-1" hidden="hidden">
                                        <div class="main-header pull-right">
                                            <asp:Button ID="btn_nongovt" runat="server" Text="Non-Govt" class="btn btn-danger btn-sm mt-3 has-ripple" OnClick="btn_nongovt_Click" />
                                        </div>
                                    </div>
                                    <div class="col-sm-1">
                                        <div class="main-header pull-right">
                                            <asp:Button ID="btn_govt" runat="server" Text="Govt" class="btn btn-secondary btn-sm mt-3 has-ripple" OnClick="btn_govt_on_Click" />
                                        </div>
                                    </div>
                                    <div class="col-sm-1">
                                        <div class="main-header pull-right">
                                            <asp:Button ID="btn_jbs" runat="server" Text="JBS" class="btn btn-primary btn-sm mt-3 has-ripple" OnClick="btn_jbs_on_Click" />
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
                                        <div class="col-md-12" style="font-size: 12px; overflow-x: scroll; width: 100%; overflow-y: scroll; height: 800px;">

                                            <asp:GridView ID="grid_product" runat="server" DataKeyNames="REGISTRATION_ID" Width="100%" AutoGenerateColumns="False" CssClass="text-uppercase fees-grid" EnableModelValidation="True" ShowFooter="True">
                                                <Columns>
                                                    <asp:TemplateField HeaderText="SN">
                                                        <ItemTemplate>
                                                            <%# Container.DataItemIndex + 1 %>
                                                        </ItemTemplate>
                                                        <HeaderStyle HorizontalAlign="Left" />
                                                    </asp:TemplateField>

                                                    <asp:BoundField DataField="COURSE_NAME" HeaderText="COURSE" />
                                                    <asp:BoundField DataField="PART" HeaderText="PART" />
                                                    <asp:BoundField DataField="STUDENT_NAME" HeaderText="STUDENT_NAME" />
                                                    <asp:BoundField DataField="FATHERNAME" HeaderText="FATHER NAME" />
                                                    <asp:BoundField DataField="REGISTRATION_ID" HeaderText="RegId" />
                                                    <asp:BoundField DataField="PERMANENT_REGISTRATION_NO" HeaderText="PerRegId" />
                                                    <asp:BoundField DataField="TRANSACTIONID" HeaderText="RECEIPT_NO" />
                                                    <asp:BoundField DataField="GENDER" HeaderText="GENDER" />
                                                    <asp:BoundField DataField="CATEGORY" HeaderText="CATEGORY" />

                                                    <asp:BoundField DataField="TF" HeaderText="TF">
                                                        <ItemStyle BackColor="#B7E8FF" />
                                                    </asp:BoundField>
                                                    <asp:BoundField DataField="LAB" HeaderText="LAB">
                                                        <ItemStyle BackColor="#B7E8FF" />
                                                    </asp:BoundField>
                                                    <asp:BoundField DataField="AD" HeaderText="AD">
                                                        <ItemStyle BackColor="#B7E8FF" />
                                                    </asp:BoundField>
                                                    <asp:BoundField DataField="ST" HeaderText="ST">
                                                        <ItemStyle BackColor="#B7E8FF" />
                                                    </asp:BoundField>
                                                    <asp:BoundField DataField="GOVT" HeaderText="GOVT">
                                                        <ItemStyle BackColor="#B7E8FF" />
                                                    </asp:BoundField>
                                                   
                                                    
                                                    <asp:BoundField DataField="TOTAL" HeaderText="TOTAL" />
                                                </Columns>
                                                <FooterStyle BackColor="Maroon" Font-Bold="True" ForeColor="White" />
                                            </asp:GridView>
                                        </div>
                                    </div>
                                </div>
                                <div class="row">
                                    <div class="col-md-6">
                                        <table class="table table-responsive table-bordered" width="100%">
                                            <thead>
                                                <tr>
                                                    <td>Head</td>
                                                    <td>Amount</td>
                                                </tr>
                                            </thead>
                                            <tbody>
                                                <tr>
                                                    <td>Govt.</td>
                                                    <td>
                                                        <asp:Label runat="server" ID="lblGovt"></asp:Label></td>
                                                </tr>
                                                <tr>
                                                    <td>AF</td>
                                                    <td>
                                                        <asp:Label runat="server" ID="lblAf"></asp:Label></td>
                                                </tr>
                                                <tr>
                                                    <td>PD</td>
                                                    <td>
                                                        <asp:Label runat="server" ID="lblPd"></asp:Label></td>
                                                </tr>
                                                <tr>
                                                    <td>University</td>
                                                    <td>
                                                        <asp:Label runat="server" ID="lblUniversity"></asp:Label></td>
                                                </tr>
                                                <tr>
                                                    <td>Janbhagidari</td>
                                                    <td>
                                                        <asp:Label runat="server" ID="lblJanbhagidari"></asp:Label></td>
                                                </tr>
                                                <tr>
                                                    <td>Total Fees</td>
                                                    <td>
                                                        <asp:Label runat="server" ID="lblTotal"></asp:Label></td>
                                                </tr>
                                            </tbody>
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

