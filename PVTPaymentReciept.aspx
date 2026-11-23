<%@ Page Language="C#" AutoEventWireup="true" CodeFile="PVTPaymentReciept.aspx.cs" Inherits="PVTPaymentReciept" %>

<!DOCTYPE html>

<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    <title>Payment Reciept-Shaheed Nandkumar Patel Shaskiya Mahavidyalaya Birgaon, Raipur Chhattisgarh</title>
    <meta charset="utf-8" />
    <meta name="viewport" content="width=device-width, initial-scale=1.0, user-scalable=0, minimal-ui" />
    <meta http-equiv="X-UA-Compatible" content="IE=edge" />
    <meta name="description" content="Shaheed Nandkumar Patel Shaskiya Mahavidyalaya has been a beacon of excellence in education, fostering intellectual growth, innovation, and character development." />
    <meta name="keywords" content="Shaheed Nandkumar Patel Shaskiya Mahavidyalaya Birgaon Raipur Chhattisgarh, शहीद नंदकुमार पटेल शासकीय महाविद्यालय बीरगांव रायपुर छत्तीसगढ़, snkp.ac.in, www.snkp.ac.in, 
    snkp, Shaheed Nandkumar Patel Govt College, Shaheed Nandkumar Patel Govt College in Raipur, Shaheed Nandkumar Patel Govt College Birgaon, Shaheed Nandkumar Patel Govt College in Birgaon, Shaheed Nandkumar Patel Govt College Birgaon in Raipur, Shaheed Nandkumar Patel, College Birgaon in Raipur, Govt College Birgaon in Raipur, Shaskiya Mahavidyalaya Birgaon, Shaskiya Mahavidyalaya, Shaskiya Mahavidyalaya Raipur, Shaskiya Mahavidyalaya Chhattisgarh, Govt College Raipur, Govt College Birgaon, University in Raipur, Chhattisgarh." />
    <meta name="author" content="Shaheed Nandkumar Patel Shaskiya Mahavidyalaya Birgaon, Raipur Chhattisgarh" />
    <!-- Favicon icon -->
    <link rel="icon" href="assets/images/favicon.ico" type="image/x-icon" />
    <style>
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
                border: 1px solid #ccc;
                padding: 8px;
                font-weight: 700;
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

        .student-words {
            margin-top: 15px;
            border: 1px dashed #999;
            padding: 10px;
            background: #fafafa;
            font-weight: 700;
        }
            .student-words span {
                color:red;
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

            table, table th, table td {
                border: 1px solid #000 !important;
            }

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
    </style>
</head>
<body>
    <form id="form1" runat="server">
        <div>
            <div id="print_hidden">
                <div class="row" style="display: flex; justify-content: center; align-items: center; margin-bottom: 0px;">
                    <div class="col-md-12">
                        <strong class="receipt-subtitle">Your fee payment has been successfully processed.</strong>
                    </div>
                </div>
                <div class="row" style="display: flex; justify-content: center; align-items: center;">
                    <div class="col-md-12 receipt-title">
                        <strong><i class="fa fa-file-text-o"></i>📄 Payment Receipt</strong>
                    </div>
                </div>
                <div class="row" style="display: flex; margin-bottom: 0px;">
                    <div class="col-md-4 text-center">
                        <button type="button" class="btn-print" onclick="window.print();">🖨 Print Receipt</button>
                        <asp:Label ID="lbl_msg" Visible="false" runat="server" ForeColor="Green"></asp:Label>
                    </div>
                    <div class="col-md-4 text-center">
                        <asp:Button ID="btnBack" runat="server" Text="⬅️ Back" CssClass="btn-print" Style="background: linear-gradient(135deg, #621987, #252e2a);" OnClick="btn_back_Click" />
                    </div>

                </div>
            </div>
            <div class="print-wrapper">

                <!-- STUDENT COPY -->

                <div class="receipt">

                    <div class="header">
                        <img src="assets/images/favicon.png" class="logo" />

                        <div class="header-content">
                            <div class="college-name" style="font-size: 17px;">
                                Shaheed Nandkumar Patel Shaskiya Mahavidyalaya, Birgaon, Raipur C.G.<br />
                                <span style="color: #000;">शहीद नंदकुमार पटेल शासकीय महाविद्यालय, बीरगांव, रायपुर (छ.ग.)
                                </span>
                            </div>

                            <div class="address" style="color: #a70808; font-weight: 700;">
                                Affiliated to Pt. Ravishankar Shukla University, Raipur (C.G.)<br />
                                <strong>सत्र - 2026-27</strong>
                            </div>
                        </div>
                    </div>

                    <div class="copy-title">
                        कार्यालय प्रति
                    </div>

                    <div class="row">
                        <div class="col info-box">
                            <span class="label">रसीद क्रमांक :</span> <%= receiptNumber %>
                        </div>

                        <div class="col info-box">
                            <span class="label">दिनांक :</span> <%= formattedDate %>
                        </div>
                    </div>

                    <div class="row">
                        <div class="col info-box">
                            <span class="label">कक्षा :</span> <%= studentClass +" Part-"+ studentPart %>
                        </div>

                        <div class="col info-box">
                            <span class="label">ट्रांजेक्शन आई.डी.:</span> <%= merchant_order_id %>
                        </div>
                    </div>

                    <div class="row">
                        <div class="col info-box">
                            <span class="label">छात्र/छात्रा का नाम :</span> <%= studentName %>
                        </div>

                        <div class="col info-box">
                            <span class="label">पिता का नाम श्री :</span> <%= fathersName %>
                        </div>
                    </div>
                    <div class="row">
                        <div class="col-md-12">
                            <span class="label">फीस से प्राप्त राशि का विवरण :-</span>
                        </div>
                    </div>
                    <table>
                        <tr>
                            <th>क्रं.</th>
                            <th>विवरण /मद का नाम</th>
                            <th>रूपये (रू.)</th>
                        </tr>

                        <tr>
                            <td>1</td>
                            <td>Janbhagidari Fee</td>
                            <td><%= JBS %></td>
                        </tr>

                        <tr>
                            <td>2</td>
                            <td>PD TOTAL Fee</td>
                            <td>
                                <asp:Label ID="lbl_PDTotalfees" Font-Bold="true" runat="server"></asp:Label></td>
                        </tr>

                        <tr>
                            <td>3</td>
                            <td>PD TOTAL Fee</td>
                            <td>
                                <asp:Label ID="lbl_total" Font-Bold="true" runat="server"></asp:Label></td>
                        </tr>


                        <tr class="total-row">
                            <td colspan="2">
                                <asp:Label ID="lbl_feespaidornot1" Font-Bold="true" runat="server" ForeColor="Green"></asp:Label>
                                कुलः-</td>
                            <td>: <%= feesTobePaid %>
                            </td>
                        </tr>
                    </table>
                    <div class="student-words">
                        <b>Student Type :-</b>
                        <span class="text-danger">Private </span>
                    </div>

                    <div class="amount-words">
                        <b>सत्र 2026-2027 के लिये कुल राशि (शब्दों में) :-</b>
                        <%= AmountInWords %>
                    </div>

                    <div class="sign-section">

                        <div class="sign">
                            <div class="sign-line">
                                छात्र/छात्रा के हस्ताक्षर
                            </div>
                        </div>

                        <div class="sign">
                            <div class="">
                                &nbsp;
                            </div>
                        </div>

                        <div class="sign">
                            <div class="sign-line">
                                प्राप्तकर्ता लिपिक/केशियार
                            </div>
                        </div>

                    </div>

                    <div class="note">
                        <strong style="color: #000; font-size: 15px;">टिप्पणीः-
                            <asp:Label ID="lbl_note1" Font-Size="16px" Font-Bold="true" runat="server" ForeColor="Green"></asp:Label>
                        </strong>
                    </div>

                </div>
                <div class="separator"></div>

                <!-- OFFICE COPY -->
                <div class="receipt">

                    <div class="header">
                        <img src="assets/images/favicon.png" class="logo" />

                        <div class="header-content">
                            <div class="college-name" style="font-size: 17px;">
                                Shaheed Nandkumar Patel Shaskiya Mahavidyalaya, Birgaon, Raipur C.G.<br />
                                <span style="color: #000;">शहीद नंदकुमार पटेल शासकीय महाविद्यालय, बीरगांव, रायपुर (छ.ग.)
                                </span>
                            </div>

                            <div class="address" style="color: #a70808; font-weight: 700;">
                                Affiliated to Pt. Ravishankar Shukla University, Raipur (C.G.)<br />
                                <strong>सत्र - 2026-27</strong>
                            </div>
                        </div>
                    </div>

                    <div class="copy-title">
                        स्टूडेंट प्रति
                    </div>

                    <div class="row">
                        <div class="col info-box">
                            <span class="label">रसीद क्रमांक :</span> <%= receiptNumber  %>
                        </div>

                        <div class="col info-box">
                            <span class="label">दिनांक :</span> <%= formattedDate %>
                        </div>
                    </div>

                    <div class="row">
                        <div class="col info-box">
                            <span class="label">कक्षा :</span> <%= studentClass +" Part-"+ studentPart %>
                        </div>

                        <div class="col info-box">
                            <span class="label">ट्रांजेक्शन आई.डी.:</span> <%= merchant_order_id %>
                        </div>
                    </div>

                    <div class="row">
                        <div class="col info-box">
                            <span class="label">छात्र/छात्रा का नाम :</span> <%= studentName %>
                        </div>

                        <div class="col info-box">
                            <span class="label">पिता का नाम श्री :</span> <%= fathersName %>
                        </div>
                    </div>
                    <div class="row">
                        <div class="col-md-12">
                            <span class="label">फीस से प्राप्त राशि का विवरण :-</span>
                        </div>
                    </div>
                    <table>
                        <tr>
                            <th>क्रं.</th>
                            <th>विवरण /मद का नाम</th>
                            <th>रूपये (रू.)</th>
                        </tr>

                        <tr>
                            <td>1</td>
                            <td>Janbhagidari Fee</td>
                            <td><%= JBS %></td>
                        </tr>

                        <tr>
                            <td>2</td>
                            <td>PD TOTAL Fee</td>
                            <td>
                                <asp:Label ID="lbl_PDTotalfees1" Font-Bold="true" runat="server" ForeColor="Green"></asp:Label></td>
                        </tr>

                        <tr>
                            <td>3</td>
                            <td>PD TOTAL Fee</td>
                            <td>
                                <asp:Label ID="lbl_total1" Font-Bold="true" runat="server"></asp:Label></td>
                        </tr>

                        <tr class="total-row">
                            <td colspan="2">
                                <asp:Label ID="lbl_feespaidornot" Font-Bold="true" runat="server" ForeColor="Green"></asp:Label>
                                कुलः-</td>
                            <td>: <%= feesTobePaid %>
                            </td>
                        </tr>
                    </table>
                    <div class="student-words">
                        <b>Student Type :-</b>
                        <span class="text-danger">Private </span>
                    </div>

                    <div class="amount-words">
                        <b>सत्र 2026-2027 के लिये कुल राशि (शब्दों में) :-</b>
                        <%= AmountInWords %>
                    </div>

                    <div class="sign-section">

                        <div class="sign">
                            <div class="sign-line">
                                छात्र/छात्रा के हस्ताक्षर
                            </div>
                        </div>

                        <div class="sign">
                            <div class="">
                                &nbsp;
                            </div>
                        </div>

                        <div class="sign">
                            <div class="sign-line">
                                प्राप्तकर्ता लिपिक/केशियार
                            </div>
                        </div>

                    </div>

                    <div class="note">
                        <strong style="color: #000; font-size: 15px;">टिप्पणीः-
                            <asp:Label ID="lbl_note" Font-Size="16px" Font-Bold="true" runat="server" ForeColor="Green"></asp:Label></strong>
                    </div>

                </div>

            </div>
        </div>
    </form>
</body>
</html>
