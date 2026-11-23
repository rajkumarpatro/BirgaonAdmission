<%@ Page Title="" Language="C#" MasterPageFile="~/Admin.master" AutoEventWireup="true" CodeFile="DownloadAdmissionListOffice.aspx.cs" Inherits="DownloadMeritList" %>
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
                                <h5>Download Admission Taken Student List (Office Copy)</h5>
                            </div>
                            <div class="card-body">
                                <asp:ToolkitScriptManager ID="ToolkitScriptManager1" runat="server"></asp:ToolkitScriptManager>
                                <div class="row">
                                    <div class="col-md-2">
                                        <div class="form-group fill">
                                            <label>कक्षा<span class="text-danger">*</span></label>
                                            <asp:DropDownList ID="ddl_admissionclass" runat="server" CssClass="form-control"></asp:DropDownList>

                                            
                                        </div>
                                    </div>
                                    <div class="col-md-2">
                                        <div class="form-group fill">
                                            <label>सेमेस्टर<span class="text-danger">*</span></label>
                                            <asp:DropDownList ID="ddl_part" runat="server" CssClass="form-control"></asp:DropDownList>

                                            
                                        </div>
                                    </div>
                                    <div class="col-md-2">
                                        <div class="form-group fill">
                                            <label>अल्पसंख्यक<span class="text-danger">*</span></label>
                                            <asp:DropDownList ID="ddl_religion" runat="server" CssClass="form-control"></asp:DropDownList>
                                            
                                        </div>
                                    </div>
                                    <div class="col-md-2">
                                        <div class="form-group fill">
                                            <label>वर्ग <span class="text-danger">*</span></label>
                                            <asp:DropDownList ID="ddl_category" runat="server" CssClass="form-control"></asp:DropDownList>

                                            
                                        </div>
                                    </div>
                                    <div class="col-sm-2">
                                        <div class="form-group fill">
                                            <label>विकलांगता<span class="text-danger">*</span></label>
                                            <asp:DropDownList ID="ddl_ph" runat="server" CssClass="form-control"></asp:DropDownList>
                                            
                                        </div>
                                    </div>
                                    <div class="col-sm-2">

                                        <asp:Button ID="btn_submit" ValidationGroup="g1" runat="server" Text="Search" class="btn btn-success btn-sm mt-3 has-ripple" OnClick="btn_submit_Click" />&nbsp;
                                            
                                                <asp:Button ID="btn_download" runat="server" Text="Download" class="btn btn-danger btn-sm mt-3 has-ripple" OnClick="btn_download_Click" />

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
                                <div style="overflow: auto; height: 1000px;">
                                    <asp:GridView runat="server" ID="gv_admission" BackColor="White" BorderColor="#999999" BorderStyle="Solid" BorderWidth="1px" CellPadding="3" ForeColor="Black" GridLines="Vertical" CssClass="text-uppercase" AutoGenerateColumns="False">
                                        <AlternatingRowStyle BackColor="#CCCCCC" />

                                        <Columns>
                                            <asp:TemplateField HeaderText="SN">
                                                <ItemTemplate>
                                                    <%# Container.DataItemIndex + 1 %>
                                                </ItemTemplate>
                                                <HeaderStyle HorizontalAlign="Left" />
                                            </asp:TemplateField>
                                            <asp:BoundField DataField="ENROLLMENT_NUMBER" HeaderText="प्रवेश_क्र." />
                                            <asp:BoundField DataField="ADMISSION_DATE" HeaderText="प्रवेश_दिनांक" />
                                            <asp:BoundField HeaderText="नामांकन_क्र." />
                                            <asp:BoundField DataField="STUDENT_NAME" HeaderText="नाम" />
                                            <asp:BoundField DataField="FATHERNAME" HeaderText="पिता का नाम" />
                                            <asp:BoundField DataField="MOTHERNAME" HeaderText="माता का नाम" />
                                            <asp:BoundField DataField="DOB" HeaderText="जन्म_तिथि____" />
                                            <asp:BoundField DataField="OCCUPATION" HeaderText="पिता का व्यवसाय" />
                                            <asp:BoundField DataField="CATEGORY" HeaderText="वर्ग" />
                                            <asp:BoundField DataField="CASTE" HeaderText="जाति" />
                                            <asp:BoundField DataField="GENDER" HeaderText="लिंग" />
                                            <asp:BoundField DataField="ADDRESS" HeaderText="पता स्थानीय" />
                                            <asp:BoundField HeaderText="विषय 1" />
                                            <asp:BoundField HeaderText="विषय 2" />
                                            <asp:BoundField HeaderText="विषय 3" />
                                            <asp:BoundField HeaderText="10वीं प्राप्तांक" />
                                            <asp:BoundField HeaderText="10वीं उत्तीर्ण वर्ष" />
                                            <asp:BoundField HeaderText="12वीं प्राप्तांक" />
                                            <asp:BoundField HeaderText="12वीं उत्तीर्ण वर्ष" />
                                            <asp:BoundField DataField="GAP" HeaderText="गैप है या नही" />
                                            <asp:BoundField DataField="ADHARNUMBER" HeaderText="आधार कार्ड न." />
                                            <asp:BoundField DataField="MOBILENO" HeaderText="मोबाइल नं." />
                                            <asp:BoundField DataField="E_MAIL" HeaderText="ईमेल" />
                                            <asp:BoundField HeaderText="रिमार्क T.C." />
                                            <asp:BoundField HeaderText="प्राचार्य हस्ताक्षर" />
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
            </div>
        </div>
    </div>
    
</asp:Content>
