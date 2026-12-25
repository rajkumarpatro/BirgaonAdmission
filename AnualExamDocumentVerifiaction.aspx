<%@ Page Title="" Language="C#" MasterPageFile="~/Admin.master" AutoEventWireup="true" CodeFile="AnualExamDocumentVerifiaction.aspx.cs" Inherits="AnualExamDocumentVerifiaction" %>

<%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit" TagPrefix="asp" %>
<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="Server">
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="Server">

    <%--<asp:UpdatePanel ID="UpdatePanel1" runat="server">
        <ContentTemplate>--%>
    <div class="pcoded-main-container">
        <div class="pcoded-content">
            <div class="page-wrapper">
                 
                <div class="row"> 
                    <div class="col-sm-12">
                        <div class="card">
                            <div class="card-header">
                                <h5>Document Verification</h5>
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
                                            <div class="col-sm-1">
                                                <div class="form-group fill">
                                                    <label>Select Year<span class="text-danger"></span></label>
                                                    <asp:DropDownList ID="ddl_session" class="form-control" runat="server" ClientIDMode="Static"></asp:DropDownList>
                                                </div>
                                            </div>
                                            <div class="col-sm-2">
                                                <div class="form-group fill">
                                                    <label>कक्षा का स्तर<span class="text-danger">*</span></label>
                                                    <asp:DropDownList ID="ddl_admissionclasstype" runat="server" CssClass="form-control" ClientIDMode="Static" AutoPostBack="True" OnSelectedIndexChanged="ddl_admissionclasstype_SelectedIndexChanged"></asp:DropDownList>
                                                </div>
                                            </div>
                                            <div class="col-md-2">
                                                <div class="form-group fill">
                                                    <label>कक्षा<span class="text-danger">*</span></label>
                                                    <asp:DropDownList ID="ddl_admissionclass" runat="server" CssClass="form-control"></asp:DropDownList>
                                                </div>
                                            </div>
                                            <div class="col-md-1">
                                                <div class="form-group fill">
                                                    <label>वर्ष<span class="text-danger">*</span></label>
                                                    <asp:DropDownList ID="ddl_YEAR" class="form-control text-capitalize" runat="server">
                                                        <asp:ListItem Value="0" Selected="True">All</asp:ListItem>
                                                        <asp:ListItem Value="2">2</asp:ListItem>
                                                        <asp:ListItem Value="3">3</asp:ListItem>
                                                    </asp:DropDownList>
                                                </div>
                                            </div>

                                            <div class="col-sm-2">
                                                <div class="form-group fill">
                                                    <label>Verified<span class="text-danger">*</span></label>
                                                    <asp:DropDownList ID="ddl_searchverify" runat="server" CssClass="form-control">
                                                        <asp:ListItem Value="0">All</asp:ListItem>
                                                        <asp:ListItem Value="Yes">Yes</asp:ListItem>
                                                        <asp:ListItem Value="No" Selected="True">No</asp:ListItem>
                                                    </asp:DropDownList>

                                                </div>

                                            </div>
                                            <div class="col-md-3">
                                                <div class="form-group fill">
                                                    <label>Search By Name<span class="text-danger"></span></label>
                                                    <asp:TextBox ID="txt_searchname" runat="server" CssClass="form-control"></asp:TextBox>
                                                </div>
                                            </div>

                                            <div class="col-sm-1">

                                                <asp:Button ID="btn_submit" ValidationGroup="g1" runat="server" Text="Search" class="btn btn-success btn-sm mt-3 has-ripple" OnClick="btn_submit_Click" />

                                            </div>

                                        </div>
                                        <div class="row">
                                            <div class="col-md-12">
                                                <asp:Label runat="server" ID="lbl_msg" Font-Size="Large" ForeColor="Red"></asp:Label>
                                            </div>
                                        </div>
                                        <div style="overflow: auto; height: 1000px;">
                                            <asp:GridView runat="server" EnableModelValidation="True" ID="gv_admission" BackColor="White" BorderColor="#999999"
                                                BorderStyle="Solid" BorderWidth="1px" CellPadding="3" ForeColor="Black" GridLines="Vertical" CssClass="text-uppercase"
                                                AutoGenerateColumns="False" Width="100%" DataKeyNames="REGISTRATION_ID,MOBILENO,TOTAL_FEES,PASSWORD,FATHERNAME,STUDENT_NAME,PERMANENT_REGISTRATION_NO "
                                                OnRowDataBound="gv_admission_RowDataBound">
                                                <AlternatingRowStyle BackColor="#CCCCCC" />

                                                <Columns>
                                                    <asp:TemplateField HeaderText="SAVE" ItemStyle-HorizontalAlign="Center">
                                                        <ItemTemplate>
                                                            <asp:ImageButton ID="imgbtn_save" runat="server" ImageUrl="~/assets/images/btn_save.jpg" OnClick="imgbtn_save_Click" />
                                                        </ItemTemplate>
                                                        <ItemStyle HorizontalAlign="Center" />
                                                    </asp:TemplateField>
                                                    <asp:TemplateField HeaderText="ACCEPT" ItemStyle-HorizontalAlign="Center">
                                                        <ItemTemplate>
                                                            <asp:DropDownList ID="ddl_verify" runat="server">
                                                                <asp:ListItem Value="Yes">Yes</asp:ListItem>
                                                                <asp:ListItem Value="No">No</asp:ListItem>
                                                            </asp:DropDownList>
                                                            <asp:Label ID="lbl_verify" runat="server" Text='<%# Eval("DOCUMENT_ACCEPT") %>' Visible="False"></asp:Label>
                                                        </ItemTemplate>
                                                        <ItemStyle HorizontalAlign="Center" />
                                                    </asp:TemplateField>
                                                    <asp:TemplateField HeaderText="REASON" ItemStyle-HorizontalAlign="Center">
                                                        <ItemTemplate>
                                                            <asp:TextBox ID="txt_reason" runat="server" Text='<%# Eval("DOCUMENT_REASON") %>'></asp:TextBox>
                                                        </ItemTemplate>
                                                        <ItemStyle HorizontalAlign="Center" />
                                                    </asp:TemplateField>
                                                    <asp:TemplateField HeaderText="DATE" ItemStyle-HorizontalAlign="Center">
                                                        <ItemTemplate>
                                                            <asp:TextBox ID="txt_verifydate" runat="server" Width="80" Text='<%# Eval("DOCUMENT_VERIFY_DATE") %>'></asp:TextBox>
                                                            <asp:FilteredTextBoxExtender ID="txt_verifydate_FilteredTextBoxExtender" ValidChars="0987654321-" runat="server" Enabled="True" TargetControlID="txt_verifydate">
                                                            </asp:FilteredTextBoxExtender>
                                                            <asp:CalendarExtender ID="txt_verifydate_CalendarExtender" runat="server" Format="dd-MM-yyyy" Enabled="True" TargetControlID="txt_verifydate">
                                                            </asp:CalendarExtender>
                                                        </ItemTemplate>
                                                        <ItemStyle HorizontalAlign="Center" />
                                                    </asp:TemplateField>
                                                    <asp:BoundField DataField="REGISTRATION_ID" HeaderText="REG_ID"></asp:BoundField>
                                                    <asp:BoundField DataField="COURSE_NAME" HeaderText="COURSE NAME"></asp:BoundField>
                                                    <asp:BoundField DataField="YEAR" HeaderText="YEAR"></asp:BoundField>
                                                    <asp:BoundField DataField="STUDENT_NAME" HeaderText="STUDENT_NAME"></asp:BoundField>
                                                    <asp:BoundField DataField="GENDER" HeaderText="GENDER"></asp:BoundField> 
                                                    <asp:BoundField DataField="FATHERNAME" HeaderText="FATHERNAME"></asp:BoundField>  
                                                    <asp:BoundField DataField="TOTAL_FEES" HeaderText="FEES"></asp:BoundField>
                                                    <asp:BoundField DataField="MOBILENO" HeaderText="MOBILENO"></asp:BoundField>                                                    
                                                    <asp:TemplateField HeaderText="Fees STATUS">                                                        
                                                        <ItemTemplate>
                                                            <%# Eval("FEES_PAID").ToString() == "YES" ? "Paid" : "UnPaid" %>
                                                        </ItemTemplate>

                                                    </asp:TemplateField>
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

