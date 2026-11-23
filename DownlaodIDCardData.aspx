<%@ Page Title="Download ID Card Data Details" Language="C#" MasterPageFile="~/Admin.master" AutoEventWireup="true" CodeFile="DownlaodIDCardData.aspx.cs" Inherits="DownlaodIDCardData" %>

<%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit" TagPrefix="asp" %>

<%-- 1. Keep the 'head' content placeholder only for page-specific styles or scripts --%>
<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="Server">
</asp:Content>

<%-- 2. Move all HTML layout and UpdatePanels to the main body ContentPlaceHolder (Check your Admin.master for the exact ID, usually 'ContentPlaceHolder1' or 'MainContent') --%>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="Server">
    <div class="pcoded-main-container">
        <div class="pcoded-content">
            <div class="page-wrapper">
                <!-- [ Main Content ] start -->
                <div class="row">
                    <div class="col-sm-12">
                        <div class="card">
                            <div class="card-header">
                                <h5>Download ID Card Data Details</h5>
                            </div>
                            <div class="card-body">
                                <asp:ToolkitScriptManager ID="ToolkitScriptManager1" runat="server"></asp:ToolkitScriptManager>

                                <div class="row">
                                    <div class="col-sm-12">
                                        <asp:Label runat="server" ID="lbl_msg" Font-Size="Large" ForeColor="Red"></asp:Label>
                                    </div>
                                </div>

                                <div class="row">
                                    <div class="col-sm-2">
                                        <div class="form-group fill">
                                            <label>Select Year</label>
                                            <asp:DropDownList ID="ddl_session" class="form-control" runat="server" ClientIDMode="Static"></asp:DropDownList>
                                        </div>
                                    </div>
                                    <div class="col-md-2">
                                        <div class="form-group fill">
                                            <label>कक्षा<span class="text-danger">*</span></label>
                                            <asp:DropDownList ID="ddl_admissionclass" AutoPostBack="True" OnSelectedIndexChanged="ddl_admissionclass_SelectedIndexChanged" runat="server" CssClass="form-control"></asp:DropDownList>
                                        </div>
                                    </div>
                                    <div class="col-md-2">
                                        <div class="form-group fill">
                                            <label>सेमेस्टर<span class="text-danger">*</span></label>
                                            <asp:DropDownList ID="ddl_part" runat="server" CssClass="form-control">
                                                <asp:ListItem Value="1" Text="1"></asp:ListItem>
                                                <asp:ListItem Value="3" Text="3"></asp:ListItem>
                                                <asp:ListItem Value="5" Text="5"></asp:ListItem>
                                            </asp:DropDownList>
                                        </div>
                                    </div>
                                    <div class="col-md-3">
                                        <div class="form-group fill">
                                            <label>Search By Name</label>
                                            <asp:TextBox ID="txt_searchname" runat="server" CssClass="form-control"></asp:TextBox>
                                        </div>
                                    </div>
                                    <div class="col-sm-3">
                                        <asp:Button ID="btn_submit" ValidationGroup="g1" runat="server" Text="Search" class="btn btn-success btn-sm mt-3 has-ripple" OnClick="btn_submit_Click" />
                                        &nbsp;
                                        <asp:Button ID="btn_print" ValidationGroup="g1" runat="server" Text="Download Excel" Style="background-color: #000;" class="btn btn-success btn-sm mt-3 has-ripple" OnClick="btn_print_Click" />
                                        &nbsp;
                                        <asp:Button ID="btnDownloadPhoto" ValidationGroup="g1" runat="server" Text="Download Photos" OnClick="btnDownloadPhoto_Click" CssClass="btn btn-danger btn-sm mt-3 has-ripple" Style="margin: 5px" />
                                    </div>
                                </div>

                                <div style="overflow: auto; height: 1000px;">
                                    <asp:GridView runat="server" ID="gv_id_card_details"
                                        AutoGenerateColumns="False"
                                        EnableModelValidation="True"
                                        DataKeyNames="REGISTRATION_ID,STUDENT_NAME,DOB,FATHERNAME,PHOTOPATH"
                                        CssClass="text-uppercase"
                                        Width="100%"
                                        GridLines="Both"
                                        BorderStyle="Solid"
                                        BorderWidth="1px"
                                        BorderColor="#999999"
                                        CellPadding="6"
                                        EmptyDataText="No Records Found">
                                        <Columns>
                                            <asp:TemplateField HeaderText="SN">
                                                <ItemTemplate>
                                                    <%# Container.DataItemIndex + 1 %>
                                                </ItemTemplate>
                                                <HeaderStyle HorizontalAlign="Left" />
                                            </asp:TemplateField>
                                            <asp:BoundField DataField="REGISTRATION_ID" HeaderText="REG_ID" />

                                            <asp:TemplateField HeaderText="STUDENT NAME">
                                                <ItemTemplate>
                                                    <strong><%# Eval("STUDENT_NAME") %></strong>
                                                </ItemTemplate>
                                            </asp:TemplateField>

                                            <asp:TemplateField HeaderText="FATHER NAME">
                                                <ItemTemplate>
                                                    <strong><%# Eval("FATHERNAME") %></strong>
                                                </ItemTemplate>
                                            </asp:TemplateField>

                                            <asp:TemplateField HeaderText="CLASS WITH SEM">
                                                <ItemTemplate>
                                                    <strong><%# Eval("CourseName") %></strong>
                                                </ItemTemplate>
                                            </asp:TemplateField>

                                            <asp:TemplateField HeaderText="COURSE SHORT NAME">
                                                <ItemTemplate>
                                                    <strong><%# Eval("CourseShortname") %></strong>
                                                </ItemTemplate>
                                            </asp:TemplateField>


                                            <asp:TemplateField HeaderText="DOB">
                                                <ItemTemplate>
                                                    <strong><%# Eval("DOB") %></strong>
                                                </ItemTemplate>
                                            </asp:TemplateField>

                                            <asp:TemplateField HeaderText="BLOOD GROUP">
                                                <ItemTemplate>
                                                    <strong><%# Eval("BLOOD_GROUP") %></strong>
                                                </ItemTemplate>
                                            </asp:TemplateField>

                                            <asp:TemplateField HeaderText="MOBILE NUMBER">
                                                <ItemTemplate>
                                                    <strong><%# Eval("MOBILENO") %></strong>
                                                </ItemTemplate>
                                            </asp:TemplateField>

                                            <asp:TemplateField HeaderText="ADDRESS">
                                                <ItemTemplate>
                                                    <strong><%# Eval("ADDRESS") %></strong>
                                                </ItemTemplate>
                                            </asp:TemplateField>

                                            <asp:TemplateField HeaderText="SESSION">
                                                <ItemTemplate>
                                                    <strong><%# Eval("SESSION") %></strong>
                                                </ItemTemplate>
                                            </asp:TemplateField>

                                            <asp:TemplateField HeaderText="Photo">
                                                <ItemTemplate>
                                                    <asp:Label ID="lblPhotoPath" runat="server" Text='<%# Eval("PHOTOPATH") %>' ></asp:Label>
                                                </ItemTemplate>
                                            </asp:TemplateField>
                                        </Columns>
                                        <HeaderStyle BackColor="#2c3e50" ForeColor="White" Font-Bold="True" Height="45px" HorizontalAlign="Center" BorderStyle="Solid" BorderWidth="1px" />
                                        <RowStyle BackColor="#ffffff" HorizontalAlign="Center" BorderStyle="Solid" BorderWidth="1px" />
                                        <AlternatingRowStyle BackColor="#f2f2f2" BorderStyle="Solid" BorderWidth="1px" />
                                        <SelectedRowStyle BackColor="#007bff" ForeColor="White" Font-Bold="True" />
                                        <FooterStyle BackColor="#eaeaea" Font-Bold="True" />
                                        <PagerStyle BackColor="#34495e" ForeColor="White" HorizontalAlign="Center" />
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
