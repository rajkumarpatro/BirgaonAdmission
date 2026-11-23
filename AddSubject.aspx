<%@ Page Title="" Language="C#" MasterPageFile="~/Admin.master" AutoEventWireup="true" CodeFile="AddSubject.aspx.cs" Inherits="AddSubject" %>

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
                                <h5>Pre Course Master for Admission</h5>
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
                                            <asp:Label ID="lbl_id" runat="server" Visible="false"></asp:Label>
                                            <label>Course <span class="text-danger">*</span></label>
                                            <asp:TextBox ID="txt_name" runat="server" class="form-control text-capitalize" autocomplete="off"></asp:TextBox>
                                            
                                            <asp:FilteredTextBoxExtender ID="txt_name_FilteredTextBoxExtender" runat="server" Enabled="True" TargetControlID="txt_name" ValidChars="abcdefghijklmnopqrstuvwxyz ABCDEFGHIJKLMNOPQRSTUVWXYZ-1234567890.()+-*">
                                            </asp:FilteredTextBoxExtender>
                                            <asp:RequiredFieldValidator ID="RequiredFieldValidator17" ForeColor="Red" runat="server" ErrorMessage="Please Enter Subject Name" ControlToValidate="txt_name" ValidationGroup="g1" Display="Dynamic" Text="Please Enter Subject Name"></asp:RequiredFieldValidator>
                                        </div>
                                    </div>

                                    <div class="col-md-3">
                                        <div class="form-group fill">
                                            <label>Course Type<span class="text-danger">*</span></label>
                                            <asp:DropDownList ID="ddl_coursetype" class="form-control text-capitalize" runat="server">
                                                <asp:ListItem Value="0" Text="Select"></asp:ListItem>
                                                <asp:ListItem Value="UG" Text="UG"></asp:ListItem>
                                                <asp:ListItem Value="PG" Text="PG"></asp:ListItem>
                                            </asp:DropDownList>
                                            
                                            <asp:RequiredFieldValidator ID="RequiredFieldValidator16" ForeColor="Red" runat="server" ErrorMessage="Please Enter User type" ControlToValidate="ddl_coursetype" ValidationGroup="g1" Display="Dynamic" Text="Please Select Course Type" InitialValue="0"> </asp:RequiredFieldValidator>
                                        </div>
                                    </div>


                                    <div class="col-sm-2">
                                        <asp:Button ID="btn_submit" ValidationGroup="g1" runat="server" Text="Submit" class="btn btn-success btn-sm mt-3 has-ripple" OnClick="btn_submit_Click" />
                                    </div>

                                </div>
                                <div class="row">
                                    <div class="col-md-12">

                                        <asp:GridView ID="grid_product" runat="server" Width="100%" AutoGenerateColumns="False" DataKeyNames="PRESUBJECT_ID" CssClass="text-uppercase" CellPadding="3" EnableModelValidation="True" ForeColor="Black" GridLines="Vertical" BackColor="White" BorderColor="#999999" BorderStyle="Solid" BorderWidth="1px">
                                            <AlternatingRowStyle BackColor="#CCCCCC" />
                                            <Columns>
                                                <asp:TemplateField HeaderText="SN">
                                                    <ItemTemplate>
                                                        <%# Container.DataItemIndex + 1 %>
                                                    </ItemTemplate>
                                                    <HeaderStyle HorizontalAlign="Left" />
                                                </asp:TemplateField>
                                                <asp:BoundField DataField="PRESUBJECT_ID" HeaderText="PRESUBJECT_ID" Visible="False" />
                                                <asp:BoundField DataField="PRESUBJECT_NAME" HeaderText="Subject Name" />
                                                <asp:BoundField DataField="COURSE_TYPE" HeaderText="Course" />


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

