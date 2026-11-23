<%@ Page Title="" Language="C#" MasterPageFile="~/Admin.master" AutoEventWireup="true" CodeFile="Admission.aspx.cs" Inherits="DownloadMeritList" %>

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
                                <h5>Admission</h5>
                            </div>
                            <div class="card-body">
                                <asp:UpdatePanel ID="UpdatePanel1" runat="server">
                                    <ContentTemplate>
                                        <asp:UpdateProgress ID="UpdateProgress1" runat="server">
                                            <ProgressTemplate>
                                                <img src="assets/images/loading.gif" style="left: 50%; top: 10%; position: absolute;" alt="Loading..." />
                                            </ProgressTemplate>
                                        </asp:UpdateProgress>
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

                                            <div class="col-md-2">
                                                <div class="form-group fill">
                                                    <label>Search By Name<span class="text-danger"></span></label>
                                                    <asp:TextBox ID="txt_searchname" runat="server" CssClass="form-control"></asp:TextBox>




                                                </div>
                                            </div>
                                            <div class="col-sm-2">

                                                <asp:Button ID="btn_submit" ValidationGroup="g1" runat="server" Text="Search" class="btn btn-success btn-sm mt-3 has-ripple" OnClick="btn_submit_Click" />

                                            </div>

                                        </div>
                                        <div style="overflow: auto; height: 1000px;">
                                            <asp:GridView runat="server" EnableModelValidation="True" ID="gv_admission" BackColor="White" BorderColor="#999999" BorderStyle="Solid" BorderWidth="1px" CellPadding="3" ForeColor="Black" GridLines="Vertical" CssClass="text-uppercase" AutoGenerateColumns="False" Width="100%" DataKeyNames="REGISTRATION_ID" OnRowDataBound="gv_admission_RowDataBound">
                                                <AlternatingRowStyle BackColor="#CCCCCC" />

                                                <Columns>
                                                    <asp:TemplateField HeaderText="SAVE" ItemStyle-HorizontalAlign="Center">
                                                        <ItemTemplate>
                                                            <asp:ImageButton ID="imgbtn_save" runat="server" ImageUrl="~/assets/images/btn_save.jpg" OnClick="imgbtn_save_Click" />
                                                        </ItemTemplate>
                                                        <ItemStyle HorizontalAlign="Center" />
                                                    </asp:TemplateField>
                                                    <asp:TemplateField HeaderText="ADMISSION" ItemStyle-HorizontalAlign="Center">
                                                        <ItemTemplate>
                                                            <asp:DropDownList ID="ddl_admission" runat="server">
                                                                <asp:ListItem Value="Yes">Yes</asp:ListItem>
                                                                <asp:ListItem Value="No">No</asp:ListItem>
                                                            </asp:DropDownList>
                                                            <asp:Label ID="lbl_admission" runat="server" Text='<%# Eval("ADMISSION_STATUS") %>' Visible="False"></asp:Label>
                                                        </ItemTemplate>
                                                        <ItemStyle HorizontalAlign="Center" />
                                                    </asp:TemplateField>
                                                    <asp:TemplateField HeaderText="ADMISSION_NO" ItemStyle-HorizontalAlign="Center">
                                                        <ItemTemplate>
                                                            <asp:TextBox ID="txt_enrollment" runat="server" Text='<%# Eval("ENROLLMENT_NUMBER") %>'></asp:TextBox>
                                                        </ItemTemplate>
                                                        <ItemStyle HorizontalAlign="Center" />
                                                    </asp:TemplateField>
                                                    <asp:TemplateField HeaderText="LIBRARY_NO" ItemStyle-HorizontalAlign="Center">
                                                        <ItemTemplate>
                                                            <asp:TextBox ID="txt_library" runat="server" Text='<%# Eval("LIBRARY_NO") %>'></asp:TextBox>
                                                        </ItemTemplate>
                                                        <ItemStyle HorizontalAlign="Center" />
                                                    </asp:TemplateField>
                                                    <asp:TemplateField HeaderText="ADM_DATE" ItemStyle-HorizontalAlign="Center">
                                                        <ItemTemplate>
                                                            <asp:TextBox ID="txt_admission_date" runat="server" Width="80" Text='<%# Eval("ADMISSION_DATE") %>'></asp:TextBox>
                                                            <asp:FilteredTextBoxExtender ID="txt_verifydate_FilteredTextBoxExtender" ValidChars="0987654321-" runat="server" Enabled="True" TargetControlID="txt_admission_date">
                                                            </asp:FilteredTextBoxExtender>
                                                            <asp:CalendarExtender ID="txt_verifydate_CalendarExtender" runat="server" Format="dd-MM-yyyy" Enabled="True" TargetControlID="txt_admission_date">
                                                            </asp:CalendarExtender>
                                                        </ItemTemplate>
                                                        <ItemStyle HorizontalAlign="Center" />
                                                    </asp:TemplateField>
                                                    <asp:BoundField DataField="REGISTRATION_ID" HeaderText="REG_ID"></asp:BoundField>
                                                    <asp:BoundField DataField="STUDENT_NAME" HeaderText="STUDENT_NAME"></asp:BoundField>
                                                    <asp:BoundField DataField="FATHERNAME" HeaderText="FATHERNAME"></asp:BoundField>
                                                    <asp:BoundField DataField="MOTHERNAME" HeaderText="MOTHERNAME"></asp:BoundField>
                                                    <asp:BoundField DataField="DOB" HeaderText="DOB"></asp:BoundField>
                                                    <asp:BoundField DataField="PERCENTAGE" HeaderText="PERCENTAGE"></asp:BoundField>
                                                    <asp:BoundField DataField="REGDATE" HeaderText="REGDATE"></asp:BoundField>
                                                </Columns>

                                                <FooterStyle BackColor="#CCCCCC" />
                                                <HeaderStyle BackColor="Black" Font-Bold="True" ForeColor="White" />
                                                <PagerStyle BackColor="#999999" ForeColor="Black" HorizontalAlign="Center" />
                                                <SelectedRowStyle BackColor="#000099" Font-Bold="True" ForeColor="White" />
                                            </asp:GridView>
                                        </div>
                                    </ContentTemplate>
                                </asp:UpdatePanel>
                            </div>
                        </div>
                    </div>
                </div>
            </div>
        </div>
    </div>
    <%--</ContentTemplate>
    </asp:UpdatePanel>--%>
</asp:Content>
