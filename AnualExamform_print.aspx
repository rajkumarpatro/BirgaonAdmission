
<%@ Page Title="" Language="C#" MasterPageFile="~/AnualExam.master" AutoEventWireup="true" CodeFile="AnualExamform_print.aspx.cs" Inherits="AnualExamform_print" %>
<%@ Import Namespace="System.Data" %>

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

        .innertable td,
        .innertable th {
            border: 1px solid #000;
            text-align: left;
            padding: 3px;
            font-weight: bold;
            text-transform: uppercase;
        }

        @media print {
            .no-print {
                display: none !important;
            }
        }
    </style>
</asp:Content>

<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="Server">

    <% if (dt_details != null && dt_details.Rows.Count > 0)
       {
           DataRow dr = dt_details.Rows[0];
    %>

    <div class="row no-print">
        <div class="col-sm-6 text-uppercase">
            <asp:Button ID="btn_next" runat="server"
                CssClass="btn btn-success btn-sm mt-3 has-ripple"
                Text="Print Your Application"
                OnClientClick="window.print(); return false;" />

            <a href="Anualexamindex.aspx" class="btn btn-dark btn-sm mt-3 has-ripple">Home</a>
        </div>

        <div class="col-sm-6 text-uppercase">
            <div class="text-right">
                <h1><%= Server.HtmlEncode(dr["COURSE_SHORT_NAME"].ToString()) %>-<%= Server.HtmlEncode(dr["YEAR"].ToString()) %></h1>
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
                        <table class="innertable">
                            <tr valign="top">
                                <td align="center" style="font-size: 16px;">
                                    <b>Registration No: <%= Server.HtmlEncode(dr["REGISTRATION_ID"].ToString()) %></b>
                                    <asp:Label runat="server" ID="lbl_id" Visible="false"></asp:Label>
                                </td>
                                <td colspan="2" class="text-uppercase" align="center" style="font-size: 16px;">
                                    <b>Class: <%= Server.HtmlEncode(dr["COURSE_NAME"].ToString()) %> - <%= str_partsem %> <%= Server.HtmlEncode(dr["YEAR"].ToString()) %></b>
                                    <br />
                                </td>
                            </tr>

                            <tr valign="top">
                                <td colspan="3">
                                    <h6 style="color: #053eb2; font-weight: 700;">Personal Details</h6>
                                </td>
                            </tr>

                            <tr valign="top">
                                <td>Uni. Reg. No.: <%= Server.HtmlEncode(dr["UNIVERSITY_APPILICATION_NO"].ToString()) %></td>
                                <td>Name: <%= Server.HtmlEncode(dr["STUDENT_NAME"].ToString()) %></td>
                                <td>DOB: <%= Server.HtmlEncode(dr["DOB"].ToString()) %></td>
                            </tr>

                            <tr valign="top">
                                <td>Gender: <%= Server.HtmlEncode(dr["GENDER"].ToString()) %></td>
                                <td>Father/Guardian/Husband Name: <%= Server.HtmlEncode(dr["FATHERNAME"].ToString()) %></td>
                                <td>Mother's Name: <%= Server.HtmlEncode(dr["MOTHERNAME"].ToString()) %></td>
                            </tr>

                            <tr valign="top">
                                <td>Mobile No.: <%= Server.HtmlEncode(dr["MOBILENO"].ToString()) %></td>
                                <td colspan="2">Email Id: <%= Server.HtmlEncode(dr["EMAIL"].ToString()) %></td>
                            </tr>
                        </table>
                    </td>
                </tr>

                <tr>
                    <td>
                        <h6 class="text-danger">
                            संलग्न पत्रों की सूची(स्वप्रमाणित) एवं मूल प्रमाण पत्रों सहित सत्यापन के समय प्रस्तुत करना अनिवार्य होगा |
                            <br />
                            (All enclosures are to be self attested.)
                        </h6>

                        <ol>
                            <li>पिछली परीक्षाओं की अंकसूची (Marksheet of last exams)</li>
                            <li>जन्म तारीख का प्रमाण पत्र/ दसवीं की अंकसूची (Date of birth certificate / Marksheet of class 10th)</li>
                            <li>जाति / वर्ग प्रमाण-पत्र/ST, SC, OBC Cast Certificate (Caste / Category certificate)</li>
                            <li>C.G. Govt. Class III & IV Employee Certificate</li>
                            <li>स्थानांतरण प्रमाण-पत्र व चरित्र प्रमाण पत्र (T.C. & Character Certificate)</li>
                            <li>शपथ पत्र (Affidavit) If necessary</li>
                            <li>प्रवजन प्रमाण-पत्र - अन्य विश्वविद्यालय से आने पर (Migration Certificate)</li>
                            <li>यदि गैप हो तो गैप का प्रमाण पत्र</li>
                            <li>निवास प्रमाण पत्र (Domicile)</li>
                            <li>पासपोर्ट साइज़ फोटो(Passport Size Photo)</li>
                            <li>अन्य(Other)</li>
                        </ol>
                    </td>
                </tr>

                <tr>
                    <td>
                        <% if (dr["COURSE_ID"].ToString() == "11" && dr["YEAR"].ToString() == "1")
                           { %>

                            <h6 class="text-dark">
                                मैंने उपरोक्त लिंक पर क्लिक कर "काउंसलिंग फॉर्म" भर कर सबमिट कर दिया है,
                                तथा मोबाइल पर इसका स्क्रीनशॉट भी ले लिया है।
                                (केवल बी.ए. भाग-I में प्रवेश लेने वाले आवेदनकर्ताओं पर लागू)
                            </h6>

                        <% } %>

                        <h6 class="text-dark">
                            मै यह घोषणा करता/करती हूँ कि मेरे द्वारा उपरोक्त दी गई समस्त जानकारी सत्य है,
                            महाविद्यालय विवरणिका के नियमों एवं व्यवस्थाओं का मैंने भली भांति अध्ययन कर लिया है|
                            किसी भी प्रकार की जानकारी गलत पाए जाने पर मेरा आवेदन स्वतः निरस्त माना जायेगा
                        </h6>
                    </td>
                </tr>

                <tr>
                    <td>
                        <table width="100%">
                            <tr>
                                <td>&nbsp;</td>
                                <td>&nbsp;</td>
                                <td>&nbsp;</td>
                            </tr>
                            <tr>
                                <td width="33%">दिनांक:_____________________</td>
                                <td width="33%" align="center">स्थान: _____________________</td>
                                <td width="34%" align="right">हस्ताक्षर:_____________________</td>
                            </tr>
                        </table>
                    </td>
                </tr>

                <tr>
                    <td>
                        <div style="page-break-after: always;">
                            <hr />
                        </div>
                    </td>
                </tr>
            </table>
        </div>
    </div>

    <% } %>

</asp:Content>
