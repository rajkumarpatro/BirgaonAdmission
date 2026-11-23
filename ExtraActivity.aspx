<%@ Page Title="" Language="C#" MasterPageFile="~/Admin.master" AutoEventWireup="true" CodeFile="ExtraActivity.aspx.cs" Inherits="ExtraActivity" %>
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
                                <h5>Extra Activity</h5>
                            </div>
                            <div class="card-body">
                                <asp:UpdateProgress ID="UpdateProgress1" runat="server">
                                    <ProgressTemplate>
                                        <img src="assets/images/loading.gif" style="left: 50%; top: 10%; position: absolute;" alt="Loading..." />
                                    </ProgressTemplate>
                                </asp:UpdateProgress>
                                <asp:ToolkitScriptManager ID="ToolkitScriptManager1" runat="server"></asp:ToolkitScriptManager>

                                <div class="row">

                                    <div class="col-sm-12">
                                        <div class="form-group fill">
                                            <label>Category <span class="text-danger">*</span></label>
                                            <asp:DropDownList ID="ddl_category" runat="server" CssClass="form-control"></asp:DropDownList>
                                            <asp:RequiredFieldValidator ID="RequiredFieldValidator2" ForeColor="Red" runat="server" ErrorMessage="कृपया वर्ग चुनिये" ControlToValidate="ddl_category" ValidationGroup="g1" Display="Dynamic" Text="कृपया वर्ग चुनिये" InitialValue="0"></asp:RequiredFieldValidator>
                                            
                                        </div>
                                    </div>
                                </div>

                                <div class="row">

                                    <div class="col-md-12">
                                        <div class="form-group fill">
                                            <asp:Label ID="lbl_id" runat="server" Visible="false"></asp:Label>
                                            <label>Activity<span class="text-danger">*</span></label>
                                            <asp:TextBox ID="txt_name" runat="server" class="form-control text-capitalize" autocomplete="off" TextMode="MultiLine"></asp:TextBox>
                                            
                                            <%--  <asp:FilteredTextBoxExtender ID="txt_name_FilteredTextBoxExtender" runat="server" Enabled="True" TargetControlID="txt_name" ValidChars="abcdefghijklmnopqrstuvwxyz ABCDEFGHIJKLMNOPQRSTUVWXYZ-1234567890.()+-*">
                                        </asp:FilteredTextBoxExtender>--%>
                                            <asp:RequiredFieldValidator ID="RequiredFieldValidator17" ForeColor="Red" runat="server" ErrorMessage="Please Enter Subject Name" ControlToValidate="txt_name" ValidationGroup="g1" Display="Dynamic" Text="Please Enter Category"></asp:RequiredFieldValidator>
                                        </div>
                                    </div>
                                </div>

                                <div class="row">

                                    <div class="col-md-3">
                                        <div class="form-group fill">
                                            <label>Mark<span class="text-danger">*</span></label>
                                            <asp:TextBox ID="txt_mark" runat="server" class="form-control text-capitalize" autocomplete="off"></asp:TextBox>
                                            
                                            <asp:FilteredTextBoxExtender ID="txt_name_FilteredTextBoxExtender" runat="server" Enabled="True" TargetControlID="txt_mark" ValidChars="1234567890.()+-*">
                                            </asp:FilteredTextBoxExtender>
                                            <asp:RequiredFieldValidator ID="RequiredFieldValidator1" ForeColor="Red" runat="server" ErrorMessage="Please Enter Subject Name" ControlToValidate="txt_mark" ValidationGroup="g1" Display="Dynamic" Text="Please Enter Mark"></asp:RequiredFieldValidator>
                                        </div>
                                    </div>

                                    <div class="col-sm-2">
                                        <asp:Button ID="btn_submit" ValidationGroup="g1" runat="server" Text="Submit" class="btn btn-success btn-sm mt-3 has-ripple" OnClick="btn_submit_Click" />
                                    </div>

                                </div>

                                <div class="row">
                                    <div class="col-md-12">

                                        <asp:GridView ID="grid_product" runat="server" Width="100%" AutoGenerateColumns="False" DataKeyNames="EA_ID,EA_CAT_ID" CssClass="text-uppercase" CellPadding="3" EnableModelValidation="True" ForeColor="Black" GridLines="Vertical" BackColor="White" BorderColor="#999999" BorderStyle="Solid" BorderWidth="1px">
                                            <AlternatingRowStyle BackColor="#CCCCCC" />
                                            <Columns>
                                                <asp:TemplateField HeaderText="SN">
                                                    <ItemTemplate>
                                                        <%# Container.DataItemIndex + 1 %>
                                                    </ItemTemplate>
                                                    <HeaderStyle HorizontalAlign="Left" />
                                                </asp:TemplateField>
                                                <asp:BoundField DataField="EA_ID" HeaderText="EA_ID" Visible="False" />
                                                <asp:BoundField DataField="EA_CAT_ID" HeaderText="EA_CAT_ID" Visible="False" />
                                                <asp:BoundField DataField="EA_CAT_NAME" HeaderText="Category Name" />
                                                <asp:BoundField DataField="EA_NAME" HeaderText="Activity Name" />
                                                <asp:BoundField DataField="EA_MARKS" HeaderText="Marks" />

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
            </div>
        </div>
    </div>
</asp:Content>

