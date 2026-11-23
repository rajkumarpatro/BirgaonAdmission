<%@ Page Title="" Language="C#" MasterPageFile="~/Admin.master" AutoEventWireup="true" CodeFile="EditPrivateApplication.aspx.cs" Inherits="EditPrivateApplication" %>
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
                                <h5>Edit Private Application</h5>
                            </div>
                            <div class="card-body">
                                <asp:UpdateProgress ID="UpdateProgress1" runat="server">
                                    <ProgressTemplate>
                                        <img src="assets/images/loading.gif" style="left: 50%; top: 10%; position: absolute;" alt="Loading..." />
                                    </ProgressTemplate>
                                </asp:UpdateProgress>
                                <asp:ToolkitScriptManager ID="ToolkitScriptManager1" runat="server"></asp:ToolkitScriptManager>
                                <div class="row">
                                    <div class="col-md-3">
                                        <div class="form-group fill">
                                            <label>कक्षा<span class="text-danger">*</span></label>
                                            <asp:DropDownList ID="ddl_admissionclass" AutoPostBack="True" OnSelectedIndexChanged="ddl_admissionclass_SelectedIndexChanged" runat="server" CssClass="form-control"></asp:DropDownList>
                                            
                                        </div>
                                    </div>
                                    <div class="col-md-3">
                                        <div class="form-group fill">
                                            <label>सेमेस्टर<span class="text-danger">*</span></label>
                                            <asp:DropDownList ID="ddl_part" runat="server" CssClass="form-control"></asp:DropDownList>
                                            
                                        </div>
                                    </div>
                                    <div class="col-md-4">
                                        <div class="form-group fill">
                                            <label>Search By Name/Registration Id<span class="text-danger"></span></label>
                                            <asp:TextBox ID="txt_searchname" runat="server" CssClass="form-control"></asp:TextBox>
                                            
                                        </div>
                                    </div>
                                    <div class="col-sm-2">
                                        <asp:Button ID="btn_submit" ValidationGroup="g1" runat="server" Text="Search" class="btn btn-success btn-sm mt-3 has-ripple" OnClick="btn_submit_Click" />
                                    </div>
                                </div>
                                <div style="overflow: auto; height: 1000px;">
                                    <asp:GridView runat="server" EnableModelValidation="True" ID="gv_admission" BackColor="White" BorderColor="#999999" BorderStyle="Solid"
                                        BorderWidth="1px" CellPadding="3" ForeColor="Black" GridLines="Vertical" CssClass="text-uppercase" AutoGenerateColumns="False" Width="100%" DataKeyNames="REGISTRATION_ID">
                                        <AlternatingRowStyle BackColor="#CCCCCC" />
                                        <Columns>

                                            <asp:BoundField DataField="REGISTRATION_ID" HeaderText="REG_ID"></asp:BoundField>
                                            <asp:BoundField DataField="STUDENT_NAME" HeaderText="STUDENT_NAME"></asp:BoundField>
                                            <asp:BoundField DataField="FATHERNAME" HeaderText="FATHERNAME"></asp:BoundField>
                                            <asp:BoundField DataField="MOTHERNAME" HeaderText="MOTHERNAME"></asp:BoundField>
                                            <asp:BoundField DataField="DOB" HeaderText="DOB"></asp:BoundField>
                                            <asp:TemplateField HeaderText="EDIT" ItemStyle-HorizontalAlign="Center">
                                                <ItemTemplate>
                                                    <asp:LinkButton ID="lnk_edit" runat="server" OnClick="lnk_edit_Click">Edit</asp:LinkButton>
                                                </ItemTemplate>
                                                <ItemStyle HorizontalAlign="Center" />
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
            </div>
        </div>
    </div>


</asp:Content>

