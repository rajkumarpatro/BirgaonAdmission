<%@ Page Title="" Language="C#" MasterPageFile="~/Exam.master" AutoEventWireup="true" CodeFile="ExamFormReciept.aspx.cs" Inherits="ExamFormReciept" %>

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
        .center {
            margin: auto;
            width: 100%;
            padding: 1px;
        }
    </style>
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="Server">
    <div class="row" style="min-height: 600px;">
        <div class="col-md-12">
            <table>
                <tr>
                    <td align="center" style="font-size: 18px;">Payment Reciept<br />
                        <div id="btn_print" runat="server" class="btn btn-success btn-sm mt-3 has-ripple" onclick="javascript:window.print();">Print Your Exam Form Fees Reciept</div>
                        <asp:Label ID="lbl_msg" Visible="false" runat="server" ForeColor="Green"></asp:Label>
                    </td>
                </tr>

                <tr>
                    <td>
                        <table class="innertable">
                            <tr valign="top">
                                <td style="font-size: 16px;">
                                    <asp:Label ID="lbl_feespaidornot" Font-Bold="true" runat="server" ForeColor="Green"></asp:Label>
                                    : <%= feesTobePaid %></td>
                                <td>Reciept no. : <%= merchant_order_id %></td>
                                <td>Payment Date : <%= formattedDate %></td>
                                <td>Payment Status : <%= feesPaidStatus %></td>                                
                            </tr>
                            <tr valign="top">
                                <td>Registration no. : <%= registrationid %> </td>
                                <td>Class : <%= studentClass +" Part-"+ studentPart %></td>
                                <td>University Application No. : <%= universityApplicationNo %></td>
                                <td>Student Type: <%= studentStatus %></td>                                
                            </tr>
                            <tr valign="top">
                                <td>GEC : <%= GECSUBJECT %></td>
                                <td>VAC : <%= VACSUBJECT %></td>
                                <td>Student Name : <%= studentName %></td>
                                <td>DOB : <%= dob %></td>
                                
                            </tr>
                            <tr valign="top">
                                <td>Gender : <%= gender %></td>
                                <td>Father/Husband name : <%= fathersName %></td>    
                                <td>Mother's Name : <%= mothername %></td>
                                <td>Category : <%= category %></td>                                
                            </tr>
                            
                            <tr valign="top" hidden="hidden">
                                <td>Practical Exam? : <%= practical %>
                                </td>
                                <td>
                                    <%
                                        if (practical == "YES")
                                        {
                                    %>
                                    College Practical Registration No.: <%= practicalRegistration %>
                                    <%
                                        }
                                    %>
                                </td>
                            </tr>
                            
                            
                            
                            <tr valign="top">
                                <td>Mobile No. : <%= mobileNumber %></td>
                                <td colspan="4" align="left">Note :
                                    <asp:Label ID="lbl_note" Font-Size="16px" Font-Bold="true" runat="server" ForeColor="Green"></asp:Label></td>
                            </tr>
                        </table>
                    </td>
                </tr>
            </table>
        </div>


          <div class="row center" runat="server" id="dv_icard">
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
                                        <div class="row text-center text-black-50">
                                            <div class="col-md-12 text-center text-black-50">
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
                                                    <h5>Provisional Identity Card 
                                                        For Private Examinee <%= str_yeartext %></h5>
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
                                                                        <img src="https://online.gdckohka.ac.in/pp.png" width="130" class="img-fluid" />
                                                                    </td>
                                                                    <td colspan="2" class="text-uppercase" align="left" style="font-size: 14px; line-height:1.8em;">
                                                                        <b>
                                                                            &nbsp;&nbsp;Class&nbsp; :&nbsp;<%= studentClass +" -"+ studentPart %><br />
                                                                            &nbsp;&nbsp;Name&nbsp; :&nbsp;<% = studentName %><br />
                                                                            &nbsp;&nbsp;Father's Name&nbsp; :&nbsp; <% = fathersName %><br />                                                                            
                                                                            &nbsp;&nbsp;Registration No.&nbsp; :&nbsp;<%= registrationid %><br />
                                                                            &nbsp;&nbsp;GEC&nbsp; :&nbsp;<%= GECSUBJECT %><br />
                                                                            &nbsp;&nbsp;VAC&nbsp; :&nbsp;<%= VACSUBJECT %><br />
                                                                        </b>
                                                                    </td>
                                                                </tr>

                                                                <tr valign="top" style="padding-top:10px;">
                                                                    <td>&nbsp;</td>
                                                                    <td>&nbsp;</td>
                                                                    <td>&nbsp;</td>
                                                                </tr>
                                                                <tr valign="top" style="padding-top:10px;">
                                                                    <td>&nbsp;</td>
                                                                    <td>&nbsp;</td>
                                                                    <td>&nbsp;</td>
                                                                </tr>
                                                                
                                                                <tr valign="top" style="padding-top:10px;">
                                                                    <td>&nbsp;</td>
                                                                    <td style="font-weight:800;">FEE CLERK</td>
                                                                    <td style="font-weight:800;" colspan="2">PRINCIPAL</td>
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


          <div class="col-md-12">
                    <table class="innertable">
                            <tr valign="top">
                                <td style="font-size: 16px;">
                                    <asp:Label ID="lbl_feespaidornot1" Font-Bold="true" runat="server" ForeColor="Green"></asp:Label>
                                    : <%= feesTobePaid %></td>
                                <td>Reciept no. : <%= merchant_order_id %></td>
                                <td>Payment Date : <%= formattedDate %></td>
                                <td>Payment Status : <%= feesPaidStatus %></td>                                
                            </tr>
                            <tr valign="top">
                                <td>Registration no. : <%= registrationid %> </td>
                                <td>Class : <%= studentClass +" Part-"+ studentPart %></td>
                                <td>University Application No. : <%= universityApplicationNo %></td>
                                <td>Student Type: <%= studentStatus %></td>                                
                            </tr>
                            <tr valign="top">
                                <td>GEC : <%= GECSUBJECT %></td>
                                <td>VAC : <%= VACSUBJECT %></td>
                                <td>Student Name : <%= studentName %></td>
                                <td>DOB : <%= dob %></td>
                                
                            </tr>
                            <tr valign="top">
                                <td>Gender : <%= gender %></td>
                                <td>Father/Husband name : <%= fathersName %></td>    
                                <td>Mother's Name : <%= mothername %></td>
                                <td>Category : <%= category %></td>                                
                            </tr>
                            
                            <tr valign="top" hidden="hidden">
                                <td>Practical Exam? : <%= practical %>
                                </td>
                                <td>
                                    <%
                                        if (practical == "YES")
                                        {
                                    %>
                                    College Practical Registration No.: <%= practicalRegistration %>
                                    <%
                                        }
                                    %>
                                </td>
                            </tr>
                            
                            
                            
                            <tr valign="top">
                                <td>Mobile No. : <%= mobileNumber %></td>
                                <td colspan="4" align="left">Note :
                                    <asp:Label ID="lbl_note1" Font-Size="16px" Font-Bold="true" runat="server" ForeColor="Green"></asp:Label></td>
                            </tr>
                        </table>
                </div>
    </div>
</asp:Content>

