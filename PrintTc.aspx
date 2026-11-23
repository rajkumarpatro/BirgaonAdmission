<%@ Page Language="C#" AutoEventWireup="true" CodeFile="PrintTc.aspx.cs" Inherits="PrintTc" %>

<!DOCTYPE html>
<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    <meta charset="UTF-8" />
    <meta name="viewport" content="width=device-width, initial-scale=1.0" />
    <title>Transfer Certificate - Shaheed Nand Kumar Patel Govt. College</title>
    <!-- Favicon icon -->
    <link rel="icon" href="assets/images/favicon.ico" type="image/x-icon" />
    <script src="https://code.jquery.com/jquery-3.6.0.min.js"></script>

    <style>
        @import url('https://fonts.googleapis.com/css2?family=Tiro+Devanagari+Hindi&display=swap');

        @page {
            size: A4 landscape !important; /* ब्राउज़र को लैंडस्केप पेपर चुनने पर मजबूर करता है */
            margin: 5mm !important;
        }

        body {
            font-family: 'Tiro Devanagari Hindi', 'Mangal', 'Devanagari', serif;
            background-color: #f5f5f5;
            display: flex;
            flex-direction: column;
            align-items: center;
            padding: 10px;
            margin: 0;
            -webkit-print-color-adjust: exact;
            print-color-adjust: exact;
        }

        .a4-page-wrapper {
            display: flex;
            flex-direction: column;
            gap: 15px;
        }

        .page {
            width: 280mm;
            min-height: 165mm;
            background-color: #fff;
            padding: 5mm 15mm;
            position: relative;
            box-shadow: 0 0 10px rgba(0,0,0,0.15);
            border: 2px solid #000;
            box-sizing: border-box;
            line-height: 1.4;
            color: #000;
            font-size: 14px;
        }

        /* College Header Section */
        .header-section {
            text-align: center;
            margin-bottom: 4px;
            border-bottom: 1.5px solid #000;
            padding-bottom: 3px;
            position: relative;
        }

        .header-logo {
            width: 55px;
            height: auto;
            display: block;
            margin: 0 auto 5px auto;
        }

        .college-name-en {
            font-size: 15px;
            font-weight: bold;
            margin: 0;
            line-height: 1.2;
            text-transform: uppercase;
        }

        .college-name-hi {
            font-size: 17px;
            font-weight: bold;
            margin: 2px 0;
            line-height: 1.2;
        }

        .college-sub {
            font-size: 11px;
            margin: 0;
            line-height: 1.2;
        }

        .top-code {
            position: absolute;
            right: 0;
            top: 0;
            font-size: 12px;
            font-weight: bold;
        }

        h2.cert-title {
            text-align: center;
            font-size: 18px;
            font-weight: bold;
            margin: 6px 0 2px 0;
            text-decoration: underline;
        }

        .subtitle {
            text-align: center;
            font-size: 12px;
            margin-bottom: 10px;
        }

        /* Form Line & Flex Rows */
        .form-line, .flex-row {
            display: flex;
            align-items: baseline;
            margin-bottom: 8px;
            font-size: 14px;
            flex-wrap: wrap;
        }

        .line-fill, .dots {
            flex-grow: 1;
            border-bottom: 1px dotted #000;
            margin: 0 5px;
            min-width: 40px;
            text-align: center;
            font-weight: bold;
        }

        .vertical-text {
            position: absolute;
            left: 3px;
            bottom: 151px;
            writing-mode: vertical-rl;
            transform: rotate(180deg);
            font-size: 9px;
        }

        /* Footer & Signature Block */
        .footer-container {
            margin-top: 9px;
            display: flex;
            justify-content: flex-end;
        }

        .footer-sign {
            font-weight: bold;
            font-size: 13px;
            line-height: 1.4;
            
        }

        /* Dynamic Editable Field Styling */
        .blank-editable {
            display: inline-block;
            border-bottom: 1px dotted #000;
            font-weight: bold;
            text-align: center;
            background-color: #fff8e1;
            outline: none;
            padding: 0 4px;
            line-height: 1.2;
            cursor: text;
        }

            .blank-editable:focus {
                background-color: #fff;
                border-bottom: 1.5px solid #1f3c88;
            }

            .blank-editable.locked {
                background-color: transparent !important;
                cursor: default !important;
                border-bottom: 1px dotted #000 !important;
            }

            .blank-editable:empty:before {
                content: attr(data-placeholder);
                color: #888;
                font-weight: normal;
            }

        /* Action Buttons */
        .btn-custom {
            padding: 8px 16px;
            font-size: 14px;
            font-weight: bold;
            border: none;
            border-radius: 4px;
            cursor: pointer;
            box-shadow: 0 3px 5px rgba(0,0,0,0.1);
            display: inline-flex;
            align-items: center;
            gap: 5px;
        }

        .btn-save {
            background-color: #1f3c88;
            color: white;
        }

        .btn-edit {
            background-color: #f39c12;
            color: white;
        }

        .btn-print {
            background-color: #27ae60;
            color: white;
        }

        @media print {
            @page {
                size: A4 landscape;
                margin: 3mm;
            }

            html,
            body {
                width: 100% !important;
                margin: 0 !important;
                padding: 0 !important;
                background: #fff !important;
            }

           .a4-page-wrapper {
        width: 100vw !important;
        max-width: 100vw !important;
    }

            .page {
                width: 100% !important;
                max-width: none !important;
                min-height: 0 !important;
                height: auto !important;
                margin: 0 !important;
                padding: 6mm 8mm !important;
                box-sizing: border-box !important;
                border: 2px solid #000 !important;
                box-shadow: none !important;
                background: #fff !important;
                overflow: hidden !important;
                break-after: page !important;
                page-break-after: always !important;
            }

                .page:last-child {
                    break-after: auto !important;
                    page-break-after: auto !important;
                }

            .no-print,
            #print_hidden,
            header,
            footer,
            button {
                display: none !important;
            }

            .blank-editable {
                background: transparent !important;
                color: #000 !important;
            }
        }
    </style>

    <script type="text/javascript">
        $(document).ready(function () {
            var page = $('.page').first();
            var isSaved = page.attr('data-issaved') === "true";

            if (isSaved) {
                lockFields();
            } else {
                unlockFields();
            }
        });

        function lockFields() {
            $('.blank-editable').attr('contenteditable', 'false').addClass('locked');
            $('#btnSave').html('🔄 Update & Print');
            $('#btnEdit').show();
        }

        function enableEditMode() {
            $('.blank-editable').attr('contenteditable', 'true').removeClass('locked');
            $('#btnEdit').hide();
            $('#btnSave').html('💾 Save & Print');
            $('.blank-editable').first().focus();
        }

        function unlockFields() {
            $('.blank-editable').attr('contenteditable', 'true').removeClass('locked');
            $('#btnEdit').hide();
            $('#btnSave').html('💾 Save & Print');
        }

        function isValidDate(dateString) {
            if (!dateString || dateString.trim() === "") return true;
            var regEx = /^(\d{1,2})[\/\-](\d{1,2})[\/\-](\d{4})$/;
            if (!dateString.match(regEx)) return false;
            var parts = dateString.split(/[\/\-]/);
            var day = parseInt(parts[0], 10);
            var month = parseInt(parts[1], 10);
            var year = parseInt(parts[2], 10);

            if (month < 1 || month > 12) return false;
            if (day < 1 || day > 31) return false;
            if (year < 1900 || year > 2099) return false;
            return true;
        }

        function saveAndPrint() {
            var page = document.querySelector('.page');
            if (!page) return;

            var regId = page.getAttribute('data-regid');
            var getVal = function (field) {
                var el = document.querySelector('[data-field="' + field + '"]');
                return el ? el.innerText.trim() : '';
            };

            var tcJoinDate = getVal('TC_JOIN_DATE');
            var tcLeaveDate = getVal('TC_LEAVE_DATE');
            var tcRelievingDate = getVal('TC_RELIEVING_DATE');
            var tcDuesPaidDate = getVal('TC_DUES_PAID_DATE');

            var dateList = [
                { name: "TC Join Date", val: tcJoinDate },
                { name: "TC Leave Date", val: tcLeaveDate },
                { name: "TC Relieving Date", val: tcRelievingDate },
                { name: "TC Dues Paid Date", val: tcDuesPaidDate }
            ];

            for (var i = 0; i < dateList.length; i++) {
                if (dateList[i].val !== "" && !isValidDate(dateList[i].val)) {
                    alert("❌ आपने " + dateList[i].name + " गलत फॉर्मेट में डाला है: [" + dateList[i].val + "]\n\nकृपया सही डेट फ़ॉर्मेट डालें (उदा: DD/MM/YYYY)");
                    return;
                }
            }

            var dataObj = {
                regId: regId,
                tcEnrollmentNo: getVal('TC_ENROLLMENT_NO'),
                tcCaste: getVal('TC_CASTE'),
                tcJoinDate: tcJoinDate,
                tcLeaveDate: tcLeaveDate,
                tcRelievingDate: tcRelievingDate,
                tcExamResult: getVal('TC_EXAM_RESULT'),
                tcDuesPaidDate: tcDuesPaidDate,
                ccCaste: getVal('TC_CASTE'),
                ccJoinDate: tcJoinDate,
                ccLeaveDate: tcLeaveDate,
                ccDivisionResult: getVal('TC_EXAM_RESULT'),
                ccIssueDate: tcRelievingDate,

                // 🔴 नए जोड़े गए JS Data Attributes
                tcAttendancePresent: getVal('TC_ATTENDANCE_PRESENT'),
                tcAttendanceTotal: getVal('TC_ATTENDANCE_TOTAL'),
                tcLeavingReason: getVal('TC_LEAVING_REASON'),
                tcFailedSubject: getVal('TC_FAILED_SUBJECT'),
                tcConduct: getVal('TC_CONDUCT')
            };

            $.ajax({
                type: "POST",
                url: "PrintTc.aspx/SaveTcDetails",
                data: JSON.stringify({ dto: dataObj }),
                contentType: "application/json; charset=utf-8",
                dataType: "json",
                success: function (response) {
                    if (response.d === "SUCCESS") {
                        alert("Data Saved Successfully!");
                        lockFields();
                        triggerPrint();
                    } else {
                        alert("Error: " + response.d);
                    }
                },
                error: function (xhr, status, error) {
                    alert("Server error: " + error);
                }
            });
        }

        function triggerPrint() {
            var oldTitle = document.title;
            document.title = "tc_print_raipur";
            window.print();
            setTimeout(function () { document.title = oldTitle; }, 100);
        }
    </script>
</head>
<body>
    <form id="form1" runat="server">
        <div style="text-align: center; margin: 10px 0; display: flex; justify-content: center; gap: 10px;" class="no-print" id="print_hidden">
            <button type="button" id="btnSave" onclick="saveAndPrint();" class="btn-custom btn-save">💾 Save & Print</button>
            <button type="button" id="btnEdit" onclick="enableEditMode();" class="btn-custom btn-edit" style="display: none;">✏️ Edit Details</button>
            <button type="button" onclick="triggerPrint();" class="btn-custom btn-print">🖨️ Direct Print</button>
        </div>

        <div class="a4-page-wrapper">
            <asp:Repeater ID="rptTc" runat="server">
                <ItemTemplate>

                    <!-- ==================== PAGE 1 (OFFICE STOOL COPY) ==================== -->
                    <div class="page form-container-p1" data-regid="<%# Eval("REGISTRATION_ID") %>" data-issaved="<%# Eval("IS_SAVED") %>">
                        <div class="vertical-text">
                            शासकीय क्षेत्रीय मुद्रणालय, राजनांदगांव—FS/144—7/2024—500 बुक ( 100 lvs ).
                        </div>

                        <div class="header-section">
                            <img src="https://www.snkp.ac.in/images/onlylogo.png" alt="College Logo" class="header-logo" />
                            <div class="college-name-en">Shaheed Nand Kumar Patel Government College Birgaon, Raipur (C.G.)</div>
                            <div class="college-name-hi">शहीद नंदकुमार पटेल शासकीय महाविद्यालय बीरगांव, रायपुर (छ.ग.)</div>
                            <div class="college-sub">Affiliated to Pt. Ravishankar Shukla University, Raipur (C.G.), AISHE CODE: 62903</div>
                        </div>

                        <h2 class="cert-title">महाविद्यालय छोड़ने का या स्थानांतरण प्रमाणपत्र</h2>

                        <div class="form-line serial-number">
                            <span>प्रमाणपत्र क्रमांक</span>
                            <div class="line-fill"></div>
                        </div>

                        <div class="form-line">
                            <span>नाम</span>
                            <div class="line-fill"><%# Eval("STUDENT_NAME") %></div>
                        </div>

                        <div class="form-line">
                            <span>विश्वविद्यालय नामांकन क्रमांक</span>
                            <div contenteditable="true" class="line-fill blank-editable" data-field="TC_ENROLLMENT_NO" data-placeholder="..................."><%# Eval("TC_ENROLLMENT_NO") %></div>
                        </div>

                        <div class="form-line">
                            <span>पिता का नाम</span>
                            <div class="line-fill"><%# Eval("FATHERNAME") %></div>
                        </div>

                        <div class="form-line">
                            <span>जाति</span>
                            <div contenteditable="true" class="line-fill blank-editable" data-field="TC_CASTE" data-placeholder="..........."><%# Eval("TC_CASTE") %></div>
                        </div>

                        <div class="form-line">
                            <span>कक्षा</span>
                            <div class="line-fill"><%# Eval("CourseName") %></div>
                        </div>

                        <div class="form-line">
                            <span>उपस्थिति</span>
                            <div contenteditable="true" class="line-fill blank-editable" data-field="TC_ATTENDANCE_PRESENT" style="min-width: 50px;" data-placeholder="...."><%# Eval("TC_ATTENDANCE_PRESENT") %></div>
                            <span>दिनों में से</span>
                            <div contenteditable="true" class="line-fill blank-editable" data-field="TC_ATTENDANCE_TOTAL" style="min-width: 50px;" data-placeholder="...."><%# Eval("TC_ATTENDANCE_TOTAL") %></div>
                            <span style="margin-left: 5px;">दिन</span>
                        </div>

                        <div class="form-line">
                            <span>छोड़ने का कारण</span>
                            <div contenteditable="true" class="line-fill blank-editable" data-field="TC_LEAVING_REASON" data-placeholder="उच्च शिक्षा / स्वेच्छा से"><%# Eval("TC_LEAVING_REASON") %></div>
                        </div>

                        <div class="form-line">
                            <span>उत्तीर्ण या अनुत्तीर्ण परीक्षा का नाम (वर्ष सहित)</span>
                            <div contenteditable="true" class="line-fill blank-editable" data-field="TC_EXAM_RESULT" data-placeholder="..............."><%# Eval("TC_EXAM_RESULT") %></div>
                        </div>

                        <div class="form-line">
                            <span>वह विषय जिसमें अनुत्तीर्ण हुआ</span>
                            <div contenteditable="true" class="line-fill blank-editable" data-field="TC_FAILED_SUBJECT" data-placeholder="लागू नहीं / -"><%# Eval("TC_FAILED_SUBJECT") %></div>
                        </div>

                        <div class="form-line">
                            <span>आचरण</span>
                            <div contenteditable="true" class="line-fill blank-editable" data-field="TC_CONDUCT" data-placeholder="उत्तम / अच्छा"><%# Eval("TC_CONDUCT") %></div>
                        </div>

                        <div class="form-line" style="margin-top: 20px;">
                            <div contenteditable="true" class="line-fill blank-editable" style="flex-grow: 0; width: 200px;" data-field="TC_DUES_PAID_DATE" data-placeholder="DD/MM/YYYY"><%# Eval("TC_DUES_PAID_DATE") %></div>
                            <span style="margin-left: 5px;">तक के शुल्क का भुगतान कर दिया गया.</span>
                        </div>

                        <div class="footer-container">
                            <div class="footer-sign">
                                प्राचार्य<br />
                                शहीद नंदकुमार पटेल शासकीय महाविद्यालय बीरगांव,<br />
                                रायपुर (छ.ग.)
                            </div>
                        </div>
                    </div>


                    <!-- ==================== PAGE 2 (MAIN TC CERTIFICATE) ==================== -->
                    <div class="page form-container-p2">
                        <div class="header-section">
                            <img src="https://www.snkp.ac.in/images/onlylogo.png" alt="College Logo" class="header-logo" />
                            <div class="college-name-en">Shaheed Nand Kumar Patel Government College Birgaon, Raipur (C.G.)</div>
                            <div class="college-name-hi">शहीद नंदकुमार पटेल शासकीय महाविद्यालय बीरगांव, रायपुर (छ.ग.)</div>
                            <div class="college-sub">Affiliated to Pt. Ravishankar Shukla University, Raipur (C.G.), AISHE CODE: 62903</div>
                        </div>

                        <h2 class="cert-title">महाविद्यालय छोड़ने का या स्थानांतरण प्रमाणपत्र</h2>
                        <div class="subtitle">(विश्वविद्यालय विनियमों के अध्याय 9 के विनिमय के अधीन)</div>

                        <!-- क्रमांक -->
                        <div class="flex-row" style="display: flex; justify-content: space-between; align-items: center;">

                            <div style="display: flex; align-items: center; gap: 5px;">
                                <span>क्रमांक :</span>
                                <div class="dots" style="width: 180px; text-align: left; padding-left: 10px;">
                                    &nbsp;
                                </div>
                            </div>

                            <div style="display: flex; align-items: center; gap: 5px;">
                                <span>TC Date :</span>
                                <div class="dots" style="width: 120px; text-align: left; padding-left: 10px;">
                                    &nbsp;
                                </div>
                            </div>

                        </div>

                        <!-- महाविद्यालय वाली लाइन -->
                        <div class="flex-row">
                            <div class="dots" style="text-align: center;">शहीद नंदकुमार पटेल शासकीय महाविद्यालय बीरगांव, रायपुर (छ.ग.)</div>
                            <span>महाविद्यालय</span>
                        </div>

                        <!-- वर्ष 20 वाली लाइन -->
                        <div class="flex-row">
                            <span>सत्र</span>
                            <div class="dots" style="max-width: 120px;"><%# Eval("SESSION") %></div>
                        </div>

                        <!-- प्रमाणित किया जाता है कि -->
                        <div class="flex-row" style="margin-top: 15px;">
                            <span style="padding-left: 30px;">प्रमाणित किया जाता है कि</span>
                            <div class="dots"><%# Eval("STUDENT_NAME") %></div>
                        </div>

                        <!-- विश्वविद्यालय नामांकन क्रमांक -->
                        <div class="flex-row">
                            <span>(विश्वविद्यालय नामांकन क्रमांक</span>
                            <div contenteditable="true" class="dots blank-editable" style="max-width: 180px;" data-field="TC_ENROLLMENT_NO" data-placeholder="................"><%# Eval("TC_ENROLLMENT_NO") %></div>
                            <span>) आत्मज</span>
                            <div class="dots"><%# Eval("FATHERNAME") %></div>
                        </div>

                        <!-- जाति दिनांक से दिनांक -->
                        <div class="flex-row">
                            <span>जाति</span>
                            <div contenteditable="true" class="dots blank-editable" data-field="TC_CASTE" data-placeholder="........."><%# Eval("TC_CASTE") %></div>
                            <span>दिनांक</span>
                            <div contenteditable="true" class="dots blank-editable" style="max-width: 120px;" data-field="TC_JOIN_DATE" data-placeholder="DD/MM/YYYY"><%# Eval("TC_JOIN_DATE") %></div>
                            <span>से दिनांक</span>
                            <div contenteditable="true" class="dots blank-editable" style="max-width: 120px;" data-field="TC_LEAVE_DATE" data-placeholder="DD/MM/YYYY"><%# Eval("TC_LEAVE_DATE") %></div>
                        </div>

                        <!-- वर्ष कक्षा का छात्र था... -->
                        <div class="flex-row">
                            <span>तक सत्र</span>
                            <div class="dots" style="max-width: 80px;"><%# Eval("SESSION") %></div>
                            <span>में कक्षा</span>
                            <div class="dots"><%# Eval("CourseName") %></div>
                            <span>का छात्र था, जिस अवधि के दौरान कक्षा की</span>
                        </div>

                        <!-- उपस्थिति बार ली गई थी... -->
                        <div class="flex-row">
                            <span>उपस्थिति</span>
                            <div contenteditable="true" class="dots blank-editable" style="max-width: 80px;" data-field="TC_ATTENDANCE_TOTAL" data-placeholder="...."><%# Eval("TC_ATTENDANCE_TOTAL") %></div>
                            <span>बार ली गई थी और वह</span>
                            <div contenteditable="true" class="dots blank-editable" style="max-width: 80px;" data-field="TC_ATTENDANCE_PRESENT" data-placeholder="...."><%# Eval("TC_ATTENDANCE_PRESENT") %></div>
                            <span>अवसरों पर उपस्थित था. महाविद्यालय का</span>
                        </div>

                        <!-- सत्र से तक होता है -->
                        <div class="flex-row">
                            <span>सत्र</span>
                            <div class="dots" style="max-width: 100px;">जुलाई</div>
                            <span>से</span>
                            <div class="dots" style="max-width: 100px;">मई</div>
                            <span>तक होता है.</span>
                        </div>

                        <!-- वह (कारण) 20 को परीक्षा -->
                        <div class="flex-row" style="margin-top: 15px;">
                            <span style="padding-left: 30px;">वह</span>
                            <div contenteditable="true" class="dots blank-editable" data-field="TC_LEAVING_REASON" data-placeholder="उच्च शिक्षा / स्वेच्छा से"><%# Eval("TC_LEAVING_REASON") %></div>
                            <span>कारण से सन</span>
                            <div class="dots" style="max-width: 70px;"><%# Eval("REGISTRATION_YEAR") %></div>
                            <span>की</span>
                        </div>

                        <!-- उत्तीर्ण करने के पश्चात्... -->
                        <div class="flex-row">
                            <div class="dots"><%# Eval("CourseName") %></div>
                            <span>परीक्षा</span>
                            <div contenteditable="true" class="dots blank-editable" style="max-width: 150px;" data-field="TC_EXAM_RESULT" data-placeholder="उत्तीर्ण/अनुत्तीर्ण"><%# Eval("TC_EXAM_RESULT") %></div>
                        </div>

                        <!-- अनुत्तीर्ण होने पर महाविद्यालय छोड़ रहा है -->
                        <div class="flex-row">
                            <span>करने के पश्चात् महाविद्यालय छोड़ रहा/रही है. (अनुत्तीर्ण विषय: </span>
                            <div contenteditable="true" class="dots blank-editable" style="max-width: 200px;" data-field="TC_FAILED_SUBJECT" data-placeholder="लागू नहीं / -"><%# Eval("TC_FAILED_SUBJECT") %></div>
                            <span>)</span>
                        </div>

                        <!-- उसका आचरण... -->
                        <div class="flex-row" style="margin-top: 15px;">
                            <span style="padding-left: 30px;">उसका आचरण, जहां तक प्राचार्य को ज्ञात है,</span>
                            <div contenteditable="true" class="dots blank-editable" style="max-width: 150px;" data-field="TC_CONDUCT" data-placeholder="उत्तम / अच्छा"><%# Eval("TC_CONDUCT") %></div>
                            <span>था.</span>
                        </div>

                        <!-- उसने तक उसके द्वारा... -->
                        <div class="flex-row">
                            <span>उसने</span>
                            <div contenteditable="true" class="dots blank-editable" style="max-width: 378px;" data-field="TC_DUES_PAID_DATE" data-placeholder="DD/MM/YYYY"><%# Eval("TC_DUES_PAID_DATE") %></div>
                            <span>तक उसके द्वारा महाविद्यालय की देय समस्त शुल्कों आदि</span>
                        </div>

                        <!-- का भुगतान कर दिया है -->
                        <div class="flex-row">
                            <span>का भुगतान कर दिया है.</span>
                        </div>

                        <!-- दिनांक & प्राचार्य साइन स्थान -->
                        <div class="flex-row" style="margin-top: 25px; justify-content: space-between; align-items: flex-end;">
                            <div>
                                दिनांक :
             <div contenteditable="true" class="dots blank-editable" style="min-width: 110px;" data-field="TC_RELIEVING_DATE" data-placeholder="DD/MM/YYYY"><%# Eval("TC_RELIEVING_DATE") %></div>
                            </div>
                            <div class="footer-sign">
                                प्राचार्य<br />
                                शहीद नंदकुमार पटेल शासकीय महाविद्यालय बीरगांव,<br />
                                रायपुर (छ.ग.)
                            </div>
                        </div>
                    </div>

                </ItemTemplate>
            </asp:Repeater>
        </div>
    </form>
</body>
</html>
