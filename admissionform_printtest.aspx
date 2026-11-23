<%@ Page Language="C#" AutoEventWireup="true" CodeFile="admissionform_printtest.aspx.cs" Inherits="admissionform_printtest" %>
<%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit" TagPrefix="asp" %>
<%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit.HTMLEditor" TagPrefix="cc1" %>
<%@ Import Namespace="System.Data" %>
<%@ Import Namespace="System.Data.SqlClient" %>
<!DOCTYPE html>

<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    <title>Payment Reciept-Shaheed Nandkumar Patel Shaskiya Mahavidyalaya Birgaon, Raipur Chhattisgarh</title>
    <meta charset="utf-8"/>
    <meta name="viewport" content="width=device-width, initial-scale=1.0, user-scalable=0, minimal-ui"/>
    <meta http-equiv="X-UA-Compatible" content="IE=edge" />
    <meta name="description" content="Shaheed Nandkumar Patel Shaskiya Mahavidyalaya has been a beacon of excellence in education, fostering intellectual growth, innovation, and character development."/>
    <meta name="keywords" content="Shaheed Nandkumar Patel Shaskiya Mahavidyalaya Birgaon Raipur Chhattisgarh, शहीद नंदकुमार पटेल शासकीय महाविद्यालय बीरगांव रायपुर छत्तीसगढ़, snkp.ac.in, www.snkp.ac.in, 
    snkp, Shaheed Nandkumar Patel Govt College, Shaheed Nandkumar Patel Govt College in Raipur, Shaheed Nandkumar Patel Govt College Birgaon, Shaheed Nandkumar Patel Govt College in Birgaon, Shaheed Nandkumar Patel Govt College Birgaon in Raipur, Shaheed Nandkumar Patel, College Birgaon in Raipur, Govt College Birgaon in Raipur, Shaskiya Mahavidyalaya Birgaon, Shaskiya Mahavidyalaya, Shaskiya Mahavidyalaya Raipur, Shaskiya Mahavidyalaya Chhattisgarh, Govt College Raipur, Govt College Birgaon, University in Raipur, Chhattisgarh."/>
    <meta name="author" content="Shaheed Nandkumar Patel Shaskiya Mahavidyalaya Birgaon, Raipur Chhattisgarh" />
    <!-- Favicon icon -->
    <link rel="icon" href="assets/images/favicon.ico" type="image/x-icon"/>
    <style>
         .blinking {
            animation: blinkingText 0.8s infinite;
        }

        @keyframes blinkingText {
            0% {
                color: #f00;
            }

            25% {
                color: #f00;
            }

            49% {
                color: #f00;
            }

            50% {
                color: #f00;
            }

            99% {
                color: transparent;
            }

            75% {
                color: transparent;
            }

            100% {
                color: transparent;
            }
        }
        body {
            font-family: Arial, Helvetica, sans-serif;
            background: #f5f5f5;
            margin: 0;
            padding: 20px;
        }

        .receipt {
            padding: 12px; /* 20px se kam */
        }

        .header {
            display: flex;
            align-items: center;
            justify-content: center;
            gap: 5px; /* 15px ki jagah 5px */
            border-bottom: 2px solid #0d6efd;
            padding-bottom: 10px;
            margin-bottom: 15px;
        }
        .innertable tr td {
            padding-top: 3px !important;
            padding-bottom: 3px !important;
        }
        .logo {
            width: 100px;
            height: 100px;
            margin-right: -15px; /* optional */
            flex-shrink: 0;
        }

        .header-content {
            text-align: center;
            margin-left: 0;
        }

        .college-name {
            font-size: 26px;
            font-weight: bold;
            color: #0d6efd;
            text-transform: uppercase;
        }

        .address {
            font-size: 14px;
            color: #0a0909;
        }

        .copy-title {
            text-align: center;
            background: #0d6efd;
            color: white;
            padding: 8px;
            font-weight: bold;
            margin-top: 10px;
            margin-bottom: 15px;
            border-radius: 5px;
        }

        .copy-title {
            display: flex;
            justify-content: space-between;
            align-items: center;
        }

            .copy-title .left {
                text-align: left;
                width: 33.33%;
            }

            .copy-title .center {
                text-align: center;
                width: 33.33%;
            }

            .copy-title .right {
                text-align: right;
                width: 33.33%;
            }


        .row {
            display: flex;
            justify-content: space-between;
            margin-bottom: 10px;
        }

        .col {
            width: 48%;
        }

        .label {
            font-weight: bold;
        }

        .info-box {
            border: 1px solid #ddd;
            padding: 8px;
            border-radius: 5px;
            background: #fafafa;
            font-weight: 700;
        }

        table {
            width: 100%;
            border-collapse: collapse;
            margin-top: 15px;
        }

            table th {
                background: #0d6efd;
                color: white;
                padding: 10px;
                border: 1px solid #ccc;
            }

            table td {
               /* border: 1px solid #ccc;*/
                padding:0px;
                font-weight: 700;
                font-size: 14px;
            }

        .total-row {
            font-weight: bold;
            background: #f0f7ff;
        }

        .amount-words {
            margin-top: 15px;
            border: 1px dashed #999;
            padding: 10px;
            background: #fafafa;
            font-weight: 700;
        }

        .sign-section {
            display: flex;
            justify-content: space-between;
            align-items: flex-end;
            margin-top: 37px;
            width: 100%;
            font-weight: 700;
        }

        .sign {
            width: 32%;
            text-align: center;
            font-weight: 700;
        }

        .sign-line {
            border-top: 1px solid #000;
            padding-top: 5px;
            white-space: nowrap;
            font-size: 17px;
            margin-bottom: 10px;
            font-weight: 700;
        }

        .note {
            font-size: 11px !important; /* 15px se kam */
        }

        .separator {
            margin: 10px 0;
        }

        @media print {
            @page {
                size: A4 portrait;
                margin: 5mm;
            }

            html, body {
                width: 100%;
                margin: 0;
                padding: 0;
                background: #fff !important;
            }

            body {
                zoom: 72%;
                -webkit-print-color-adjust: economy !important;
                print-color-adjust: economy !important;
            }

            .receipt {
                width: auto !important;
                max-width: 100% !important;
                margin-bottom: 5px !important;
                page-break-inside: avoid;
                box-shadow: none !important;
                background: #fff !important;
                border: 1px solid #000 !important;
            }

            * {
                color: #000 !important;
                background-image: none !important;
                box-shadow: none !important;
                text-shadow: none !important;
            }

            .header, .copy-title, .info-box, .amount-words, .total-row, table th, table td {
                background: #fff !important;
                color: #000 !important;
            }

            .header {
                border-bottom: 1px solid #000 !important;
            }

            .copy-title {
                border: 1px solid #000 !important;
            }

            .info-box, .amount-words {
                border: 1px solid #000 !important;
            }

           /* table, table th, table td {
                border: 1px solid #000 !important;
            }*/

            .separator {
                border-top: 1px dashed #000 !important;
                margin: 5px 0;
            }

            .sign-section {
                margin-top: 15px;
            }

            .note {
                font-size: 10px;
                color: #000 !important;
            }

            #print_hidden {
                display: none !important;
            }
        }




        .receipt-title {
            font-size: 26px;
            font-weight: 700;
            color: #0d6efd;
            text-transform: uppercase;
        }

        .receipt-subtitle {
            font-size: 14px;
            color: #666;
        }

        .btn-print {
            background: linear-gradient(135deg, #198754, #157347);
            color: #fff;
            border: none;
            padding: 5px 30px;
            border-radius: 50px;
            font-size: 16px;
            font-weight: 600;
            cursor: pointer;
            transition: all .3s ease;
            box-shadow: 0 4px 12px rgba(25,135,84,.30);
        }

            .btn-print:hover {
                transform: translateY(-2px);
                box-shadow: 0 8px 20px rgba(25,135,84,.40);
            }

            .innertable{
    width:100%;
    border-collapse:collapse;
    margin-top:5px;
}

.innertable td,
.innertable th{
    border:1px solid #ccc;
    padding:6px 8px;
    vertical-align:top;
}

.innertable th{
    background:#0d6efd;
    color:#fff;
    font-weight:bold;
    text-align:left;
}
.table-responsive {
    width: 100%;
    overflow-x: auto;
    margin: 5px 0;
}

.table-responsive table {
    min-width: 100%;
}
    </style>
</head>
<body>   
    <form id="form1" runat="server">
         <%
        SqlParameter[] sp = null;
        UIHelper uiHelper = new UIHelper();
        sql_operations op = new sql_operations();
        SendMsg msg = new SendMsg();

        string rid = uiHelper.Decrypt(Request.QueryString["rid"]);

        sp = new SqlParameter[1];

        sp[0] = new SqlParameter("@REGISTRATION_ID", SqlDbType.Int);
        sp[0].Value = Convert.ToInt32(rid);

        DataTable dt_details = SqlHelper.ExecuteDataTable(Connection.My_Connection(), CommandType.StoredProcedure, "ADMISSION_DETAILS_BY_REGISTRATION_ID", sp);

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
        <div>
            <div id="print_hidden">
                <div class="row" style="display: flex; margin-bottom: 0px;">
                    <div class="col-md-4 text-center">
                        <button type="button" class="btn-print" onclick="window.print();">🖨 Print Your Application</button>
                        <asp:Label ID="lbl_msg" Visible="false" runat="server" ForeColor="Green"></asp:Label>
                    </div>
                    <div class="col-md-4 text-center">
                        <asp:Button ID="btnBack" runat="server" Text="🏠 Home" CssClass="btn-print" Style="background: linear-gradient(135deg, #621987, #252e2a);" OnClick="btn_back_Click" />                        
                    </div>

                </div>
            </div>
            <div class="print-wrapper">
                <!-- OFFICE COPY -->

                <div class="receipt">

                    <div class="header">
                        <img src="assets/images/favicon.png" class="logo" />

                        <div class="header-content">
                            <div class="college-name" style="font-size: 17px;">
                                Shaheed Nandkumar Patel Shaskiya Mahavidyalaya, Birgaon, Raipur C.G.<br />
                                <span style="color: #000;font-size: 15px;">Affiliated to Pt. Ravishankar Shukla University, Raipur (C.G.)</span>
                            </div>
                            <%
                                object str_year = "";
                                string str_yeartext = "";
                                str_year = sql_operations.EnabledYear();

                                if (str_year != null)
                                {
                                    str_yeartext = str_year + "-" + (Convert.ToInt32(str_year) + 1).ToString();
                                }
                                else
                                {
                                    Response.Redirect("admissionclosed.aspx");
                                }

                                string workmode = Connection.workMode();
                            %>
                            <div class="address" style="color: #a70808; font-weight: 700;">
                                APPLICATION FORM FOR ADMISSION SESSION <strong>– <%= str_yeartext %></strong><br />
                                <%
                                    if (workmode == "Test Mode")
                                    {
                                %>
                                <span class="blinking" style="font-size:19px;"><%= workmode %></span>
                                <%
                                    }
                                %>
                            </div>
                        </div>
                    </div>

                    <div class="copy-title">
                        <div class="left">PRSU Application Form No. -  <%= dt_details.Rows[0]["UNIVERSITY_APPLICATION_NO"].ToString() %></div>
                        <div class="center"> <%= dt_details.Rows[0]["COURSE_SHORT_NAME"].ToString() %> -  <%= semesterText %></div>
                        <div class="right">Total Fees :   <%= dt_details.Rows[0]["TOTAL_FEES"].ToString() %></div>
                    </div>

                   <div class="table-responive">
                    <table>
                        <tr>
                            <td>
                                <table class="innertable">
                                    <tr valign="top">
                                        <td align="center" style="font-size: 16px;">
                                            <b>College Reg. No.: <%= dt_details.Rows[0]["PERMANENT_REGISTRATION_NO"].ToString() %><asp:Label runat="server" ID="lbl_id" Visible="false"></asp:Label></b>
                                            <hr style="margin: 5px 0; border: 0; border-top: 1px solid #000;" />
                                            <b>ABCD ID/APPAR ID: <%= dt_details.Rows[0]["ABC_ID"].ToString() %></b>

                                        </td>
                                        <td colspan="2" class="text-uppercase" align="center" style="font-size: 16px; vertical-align: middle;">
                                            <b>Class: <%= dt_details.Rows[0]["COURSE_NAME"].ToString() %>- <%= semesterText %> </b>
                                        </td>
                                        <td rowspan="9" align="center" style="width: 160px; padding: 5px;">
                                            <b>Photo</b><br />

                                            <div style="width: 140px; height: 180px; border: 1px solid #000; overflow: hidden;">
                                                <img src="<%= dt_details.Rows[0]["PHOTOPATH"].ToString() %>"
                                                    style="max-width: 140px; max-height: 180px; width: auto; height: auto;" />
                                            </div>
                                        </td>
                                    </tr>
                                    <tr>
                                        <th colspan="3">Personal Details</th>
                                    </tr>
                                    <tr valign="top">
                                        <td>Name : <span style="font-weight: 700;"><%= dt_details.Rows[0]["STUDENT_NAME"].ToString() %></span></td>
                                        <td style="width: 40%; white-space: nowrap;">Father/Guardian/Husband Name : <span style="font-weight: 700;"><%= dt_details.Rows[0]["FATHERNAME"].ToString() %></span></td>
                                        <td>Mother's Name : <span style="font-weight: 700;"><%= dt_details.Rows[0]["MOTHERNAME"].ToString() %></span></td>
                                    </tr>
                                    <tr valign="top">
                                        <td>Guardian Name : <span style="font-weight: 700; text-transform: uppercase;"><%= dt_details.Rows[0]["GUARDIANNAME"].ToString() %></span></td>
                                        <td>Father Occupation : <span style="font-weight: 700; text-transform: uppercase;"><%= dt_details.Rows[0]["OCCUPATION"].ToString() %></span></td>
                                        <td>Mother Occupation : <span style="font-weight: 700; text-transform: uppercase;"><%= dt_details.Rows[0]["MOTHER_OCCUPATION"].ToString() %></span></td>

                                    </tr>
                                    <tr valign="top">
                                        <td>Gender : <span style="font-weight: 700;"><%= dt_details.Rows[0]["GENDER"].ToString() %></span></td>
                                        <td>DOB : <span style="font-weight: 700;"><%= dt_details.Rows[0]["DOB"].ToString() %></span></td>
                                        <td>Category : <span style="font-weight: 700;"><%= dt_details.Rows[0]["CATEGORY"].ToString() %></span></td>
                                    </tr>
                                    <tr valign="top">
                                        <td>Marital Status : <span style="font-weight: 700; text-transform: uppercase;"><%= dt_details.Rows[0]["MARITAL_STATUS"].ToString() %></span></td>
                                        <td>Minority : <span style="font-weight: 700; text-transform: uppercase;"><%= dt_details.Rows[0]["MINORITY"].ToString() %></span></td>
                                        <td>Handicapped : <span style="font-weight: 700; text-transform: uppercase;"><%= dt_details.Rows[0]["PHYSICALLY"].ToString() %></span></td>
                                    </tr>
                                    <tr valign="top">
                                        <td>EWS ? : <span style="font-weight: 700; text-transform: uppercase;"><%= dt_details.Rows[0]["BPL"].ToString() %></span>
                                            <%
                                                if (dt_details.Rows[0]["BPL"].ToString() == "YES")
                                                {
                                            %>
                                        , EWS Card No.- <span style="font-weight: 700; text-transform: uppercase;"><%= dt_details.Rows[0]["BPL_NUMBER"].ToString() %></span>
                                            <%
                                                }
                                            %>
                                        </td>
                                        <td>Blood Group : <span style="font-weight: 700; text-transform: uppercase;"><%= dt_details.Rows[0]["BLOOD_GROUP"].ToString() %></span></td>
                                        <td>Religion : <span style="font-weight: 700; text-transform: uppercase;"><%= dt_details.Rows[0]["RELIGION"].ToString() %></span></td>
                                    </tr>

                                    <tr valign="top">
                                        <td>Interested in NSS? : <span style="font-weight: 700; text-transform: uppercase;"><%= dt_details.Rows[0]["NSS"].ToString() %></span></td>
                                        <td>Interested in Sports? : <span style="font-weight: 700; text-transform: uppercase;"><%= dt_details.Rows[0]["SPORTS"].ToString() %></span></td>
                                        <td>Interested in Red Cross? : <span style="font-weight: 700; text-transform: uppercase;"><%= dt_details.Rows[0]["REDRIBBON"].ToString() %></span></td>
                                    </tr>
                                </table>
                            </td>
                        </tr>

                        <tr style="text-align: left;">
                            <th colspan="3">Contact Details</th>
                        </tr>
                        <tr>
                            <td>
                                <table class="innertable">
                                    <tr valign="top">
                                        <td colspan="3">Address :<span style="font-weight: 700; text-transform: uppercase;"><%= dt_details.Rows[0]["ADDRESS"].ToString() %>, District :<%= dt_details.Rows[0]["DIST_NAME"].ToString() %>, Pincode :<%= dt_details.Rows[0]["PINCODE"].ToString() %></span>
                                        </td>
                                        <td>Email Id: <span style="font-weight: 700; text-transform: uppercase;"><%= dt_details.Rows[0]["E_MAIL"].ToString() %></span></td>
                                    </tr>
                                    <tr valign="top">
                                        <td>Nationality : <span style="font-weight: 700; text-transform: uppercase;"><%= dt_details.Rows[0]["NATIONALITY"].ToString() %></span></td>
                                        <td>Mobile No.(Whatsapp No.) : <span style="font-weight: 700; text-transform: uppercase;"><%= dt_details.Rows[0]["MOBILENO"].ToString() %></span></td>
                                        <td>Alternate No. : <span style="font-weight: 700; text-transform: uppercase;"><%= dt_details.Rows[0]["ALTERNATE_NO"].ToString() %></span></td>
                                        <td>Aadhar No. : <span style="font-weight: 700; text-transform: uppercase;"><%= dt_details.Rows[0]["ADHARNUMBER"].ToString() %></span></td>

                                    </tr>
                                    <tr valign="top" hidden="hidden">
                                        <td colspan="4">Name of Local guardian with address, phone number :  <span style="font-weight: 700; text-transform: uppercase;"><%= dt_details.Rows[0]["LOCAL_ADDRESS"].ToString() %></span></td>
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
                                "SELECT * FROM TBL_REGISTRATIONSEMESTER_SUBJECT WHERE REGISTRATION_ID='" + dt_details.Rows[0]["REGISTRATION_ID"].ToString() + "' ORDER BY SEMESTER"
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
                        <tr hidden="hidden">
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

                        <tr style="text-align: left;">
                            <th colspan="3">Past Academic Details</th>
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
                                                    if (dt_details.Rows[0]["STUDY_MEDIUM"].ToString() == "Regular") college = dt_details.Rows[0]["COLLEGE"].ToString() + ", ";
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
                            <td>
                                <hr style="border: 0; border-top: 1px solid #000; margin: 5px 0px;" />
                            </td>
                        </tr>


                        <tr>
                            <td colspan="3" style="padding: 1px; line-height: 1.8;">

                                <%
                                    if (dt_details.Rows[0]["COURSE"].ToString() == "11" && dt_details.Rows[0]["PART"].ToString() == "1")
                                    {
                                %>
                                <b style="font-size:15px;">मैंने उपरोक्त लिंक पर क्लिक कर "काउंसलिंग फॉर्म" भर कर सबमिट कर दिया है, तथा मोबाइल पर इसका स्क्रीनशॉट भी ले लिया है। (केवल बी.ए. भाग-I में प्रवेश लेने वाले आवेदनकर्ताओं पर लागू)</b><br />                                
                                <%
                                    }
                                %>
                                <b>मै यह घोषणा करता/करती हूँ कि मेरे द्वारा उपरोक्त दी गई समस्त जानकारी सत्य है,
            महाविद्यालय विवरणिका के नियमों एवं व्यवस्थाओं का मैंने भली भांति अध्ययन कर लिया है।
            किसी भी प्रकार की जानकारी गलत पाए जाने पर मेरा आवेदन स्वतः निरस्त माना जायेगा।
                                </b>

                            </td>
                        </tr>
                        <tr>
                            <td style="padding: 2px 0;">
                                <table width="100%" style="margin: 0;">
                                    <tr>
                                        <td width="33%" style="padding: 2px 0;">
                                            <span style="font-weight: 700;">दिनांक:_____________________</span>
                                        </td>

                                        <td width="33%" align="center" style="padding: 2px 0;">
                                            <span style="font-weight: 700;">स्थान: _____________________</span>
                                        </td>

                                        <td width="34%" align="right" style="padding: 2px 0;">
                                            <span style="font-weight: 700;">हस्ताक्षर:_____________________</span>
                                        </td>
                                    </tr>
                                </table>
                            </td>
                        </tr>
                        <tr>
                            <td>
                                <hr style="border: 0; border-top: 1px solid #000; margin: 5px 0px;" />
                            </td>
                        </tr>
                        <tr>
                            <td style="padding-top: 0 !important; padding-bottom: 0 !important;">
                                <table width="100%" style="margin-top: 0;">

                                    <tr>
                                        <td colspan="3"
                                            style="background: #f2f2f2; border: 1px solid #ccc; text-align: center; padding: 8px; font-size: 15px; font-weight: bold;">आवेदक की प्रतिज्ञा
                                        </td>
                                    </tr>

                                    <tr>
                                        <td colspan="3"
                                            style="padding: 6px 10px; font-weight: bold; border-left: 1px solid #ccc; border-right: 1px solid #ccc;">प्रमाण पत्र
                                        </td>
                                    </tr>

                                    <tr>
                                        <td colspan="3"
                                            style="padding: 8px 10px; line-height: 1.6; text-align: justify; border-left: 1px solid #ccc; border-right: 1px solid #ccc;">मैं प्रमाणित करता/करती हैं कि यह आवेदन-पत्र मैंने स्वयं भरा है तथा इसमें दी गयी सारी जानकारीयां सत्य है...
                                        </td>
                                    </tr>

                                    <tr>
                                        <td colspan="3" style="border-bottom: 1px solid #ccc;"></td>
                                    </tr>

                                    <tr>
                                        <td width="33%" style="padding-top: 15px;">
                                            <strong>दिनांक :</strong><br />
                                            <%= dt_details.Rows[0]["REGISTRATION_DATE"].ToString() %>
                                        </td>

                                        <td width="33%" align="center" style="padding-top: 15px;">
                                            <strong>पूरा नाम</strong><br />
                                            <%= dt_details.Rows[0]["STUDENT_NAME"].ToString() %>
                                        </td>

                                        <td width="34%" align="right" style="padding-top: 15px;">
                                            <strong>आवेदक का पूर्ण हस्ताक्षर</strong>
                                        </td>
                                    </tr>

                                </table>
                            </td>
                        </tr>
                        <tr>
                            <td>
                                <hr style="border: 0; border-top: 1px solid #000; margin: 5px 0px;" />
                            </td>
                        </tr>

                        <tr>
                            <td style="padding-top: 0 !important; padding-bottom: 0 !important;">

                                <div style="border: 1px solid #ccc; background: #f5f5f5; padding: 8px; text-align: center; font-weight: bold; margin-bottom: 8px;color:#f00;">
                                    संलग्न पत्रों की सूची (स्वप्रमाणित) एवं मूल प्रमाण पत्रों सहित सत्यापन के समय प्रस्तुत करना अनिवार्य होगा
                                    <br />
                                    <span style="font-size: 12px;color:#f00;">(All enclosures are to be self attested.)
                                    </span>
                                </div>

                                <table width="100%" style="border-collapse: collapse;margin-top: 4px;">
                                    <tr>
                                        <td width="50%" valign="top" style="padding-right: 15px;">
                                            <ol style="margin: 0; padding-left: 20px; line-height: 1.6;">
                                                <li>पिछली परीक्षाओं की अंकसूची (Marksheet of last exams)</li>
                                                <li>दसवीं की अंकसूची (Marksheet of class 10th)</li>
                                                <li>जाति / वर्ग प्रमाण-पत्र (Caste / Category certificate)</li>
                                                <li>C.G. Govt. Class III & IV Employee Certificate</li>
                                                <li>स्थानांतरण प्रमाण-पत्र व चरित्र प्रमाण पत्र (T.C. & Character Certificate)</li>
                                                <li>शपथ पत्र (Affidavit) If necessary</li>
                                            </ol>
                                        </td>

                                        <td width="50%" valign="top">
                                            <ol start="7" style="margin: 0; padding-left: 20px; line-height: 1.6;">
                                                <li>प्रवजन प्रमाण-पत्र (Migration Certificate)</li>
                                                <li>यदि गैप हो तो गैप का प्रमाण पत्र</li>
                                                <li>निवास प्रमाण पत्र (Domicile)</li>
                                                <li>पासपोर्ट साइज़ फोटो (Passport Size Photo)</li>
                                                <li>अन्य (Other)</li>
                                            </ol>
                                        </td>
                                    </tr>
                                </table>

                            </td>
                        </tr>

                        <tr>
                            <td>
                                <hr style="border: 0; border-top: 1px solid #000; margin: 5px 0px;" />
                            </td>
                        </tr>
                        <tr>
                            <td style="padding-top: 0 !important; padding-bottom: 0 !important;">

                                <table width="100%" style="border-collapse: collapse;margin-top: 4px;">

                                    <!-- Heading -->
                                    <tr>
                                        <td colspan="3"
                                            style="background: #f2f2f2; border: 1px solid #ccc; text-align: center; padding: 8px; font-size: 15px; font-weight: bold;">पिता/अभिभावक का घोषणा पत्र
                                        </td>
                                    </tr>

                                    <!-- Declaration Text -->
                                    <tr>
                                        <td colspan="3"
                                            style="border-left: 1px solid #ccc; border-right: 1px solid #ccc; padding: 10px; text-align: justify; line-height: 1.7;">मैं यह घोषणा करता हूँ कि मेरे पुत्री/पाल्य द्वारा इस आवेदन में दी गई समस्त जानकारी सत्य हैं।
                    महाविद्यालय विवरणिका के नियम एवं व्यवस्थाओं का मैंने भलीभांति अध्ययन कर लिया हैं।
                    मैं महाविद्यालय में पाल्य के अध्ययनकाल में उसके आचरण, कार्यो, उपस्थिति तथा उत्तरोत्तर प्रगति
                    और व्यवहार के सम्बन्ध में विशेष ध्यान दूंगा/दूंगी एवं वर्ष में दो बार प्राचार्य से मुलाकात करूंगा।
                    इनके लिए मैं पूर्णत: उत्तरदायी रहते हुए महाविद्यालय को पूर्ण सहयोग देता/देती रहूंगा/रहूंगी तथा
                    नियमों का अनुशासित रहकर मेरे पाल्य द्वारा शासन द्वारा निर्धारित नियमों का पालन किया जावेगा,
                    अन्यथा उनके विरुद्ध अनुशासन की कार्यवाही की जा सकेगी।
                                        </td>
                                    </tr>

                                    <!-- Bottom Border -->
                                    <tr>
                                        <td colspan="3" style="border-bottom: 1px solid #ccc;"></td>
                                    </tr>

                                    <!-- Signature Section -->
                                    <tr>
                                        <td width="33%" style="padding-top: 15px;">
                                            <strong>दिनांक :</strong><br />
                                            <%= dt_details.Rows[0]["REGISTRATION_DATE"].ToString() %>
                                        </td>

                                        <td width="33%" align="center" style="padding-top: 15px;">
                                            <strong>स्थान :</strong><br />
                                            __________________
                                        </td>

                                        <td width="34%" align="right" style="padding-top: 15px;">
                                            <strong>पिता/अभिभावक के पूर्ण हस्ताक्षर</strong>
                                        </td>
                                    </tr>

                                </table>

                            </td>
                        </tr>
                        <tr>
                            <td>
                                <hr style="border: 0; border-top: 1px solid #000; margin: 5px 0px;" />
                            </td>
                        </tr>
                        <tr style="page-break-before: always;">
                            <td style="padding-top: 0 !important; padding-bottom: 0 !important;">

                                <table width="100%" style="border-collapse: collapse;margin-top: 4px;">

                                    <!-- Main Heading -->
                                    <tr>
                                        <td colspan="3"
                                            style="background: #f2f2f2; border: 1px solid #ccc; text-align: center; padding: 8px; font-size: 15px; font-weight: bold;">छात्र/छात्रा द्वारा एन्टी रैगिंग का घोषणा पत्र
                                        </td>
                                    </tr>

                                    <!-- Sub Heading -->
                                    <tr>
                                        <td colspan="3"
                                            style="border-left: 1px solid #ccc; border-right: 1px solid #ccc; padding: 8px; font-weight: bold; text-align: center;">प्रपत्र-1<br />
                                            छात्र/छात्रा का शपथ पत्र
                                        </td>
                                    </tr>

                                    <!-- Content -->
                                    <tr>
                                        <td colspan="3"
                                            style="border-left: 1px solid #ccc; border-right: 1px solid #ccc; padding: 12px; text-align: justify; line-height: 1.8;">मैं <b><%= dt_details.Rows[0]["STUDENT_NAME"].ToString() %></b>
                                            (छात्र का पूरा नाम, प्रवेश/पंजीयन/नामांकन सहित)
                    पुत्र/पुत्री/श्री/श्रीमती
                    <b><%= dt_details.Rows[0]["FATHERNAME"].ToString() %></b>
                                            छात्र (संस्था का नाम) Shaheed Nandkumar Patel Shaskiya Mahavidyalaya Birgaon,
                    Raipur Chhattisgarh में प्रवेश प्राप्त कर चुका/चुकी हूँ।

                    <br />

                                            मैंने यू.जी.सी. नियमावली 2009 को सावधानीपूर्वक पढ़ा एवं पूर्णतः समझा है।
                    मैंने विशेष रूप से कंडिका-3 का अध्ययन किया तथा रैगिंग के स्वरूप को समझा है।

                    <br />

                                            मैंने कंडिका 7 एवं 9.1 का भी अध्ययन किया है तथा यह जानता/जानती हूँ कि
                    यदि मैं रैगिंग को बढ़ावा देता/देती हूँ अथवा प्रत्यक्ष या अप्रत्यक्ष रूप से
                    सहयोग करता/करती हूँ तो मेरे विरुद्ध प्रशासनिक एवं विधिक कार्यवाही की जा सकती है।

                    <br />

                                            <b>मैं सत्यनिष्ठा से संकल्प लेता/लेती हूँ कि -</b>

                                          
                                            <br />

                                            (अ) मैं ऐसा कोई भी कार्य नहीं करूंगा/करूंगी जो कंडिका-3 के अंतर्गत रैगिंग की श्रेणी में आता हो।

                    <br />

                                            (ब) मैं ऐसे किसी भी कार्य में प्रतिभागी नहीं बनूंगा/ बनूंगी जो कंडिका -3 रैगिंग के अंतर्गत अपराध को बढ़ावा देता हो
या (लोकप्रिय) फैलाता हो।।

                    <br />
                                          
                                            मैं सत्यनिष्ठा से वचन देता / देती हैं कि यदि मैं रैगिंग में लिप्त पाया जाता / जाती हूँ तो मेरे विरुद्ध उक्त नियमों । की कंडिका 9.1 के अंतर्गत बिना किसी पूर्व न्यायिक कार्यवाही के अपराधिक कार्यवाही की जा सकती है।

                    <br />

                                            मैं घोषणा करता / करता/करती हूँ कि देश की किसी भी संस्था से ना तो निकाला गया और न ही प्रवेश के लिये वर्जित किया गया न ही रैगिंग जैसे अपराध को बढ़ावा देने सहायता करने या षड़यंत्र में अपराधी पाया गया / गई हूँ। मैं अच्छी तरह जानता हूँ कि यदि मेरी ये घोषणा असत्य पाई जाती है तो मेरा प्रवेश निरस्त किया जा सकता है।

                                        </td>
                                    </tr>

                                    <!-- Border -->
                                    <tr>
                                        <td colspan="3" style="border-bottom: 1px solid #ccc;"></td>
                                    </tr>

                                    <!-- Signature -->
                                    <tr>
                                        <td width="40%" style="padding-top: 15px;">
                                            <strong>घोषणा की दिनांक :</strong><br />
                                            <%= dt_details.Rows[0]["REGISTRATION_DATE"].ToString() %>
                                        </td>

                                        <td width="20%">&nbsp;</td>

                                        <td width="40%" align="right" style="padding-top: 15px;">
                                            <strong>शपथकर्ता के हस्ताक्षर</strong><br />
                                            नाम :
                                            <b><%= dt_details.Rows[0]["STUDENT_NAME"].ToString() %></b>
                                        </td>
                                    </tr>

                                </table>

                            </td>
                        </tr>
                        <tr>
                            <td>
                               <hr style="border: 0; border-top: 1px solid #000; margin: 5px 0px;" />
                            </td>
                        </tr>
                        <tr>
                            <td style="padding-top: 0 !important; padding-bottom: 0 !important;">

                                <table width="100%" style="border-collapse: collapse;margin-top: 4px;">

                                    <!-- Heading -->
                                    <tr>
                                        <td colspan="3"
                                            style="background: #f2f2f2; border: 1px solid #ccc; text-align: center; padding: 8px; font-size: 15px; font-weight: bold;">सत्यापन
                                        </td>
                                    </tr>

                                    <!-- Verification Text -->
                                    <tr>
                                        <td colspan="3"
                                            style="border-left: 1px solid #ccc; border-right: 1px solid #ccc; padding: 10px; text-align: justify; line-height: 1.7;">मैं सत्यापित करता / करती हूँ कि उक्त शपथ पत्र में उल्लिखित सभी तथ्य मेरी जानकारी के अनुसार सत्य हैं तथा कोई भी तथ्य असत्य नहीं है एवं कुछ भी छिपाया नहीं गया है।
                                        </td>
                                    </tr>

                                    <tr>
                                        <td width="40%" style="padding: 10px;">
                                            <strong>दिनांक :</strong>
                                        </td>

                                        <td width="20%">&nbsp;</td>

                                        <td width="40%" align="right" style="padding: 10px;">
                                            <strong>शपथकर्ता के हस्ताक्षर</strong>
                                        </td>
                                    </tr>

                                    <!-- Verification by Commissioner -->
                                    <tr>
                                        <td colspan="3"
                                            style="border-left: 1px solid #ccc; border-right: 1px solid #ccc; padding: 12px; text-align: justify; line-height: 1.7;">मेरी उपस्थिति में शपथ-पत्र में उल्लिखित नियमों का अध्ययन कर
                    (दिन) _________ माह _________ वर्ष _________ को
                    हस्ताक्षर कर आत्मिक स्वीकृति दी गई।
                                        </td>
                                    </tr>

                                    <!-- Bottom Border -->
                                    <tr>
                                        <td colspan="3" style="border-bottom: 1px solid #ccc;"></td>
                                    </tr>

                                    <!-- Commissioner Signature -->
                                    <tr>
                                        <td width="40%" style="padding-top: 15px;">
                                            <strong>दिनांक :</strong>
                                        </td>

                                        <td width="20%">&nbsp;</td>

                                        <td width="40%" align="right" style="padding-top: 15px;">
                                            <strong>शपथ आयुक्त</strong>
                                        </td>
                                    </tr>

                                </table>

                            </td>
                        </tr>
                        <tr>
                            <td>
                                <hr style="border: 0; border-top: 1px solid #000; margin: 5px 0px;" />
                            </td>
                        </tr>
                        <tr>
                            <td style="padding-top: 0 !important; padding-bottom: 0 !important;">

                                <table width="100%" style="border-collapse: collapse;margin-top: 4px;">

                                    <!-- Heading -->
                                    <tr>
                                        <td colspan="3"
                                            style="background: #f2f2f2; border: 1px solid #ccc; text-align: center; padding: 8px; font-size: 15px; font-weight: bold;">प्रपत्र-2<br />
                                            माता-पिता/अभिभावक का शपथ पत्र
                                        </td>
                                    </tr>

                                    <!-- Content -->
                                    <tr>
                                        <td colspan="3"
                                            style="border-left: 1px solid #ccc; border-right: 1px solid #ccc; padding: 12px; text-align: justify; line-height: 1.8;">

                                            <ol style="margin: 0; padding-left: 25px;">

                                                <li>मैं श्री/श्रीमती/कु.
                            <asp:Label ID="lbl_father2" runat="server" Font-Bold="true"></asp:Label>
                                                    (माता-पिता/अभिभावक का पूरा नाम)
                            <asp:Label ID="lbl_name4" runat="server" Font-Bold="true"></asp:Label>
                                                   (माता-पिता/अभिभावक का पूरा नाम) <asp:Label ID="Label1" runat="server" font-bold="true"></asp:Label> (छात्र का पूरा नाम, प्रवेश, पंजीयन/नामांकन संख्या सहित)
_____________ ________(संस्था का नाम- Shaheed Nandkumar Patel Shaskiya Mahavidyalaya Birgaon, Raipur Chhattisgarh  में प्रवेश हो चुका है, पुष्टि करता हूँ कि मुझे रैगिंग अपराध को समाप्त करने हेतु यू.जी.सी. की नियमावली 2009 प्राप्त हुई जिसे मैने सावधानीपूर्वक पढ़ा और पूर्णतः समझा।
                                                </li>

                                                <li>मैंने विशेष रूप से कंडिका-3 का अध्ययन किया तथा रैगिंग क्या है,
                            इससे पूर्णतः अवगत हूँ।
                                                </li>

                                                <li>मैंने कंडिका 7 एवं 9.1 का अध्ययन किया है और यह जानता/जानती हूँ कि
                            यदि मेरा पुत्र/पुत्री रैगिंग को बढ़ावा देने अथवा उसमें सहयोग करने का
                            दोषी पाया जाता है तो उसके विरुद्ध प्रशासनिक कार्यवाही की जा सकती है।
                                                </li>

                                                <li>मैं सत्यनिष्ठा से संकल्प लेता/लेती हूँ कि :
                            <br />
                                                   
                                                    (अ) मेरा पुत्र / पुत्री किसी भी प्रकार के रैगिंग अपराध से सम्मिलित नहीं होगा जो कि कंडिका-3 के अंतर्गत आता है।
                                                     <br />
                            (ब) मेरा पुत्र / पुत्री किसी भी ऐसे कार्य में प्रतिभागी नहीं बनेगा तो कंडिका-3 के अंतर्गत रैगिंग अपराध की श्रेणी में आता हो।
                                                </li>

                                                <li>मैं सत्यनिष्ठा से वचन देता हूँ कि यदि मेरा पुत्र / पुत्री रैगिंग अपराध में लिप्त पाया जाता है तो उसके विरुद्ध उक्त नियमों की कंडिका 9.1 के अंतर्गत बिना किसी पूर्व न्यायिक कार्यवाही के सजा हो सकती है।
                                                </li>

                                                <li>मैं घोषणा करता हूँ कि मेरा पुत्र / पुत्री रैगिंग के अपराध के कारण देश की किसी भी संस्था से न तो निष्कासित किया गया न ही प्रवेश से वंचित किया गया।
                                                </li>

                                            </ol>

                                        </td>
                                    </tr>

                                    <!-- Bottom Border -->
                                    <tr>
                                        <td colspan="3" style="border-bottom: 1px solid #ccc;"></td>
                                    </tr>

                                    <!-- Signature Section -->
                                    <tr>
                                        <td width="35%" style="padding-top: 15px;" valign="top">
                                            <strong>घोषणा की दिनांक :</strong><br />
                                            <%= dt_details.Rows[0]["REGISTRATION_DATE"].ToString() %>
                                        </td>

                                        <td width="15%">&nbsp;</td>

                                        <td width="50%" align="right" style="padding-top: 15px;" valign="top">
                                            <strong>शपथकर्ता के हस्ताक्षर</strong><br />
                                            <br />

                                            <strong>नाम :</strong>
                                            <%= dt_details.Rows[0]["FATHERNAME"].ToString() %><br />

                                            <strong>पता :</strong>
                                            <%= dt_details.Rows[0]["ADDRESS"].ToString() %><br />

                                            <strong>फोन/मोबाइल नं. :</strong>
                                            <%= dt_details.Rows[0]["MOBILENO"].ToString() %>
                                        </td>
                                    </tr>

                                </table>

                            </td>
                        </tr>
                        <tr>
                            <td>
                                <hr style="border: 0; border-top: 1px solid #000; margin: 5px 0px;" />
                            </td>
                        </tr>
                        <tr>
                            <td style="padding-top: 0 !important; padding-bottom: 0 !important;">

                                <table width="100%" style="border-collapse: collapse;margin-top: 4px;">

                                    <!-- Heading -->
                                    <tr>
                                        <td colspan="3"
                                            style="background: #f2f2f2; border: 1px solid #ccc; text-align: center; padding: 8px; font-size: 15px; font-weight: bold;">सत्यापन
                                        </td>
                                    </tr>

                                    <!-- Verification Text -->
                                    <tr>
                                        <td colspan="3"
                                            style="border-left: 1px solid #ccc; border-right: 1px solid #ccc; padding: 12px; text-align: justify; line-height: 1.8;">मैं सत्यापित करता / करती हूँ कि उक्त शपथ पत्र में उल्लिखित सभी तथ्य
                    मेरी जानकारी के अनुसार सत्य हैं तथा कोई तथ्य असत्य नहीं है एवं
                    कुछ भी छिपाया नहीं गया है।
                                        </td>
                                    </tr>

                                    <!-- First Signature Row -->
                                   
                                    <tr>
                                        <td width="35%" style="padding: 10px 0;">
                                            <strong>दिनांक :</strong>
                                        </td>

                                        <td width="30%">&nbsp;</td>

                                        <td width="35%" align="right" style="padding: 10px 0;">
                                            <strong>शपथकर्ता के हस्ताक्षर</strong>
                                        </td>
                                    </tr>

                                    <!-- Commissioner Verification -->
                                    <tr>
                                        <td colspan="3"
                                            style="border-left: 1px solid #ccc; border-right: 1px solid #ccc; padding: 12px; text-align: justify; line-height: 1.8;">मेरी उपस्थिति में शपथ-पत्र में उल्लिखित नियमों का अध्ययन कर
                    (दिन) _________ माह _________ वर्ष _________ को हस्ताक्षर कर
                    आत्मिक स्वीकृति दी गई।
                                        </td>
                                    </tr>

                                    <!-- Bottom Border -->
                                    <tr>
                                        <td colspan="3" style="border-bottom: 1px solid #ccc;"></td>
                                    </tr>

                                    <!-- Commissioner Signature -->
                                    <tr>
                                        <td width="35%" style="padding-top: 15px;">
                                            <strong>दिनांक :</strong>
                                        </td>

                                        <td width="30%">&nbsp;</td>

                                        <td width="35%" align="right" style="padding-top: 15px;">
                                            <strong>शपथ आयुक्त</strong>
                                        </td>
                                    </tr>

                                </table>

                            </td>
                        </tr>
                        <tr>
                            <td>
                                <hr style="border: 0; border-top: 1px solid #000; margin: 5px 0px;" />
                            </td>
                        </tr>
                        <%--<tr>
                    <td>
                        <img src="images/officecopy.jpg" class="img-fluid"/></td>
                </tr>--%>
                    </table>
                       </div>
                </div>

                <div class="separator"></div>

                
            </div>
        </div>
         <%
         }
        %>
    </form>
</body>
</html>
