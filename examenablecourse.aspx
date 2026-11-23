<%@ Page Title="" Language="C#" MasterPageFile="~/Admin.master" AutoEventWireup="true" CodeFile="examenablecourse.aspx.cs" Inherits="examenablecourse" %>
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
                                <h5>Enable Disable Course (Private Students)</h5>
                            </div>
                            <div class="card-body">
                                <asp:UpdateProgress ID="UpdateProgress1" runat="server">
                                    <ProgressTemplate>
                                        <img src="assets/images/loading.gif" style="left: 50%; top: 10%; position: absolute;" alt="Loading..." />
                                    </ProgressTemplate>
                                </asp:UpdateProgress>
                                <asp:ToolkitScriptManager ID="ToolkitScriptManager1" runat="server"></asp:ToolkitScriptManager>
                                <div class="row">
                                    <div class="col-md-2">
                                        <div class="md-input-wrapper">
                                            <label>Class Type<span class="text-danger">*</span></label>
                                            <asp:DropDownList ID="ddl_admissionclasstype" runat="server" class="form-control" ClientIDMode="Static">
                                                <asp:ListItem Text="UG" Value="UG"></asp:ListItem>
                                                <asp:ListItem Text="PG" Value="PG"></asp:ListItem>
                                            </asp:DropDownList>
                                            
                                        </div>
                                    </div>
                                    <div class="col-md-2">
                                        <div class="md-input-wrapper">
                                            <label>Year/Sem<span class="text-danger">*</span></label>
                                            <asp:DropDownList ID="ddl_part" runat="server" class="form-control" ClientIDMode="Static">
                                                <asp:ListItem Text="1" Value="1"></asp:ListItem>
                                                <asp:ListItem Text="2" Value="2"></asp:ListItem>
                                                <asp:ListItem Text="3" Value="3"></asp:ListItem>
                                                <asp:ListItem Text="4" Value="4"></asp:ListItem>
                                                <asp:ListItem Text="5" Value="5"></asp:ListItem>
                                                <asp:ListItem Text="6" Value="6"></asp:ListItem>
                                                <asp:ListItem Text="7" Value="7"></asp:ListItem>
                                            </asp:DropDownList>
                                            
                                        </div>
                                    </div>
                                    <div class="col-sm-4">

                                        <asp:Button ID="btn_enable_all" ValidationGroup="g1" runat="server" Text="Enable All" class="btn btn-success btn-sm mt-3 has-ripple" OnClick="btn_enable_all_Click" />&nbsp;
                                            
                                                <asp:Button ID="btn_disable_all" runat="server" Text="Disable All" class="btn btn-danger btn-sm mt-3 has-ripple" OnClick="btn_disable_all_Click" />

                                    </div>
                                </div>
                                <div class="row">
                                    <div class="col-md-12">
                                        <asp:GridView runat="server" EnableModelValidation="True" ID="gv_enbale" DataKeyNames="EXAM_COURSE_ID" BackColor="White" BorderColor="#999999" BorderStyle="Solid" BorderWidth="1px" CellPadding="3" ForeColor="Black" GridLines="Vertical" CssClass="text-uppercase" AutoGenerateColumns="False" Width="100%">
                                    <AlternatingRowStyle BackColor="#CCCCCC" />
                                    <Columns>
                                        <asp:BoundField DataField="COURSE_NAME" HeaderText="Course"></asp:BoundField>
                                        <asp:BoundField DataField="PART" HeaderText="Part"></asp:BoundField>
                                        <asp:BoundField DataField="COURSE_TYPE" HeaderText="Type"></asp:BoundField>
                                        <%--<asp:BoundField DataField="CourseEnable" HeaderText="Enable"></asp:BoundField>--%>
                                        <asp:TemplateField HeaderText="Enable_Disable">
                                            <ItemTemplate>
                                                <asp:LinkButton runat="server" ID="lnk_enabledisable" Text='<%# Eval("ENABLE") %>' OnClick="lnk_enabledisable_Click"></asp:LinkButton>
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
                </div>
            </div>
        </div>
    </div>
</asp:Content>

