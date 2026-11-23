<%@ Page Title="Admission Discharge Report" Language="C#" MasterPageFile="~/Admin.master" AutoEventWireup="true" CodeFile="Admissiondischargereport.aspx.cs" Inherits="Admissiondischargereport" %>

<%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit" TagPrefix="asp" %>
<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="Server">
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
                                <h5>Admission Discharge Report</h5>
                            </div>
                            <div class="card-body">
                                <asp:ToolkitScriptManager ID="ToolkitScriptManager1" runat="server"></asp:ToolkitScriptManager>
                                <div class="row">
                                    <div class="col-md-2">
                                        <div class="form-group fill">
                                            <label>कक्षा<span class="text-danger">*</span></label>
                                            <asp:DropDownList ID="ddl_admissionclass" AutoPostBack="True" OnSelectedIndexChanged="ddl_admissionclass_SelectedIndexChanged" runat="server" CssClass="form-control"></asp:DropDownList>


                                        </div>
                                    </div>
                                    <div class="col-md-1">
                                        <div class="form-group fill">
                                            <label>सेमेस्टर<span class="text-danger">*</span></label>
                                            <asp:DropDownList ID="ddl_part" runat="server" CssClass="form-control"></asp:DropDownList>


                                        </div>
                                    </div>
                                    
                                    <div class="col-md-2">
                                        <div class="form-group fill">
                                            <label>Year <span class="text-danger">*</span></label>
                                            <asp:DropDownList ID="ddl_year" runat="server" CssClass="form-control"></asp:DropDownList>
                                        </div>
                                    </div>
                                    <div class="col-sm-4">
                                        <asp:Button ID="btn_submit" ValidationGroup="g1" runat="server" Text="Search" class="btn btn-success btn-sm mt-3 has-ripple" OnClick="btn_submit_Click" />
                                        <asp:Button ID="btn_download" runat="server" Text="Download" class="btn btn-danger btn-sm mt-3 has-ripple" OnClick="btn_download_Click" />
                                        <asp:Button ID="btn_print" runat="server" Text="Print" class="btn btn-danger btn-sm mt-3 has-ripple" style="background-color:#000000" OnClientClick="PrintGrid();return false;" />
                                    </div>
                                </div>
                                <div class="row">

                                    <div class="col-md-4">
                                        <div class="form-group fill">
                                            <%--<asp:TextBox ID="txt_from" runat="server" CssClass="form-control" MaxLength="10"></asp:TextBox>

                                                <asp:FilteredTextBoxExtender ID="txt_from_FilteredTextBoxExtender" ValidChars="0987654321-" runat="server" Enabled="True" TargetControlID="txt_from">
                                                </asp:FilteredTextBoxExtender>
                                                <asp:CalendarExtender ID="txt_from_CalendarExtender" Format="dd-MM-yyyy" runat="server" Enabled="True" TargetControlID="txt_from">
                                                </asp:CalendarExtender>
                                                <asp:RequiredFieldValidator ID="RequiredFieldValidator3" ForeColor="Red" runat="server" ErrorMessage="Please Select Registration Date From" ControlToValidate="txt_from" ValidationGroup="g1" Display="Dynamic" Text="Please Select Registration Date From"></asp:RequiredFieldValidator>
                                                <label>Registration From<span class="text-danger">*</span>(Excluding)</label>--%>
                                        </div>
                                    </div>
                                    <div class="col-md-4">
                                        <div class="form-group fill">
                                            <%--<asp:TextBox ID="txt_to" runat="server" CssClass="form-control" MaxLength="10"></asp:TextBox>

                                                <asp:FilteredTextBoxExtender ID="FilteredTextBoxExtender1" ValidChars="0987654321-" runat="server" Enabled="True" TargetControlID="txt_to">
                                                </asp:FilteredTextBoxExtender>
                                                <asp:CalendarExtender ID="CalendarExtender1" Format="dd-MM-yyyy" runat="server" Enabled="True" TargetControlID="txt_to">
                                                </asp:CalendarExtender>
                                                <asp:RequiredFieldValidator ID="RequiredFieldValidator1" ForeColor="Red" runat="server" ErrorMessage="Please Select Registration Date From" ControlToValidate="txt_to" ValidationGroup="g1" Display="Dynamic" Text="Please Select Registration Date To"></asp:RequiredFieldValidator>
                                                <label>To<span class="text-danger">*</span> (Excluding)</label>--%>
                                        </div>
                                    </div>

                                </div>
                                <div id="gridContainer" style="overflow: auto; height: 1000px;">
                                                                            <div class="top-scroll" id="topScroll">
    <div id="topScrollContent"></div>
</div>
                                    <div id="printArea">
                                       
                                    <asp:GridView runat="server" EnableModelValidation="True" ID="gv_admission" BackColor="White" BorderColor="#999999" BorderStyle="Solid" BorderWidth="1px" CellPadding="3" ForeColor="Black" GridLines="Vertical" CssClass="text-uppercase" AutoGenerateColumns="False" Width="100%" DataKeyNames="REGISTRATION_ID" OnRowDataBound="gv_admission_RowDataBound">
                                        <AlternatingRowStyle BackColor="#CCCCCC" />

                                        <Columns>
                                            <asp:BoundField DataField="REGISTRATION_ID" HeaderText="REG_ID"></asp:BoundField>
                                            <asp:BoundField DataField="REGISTRATION_ID" HeaderText="ABC-ID"></asp:BoundField>
                                            <asp:BoundField DataField="STUDENT_NAME" HeaderText="छात्र का नाम (Student Name)"></asp:BoundField>
                                            <asp:BoundField DataField="FATHERNAME" HeaderText="पिताका नाम (Father Name)"></asp:BoundField>
                                            <asp:BoundField DataField="MOTHERNAME" HeaderText="माता का नाम (Mother Name)"></asp:BoundField>
                                            <asp:BoundField DataField="ADDRESS" HeaderText="स्थायी पता (Permanent Address)"></asp:BoundField>
                                            <asp:BoundField DataField="DOB" HeaderText="जन्म तिथि (Date of Birth)"></asp:BoundField>
                                            <asp:BoundField DataField="CATEGORY" HeaderText="जाति (Cast)"></asp:BoundField>
                                            <asp:BoundField DataField="UNIVERSITY_APPLICATION_NO" HeaderText="वि.वि. का नामाकंन क्रं"></asp:BoundField>                                            
                                            <asp:BoundField DataField="REGDATE" HeaderText="प्रवेश तिथि (Date of admission)"></asp:BoundField>
                                            <asp:BoundField DataField="PERMANENT_REGISTRATION_NO" HeaderText="प्रवेश क्रमांक (Admission No.)"></asp:BoundField>
                                            <asp:BoundField DataField="BOARD12TH" HeaderText="पूर्व विद्यालय/बोर्ड (Previous Board)"></asp:BoundField>
                                            <asp:BoundField DataField="CourseName" HeaderText="प्रवेशित कक्षा (admitted Class)"></asp:BoundField>
                                            <asp:BoundField DataField="PASSING_YEAR" HeaderText="उतीर्ण वर्ष  (admitted Year)"></asp:BoundField>

                                            <asp:BoundField DataField="PAYMENT_RECIEPT_NUMBER" HeaderText="रसीद संख्या (Receipt No.)"></asp:BoundField>
                                            
                                            <asp:TemplateField HeaderText="संकाय/विषय (Stream/Subject)">
                                                <ItemTemplate>
                                                    &nbsp;
                                                </ItemTemplate>
                                            </asp:TemplateField>

                                            <asp:TemplateField HeaderText="खारिज तिथि (Withdrawal Date)">
                                                <ItemTemplate>
                                                    &nbsp;
                                                </ItemTemplate>
                                            </asp:TemplateField>

                                            <asp:TemplateField HeaderText="टीसी नंबर (TC Number)">
                                                <ItemTemplate>
                                                    &nbsp;
                                                </ItemTemplate>
                                            </asp:TemplateField>

                                            <asp:TemplateField HeaderText="अभ्युक्ति (Remarks)">
                                                <ItemTemplate>
                                                    &nbsp;
                                                </ItemTemplate>
                                            </asp:TemplateField>
                                        </Columns>

                                        <FooterStyle BackColor="#CCCCCC" />
                                        <HeaderStyle BackColor="Black" Font-Bold="True" ForeColor="White" />
                                        <PagerStyle BackColor="#999999" ForeColor="Black" HorizontalAlign="Center" />
                                        <SelectedRowStyle BackColor="#000099" Font-Bold="True" ForeColor="White" />
                                    </asp:GridView>
                                        </div>
                                </div>
                            </div>
                        </div>
                    </div>

                    <!-- [ horizontal-layout ] end -->
                </div>
                <!-- [ Main Content ] end -->
            </div>
        </div>
    </div>
    <script>
function PrintGrid() {

    var divContents = document.getElementById("printArea").innerHTML;

    var a = window.open('', '', 'width=1400,height=900');

    a.document.write('<html><head><title>Admission Discharge Report</title>');

    a.document.write('<style>');
    a.document.write('@page{size:A4 landscape;margin:8mm;}');
    a.document.write('body{font-family:Arial;}');
    a.document.write('table{width:100%;border-collapse:collapse;font-size:10px;}');
    a.document.write('th,td{border:1px solid #000;padding:4px;text-align:center;}');
    a.document.write('th{background:#fff;color:#000;font-weight:bold;}');
    a.document.write('</style>');

    a.document.write('</head><body>');
    a.document.write(divContents);
    a.document.write('</body></html>');

    a.document.close();

    setTimeout(function () {
        a.focus();
        a.print();
        a.close();
    }, 500);
}
    </script>

    


    <style>
         .top-scroll {
     overflow-x: auto;
     overflow-y: hidden;
     height: 20px;
 }

     .top-scroll div {
         height: 1px;
     }
        @media print {

    table {
        width: 100%;
        border-collapse: collapse;
        font-size: 10px;
    }

    th, td {
        border: 1px solid #000;
        padding: 4px;
        text-align: center;
        vertical-align: middle;
    }

    th {
        background: #fff !important;   /* White Background */
        color: #000 !important;        /* Black Text */
        font-weight: bold;             /* Bold Header */
    }
}
    </style>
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

