<%@ Page Title="" Language="C#" MasterPageFile="~/Admin.master" AutoEventWireup="true" CodeFile="VACSubjectMaster.aspx.cs" Inherits="VACSubjectMaster" %>

<%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit" TagPrefix="asp" %>
<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="Server">
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="Server">

    <div class="pcoded-main-container">
        <div class="pcoded-content">
            <div class="page-wrapper">

                <!-- [ Main Content ] start -->
                <asp:UpdatePanel ID="UpdatePanel1" runat="server">
                    <ContentTemplate>
                        <div class="row">
                            <!-- [ horizontal-layout ] start -->
                            <div class="col-sm-12">
                                <div class="card">
                                    <div class="card-header">
                                        <h5>VAC Subject Master</h5>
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
                                                    <label>VAC Subject<span class="text-danger">*</span></label>
                                                    <asp:Label ID="lbl_id" runat="server" Visible="false"></asp:Label>
                                                    <asp:TextBox ID="txt_name" runat="server" CssClass="form-control" autocomplete="off"></asp:TextBox>

                                                    <asp:FilteredTextBoxExtender ID="txt_name_FilteredTextBoxExtender" runat="server" Enabled="True" TargetControlID="txt_name" ValidChars="abcdefghijklmnopqrstuvwxyz ABCDEFGHIJKLMNOPQRSTUVWXYZ-1234567890.()+-*">
                                                    </asp:FilteredTextBoxExtender>
                                                    <asp:RequiredFieldValidator ID="RequiredFieldValidator17" ForeColor="Red" runat="server" ErrorMessage="Please Enter Subject Name" ControlToValidate="txt_name" ValidationGroup="g1" Display="Dynamic" Text="Please Enter Subject Name"></asp:RequiredFieldValidator>
                                                </div>
                                            </div>
                                            <div class="col-md-2">
                                                <div class="form-group fill">
                                                    <label>Select Semester<span class="text-danger">*</span></label>
                                                    <asp:DropDownList ID="ddl_part" class="form-control text-capitalize" runat="server">
                                                        <asp:ListItem Value="1" Text="1"></asp:ListItem>
                                                        <asp:ListItem Value="2" Text="2"></asp:ListItem>
                                                        <asp:ListItem Value="3" Text="3"></asp:ListItem>
                                                        <asp:ListItem Value="4" Text="4"></asp:ListItem>
                                                        <asp:ListItem Value="5" Text="5"></asp:ListItem>
                                                        <asp:ListItem Value="6" Text="6"></asp:ListItem>
                                                        <asp:ListItem Value="7" Text="7"></asp:ListItem>
                                                        <asp:ListItem Value="8" Text="8"></asp:ListItem>
                                                    </asp:DropDownList>
                                                </div>
                                            </div>



                                            <div class="col-sm-2">
                                                <asp:Button ID="btn_submit" ValidationGroup="g1" runat="server" Text="Submit" class="btn btn-success btn-sm mt-3 has-ripple" OnClick="btn_submit_Click" />
                                            </div>


                                            <div class="col-md-2">
                                                <div class="form-group fill">
                                                    <label style="font-weight:700;color:#e10101;">Search<span class="text-danger">*</span></label>
                                                    <asp:DropDownList ID="ddl_search" class="form-control text-capitalize" runat="server">
                                                        <asp:ListItem Value="1" Text="1"></asp:ListItem>
                                                        <asp:ListItem Value="2" Text="2"></asp:ListItem>
                                                        <asp:ListItem Value="3" Text="3"></asp:ListItem>
                                                        <asp:ListItem Value="4" Text="4"></asp:ListItem>
                                                        <asp:ListItem Value="5" Text="5"></asp:ListItem>
                                                        <asp:ListItem Value="6" Text="6"></asp:ListItem>
                                                        <asp:ListItem Value="7" Text="7"></asp:ListItem>
                                                        <asp:ListItem Value="8" Text="8"></asp:ListItem>
                                                    </asp:DropDownList>
                                                </div>
                                            </div>
                                            <div class="col-sm-2">
                                                <asp:Button ID="btn_search" runat="server" Text="Search" class="btn btn-primary btn-sm mt-3 has-ripple" OnClick="btn_search_Click" />
                                            </div>
                                        </div>
                                        <div class="row">
                                            <div class="col-md-12">

                                                <asp:GridView ID="grid_product" runat="server" Width="100%" AutoGenerateColumns="False" DataKeyNames="SUBJECTID,Part" CssClass="text-uppercase" CellPadding="3" EnableModelValidation="True" ForeColor="Black" GridLines="Vertical" BackColor="White" BorderColor="#999999" BorderStyle="Solid" BorderWidth="1px">
                                                    <AlternatingRowStyle BackColor="#CCCCCC" />
                                                    <Columns>
                                                        <asp:TemplateField HeaderText="SN">
                                                            <ItemTemplate>
                                                                <%# Container.DataItemIndex + 1 %>
                                                            </ItemTemplate>
                                                            <HeaderStyle HorizontalAlign="Left" />
                                                        </asp:TemplateField>
                                                        <asp:BoundField DataField="SUBJECTID" HeaderText="SUBJECTID" Visible="False" />
                                                        <asp:BoundField DataField="SUBJECTNAME" HeaderText="VAC SUBJECT" />
                                                        <asp:TemplateField HeaderText="Enable_Disable">
                                                            <ItemTemplate>
                                                                <asp:LinkButton runat="server" ID="lnk_enabledisable" Text='<%# Eval("ENABLE") %>' OnClick="lnk_enabledisable_Click"></asp:LinkButton>
                                                            </ItemTemplate>
                                                        </asp:TemplateField>
                                                        <asp:BoundField DataField="Part" HeaderText="SEMESTER" />
                                                        <asp:TemplateField HeaderText="Edit" ItemStyle-HorizontalAlign="Center">
                                                            <ItemTemplate>
                                                                <asp:ImageButton ID="imgbtn_edit" runat="server" ImageUrl="~/assets/images/edit.png" Style="height: 16px" OnClick="imgbtn_edit_Click" />
                                                            </ItemTemplate>
                                                            <ItemStyle HorizontalAlign="Center" />
                                                        </asp:TemplateField>
                                                        <asp:TemplateField HeaderText="Delete" ItemStyle-HorizontalAlign="Center" Visible="false">
                                                            <ItemTemplate>
                                                                <asp:ImageButton ID="imgbtn_delete" runat="server"
                                                                    ImageUrl="~/assets/images/delete.png" OnClick="imgbtn_delete_Click"
                                                                    OnClientClick="return confirm('Do you want to delete this detail? ');" />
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
                    </ContentTemplate>
                </asp:UpdatePanel>
            </div>
        </div>
    </div>

</asp:Content>

