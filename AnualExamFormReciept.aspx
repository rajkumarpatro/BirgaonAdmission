<%@ Page Title="" Language="C#" MasterPageFile="~/Exam.master" AutoEventWireup="true" CodeFile="AnualExamFormReciept.aspx.cs" Inherits="AnualExamFormReciept" %>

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

