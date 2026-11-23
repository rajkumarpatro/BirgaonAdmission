<%@ Page Title="" Language="C#" MasterPageFile="~/Admin.master" AutoEventWireup="true" CodeFile="SubjectCourseMapping.aspx.cs" Inherits="Dashboard" %>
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
                                        <h5>Subject Course Mapping</h5>
                                    </div>
                                    <div class="card-body">
                                        <asp:UpdateProgress ID="UpdateProgress1" runat="server">
                                            <ProgressTemplate>
                                                <img src="assets/images/loading.gif" style="left: 50%; top: 10%; position: absolute;" alt="Loading..." />
                                            </ProgressTemplate>
                                        </asp:UpdateProgress>
                                        
                                        <div class="row">
                                            <div class="col-sm-2">
                                                <div class="form-group fill">
                                                    <asp:DropDownList ID="ddl_admissionclasstype" runat="server" CssClass="form-control" AutoPostBack="True" OnSelectedIndexChanged="ddl_admissionclasstype_SelectedIndexChanged"></asp:DropDownList>

                                                    <label>Class Type<span class="text-danger">*</span></label>
                                                </div>
                                            </div>
                                            <div class="col-md-2">
                                                <div class="form-group fill">
                                                    <asp:DropDownList ID="ddl_admissionclass" runat="server" CssClass="form-control" AutoPostBack="True" OnSelectedIndexChanged="ddl_admissionclass_SelectedIndexChanged"></asp:DropDownList>

                                                    <label>Select Course<span class="text-danger">*</span></label>
                                                </div>
                                            </div>
                                            <%-- <div class="col-sm-2">
                                            <div class="form-group fill">
                                                <asp:DropDownList ID="ddl_part" runat="server" CssClass="form-control">
                                                </asp:DropDownList>
                                                
                                                <label>Part<span class="text-danger">*</span></label>
                                            </div>
                                        </div>--%>
                                        </div>
                                        <div class="row">
                                            <div class="col-md-6">
                                                <h5>Subjects</h5>
                                                <asp:GridView runat="server" EnableModelValidation="True" AutoGenerateColumns="False" CssClass="table table-hover" ID="gv_allsubjects" DataKeyNames="SubjectId">
                                                    <Columns>
                                                        <asp:TemplateField HeaderText="SN">
                                                            <ItemTemplate>
                                                                <%# Container.DataItemIndex + 1 %>
                                                            </ItemTemplate>
                                                            <HeaderStyle HorizontalAlign="Left" />
                                                        </asp:TemplateField>
                                                        <asp:BoundField DataField="SubjectId" HeaderText="SubjectId" Visible="False"></asp:BoundField>
                                                        <asp:BoundField DataField="SubjectName" HeaderText="Subject"></asp:BoundField>
                                                        <asp:TemplateField HeaderText="Add">
                                                            <ItemTemplate>
                                                                <asp:ImageButton runat="server" runat="server" ID="img_add" Height="16px" ImageUrl="~/assets/images/add.png" OnClick="img_add_Click"></asp:ImageButton>
                                                            </ItemTemplate>
                                                        </asp:TemplateField>
                                                    </Columns>
                                                </asp:GridView>
                                            </div>
                                            <div class="col-md-6">
                                                <h5>Subjects in Selected Course</h5>
                                                <asp:GridView runat="server" EnableModelValidation="True" AutoGenerateColumns="False" CssClass="table table-hover" ID="gv_coursesubject" DataKeyNames="SubjectId">
                                                    <Columns>
                                                        <asp:TemplateField HeaderText="SN">
                                                            <ItemTemplate>
                                                                <%# Container.DataItemIndex + 1 %>
                                                            </ItemTemplate>
                                                            <HeaderStyle HorizontalAlign="Left" />
                                                        </asp:TemplateField>
                                                        <asp:BoundField DataField="SubjectId" HeaderText="SubjectId" Visible="False"></asp:BoundField>
                                                        <asp:BoundField DataField="SubjectName" HeaderText="Subject"></asp:BoundField>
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

