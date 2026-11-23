<%@ Page Title="" Language="C#" MasterPageFile="~/Admin.master" AutoEventWireup="true" CodeFile="AECSubjectMapping.aspx.cs" Inherits="AECSubjectMapping" %>

<%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit" TagPrefix="asp" %>
<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="Server">
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="Server">
    <%--<asp:UpdatePanel ID="UpdatePanel1" runat="server">
        <ContentTemplate>--%>
    <div class="pcoded-main-container">
        <div class="pcoded-content">
            <div class="page-wrapper">

                <!-- [ Main Content ] start -->
                <div class="row">
                    <!-- [ horizontal-layout ] start -->
                    <div class="col-sm-12">
                        <div class="card">
                            <div class="card-header">
                                <h5>AEC Subject Course Mapping</h5>
                            </div>
                            <div class="card-body">
                                <asp:UpdateProgress ID="UpdateProgress1" runat="server">
                                    <ProgressTemplate>
                                        <img src="assets/images/loading.gif" style="left: 50%; top: 10%; position: absolute;" alt="Loading..." />
                                    </ProgressTemplate>
                                </asp:UpdateProgress>

                                <div class="row">

                                    <div class="col-md-2">
                                        <div class="form-group fill">
                                            <label>Select Stream<span class="text-danger">*</span></label>
                                            <asp:DropDownList ID="ddl_admissionclass" class="form-control text-capitalize" runat="server" AutoPostBack="True" OnSelectedIndexChanged="ddl_admissionclass_SelectedIndexChanged">
                                                <asp:ListItem Value="0" Text="Select"></asp:ListItem>
                                                <asp:ListItem Value="B.A." Text="B.A."></asp:ListItem>
                                                <asp:ListItem Value="B.SC." Text="B.SC."></asp:ListItem>
                                                <asp:ListItem Value="B.COM." Text="B.COM."></asp:ListItem>
                                            </asp:DropDownList>

                                        </div>
                                    </div>
                                    <div class="col-md-2">
                                        <div class="form-group fill">
                                            <label>Select Semester<span class="text-danger">*</span></label>
                                            <asp:DropDownList ID="ddl_part" class="form-control text-capitalize" runat="server" AutoPostBack="True" OnSelectedIndexChanged="ddl_semester_SelectedIndexChanged">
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

                                </div>
                                <div class="row">
                                    <div class="col-md-6">
                                        <h5>AEC Subjects</h5>
                                        <asp:GridView runat="server" EnableModelValidation="True" AutoGenerateColumns="False" CssClass="table table-hover" ID="gv_allsubjects" DataKeyNames="SubjectId">
                                            <Columns>
                                                <asp:TemplateField HeaderText="SN">
                                                    <ItemTemplate>
                                                        <%# Container.DataItemIndex + 1 %>
                                                    </ItemTemplate>
                                                    <HeaderStyle HorizontalAlign="Left" />
                                                </asp:TemplateField>
                                                <asp:BoundField DataField="SubjectId" HeaderText="SubjectId" Visible="False"></asp:BoundField>
                                                <asp:BoundField DataField="SubjectName" HeaderText="AEC Subject"></asp:BoundField>
                                                <asp:TemplateField HeaderText="Add">
                                                    <ItemTemplate>
                                                        <asp:ImageButton runat="server" runat="server" ID="img_add" Height="16px" ImageUrl="~/assets/images/add.png" OnClick="img_add_Click"></asp:ImageButton>
                                                    </ItemTemplate>
                                                </asp:TemplateField>
                                            </Columns>
                                        </asp:GridView>
                                    </div>
                                    <div class="col-md-6">
                                        <h5>AEC Subjects in Selected Course</h5>
                                        <asp:GridView runat="server" EnableModelValidation="True" AutoGenerateColumns="False" CssClass="table table-hover" ID="gv_coursesubject" DataKeyNames="SubjectId">
                                            <Columns>
                                                <asp:TemplateField HeaderText="SN">
                                                    <ItemTemplate>
                                                        <%# Container.DataItemIndex + 1 %>
                                                    </ItemTemplate>
                                                    <HeaderStyle HorizontalAlign="Left" />
                                                </asp:TemplateField>
                                                <asp:BoundField DataField="SubjectId" HeaderText="SubjectId" Visible="False"></asp:BoundField>
                                                <asp:BoundField DataField="SubjectName" HeaderText="AEC Subject"></asp:BoundField>
                                                <asp:TemplateField HeaderText="Remove">
                                                    <ItemTemplate>
                                                        <asp:ImageButton runat="server" runat="server" ID="img_remove" Height="16px" ImageUrl="~/assets/images/remove.png" OnClick="img_remove_Click"></asp:ImageButton>
                                                    </ItemTemplate>
                                                </asp:TemplateField>
                                            </Columns>
                                        </asp:GridView>
                                        <asp:ToolkitScriptManager ID="ToolkitScriptManager1" runat="server">
                                        </asp:ToolkitScriptManager>
                                    </div>
                                </div>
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

