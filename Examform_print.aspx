<%@ Page Title="" Language="C#" MasterPageFile="~/Print.master" AutoEventWireup="true" CodeFile="Examform_print.aspx.cs" Inherits="Examform_print" %>

<%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit.HTMLEditor" TagPrefix="cc1" %>

<%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit" TagPrefix="asp" %>
<%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit.HTMLEditor" TagPrefix="cc1" %>

<%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit" TagPrefix="asp" %>
<%@ Import Namespace="System.Data" %>
<%@ Import Namespace="System.Data.OleDb" %>
<%@ Import Namespace="System.Data.SqlClient" %>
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

    <%
        SqlParameter[] sp = null;
        UIHelper uiHelper = new UIHelper();
        sql_operations op = new sql_operations();
        SendMsg msg = new SendMsg();

        string rid = uiHelper.Decrypt(Request.QueryString["rid"]);

        sp = new SqlParameter[1];

        sp[0] = new SqlParameter("@REGISTRATION_ID", SqlDbType.Int);
        sp[0].Value = Convert.ToInt32(rid);

        DataTable dt_details = SqlHelper.ExecuteDataTable(Connection.My_Connection(), CommandType.StoredProcedure, "PRIVATE_EXAM_DETAILS_BY_REGISTRATION", sp);

        string str_partsem = "Semester";
        if (dt_details.Rows[0]["REGISTRATION_TYPE"].ToString() == "UG")
        {
            str_partsem = "Year";
        }
    %>

    <div class="row">
        <div class="col-sm-6 text-uppercase">
            <asp:Button ID="btn_next" runat="server" class="btn btn-success btn-sm mt-3 has-ripple" Text="Print Your Application" OnClientClick="javascript:window.print();" />
            <a href="examindex.aspx" class="btn btn-dark btn-sm mt-3 has-ripple">Home</a>
        </div>
        <div class="col-sm-6 text-uppercase">
            <div class="text-right">
               <h1><%= dt_details.Rows[0]["COURSE_SHORT_NAME"].ToString() %>-<%= dt_details.Rows[0]["PART"].ToString() %></h1> 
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
                                <td align="center" style="font-size:16px;">
                                <b>Registration No: <%= dt_details.Rows[0]["REGISTRATION_ID"].ToString() %><asp:Label runat="server" ID="lbl_id" Visible="false"></asp:Label></b>
                                </td>
                                <td colspan="2" class="text-uppercase" align="center" style="font-size:16px;">
                                    <b>Class&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;: -  <%= dt_details.Rows[0]["COURSE_NAME"].ToString() %> - <%= str_partsem %> <%= dt_details.Rows[0]["PART"].ToString() %></b><br />
                                    <b>GEC/DSE: -  <%= dt_details.Rows[0]["GEC_SUBJECT_ID"].ToString() %></b><br />
                                    <b>VAC&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;: -  <%= dt_details.Rows[0]["VAC_SUBJECT_ID"].ToString() %></b>
                                </td>                                
                            </tr>
                            <tr valign="top">
                                <td colspan="3"><h6 style="color:#053eb2;font-weight:700;">Personal Details</h6></td>
                            </tr>
                            <tr valign="top">
                                <td>Uni. Reg. No. : <%= dt_details.Rows[0]["UNIVERSITY_APPILICATION_NO"].ToString() %></td>
                                <td>Name : <%= dt_details.Rows[0]["STUDENT_NAME"].ToString() %></td>
                                <td>DOB : <%= dt_details.Rows[0]["DOB"].ToString() %></td>
                                
                                
                            </tr>
                            <tr valign="top">
                                <td>Gender : <%= dt_details.Rows[0]["GENDER"].ToString() %></td>
                                <td>Father/Guardian/Husband Name : <%= dt_details.Rows[0]["FATHERNAME"].ToString() %></td>
                                <td>Mother's Name : <%= dt_details.Rows[0]["MOTHERNAME"].ToString() %></td>                                
                            </tr>
                            <tr valign="top">
                                <td>Mobile No. : <%= dt_details.Rows[0]["MOBILENO"].ToString() %></td>
                                <td colspan="2">Email Id: <%= dt_details.Rows[0]["EMAIL"].ToString() %></td>
                            </tr>
                            
                        </table>
                    </td>
                </tr>

                <tr>
                    <td>
                        <h6 class="text-danger">संलग्न पत्रों की सूची(स्वप्रमाणित) एवं मूल प्रमाण पत्रों सहित सत्यापन के समय प्रस्तुत करना अनिवार्य होगा |<br />
                            (All enclosures are to be self attested.)</h6>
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
                        <%
                            if(dt_details.Rows[0]["COURSE"].ToString()=="11" && dt_details.Rows[0]["PART"].ToString()=="1")
                            {
                                %>
                        <h6 class="text-dark">मैंने उपरोक्त लिंक पर क्लिक कर "काउंसलिंग फॉर्म" भर कर सबमिट कर दिया है, तथा  मोबाइल पर इसका स्क्रीनशॉट भी ले लिया है।
(केवल बी.ए. भाग-I में प्रवेश लेने वाले आवेदनकर्ताओं पर लागू)</h6>
                                <%
                            }
                        %>
                        
                        <h6 class="text-dark">मै यह घोषणा करता/करती हूँ कि मेरे द्वारा उपरोक्त दी गई समस्त जानकारी सत्य है, महाविद्यालय विवरणिका के नियमों एवं व्यवस्थाओं का मैंने भली भांति अध्ययन कर लिया है| किसी भी प्रकार की जानकारी गलत पाए जाने पर मेरा आवेदन स्वतः निरस्त माना जायेगा</h6>
                    </td>
                </tr>
                <tr>
                    <td>
                        <table width="100">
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
                    <td><div style="page-break-after: always;"><hr /></div></td>
                </tr>
                <tr hidden="hidden">
                    <td>
                        <table width="100">
                            <tr>
                                <td colspan="3" align="center"><h5>आवेदक की प्रतिज्ञा</h5></td>
                            </tr>
                            <tr>
                                <td colspan="3"><h6> प्रमाण पत्र</h6></td>
                            </tr>
                            <tr>
                                <td colspan="3">
                                    मैं प्रमाणित करता/करती हैं कि यह आवेदन-पत्र मैंने स्वयं भरा है तथा इसमें दी गयी सारी जानकारीयां सत्य है। मैं वचन देता हूँ / देती हूँ कि उच्च शिक्षा, छत्तीसगढ़ शासन, पं. रविशंकर विश्वविद्यालय, रायपुर तथा महाविद्यालय द्वारा निर्धारित उपनियमों एवं आचरण संहिता का पालन करूंगी। मुझे ज्ञात है कि किसी भी स्तर पर जानकारी असत्य पाई जाने पर यह प्रवेश निरस्त किया जा सकता है।<br />
                                </td>
                            </tr>
                            <tr>
                                <td colspan="3">&nbsp;</td>
                            </tr>
                            <tr>
                                <td class="text-uppercase" width="33%">
                                    दिनांक :<br /><%= dt_details.Rows[0]["REGISTRATION_DATE"].ToString() %>
                                </td>
                                <td class="text-uppercase" width="33%" align="center">
                                    पूरा नाम<br /><%= dt_details.Rows[0]["STUDENT_NAME"].ToString() %>
                                </td>
                                <td class="text-uppercase" width="34%" align="right">
                                    आवेदक का पूर्ण हस्ताक्षर<br />
                                </td>
                            </tr>
                        </table>
                    </td>
                </tr>
                <%--<tr>
                    <td><hr /></td>
                </tr>--%>
                <tr hidden="hidden">
                    <td>
                        <table width="100">
                            <tr>
                                <td colspan="3"><h6>पिता/अभिभावक का घोषणा पत्र</h6></td>
                            </tr>
                            <tr>
                                <td colspan="3">
                                    मैं यह घोषणा करता हूँ कि मेरे पुत्री/पाल्य द्वारा इस आवेदन में दी गई समस्त जानकारी सत्य हैं। महाविद्यालय विवरणिका के नियम एवं व्यवस्थाओं का मैंने भलीभांति अध्ययन कर लिया हैं। मैं महाविद्यालय में पाल्य के अध्ययनकाल में उसके आचरण,कार्यो, उपस्थिति तथा उत्तरोत्तर प्रगति और व्यवहार के सम्बन्ध में विशेष ध्यान दूंगा/दूंगी एवं वर्ष में दो बार प्राचार्य से मुलाकात करूंगा तथा इनके लिए मैं पूर्णत: उत्तरदायी रहते हुए महाविद्यालय को पूर्ण सहयोग देता/देती रहूंगा/रहूंगी तथा नियमों का अनुशासित रहकर मेरे पाल्य द्वारा शासन द्वारा निर्धारित नियमों का पालन किया जावेगा अन्यथा उनके विरुद्ध अनुशासन की कार्यवाही की जा सकेगी।
                                </td>
                            </tr>
                            <tr>
                                <td colspan="3">&nbsp;</td>
                            </tr>
                            <tr>
                                <td class="text-uppercase" width="33%">
                                    दिनांक :<br /><%= dt_details.Rows[0]["REGISTRATION_DATE"].ToString() %>
                                </td>
                                <td class="text-uppercase" width="33%" align="center">
                                    स्थान :<br />
                                </td>
                                <td class="text-uppercase" width="34%" align="right">
                                    पिता/ अभिभावक के पूर्ण हस्ताक्षर<br />
                                </td>
                            </tr>
                        </table>
                    </td>
                </tr>
                <%--<tr>
                    <td><hr /></td>
                </tr>--%>
                <tr hidden="hidden">
                    <td>
                        <table width="100">
                            <tr>
                                <td colspan="3" align="center"><h5>छात्र/छात्रा द्वारा एन्टी रैगिंग का घोषणा पत्र</h5></td>
                            </tr>
                            <tr>
                                <td colspan="3"><h6>प्रपत्र-1<br />छात्र/छात्रा का शपथ पत्र </h6></td>
                            </tr>
                            <tr>
                                <td colspan="3">
                                    मैं <%= dt_details.Rows[0]["STUDENT_NAME"].ToString() %> &nbsp;(छात्र  का पूरा नाम , प्रवेश/पंजीयन /नामाकंन सहित) पुत्र/पुत्री/श्री/श्रीमती <%= dt_details.Rows[0]["FATHERNAME"].ToString() %> &nbsp;छात्र (संस्था का नाम) Shaheed Nandkumar Patel Shaskiya Mahavidyalaya Birgaon, Raipur Chhattisgarh में हो चुका है या हो गया है को उच्च शिक्षण संस्थानों में रैगिंग के अपराध को समाप्त करने के लिए यू.जी.सी. नियमावली 2009 प्राप्त की उसको सावधानी पूर्वक पढ़ा और पूर्णतः समझा।<br />
मैने विशेषत: नियमों की कंडिका-3 का अध्ययन किया और रैगिंग किस प्रकार की होती है के प्रति सजग हुआ।<br />
मैने कंडिका 7 और 9.1 के नियमों का भी विशेष अध्ययन किया और मैं प्रशासकीय कार्यवाही से अवगत हैं जिसके अंतर्गत यदि मैं रैगिंग को बढ़ावा देता हूँ / देती हूँ अथवा प्रत्यक्ष / अप्रत्यक्ष रूप से सहयोग करता / करता/करती हैं या षड्यंत्र करता / करता/करती हूँ तो मेरे विरुद्ध कार्यवाही हो सकती है।<br />
मैं सत्य निष्ठा से संकल्प लेता / लेती हूँ कि - <br />
(अ) । मैं ऐसा कोई भी कार्य नहीं करूंगा / करूंगी जो कि कंडिका - 3 के नियम के अंतर्गत रैगिंग की श्रेणी में आता हो। <br />
(ब) मैं ऐसे किसी भी कार्य में प्रतिभागी नहीं बनूंगा/ बनूंगी जो कंडिका -3 रैगिंग के अंतर्गत अपराध को बढ़ावा देता हो <br />
या (लोकप्रिय) फैलाता हो।<br /><br />
          मैं सत्यनिष्ठा से वचन देता / देती हैं कि यदि मैं रैगिंग में लिप्त पाया जाता / जाती हूँ तो मेरे विरुद्ध उक्त नियमों । की कंडिका 9.1 के अंतर्गत बिना किसी पूर्व न्यायिक कार्यवाही के अपराधिक कार्यवाही की जा सकती है।<br />
          मैं घोषणा करता / करता/करती हूँ कि देश की किसी भी संस्था से ना तो निकाला गया और न ही प्रवेश के लिये वर्जित किया गया न ही रैगिंग जैसे अपराध को बढ़ावा देने सहायता करने या षड़यंत्र में अपराधी पाया गया / गई हूँ। मैं अच्छी तरह जानता हूँ कि यदि मेरी ये घोषणा असत्य पाई जाती है तो मेरा प्रवेश निरस्त किया जा सकता है।  

                                </td>
                            </tr>
                            <tr>
                                <td colspan="3">&nbsp;</td>
                            </tr>
                            <tr>
                                <td class="text-uppercase" align="left">
                                    घोषणा की दिनांक - <br /><%= dt_details.Rows[0]["REGISTRATION_DATE"].ToString() %>
                                </td>
                                <td class="text-uppercase">
                                    &nbsp
                                </td>
                                <td class="text-uppercase" align="right">
                                    शपथकर्ता के हतस्ताक्षर<br />नाम <%= dt_details.Rows[0]["STUDENT_NAME"].ToString() %>
                                </td>
                            </tr>
                        </table>
                    </td>
                </tr>
               <%-- <tr>
                    <td><hr /></td>
                </tr>--%>
                <tr hidden="hidden">
                    <td>
                        <table width="100">
                            <tr>
                                <td colspan="3"><h6>सत्यापन</h6></td>
                            </tr>
                            <tr>
                                <td colspan="3">
                                     मैं सत्यापित करता / करता/करती हैं कि उक्त शपथ पत्र में उल्लिखित सभी तथ्य मेरी जानकारी में सत्य है और कोई तथ्य सत्य नहीं है तथा कुछ भी छिपाया नहीं गया है।
                                </td>
                            </tr>
                            <tr>
                                <td colspan="3">&nbsp;</td>
                            </tr>
                            <tr>
                                <td class="text-uppercase">
                                    दिनांक :<br />
                                </td>
                                <td class="text-uppercase">
                                    &nbsp;
                                </td>
                                <td class="text-uppercase" align="right">
                                    शपथकर्ता के हतस्ताक्षर<br />
                                </td>
                            </tr>
                            <tr>
                                <td colspan="3">&nbsp;</td>
                            </tr>
                            <tr>
                                <td colspan="3">मेरी उपस्थिति में शपथ-पत्र में उल्लिखित नियमों का अध्ययन कर (दिन) _________ माह _________वर्ष__________ को हस्ताक्षर कर आत्मिक स्वीकृति दी गई।</td>
                            </tr>
                            <tr>
                                <td colspan="3">&nbsp;</td>
                            </tr>
                            <tr>
                                <td class="text-uppercase">
                                    दिनांक :<br />
                                </td>
                                <td class="text-uppercase">
                                    &nbsp;
                                </td>
                                <td class="text-uppercase" align="right">
                                    शपथ आयुक्त<br />
                                </td>
                            </tr>
                        </table>
                    </td>
                </tr>
                <%--<tr>
                    <td><hr /></td>
                </tr>--%>
                <tr hidden="hidden">
                    <td>
                        <table width="100">
                            <tr>
                                <td colspan="3"><h6>प्रपत्र-2<br />माता-पिता/अभिभावक का शपथ पत्र</h6></td>
                            </tr>
                            <tr>
                                <td colspan="3">
                                     <ol>
                                            <li>
                                                मैं श्री/श्रीमती/कु. <asp:Label ID="lbl_father2" runat="server" font-bold="true"></asp:Label> (माता-पिता/अभिभावक का पूरा नाम) <asp:Label ID="lbl_name4" runat="server" font-bold="true"></asp:Label> (छात्र का पूरा नाम, प्रवेश, पंजीयन/नामांकन संख्या सहित)
_____________ ________(संस्था का नाम- Shaheed Nandkumar Patel Shaskiya Mahavidyalaya Birgaon, Raipur Chhattisgarh  में प्रवेश हो चुका है, पुष्टि करता हूँ कि मुझे रैगिंग अपराध को समाप्त करने हेतु यू.जी.सी. की नियमावली 2009 प्राप्त हुई जिसे मैने सावधानीपूर्वक पढ़ा और पूर्णतः समझा।
                                            </li>
                                            <li>
                                                मैंने विशेषत: नियमों की कंडिका-3 का अध्ययन किया और रैगिंग क्या है से अवगत हुआ।
                                            </li>
                                            <li>
                                                मैंने उक्त नियमों की कंडिका 7 और 9.1 का विशेष अध्ययन किया और पूर्ण रूप से अवगत हैं कि यदि मेरा पुत्र/ पुत्री रैगिंग को बढ़ावा देने में प्रत्यक्ष या अप्रत्यक्ष रूप से सहयोग करने में अपराधी पाया जाता है तो उसके विरुद्ध प्रशासनिक कार्यवाही की जा सकती है।
                                            </li>
                                            <li>मैं सत्य निष्ठा से संकल्प लेता हूँ कि - <br />
(अ) मेरा पुत्र / पुत्री किसी भी प्रकार के रैगिंग अपराध से सम्मिलित नहीं होगा जो कि कंडिका-3 के अंतर्गत
आता है। <br />
(ब) मेरा पुत्र / पुत्री किसी भी ऐसे कार्य में प्रतिभागी नहीं बनेगा तो कंडिका-3 के अंतर्गत रैगिंग अपराध की श्रेणी में आता हो।</li>
                                            <li>मैं सत्यनिष्ठा से वचन देता हूँ कि यदि मेरा पुत्र / पुत्री रैगिंग अपराध में लिप्त पाया जाता है तो उसके विरुद्ध उक्त नियमों की कंडिका 9.1 के अंतर्गत बिना किसी पूर्व न्यायिक कार्यवाही के सजा हो सकती है।</li>
                                            <li>मैं घोषणा करता हूँ कि मेरा पुत्र / पुत्री रैगिंग के अपराध के कारण देश की किसी भी संस्था से न तो निष्कासित किया गया न ही प्रवेश से वंचित किया गया।</li>
                                        </ol>
  
                                </td>
                            </tr>
                            <tr>
                                <td colspan="3">&nbsp;</td>
                            </tr>
                            <tr>
                                <td class="text-uppercase" valign="top">
                                    घोषणा की दिनांक :<br /><%= dt_details.Rows[0]["REGISTRATION_DATE"].ToString() %>
                                </td>
                                <td class="text-uppercase">
                                    &nbsp;
                                </td>
                                <td class="text-uppercase" align="right">
                                    शपथकर्ता के हतस्ताक्षर<br />
                                    नाम : <%= dt_details.Rows[0]["FATHERNAME"].ToString() %><br />
                                    
                                    फोन/मोबाईल नं. <%= dt_details.Rows[0]["MOBILENO"].ToString() %><br />
                                </td>
                            </tr>
                           
                        </table>
                    </td>
                </tr>
               <%-- <tr>
                    <td><hr /></td>
                </tr>--%>
                <tr hidden="hidden">
                    <td>
                        <table width="100">
                            <tr>
                                <td colspan="3"><h6>सत्यापन</h6></td>
                            </tr>
                            <tr>
                                <td colspan="3">
                                     मैं सत्यापित करता / करता/करती हैं कि उक्त शपथ पत्र में उल्लिखित सभी तथ्य मेरी जानकारी में सत्य है और कोई तथ्य सत्य नहीं है तथा कुछ भी छिपाया नहीं गया है।
                                </td>
                            </tr>
                            <tr>
                                <td colspan="3">&nbsp;</td>
                            </tr>
                            <tr>
                                <td class="text-uppercase">
                                    दिनांक :<br />
                                </td>
                                <td class="text-uppercase">
                                    &nbsp;
                                </td>
                                <td class="text-uppercase" align="right">
                                    शपथकर्ता के हतस्ताक्षर<br />
                                </td>
                            </tr>
                            <tr>
                                <td colspan="3">&nbsp;</td>
                            </tr>
                            <tr>
                                <td colspan="3">मेरी उपस्थिति में शपथ-पत्र में उल्लिखित नियमों का अध्ययन कर (दिन) _________ माह _________वर्ष__________ को हस्ताक्षर कर आत्मिक स्वीकृति दी गई।</td>
                            </tr>
                            <tr>
                                <td colspan="3">&nbsp;</td>
                            </tr>
                            <tr>
                                <td class="text-uppercase">
                                    दिनांक :<br />
                                </td>
                                <td class="text-uppercase">
                                    &nbsp;
                                </td>
                                <td class="text-uppercase" align="right">
                                    शपथ आयुक्त<br />
                                </td>
                            </tr>
                        </table>
                    </td>
                </tr>
                <%--<tr>
                    <td><hr /></td>
                </tr>--%>
                <tr hidden="hidden">
                    <td>
                        <img src="images/officecopy.jpg" class="img-fluid"/></td>
                </tr>
            </table>

            
        </div>
    </div>
    
</asp:Content>
