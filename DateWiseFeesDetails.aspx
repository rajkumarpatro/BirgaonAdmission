<%@ Page Title="" Language="C#" MasterPageFile="~/Admin.master" AutoEventWireup="true" CodeFile="DateWiseFeesDetails.aspx.cs" Inherits="DateWiseFeesDetails" %>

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
            background: #eef6ff !important;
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
                                        <h5>Fees Details of Date- <%= Request.QueryString["dt"].ToString() %></h5>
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
                                        <div class="col-md-12" style="font-size: 12px; overflow-x: scroll; width: 100%;">
                                            <asp:GridView runat="server"
                                                ID="grid_product"
                                                ClientIDMode="Static"
                                                Width="100%" AutoGenerateColumns="False"
                                                CssClass="text-uppercase fees-grid" OnRowDataBound="grid_product_RowDataBound" EnableModelValidation="True" ShowFooter="True">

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
                                                        <ItemStyle CssClass="blue-fee" />
                                                    </asp:BoundField>

                                                    <asp:BoundField DataField="LAB" HeaderText="LAB">
                                                        <ItemStyle CssClass="blue-fee" />
                                                    </asp:BoundField>

                                                    <asp:BoundField DataField="AD" HeaderText="AD">
                                                        <ItemStyle CssClass="blue-fee" />
                                                    </asp:BoundField>

                                                    <asp:BoundField DataField="ST" HeaderText="ST">
                                                        <ItemStyle CssClass="blue-fee" />
                                                    </asp:BoundField>

                                                    <asp:BoundField DataField="GOVT" HeaderText="GOVT">
                                                        <ItemStyle CssClass="blue-fee" />
                                                    </asp:BoundField>


                                                    <asp:BoundField DataField="CS" HeaderText="CS">
                                                        <ItemStyle CssClass="pink-fee" />
                                                    </asp:BoundField>

                                                    <asp:BoundField DataField="CM" HeaderText="CM">
                                                        <ItemStyle CssClass="pink-fee" />
                                                    </asp:BoundField>

                                                    <asp:BoundField DataField="LIB" HeaderText="LIB">
                                                        <ItemStyle CssClass="pink-fee" />
                                                    </asp:BoundField>

                                                    <asp:BoundField DataField="PW" HeaderText="PW">
                                                        <ItemStyle CssClass="pink-fee" />
                                                    </asp:BoundField>

                                                    <asp:BoundField DataField="BS" HeaderText="BS">
                                                        <ItemStyle CssClass="pink-fee" />
                                                    </asp:BoundField>

                                                    <asp:BoundField DataField="DEV" HeaderText="DEV">
                                                        <ItemStyle CssClass="pink-fee" />
                                                    </asp:BoundField>

                                                    <asp:BoundField DataField="ID" HeaderText="ID">
                                                        <ItemStyle CssClass="pink-fee" />
                                                    </asp:BoundField>

                                                    <asp:BoundField DataField="RC" HeaderText="RC">
                                                        <ItemStyle CssClass="pink-fee" />
                                                    </asp:BoundField>

                                                    <asp:BoundField DataField="MAG" HeaderText="MAG">
                                                        <ItemStyle CssClass="pink-fee" />
                                                    </asp:BoundField>

                                                    <asp:BoundField DataField="IE" HeaderText="IE">
                                                        <ItemStyle CssClass="pink-fee" />
                                                    </asp:BoundField>

                                                    <asp:BoundField DataField="ENROLL" HeaderText="ENROLL">
                                                        <ItemStyle CssClass="pink-fee" />
                                                    </asp:BoundField>

                                                    <asp:BoundField DataField="USPS" HeaderText="USPS">
                                                        <ItemStyle CssClass="pink-fee" />
                                                    </asp:BoundField>

                                                    <asp:BoundField DataField="OP" HeaderText="OP">
                                                        <ItemStyle CssClass="pink-fee" />
                                                    </asp:BoundField>


                                                    <asp:BoundField DataField="TOTAL_PD" HeaderText="PD TOTAL">
                                                        <ItemStyle CssClass="pink-fee" />
                                                    </asp:BoundField>


                                                    <asp:BoundField DataField="INFRA" HeaderText="INFRA">
                                                        <ItemStyle CssClass="yellow-fee" />
                                                    </asp:BoundField>

                                                    <asp:BoundField DataField="SU" HeaderText="SU">
                                                        <ItemStyle CssClass="yellow-fee" />
                                                    </asp:BoundField>

                                                    <asp:BoundField DataField="SHS" HeaderText="SHS">
                                                        <ItemStyle CssClass="yellow-fee" />
                                                    </asp:BoundField>

                                                    <asp:BoundField DataField="PD" HeaderText="PD">
                                                        <ItemStyle CssClass="yellow-fee" />
                                                    </asp:BoundField>

                                                    <asp:BoundField DataField="SS" HeaderText="SS">
                                                        <ItemStyle CssClass="yellow-fee" />
                                                    </asp:BoundField>

                                                    <asp:BoundField DataField="TOTAL_AF" HeaderText="AF TOTAL">
                                                        <ItemStyle CssClass="yellow-fee" />
                                                    </asp:BoundField>
                                                    <asp:BoundField DataField="TOTAL_NON_GOVT" HeaderText="NON GOVT">
                                                        <ItemStyle CssClass="pink-fee" />
                                                    </asp:BoundField>

                                                    <asp:BoundField DataField="MIGRATION" HeaderText="MIG">
                                                        <ItemStyle CssClass="violet-accent" Width="30px" />
                                                        <HeaderStyle Width="30px" />
                                                    </asp:BoundField>

                                                    <asp:BoundField DataField="DCF" HeaderText="DCF">
                                                        <ItemStyle CssClass="violet-accent" />
                                                    </asp:BoundField>

                                                    <asp:BoundField DataField="FORWARDINGFEES" HeaderText="FORWA. FEES">
                                                        <ItemStyle CssClass="violet-accent" />
                                                    </asp:BoundField>

                                                    <asp:BoundField DataField="PDF" HeaderText="PDF">
                                                        <ItemStyle CssClass="violet-accent" />
                                                    </asp:BoundField>

                                                    <asp:BoundField DataField="JBS" HeaderText="JBS">
                                                        <ItemStyle CssClass="orange-fee" />
                                                    </asp:BoundField>

                                                    <asp:BoundField DataField="TOTAL" HeaderText="TOTAL">
                                                        <HeaderStyle CssClass="total-header" />
                                                        <ItemStyle CssClass="total-column" />
                                                        <FooterStyle CssClass="total-footer" />
                                                    </asp:BoundField>

                                                </Columns>

                                                <HeaderStyle Height="45px" />
                                                <RowStyle Height="35px" ForeColor="Black" />
                                                <AlternatingRowStyle BackColor="#F8FBFF" />

                                            </asp:GridView>
                                        </div>
                                    </div>
                                </div>
                                <div class="row">
                                    <div class="col-md-6">
                                        <table class="table table-bordered fee-table" width="100%">
                                            <thead>
                                                <tr>
                                                    <th>Fee Head</th>
                                                    <th class="text-end">Amount (₹)</th>
                                                </tr>
                                            </thead>
                                            <tbody>
                                                <tr>
                                                    <td>Govt.</td>
                                                    <td class="text-end">
                                                        <asp:Label runat="server" ID="lblGovt"></asp:Label>
                                                    </td>
                                                </tr>
                                                <tr>
                                                    <td>AF</td>
                                                    <td class="text-end">
                                                        <asp:Label runat="server" ID="lblAf"></asp:Label>
                                                    </td>
                                                </tr>
                                                <tr>
                                                    <td>PD</td>
                                                    <td class="text-end">
                                                        <asp:Label runat="server" ID="lblPd"></asp:Label>
                                                    </td>
                                                </tr>
                                                <tr>
                                                    <td>University (Non-Govt)</td>
                                                    <td class="text-end">
                                                        <asp:Label runat="server" ID="lblUniversity"></asp:Label>
                                                    </td>
                                                </tr>
                                                <tr>
                                                    <td>Janbhagidari</td>
                                                    <td class="text-end">
                                                        <asp:Label runat="server" ID="lblJanbhagidari"></asp:Label>
                                                    </td>
                                                </tr>
                                                <tr class="total-row">
                                                    <td><strong>Total Fees</strong></td>
                                                    <td class="text-end">
                                                        <strong>
                                                            <asp:Label runat="server" ID="lblTotal"></asp:Label>
                                                        </strong>
                                                    </td>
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
    <style>
        .fee-table {
            border-collapse: separate;
            border-spacing: 0;
            border-radius: 12px;
            overflow: hidden;
            font-family: 'Segoe UI', sans-serif;
            box-shadow: 0 6px 18px rgba(0,0,0,.10);
        }

            .fee-table thead th {
               
                color: #000;
                font-size: 16px;
                text-align: center;
                padding: 12px;
                border: none;
            }

            .fee-table tbody td {
                padding: 12px 15px;
                font-size: 15px;
                vertical-align: middle;
            }

            .fee-table tbody tr:nth-child(even) {
                background: #f8f9fc;
            }

            .fee-table tbody tr:hover {
                background: #eef4ff;
                transition: .3s;
            }

            .fee-table tbody td:first-child {
                font-weight: 600;
                color: #333;
            }

            .fee-table tbody td:last-child {
                text-align: right;
                font-weight: bold;
                color: #0d6efd;
            }

        .total-row {
            background: linear-gradient(135deg,#198754,#20c997) !important;
        }

            .total-row td {
                color: #fff !important;
                font-size: 17px;
                font-weight: bold;
            }

        .text-end {
            text-align: right;
        }
    </style>
</asp:Content>

