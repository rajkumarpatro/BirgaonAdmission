<%@ Page Title="" Language="C#" MasterPageFile="~/PVTHome.master" AutoEventWireup="true" CodeFile="PVTadmissionform_print.aspx.cs" Inherits="PVTadmissionform_print" %>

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
                text-transform: none;
            }
            @media print{
    tr td:empty{
        padding:0 !important;
        height:0 !important;
    }
}
            @media print{

    .innertable td{
        font-size:13px !important;
    }

}
            @page {
            size: A4;
            margin: 4mm;
        }

        body {
            font-size: 15px;
            line-height: 1.2;
            color: #000;
        }

        table {
            border-collapse: collapse;
            width: 100%;
        }

        .innertable {
            width: 100%;
        }

            .innertable td,
            .innertable th {
                border: 1px solid #000;
                padding: 4px 6px;
                font-size: 15px;
                vertical-align: top;
            }

        h1 {
            font-size: 24px !important;
        }

        h2 {
            font-size: 20px !important;
        }

        h5 {
            font-size: 17px !important;
            margin: 2px 0 !important;
        }

        h6 {
            font-size: 15px !important;
            margin: 2px 0 !important;
        }

        p,
        span,
        td,
        li {
            font-size: 15px !important;
        }

        ol {
            margin: 0;
            padding-left: 18px;
        }

        hr {
            margin: 4px 0 !important;
        }

        img {
            max-width: 100%;
            height: auto;
        }

        @media print {

            html,
            body {
                width: 100%;
                margin: 0 !important;
                padding: 0 !important;
            }

            .btn,
            .has-ripple,
            button,
            input[type=button],
            input[type=submit] {
                display: none !important;
            }

            body {
                zoom: 92%;
                -webkit-print-color-adjust: exact;
                print-color-adjust: exact;
            }

            table,
            tr,
            td {
                page-break-inside: auto !important;
                font-size:14px;
            }

            .top-header-print {
                display: table !important;
                width: 100% !important;
                table-layout: fixed !important;
            }

                .top-header-print > div {
                    display: table-cell !important;
                    vertical-align: middle !important;
                }

            .left-btn {
                width: 25% !important;
            }

            .center-reg {
                width: 45% !important;
                text-align: center !important;
            }

            .right-course {
                width: 30% !important;
                text-align: right !important;
            }

            .top-header-print h2 {
                font-size: 20px !important;
                font-weight: 900 !important;
                margin: 0 !important;
                white-space: nowrap !important;
            }

            /* Reduce extra gaps */
            tr td {
                padding-top: 3px !important;
                padding-bottom: 3px !important;
            }

            /* Images compact */
            img {
                max-height: 120px !important;
            }
        }

         @media print {

            .top-header-print {
                display: table !important;
                width: 100% !important;
                table-layout: fixed !important;
            }

                .top-header-print > div {
                    display: table-cell !important;
                    vertical-align: middle !important;
                }

            .left-btn {
                width: 25% !important;
            }

            .center-reg {
                width: 45% !important;
                text-align: center !important;
            }

            .right-course {
                width: 30% !important;
                text-align: right !important;
            }

            .top-header-print h2 {
                margin: 0 !important;
                font-size: 20px !important;
                font-weight: 900 !important;
                white-space: nowrap !important;
            }
        }

        @media print {

            body {
                margin: 0 !important;
                padding: 0 !important;
            }

            p, span, td, div {
                margin-top: 0 !important;
                margin-bottom: 0 !important;
                font-size:14px;
            }

            img {
                display: block !important;
                margin: 0 !important;
                padding: 0 !important;
            }

            /* Father/Guardian/Husband Name ek hi line me */
            .name-row,
            .father-name {
                white-space: nowrap !important;
            }

            /* Table cell me extra gap remove */
            td {
                padding-top: 2px !important;
                padding-bottom: 2px !important;
                line-height: 1.1 !important;
                font-size: 14px;
            }
        }
        @media print {

            .header-logo > a {
                display: table-cell !important;
                width: 55px !important;
                vertical-align: middle !important;
            }

            .header-logo img {
                width: 50px !important;
                max-width: 50px !important;
                margin: 0 !important;
            }

            .logo-text {
                display: table-cell !important;
                vertical-align: middle !important;
                padding-left: 2px !important;
            }
        }
        @media print {

    .innertable img{
        width: auto !important;
        height: auto !important;
        max-width: 140px !important;
        max-height: 180px !important;
        object-fit: contain !important;
    }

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

        DataTable dt_details = SqlHelper.ExecuteDataTable(Connection.My_Connection(), CommandType.StoredProcedure, "ADMISSION_DETAILS_BY_PVT_REGISTRATION_ID", sp);

        string str_partsem = "Semester";

    %>

    <%
        foreach (DataRow drsem in dt_details.Rows)
        {
            int sem = Convert.ToInt32(drsem["PART"]);

            string semesterText = "";

            switch (sem)
            {
                case 1:
                    semesterText = "1st Semester";
                    break;
                case 2:
                    semesterText = "2nd Semester";
                    break;
                case 3:
                    semesterText = "3rd Semester";
                    break;
                default:
                    semesterText = sem + "th Semester";
                    break;
            }
       
%>

    <div class="row align-items-center top-header-print">

        <!-- Left Buttons -->
        <div class="col-sm-3">
            <asp:Button ID="btn_next" runat="server"
                class="btn btn-success btn-sm mt-2 has-ripple"
                Text="Print Your Application"
                OnClientClick="javascript:window.print();" />

            <a href="admissionindex.aspx"
                class="btn btn-dark btn-sm mt-2 has-ripple">HOME
            </a>
        </div>

        <!-- Center University Reg No -->
        <div class="col-sm-5 text-center">
            <h2 style="font-weight: 900; margin: 0;">Pt.R.S.U Application From NO. -
            <%= dt_details.Rows[0]["UNIVERSITY_APPLICATION_NO"].ToString() %>
            </h2>
        </div>

        <!-- Right Course -->
        <div class="col-sm-4 text-right">
            <h2 style="font-weight: 900; margin: 0;">
                <%= dt_details.Rows[0]["COURSE_SHORT_NAME"].ToString() %>
            -
             <%= semesterText %>
                <br />
                <span style="color: #000; font-weight: 700;">Total Fees :
                   <%= dt_details.Rows[0]["TOTAL_FEES"].ToString() %>
                </span>
            </h2>
        </div>

    </div>

    <div class="row">
        <div class="col-sm-12">
            <table>
                <tr valign="top">
                    <td style="font-size: 16px;">                        
                        
                    </td>
                </tr>
                <tr>
                    <td>&nbsp;</td>
                </tr>
                
                <tr>
                    <td>
                        <table class="innertable">
                            <tr valign="top">
                                <td align="center" style="font-size: 16px;">
                                    <b>College Reg. No.: <%= dt_details.Rows[0]["PERMANENT_REGISTRATION_NO"].ToString() %><asp:Label runat="server" ID="lbl_id" Visible="false"></asp:Label></b>
                                    <hr style="margin:5px 0; border:0; border-top:1px solid #000;" />
                                    <b>ABCD ID/APPAR ID: <%= dt_details.Rows[0]["ABC_ID"].ToString() %></b>

                                </td>
                                <td colspan="2" class="text-uppercase" align="center" style="font-size:16px; vertical-align:middle;">
                                    <b>Student Type : <span class="text-danger">Private</span></b>
                                    <hr style="margin:5px 0; border:0; border-top:1px solid #000;" />
                                    <b>Class: <%= dt_details.Rows[0]["COURSE_NAME"].ToString() %>- <%= semesterText %> </b> 
                                </td>
                                <td rowspan="9" align="center" style="width:160px; padding:5px;">
    <b>Photo</b><br />

    <div style="width:140px;height:180px;border:1px solid #000;overflow:hidden;">
        <img src="<%= dt_details.Rows[0]["PHOTOPATH"].ToString() %>"
             style="max-width:140px;max-height:180px;width:auto;height:auto;" />
    </div>
</td>
                            </tr>
                            <tr valign="top">
                                
                                <td colspan="3"><h6 class="text-primary">Personal Details</h6></td>
                            </tr>
                            <tr valign="top">  
                                <td>Name : <span style="font-weight: 700;"><%= dt_details.Rows[0]["STUDENT_NAME"].ToString() %></span></td>
                                <td style="width:40%; white-space:nowrap;">Father/Guardian/Husband Name : <span style="font-weight: 700;"><%= dt_details.Rows[0]["FATHERNAME"].ToString() %></span></td>
                                <td>Mother's Name : <span style="font-weight: 700;"><%= dt_details.Rows[0]["MOTHERNAME"].ToString() %></span></td>                               
                            </tr>
                            <tr valign="top">
                                <td>Guardian Name : <span style="font-weight: 700;text-transform:uppercase;"><%= dt_details.Rows[0]["GUARDIANNAME"].ToString() %></span></td>
                                <td>Father Occupation : <span style="font-weight: 700;text-transform:uppercase;"><%= dt_details.Rows[0]["OCCUPATION"].ToString() %></span></td>
                                <td>Mother Occupation : <span style="font-weight: 700;text-transform:uppercase;"><%= dt_details.Rows[0]["MOTHER_OCCUPATION"].ToString() %></span></td>                                                                                               
                                
                            </tr>
                             <tr valign="top">
                                <td>Gender : <span style="font-weight: 700;"><%= dt_details.Rows[0]["GENDER"].ToString() %></span></td>
                                <td>DOB : <span style="font-weight: 700;"><%= dt_details.Rows[0]["DOB"].ToString() %></span></td>
                                <td>Category : <span style="font-weight: 700;"><%= dt_details.Rows[0]["CATEGORY"].ToString() %></span></td>
                            </tr>
                            <tr valign="top">
                                <td>Marital Status : <span style="font-weight: 700;text-transform:uppercase;"><%= dt_details.Rows[0]["MARITAL_STATUS"].ToString() %></span></td>                                                                
                                <td>Minority : <span style="font-weight: 700;text-transform:uppercase;"><%= dt_details.Rows[0]["MINORITY"].ToString() %></span></td>                                                                
                                <td>Handicapped : <span style="font-weight: 700;text-transform:uppercase;"><%= dt_details.Rows[0]["PHYSICALLY"].ToString() %></span></td>                                
                            </tr>
                            <tr valign="top">    
                                <td>EWS ? : <span style="font-weight: 700;text-transform:uppercase;"><%= dt_details.Rows[0]["BPL"].ToString() %></span>
                                    <%
                                        if(dt_details.Rows[0]["BPL"].ToString()=="YES")
                                        {
                                    %>
                                        , EWS Card No.- <span style="font-weight: 700;text-transform:uppercase;"><%= dt_details.Rows[0]["BPL_NUMBER"].ToString() %></span>
                                    <%
                                        }
                                    %>
                                </td>
                                <td>Blood Group : <span style="font-weight: 700;text-transform:uppercase;"><%= dt_details.Rows[0]["BLOOD_GROUP"].ToString() %></span></td>
                                <td>Religion : <span style="font-weight: 700;text-transform:uppercase;"><%= dt_details.Rows[0]["RELIGION"].ToString() %></span></td>
                            </tr>                            
                           
                             <tr valign="top">
                                <td>Interested in NSS? : <span style="font-weight: 700;text-transform:uppercase;"><%= dt_details.Rows[0]["NSS"].ToString() %></span></td>
                                <td>Interested in Sports? : <span style="font-weight: 700;text-transform:uppercase;"><%= dt_details.Rows[0]["SPORTS"].ToString() %></span></td>
                                <td>Interested in Red Ribbon Club? : <span style="font-weight: 700;text-transform:uppercase;"><%= dt_details.Rows[0]["REDRIBBON"].ToString() %></span></td>                                                                
                            </tr>
                        </table>
                    </td>
                </tr>

                <tr>
                    <td>
                        <h6 class="text-primary">Contact Details</h6>
                    </td>
                </tr>
                <tr>
                    <td>
                        <table class="innertable">
                            <tr valign="top">
                                <td colspan="3">Address :<span style="font-weight: 700;text-transform:uppercase;"><%= dt_details.Rows[0]["ADDRESS"].ToString() %>, District :<%= dt_details.Rows[0]["DIST_NAME"].ToString() %>, Pincode :<%= dt_details.Rows[0]["PINCODE"].ToString() %></span> 
                                </td>
                                <td>Email Id: <span style="font-weight: 700;text-transform:uppercase;"><%= dt_details.Rows[0]["E_MAIL"].ToString() %></span></td>
                            </tr>
                            <tr valign="top">
                                <td>Nationality : <span style="font-weight: 700;text-transform:uppercase;"><%= dt_details.Rows[0]["NATIONALITY"].ToString() %></span></td>
                                <td>Mobile No.(Whatsapp No.) : <span style="font-weight: 700;text-transform:uppercase;"><%= dt_details.Rows[0]["MOBILENO"].ToString() %></span></td>
                                <td>Alternate No. : <span style="font-weight: 700;text-transform:uppercase;"><%= dt_details.Rows[0]["ALTERNATE_NO"].ToString() %></span></td>
                                <td>Aadhar No. : <span style="font-weight: 700;text-transform:uppercase;"><%= dt_details.Rows[0]["ADHARNUMBER"].ToString() %></span></td>
                                
                            </tr>
                            <tr valign="top" hidden="hidden">
                                <td colspan="4">Name of Local guardian with address, phone number :  <span style="font-weight: 700;text-transform:uppercase;"><%= dt_details.Rows[0]["LOCAL_ADDRESS"].ToString() %></span></td>
                            </tr>
                        </table>
                    </td>
                </tr>
                <tr hidden="hidden">
                    <td>
                        <h6 class="text-primary">Bank Details</h6>

                    </td>
                </tr>
                <tr hidden="hidden">
                    <td>
                        <table class="innertable">
                            <tr valign="top">
                                <td>Bank : <%= dt_details.Rows[0]["BANK_NAME"].ToString() %></td>
                                <td>Branch : <%= dt_details.Rows[0]["BANK_BRANCH"].ToString() %></td>
                                <td>BANK A/c No. : <%= dt_details.Rows[0]["BANK_ACCOUNT"].ToString() %></td>
                                <td>IFSC Code : <%= dt_details.Rows[0]["BANK_IFSC"].ToString() %></td>
                            </tr>
                        </table>
                    </td>
                </tr>
                <%
                    DataTable dtSubject = SqlHelper.ExecuteDataTable
                    (
                        Connection.My_Connection(),
                        CommandType.Text,
                        "SELECT * FROM TBL_PVT_REGISTRATIONSEMESTER_SUBJECT WHERE REGISTRATION_ID='" + dt_details.Rows[0]["REGISTRATION_ID"].ToString() + "' ORDER BY SEMESTER"
                    );
                %>
                <tr hidden="hidden">
                    <td>
                        <h6 class="text-primary">Semester Subject Details</h6>
                    </td>
                </tr>

                <% 
                    if (dt_details.Rows[0]["COLLEGE"].ToString() != "Other College")
                    {
                        %>
                <tr>
                    <td>
                        <table class="innertable">

                            <%
                                // =========================
                                // PART = 3
                                // =========================
                                if (dt_details.Rows[0]["PART"].ToString() == "3")
                                {
                                    foreach (DataRow dr in dtSubject.Rows)
                                    {
                                        // 1st Semester
                                        if (dr["SEMESTER"].ToString() == "1")
                                        {
                            %>

                            <tr>
                                <td colspan="2" style="background: #f2f2f2; text-align: center; font-weight: bold; text-transform: uppercase">
                                    <span style="font-weight: 700;">1st Semester Subjects</span>
                                </td>
                            </tr>

                            <tr>
                                <td>GE Subject :
                                    <span style="font-weight: 700; text-transform: uppercase;"><%= dr["GEC_SUBJECT_NAME"].ToString() %></span>
                                </td>

                                <td>VAC Subject :
                                    <span style="font-weight: 700; text-transform: uppercase;"><%= dr["VAC_SUBJECT_NAME"].ToString() %></span>
                                </td>
                            </tr>

                            <%
                                }

                                // 2nd Semester
                                if (dr["SEMESTER"].ToString() == "2")
                                {
                            %>

                            <tr>
                                <td colspan="2" style="background: #f2f2f2; text-align: center; font-weight: bold; text-transform: uppercase">
                                    <span style="font-weight: 700;">2nd Semester Subjects</span>
                                </td>
                            </tr>

                            <tr>
                                <td>GE Subject :
                                    <span style="font-weight: 700; text-transform: uppercase;"><%= dr["GEC_SUBJECT_NAME"].ToString() %></span>
                                </td>

                                <td>SEC Subject :
                                    <span style="font-weight: 700; text-transform: uppercase;"><%= dr["SEC_SUBJECT_NAME"].ToString() %></span>
                                </td>
                            </tr>

                            <%
                                        }
                                    }
                                }



                                // =========================
                                // PART = 5
                                // =========================
                                if (dt_details.Rows[0]["PART"].ToString() == "5")
                                {
                                    foreach (DataRow dr in dtSubject.Rows)
                                    {

                                        // 1st Semester
                                        if (dr["SEMESTER"].ToString() == "1")
                                        {
                            %>

                            <tr>
                                <td colspan="2" style="background: #f2f2f2; text-align: center; font-weight: bold; text-transform: uppercase">
                                    <span style="font-weight: 700;">1st Semester Subjects</span>
                                </td>
                            </tr>

                            <tr>
                                <td>GE Subject :
                                    <span style="font-weight: 700; text-transform: uppercase;"><%= dr["GEC_SUBJECT_NAME"].ToString() %></span>
                                </td>

                                <td>VAC Subject :
                                    <span style="font-weight: 700; text-transform: uppercase;"><%= dr["VAC_SUBJECT_NAME"].ToString() %></span>
                                </td>
                            </tr>

                            <%
                                }

                                // 2nd Semester
                                if (dr["SEMESTER"].ToString() == "2")
                                {
                            %>

                            <tr>
                                <td colspan="2" style="background: #f2f2f2; text-align: center; font-weight: bold; text-transform: uppercase">
                                    <span style="font-weight: 700;">2nd Semester Subjects</span>
                                </td>
                            </tr>

                            <tr>
                                <td>GE Subject :
                                     <span style="font-weight: 700; text-transform: uppercase;"><%= dr["GEC_SUBJECT_NAME"].ToString() %></span>
                                </td>

                                <td>SEC Subject :
                                    <span style="font-weight: 700; text-transform: uppercase;"><%= dr["SEC_SUBJECT_NAME"].ToString() %></span>
                                </td>
                            </tr>

                            <%
                                }

                                // 3rd Semester
                                if (dr["SEMESTER"].ToString() == "3")
                                {
                            %>

                            <tr>
                                <td colspan="2" style="background: #f2f2f2; text-align: center; font-weight: bold; text-transform: uppercase">
                                    <span style="font-weight: 700;"><b>3rd Semester Subjects</b></span>
                                </td>
                            </tr>

                            <tr>
                                <td>DSE Subject :
                                    <span style="font-weight: 700; text-transform: uppercase;"><%= dr["DSE_SUBJECT_NAME"].ToString() %></span>
                                </td>

                                <td>VAC Subject :
                                    <span style="font-weight: 700; text-transform: uppercase;"><%= dr["VAC_SUBJECT_NAME"].ToString() %></span>
                                </td>
                            </tr>

                            <%
                                }

                                // 4th Semester
                                if (dr["SEMESTER"].ToString() == "4")
                                {
                            %>

                            <tr>
                                <td colspan="2" style="background: #f2f2f2; text-align: center; font-weight: bold; text-transform: uppercase">
                                    <span style="font-weight: 700; text-transform: uppercase;"><b>4th Semester Subjects</b></span>
                                </td>
                            </tr>

                            <tr>
                                <td>DSE Subject :
                                    <span style="font-weight: 700; text-transform: uppercase;"><%= dr["DSE_SUBJECT_NAME"].ToString() %></span>
                                </td>

                                <td>SEC Subject :
                                    <span style="font-weight: 700; text-transform: uppercase;"><%= dr["SEC_SUBJECT_NAME"].ToString() %></span>
                                </td>
                            </tr>

                            <%
                                        }
                                    }
                                }
                            %>
                        </table>
                    </td>
                </tr>
                <%
                    }
                    else
                {
                         %>
                <tr>
                    <td>
                        <table class="innertable">

                            <% if (dt_details.Rows[0]["PART"].ToString() == "3")
                                { %>

                            <!-- 1st Semester -->
                            <tr>
                                <td colspan="2" style="background: #f2f2f2; text-align: center; font-weight: bold;">1st Semester Subjects</td>
                            </tr>
                            <tr>
                                <td>GE Subject :                   
                                    &nbsp;
                                </td>
                                <td>VAC Subject :                   
                                   &nbsp;
                                </td>
                            </tr>

                            <!-- 2nd Semester -->
                            <tr>
                                <td colspan="2" style="background: #f2f2f2; text-align: center; font-weight: bold;">2nd Semester Subjects</td>
                            </tr>
                            <tr>
                                <td>GE Subject :                   
                                    &nbsp;
                                </td>
                                <td>SEC Subject :                   
                                    &nbsp;
                                </td>
                            </tr>

                            <% } %>

                            <% if (dt_details.Rows[0]["PART"].ToString() == "5")
                                { %>

                            <!-- 1st Semester -->
                            <tr>
                                <td colspan="2" style="background: #f2f2f2; text-align: center; font-weight: bold;">1st Semester Subjects</td>
                            </tr>
                            <tr>
                                <td>GE Subject :                   
                                    &nbsp;
                                </td>
                                <td>VAC Subject :                   
                                    &nbsp;
                                </td>
                            </tr>

                            <!-- 2nd Semester -->
                            <tr>
                                <td colspan="2" style="background: #f2f2f2; text-align: center; font-weight: bold;">2nd Semester Subjects</td>
                            </tr>
                            <tr>
                                <td>GE Subject :                   
                                    &nbsp;
                                </td>
                                <td>SEC Subject :                   
                                    &nbsp;
                                </td>
                            </tr>

                            <!-- 3rd Semester -->
                            <tr>
                                <td colspan="2" style="background: #f2f2f2; text-align: center; font-weight: bold;">3rd Semester Subjects</td>
                            </tr>
                            <tr>
                                <td>DSE Subject :                   
                                    &nbsp;
                                </td>
                                <td>VAC Subject :                   
                                    &nbsp;
                                </td>
                            </tr>

                            <!-- 4th Semester -->
                            <tr>
                                <td colspan="2" style="background: #f2f2f2; text-align: center; font-weight: bold;">4th Semester Subjects</td>
                            </tr>
                            <tr>
                                <td>DSE Subject :                   
                                    &nbsp;
                                </td>
                                <td>SEC Subject :                   
                                    &nbsp;
                                </td>
                            </tr>

                            <% } %>
                        </table>
                    </td>
                </tr>
                <%   
                }
                    %>
              
                <tr>
                    <td>
                        <h6 class="text-primary">Past Academic Details</h6>
                    </td>
                </tr>
                <tr>
                    <td>
                        <table class="innertable">
                            <tr>
                                <td>Mode of Study in Last Class : <span style="font-weight: 700;"><%= dt_details.Rows[0]["STUDY_MEDIUM"].ToString() %></span>
                                </td>
                                <td>
                                    <%
                                        if (dt_details.Rows[0]["REGISTRATION_TYPE"].ToString() == "UG" && dt_details.Rows[0]["PART"].ToString() == "1")
                                        {
                                    %>
                                    12th Board: <span style="font-weight: 700;"><%= dt_details.Rows[0]["BOARD12TH"].ToString() %></span>
                                    <%
                                        }
                                        else
                                        {
                                            string college = "";
                                            if (dt_details.Rows[0]["STUDY_MEDIUM"].ToString() == "Regular") college = dt_details.Rows[0]["COLLEGE"].ToString()+", ";
                                            %>
                                                <span style="font-weight: 700;"><%= college %></span>                                    
                                                University: <span style="font-weight: 700;"><%= dt_details.Rows[0]["UNIVERSITY_NAME"].ToString() %></span>
                                            <%
                                        }
                                    %>
                                </td>
                                <td hidden="hidden">Gap Last Year? : <span style="font-weight: 700;"><%= dt_details.Rows[0]["GAP"].ToString() %></span>
                                </td>
                            </tr>
                        </table>
                    </td>
                </tr>
                <tr>
                    <td>
                        <table class="innertable">
                            <tr>
                                <%--<td class="text-uppercase">Course </td>--%>
                                <td class="text-uppercase">Exam </td>
                                <td class="text-uppercase">Passing Year</td>
                                <td class="text-uppercase">Board/University</td>
                                <td class="text-uppercase">School/College</td>
                                <td class="text-uppercase">Roll No.</td>
                                <td class="text-uppercase">Marks Obtained</td>
                                <td class="text-uppercase">Total Marks</td>
                                <td class="text-uppercase">Percentage</td>
                            </tr>
                            <tr>
                               <%-- <td class="text-uppercase"><%= dr["PRE_COURSE"] %></td>--%>
                                <td class="text-uppercase"><span style="font-weight: 700;"><%= dt_details.Rows[0]["PASSING_EXAM"] %></span></td>
                                <td class="text-uppercase"><span style="font-weight: 700;"><%= dt_details.Rows[0]["PASSING_YEAR"] %></span></td>
                                <td class="text-uppercase"><span style="font-weight: 700;"><%= dt_details.Rows[0]["BOARD_UNIVERSITY"] %></span></td>
                                <td class="text-uppercase"><span style="font-weight: 700;"><%= dt_details.Rows[0]["SCHOOL_COLLEGE"] %></span></td>
                                <td class="text-uppercase"><span style="font-weight: 700;"><%= dt_details.Rows[0]["ROLLNO"] %></span></td>
                                <td class="text-uppercase"><span style="font-weight: 700;"><%= dt_details.Rows[0]["MARKS"] %></span></td>
                                <td class="text-uppercase"><span style="font-weight: 700;"><%= dt_details.Rows[0]["TOTALMARKS"] %></span></td>
                                <td class="text-uppercase"><span style="font-weight: 700;"><%= dt_details.Rows[0]["PERCENTAGE"] %></span></td>
                            </tr>
                        </table>
                    </td>
                </tr>
                 <tr>
                    <td><hr /></td>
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
                            <%--<tr>
                                <td>&nbsp;</td>
                                <td>&nbsp;</td>
                                <td>&nbsp;</td>
                            </tr>--%>
                            <tr>
                                <td width="33%"><span style="font-weight: 700;">दिनांक:_____________________</span></td>
                                <td width="33%" align="center"><span style="font-weight: 700;">स्थान: _____________________</span></td>
                                <td width="34%" align="right"><span style="font-weight: 700;">हस्ताक्षर:_____________________</span></td>
                            </tr>
                        </table>
                    </td>
                </tr>
               <tr>
                    <td><hr /></td>
                </tr>
                <tr >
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
                           <%-- <tr>
                                <td colspan="3">&nbsp;</td>
                            </tr>--%>
                            <tr>
                                <td class="text-uppercase" width="33%">
                                    दिनांक :<br /><span style="font-weight: 700;"><%= dt_details.Rows[0]["REGISTRATION_DATE"].ToString() %></span>
                                </td>
                                <td class="text-uppercase" width="33%" align="center">
                                    पूरा नाम<br /><span style="font-weight: 700;"><%= dt_details.Rows[0]["STUDENT_NAME"].ToString() %></span>
                                </td>
                                <td class="text-uppercase" width="34%" align="right">
                                    <span style="font-weight: 700;">आवेदक का पूर्ण हस्ताक्षर</span><br />
                                </td>
                            </tr>
                        </table>
                    </td>
                </tr>
                <tr>
                    <td><hr /></td>
                </tr>

                <tr >
    <td>
        <h6 class="text-danger">
            संलग्न पत्रों की सूची(स्वप्रमाणित) एवं मूल प्रमाण पत्रों सहित सत्यापन के समय प्रस्तुत करना अनिवार्य होगा |
            <br />
            (All enclosures are to be self attested.)
        </h6>

        <div style="display:flex; gap:40px; justify-content:space-between;">

            <!-- Left Side -->
            <ol style="width:48%;">
                <li>पिछली परीक्षाओं की अंकसूची (Marksheet of last exams)</li>
                <li>दसवीं की अंकसूची (Marksheet of class 10th)</li>
                <li>जाति / वर्ग प्रमाण-पत्र (Caste / Category certificate)</li>
                <li>C.G. Govt. Class III & IV Employee Certificate</li>
                <li>स्थानांतरण प्रमाण-पत्र व चरित्र प्रमाण पत्र (T.C. & Character Certificate)</li>
                <li>शपथ पत्र (Affidavit) If necessary</li>
            </ol>

            <!-- Right Side -->
            <ol start="7" style="width:48%;">
                <li>प्रवजन प्रमाण-पत्र - अन्य विश्वविद्यालय से आने पर (Migration Certificate)</li>
                <li>यदि गैप हो तो गैप का प्रमाण पत्र</li>
                <li>निवास प्रमाण पत्र (Domicile)</li>
                <li>पासपोर्ट साइज़ फोटो (Passport Size Photo)</li>
                <li>अन्य (Other)</li>
            </ol>

        </div>
    </td>
</tr>
                
                <tr>
                    <td><hr /></td>
                </tr>
                <tr >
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
                                    दिनांक :<br /><span style="font-weight: 700;"><%= dt_details.Rows[0]["REGISTRATION_DATE"].ToString() %></span>
                                </td>
                                <td class="text-uppercase" width="33%" align="center">
                                    <span style="font-weight: 700;">स्थान :</span><br />
                                </td>
                                <td class="text-uppercase" width="34%" align="right">
                                    <span style="font-weight: 700;">पिता/ अभिभावक के पूर्ण हस्ताक्षर</span><br />
                                </td>
                            </tr>
                        </table>
                    </td>
                </tr>
                <tr>
                    <td><hr /></td>
                </tr>
                <tr style="page-break-before:always;">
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
                                    घोषणा की दिनांक - <br /><span style="font-weight: 700;"><%= dt_details.Rows[0]["REGISTRATION_DATE"].ToString() %></span>
                                </td>
                                <td class="text-uppercase">
                                    &nbsp
                                </td>
                                <td class="text-uppercase" align="right">
                                    <span style="font-weight: 700;">शपथकर्ता के हस्ताक्षर</span><br />नाम <span style="font-weight: 700;"><%= dt_details.Rows[0]["STUDENT_NAME"].ToString() %></span>
                                </td>
                            </tr>
                        </table>
                    </td>
                </tr>
                <tr>
                    <td><hr /></td>
                </tr>
                <tr>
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
                                <td class="text-uppercase">
                                    <span style="font-weight: 700;">दिनांक :</span><br />
                                </td>
                                <td class="text-uppercase">
                                    &nbsp;
                                </td>
                                <td class="text-uppercase" align="right">
                                    <span style="font-weight: 700;">शपथकर्ता के हस्ताक्षर</span><br />
                                </td>
                            </tr>
                           
                            <tr>
                                <td colspan="3">मेरी उपस्थिति में शपथ-पत्र में उल्लिखित नियमों का अध्ययन कर (दिन) _________ माह _________वर्ष__________ को हस्ताक्षर कर आत्मिक स्वीकृति दी गई।</td>
                            </tr>
                           
                            <tr>
                                <td class="text-uppercase">
                                     <span style="font-weight: 700;">दिनांक :</span><br />
                                </td>
                                <td class="text-uppercase">
                                    &nbsp;
                                </td>
                                <td class="text-uppercase" align="right">
                                    <span style="font-weight: 700;">शपथ आयुक्त</span><br />
                                </td>
                            </tr>
                        </table>
                    </td>
                </tr>
                <tr>
                    <td><hr /></td>
                </tr>
                <tr>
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
                                    घोषणा की दिनांक :<br /><span style="font-weight: 700;"><%= dt_details.Rows[0]["REGISTRATION_DATE"].ToString() %></span>
                                </td>
                                <td class="text-uppercase">
                                    &nbsp;
                                </td>
                                <td class="text-uppercase" align="right">
                                    <span style="font-weight: 700;">शपथकर्ता के हस्ताक्षर</span><br />
                                    नाम : <span style="font-weight: 700;"><%= dt_details.Rows[0]["FATHERNAME"].ToString() %></span><br />
                                    पता : <span style="font-weight: 700;"><%= dt_details.Rows[0]["ADDRESS"].ToString() %></span><br />
                                    फोन/मोबाईल नं. <span style="font-weight: 700;"><%= dt_details.Rows[0]["MOBILENO"].ToString() %></span><br />
                                </td>
                            </tr>
                           
                        </table>
                    </td>
                </tr>
                <tr>
                    <td><hr /></td>
                </tr>
                <tr>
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
                            <%--<tr>
                                <td colspan="3">&nbsp;</td>
                            </tr>--%>
                            <tr>
                                <td class="text-uppercase">
                                    <span style="font-weight: 700;">दिनांक :</span><br />
                                </td>
                                <td class="text-uppercase">
                                    &nbsp;
                                </td>
                                <td class="text-uppercase" align="right">
                                    <span style="font-weight: 700;">शपथकर्ता के हस्ताक्षर</span><br />
                                </td>
                            </tr>
                            <tr>
                                <td colspan="3">&nbsp;</td>
                            </tr>
                            <tr>
                                <td colspan="3">मेरी उपस्थिति में शपथ-पत्र में उल्लिखित नियमों का अध्ययन कर (दिन) _________ माह _________वर्ष__________ को हस्ताक्षर कर आत्मिक स्वीकृति दी गई।</td>
                            </tr>
                           <%-- <tr>
                                <td colspan="3">&nbsp;</td>
                            </tr>--%>
                            <tr>
                                <td class="text-uppercase">
                                    <span style="font-weight: 700;">दिनांक :</span><br />
                                </td>
                                <td class="text-uppercase">
                                    &nbsp;
                                </td>
                                <td class="text-uppercase" align="right">
                                    <span style="font-weight: 700;">शपथ आयुक्त</span><br />
                                </td>
                            </tr>
                        </table>
                    </td>
                </tr>
                <tr>
                    <td><hr /></td>
                </tr>
                <%--<tr>
                    <td>
                        <img src="images/officecopy.jpg" class="img-fluid"/></td>
                </tr>--%>
            </table>


            
        </div>
    </div>
    <%
         }
        %>
</asp:Content>
