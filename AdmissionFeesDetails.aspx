<%@ Page Title="" Language="C#" MasterPageFile="~/Admin.master" AutoEventWireup="true" CodeFile="AdmissionFeesDetails.aspx.cs" Inherits="AdmissionFeesDetails" %>

<%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit" TagPrefix="asp" %>
<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="Server">
    <style>
        .top-scroll {
            overflow-x: auto;
            overflow-y: hidden;
            height: 20px;
        }

            .top-scroll div {
                height: 1px;
            }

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

        .violet-accent {
            background: rgba(139, 92, 246, 0.15);
            color: #6b3bf8;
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
                                <h5>Admission Fees Details</h5>
                            </div>
                            <div class="card-body">

                                <div class="row">
                                    <div class="col-sm-10">
                                        <div class="form-group fill">
                                            <label>Fees Details <span class="text-danger"></span></label>
                                            <asp:FileUpload ID="fileuploadExcel" runat="server" />
                                            <asp:RequiredFieldValidator ID="RequiredFieldValidator20" ForeColor="Red" runat="server" ErrorMessage="Please Choose Excel File" ControlToValidate="fileuploadExcel" ValidationGroup="g1" Display="Dynamic" Text="Please Choose Excel File"></asp:RequiredFieldValidator>
                                            <asp:Button ID="btnimport" runat="server" Text="Import Data" CssClass="btn btn-primary btn-sm mt-3 has-ripple" OnClick="btnimport_Click" ValidationGroup="g1" />
                                            <asp:Button ID="btnsubmit" runat="server" Text="Submit Data" CssClass="btn btn-success btn-sm mt-3 has-ripple" OnClick="btnsubmit_Click" />

                                        </div>
                                    </div>
                                    <div class="col-sm-2">
                                        <asp:Button ID="btn_download" runat="server" Text="Download" class="btn btn-danger btn-sm mt-3 has-ripple" OnClick="btn_download_Click" />
                                    </div>
                                </div>
                                <div class="row">
                                    <div class="col-md-12">
                                        <div class="body table-responsive">
                                            <asp:GridView ID="grid_record" runat="server" class="text-uppercase" Width="100%"></asp:GridView>
                                            <hr />
                                        </div>
                                    </div>
                                </div>
                                <div class="row">
                                    <div class="col-sm-12">
                                        <div class="top-scroll" id="topScroll">
                                            <div id="topScrollContent"></div>
                                        </div>
                                        <div class="table-responsive" id="gridContainer">
                                            <asp:GridView runat="server"
                                                ID="gv_fees"
                                                ClientIDMode="Static"
                                                Width="100%" AutoGenerateColumns="False"
                                                CssClass="text-uppercase fees-grid" OnRowDataBound="gv_fees_RowDataBound" EnableModelValidation="True" ShowFooter="True">

                                                <Columns>
                                                    <asp:TemplateField HeaderText="ID">
                                                        <ItemTemplate>
                                                            <%# Eval("ADMISSION_COURSE_ID") %>
                                                        </ItemTemplate>
                                                        <HeaderStyle HorizontalAlign="Left" />
                                                    </asp:TemplateField>

                                                    <asp:BoundField DataField="COURSE_NAME" HeaderText="COURSE_NAME" />
                                                    <asp:BoundField DataField="PART" HeaderText="PART" />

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
                                                    <asp:BoundField DataField="BS" HeaderText="BS" Visible="false" >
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
                                                    <asp:BoundField DataField="ENROLL" HeaderText="ENROLL" Visible="false" >
                                                        <ItemStyle CssClass="pink-fee" />
                                                    </asp:BoundField>
                                                    <asp:BoundField DataField="USPS" HeaderText="USPS">
                                                        <ItemStyle CssClass="pink-fee" />
                                                    </asp:BoundField>
                                                    <asp:BoundField DataField="OP" HeaderText="OP" Visible="false" >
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

                                                    <asp:BoundField DataField="MIGRATION" HeaderText="MIG" Visible="false" >
                                                        <ItemStyle CssClass="violet-accent" Width="30px" />
                                                        <HeaderStyle Width="30px" />
                                                    </asp:BoundField>

                                                    <asp:BoundField DataField="DCF" HeaderText="DCF" Visible="false" >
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

                            </div>
                        </div>
                    </div>
                </div>
            </div>
        </div>
    </div>
    <script>
        window.onload = function () {

            var topScroll = document.getElementById('topScroll');
            var gridContainer = document.getElementById('gridContainer');
            var topScrollContent = document.getElementById('topScrollContent');

            topScrollContent.style.width =
                gridContainer.scrollWidth + 'px';

            topScroll.onscroll = function () {
                gridContainer.scrollLeft = topScroll.scrollLeft;
            };

            gridContainer.onscroll = function () {
                topScroll.scrollLeft = gridContainer.scrollLeft;
            };
        };
    </script>
</asp:Content>

