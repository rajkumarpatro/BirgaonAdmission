<%@ Page Title="" Language="C#" MasterPageFile="~/Home.master" AutoEventWireup="true" CodeFile="PaymentRecieptold.aspx.cs" Inherits="PaymentRecieptold" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="Server">
    <style type="text/css">
        table {
            border-collapse: collapse;
            width: 100%;
            color: #000;
        }

        .innertable {
            width: 100%;
        }

            .innertable td, th {
                border: 1px solid #000;
                text-align: left;
                padding: 3px;
                font-weight: bold;
                text-transform: uppercase;
            }
    </style>
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="Server">
    
    <div class="row">
            <div class="col-md-12">
                <h6>Payment Reciept</h6>
                <div class="btn btn-success btn-sm mt-3 has-ripple" onclick="javascript:window.print();">Print Your Reciept</div>
                                <asp:Label ID="lbl_msg" Visible="false" runat="server" ForeColor="Green"></asp:Label>
            </div>
        </div>
    <div class="row" style="min-height: 600px;">        
        <div class="col-md-12">
            <div class="row">
                <div class="col-md-12">
                    <table>
                        <tr>
                            <td>
                                <table class="innertable">
                                    <tr valign="top">
                                        <td style="font-size: 16px;">
                                            <asp:Label ID="lbl_feespaidornot" Font-Bold="true" runat="server" ForeColor="Green"></asp:Label>
                                            : <%= feesTobePaid %></td>
                                        <td>Reciept no. : <%= merchant_order_id %>
                                        </td>
                                        <td>Payment Date : <%= formattedDate %>
                                        </td>
                                        <td>Payment Status : <%= feesPaidStatus %></td>

                                    </tr>
                                    <tr valign="top">
                                        <td>Registration no. : <%= permanentregistrationNumber %>
                                        </td>
                                        <td>Class : <%= studentClass +" Part-"+ studentPart %>
                                        </td>
                                        <td>Student Name : <%= studentName %></td>
                                        <td>Gender : <%= gender %></td>

                                    </tr>
                                    <tr valign="top">
                                        <td>Category : <%= category %>
                                        </td>
                                        <td>Father's Name : <%= fathersName %>
                                        </td>
                                        <td>Contact No. : <%= mobileNumber %></td>
                                        <td>
                                            <div runat="server" id="dv_app">
                                                University Application No. : <%= universityApplicationNo %>
                                            </div>
                                        </td>

                                    </tr>
                                    <tr valign="top">
                                        <td colspan="4" align="left">Note :
                                            <asp:Label ID="lbl_note" Font-Size="16px" Font-Bold="true" runat="server" ForeColor="Green"></asp:Label></td>
                                    </tr>
                                </table>
                            </td>
                        </tr>
                    </table>
                </div>
            </div>
            <div class="row" runat="server" id="dv_icard">
                <div class="col-md-12">
                    <div class="card-body">
                        <div class="bd-example-modal mb-4">
                            <div class="modal" tabindex="-1" role="dialog">
                                <div class="modal-dialog" role="document">
                                    <div class="modal-content">
                                        <div class="modal-header">
                                            <div class="row">
                                                <div class="col-md-12">
                                                    <div class="text-center">
                                                        <a href="admissionindex.aspx">
                                                            <img src="assets/images/logo-blue.png" alt="logo" class="img-fluid"/>
                                                        </a>
                                                    </div>
                                                </div>
                                            </div>
                                        </div>
                                        <div class="row">
                                            <div class="col-md-12">
                                                <div class="text-center text-black-50">
                                                    <%
                                                object str_year = "";
                                                string str_yeartext = "";
                                                str_year= sql_operations.EnabledYear();

                                                if (str_year != null)
                                                {
                                                    str_yeartext = str_year + "-" + (Convert.ToInt32(str_year) + 1).ToString();
                                                }
                                            %>
                                                    <h5>Provisional Identity Card<br />
                                                        <%= str_yeartext %></h5>
                                                </div>
                                            </div>
                                        </div>
                                        <div class="row">
                                            <div class="col-sm-12">
                                                <table>
                                                    <tr>
                                                        <td>&nbsp;</td>
                                                    </tr>

                                                    <tr>
                                                        <td>
                                                            <table class="">
                                                                <tr valign="top">
                                                                    <td colspan="1" align="right">
                                                                        <img src="https://online.gdckohka.ac.in/<%= photopath %>" width="130" class="img-fluid" />
                                                                    </td>
                                                                    <td colspan="2" class="text-uppercase" align="left" style="font-size: 14px; line-height:1.8em;">
                                                                        <b>&nbsp;&nbsp;Name&nbsp; :&nbsp;<% = studentName %><br />
                                                                            &nbsp;&nbsp;Father's Name&nbsp; :&nbsp; <% = fathersName %><br />
                                                                            &nbsp;&nbsp;Class&nbsp; :&nbsp;<%= studentClass +" -"+ studentPart %><br />
                                                                            &nbsp;&nbsp;Admission No.&nbsp; :&nbsp;<%= permanentregistrationNumber %><br />
                                                                            &nbsp;&nbsp;Date of Admission&nbsp; :&nbsp;<%= formattedDate %><br />
                                                                        </b></td>
                                                                </tr>


                                                                <tr valign="top">
                                                                    <td>&nbsp;
                                                                    </td>
                                                                    <td>FEE CLERK
                                                                    </td>
                                                                    <td>PRINCIPAL</td>

                                                                </tr>

                                                            </table>
                                                        </td>
                                                    </tr>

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
            <div class="row">
                <div class="col-md-12">
                    <table>
                        <tr>
                            <td align="center" style="font-size: 18px;">Payment Reciept
                                
                            </td>
                        </tr>

                        <tr>
                            <td>
                                <table class="innertable">
                                    <tr valign="top">
                                        <td style="font-size: 16px;">
                                            <asp:Label ID="lbl_feespaidornot1" Font-Bold="true" runat="server" ForeColor="Green"></asp:Label>
                                            : <%= feesTobePaid %></td>
                                        <td>Reciept no. : <%= merchant_order_id %>
                                        </td>
                                        <td>Payment Date : <%= formattedDate %>
                                        </td>
                                        <td>Payment Status : <%= feesPaidStatus %></td>

                                    </tr>
                                    <tr valign="top">
                                        <td>Registration no. : <%= permanentregistrationNumber %>
                                        </td>
                                        <td>Class : <%= studentClass +" Part-"+ studentPart %>
                                        </td>
                                        <td>Student Name : <%= studentName %></td>
                                        <td>Gender : <%= gender %></td>

                                    </tr>
                                    <tr valign="top">
                                        <td>Category : <%= category %>
                                        </td>
                                        <td>Father's Name : <%= fathersName %>
                                        </td>
                                        <td>Contact No. : <%= mobileNumber %></td>
                                        <td>
                                            <div runat="server" id="dv_app1">
                                                University Application No. : <%= universityApplicationNo %>
                                            </div>
                                        </td>

                                    </tr>
                                    <tr valign="top">
                                        <td colspan="4" align="left">Note :
                                            <asp:Label ID="lbl_note1" Font-Size="16px" Font-Bold="true" runat="server" ForeColor="Green"></asp:Label></td>
                                    </tr>
                                </table>
                            </td>
                        </tr>
                    </table>
                </div>
            </div>
        </div>
    </div>
</asp:Content>

