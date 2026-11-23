<%@ Page Title="" Language="C#" MasterPageFile="~/Admin.master" AutoEventWireup="true" CodeFile="ExamSummary.aspx.cs" Inherits="ExamSummary" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="Server">
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="Server">
    <div class="pcoded-main-container">
        <div class="pcoded-content">
            <div class="page-wrapper">
                <div class="card">
                    <div class="card-body">
                        <!-- [ Main Content ] start -->
                        <div class="row">
                            <div class="col-sm-9">
                                <h5>Exam Summary</h5>
                            </div>
                            <div class="col-sm-3">
                                <div class="form-group fill">
                                    <label>Select Year<span class="text-danger"></span></label>
                                    <asp:DropDownList ID="ddl_session" class="form-control" runat="server" AutoPostBack="true" ClientIDMode="Static" OnSelectedIndexChanged="ddl_session_SelectedIndexChanged"></asp:DropDownList>
                                </div>
                            </div>
                        </div>
                        
                        <div class="row">
                            <!-- [ horizontal-layout ] start -->

                            <div class="col-sm-12">
                                <div class="table-responsive">
                                <asp:GridView runat="server" EnableModelValidation="True" EmptyDataText="No Records Found" AutoGenerateColumns="False" CssClass="table table-hover mb-0" ShowFooter="true" ID="gv_classwiseadmited">
                                    <Columns>
                                        <asp:TemplateField HeaderText="SN">
                                            <ItemTemplate>
                                                <%# Container.DataItemIndex + 1 %>
                                            </ItemTemplate>
                                            <HeaderStyle HorizontalAlign="Left" />
                                        </asp:TemplateField>
                                        <asp:BoundField DataField="CourseName" HeaderText="COURSE_NAME"></asp:BoundField>
                                        <asp:BoundField DataField="PART" HeaderText="PART"></asp:BoundField>
                                        <asp:TemplateField HeaderText="REGULAR">
                                            <ItemTemplate>
                                                <h5><a href="ExamDetails.aspx?st=REGULAR&c=<%# Eval("COURSE") %>&p=<%# Eval("PART") %>&y=<%# Eval("REGISTRATION_YEAR") %>" class="badge badge-pill badge-primary"><%# Eval("REGULAR") %></a></h5>
                                            </ItemTemplate>
                                            <HeaderStyle HorizontalAlign="Left" />
                                        </asp:TemplateField>
                                        <asp:TemplateField HeaderText="PRIVATE">
                                            <ItemTemplate>
                                                <h5><a href="ExamDetails.aspx?st=PRIVATE&c=<%# Eval("COURSE") %>&p=<%# Eval("PART") %>&y=<%# Eval("REGISTRATION_YEAR") %>" class="badge badge-pill badge-warning"><%# Eval("PRIVATE") %></a></h5>
                                            </ItemTemplate>
                                            <HeaderStyle HorizontalAlign="Left" />
                                        </asp:TemplateField>
                                        <asp:TemplateField HeaderText="EX">
                                            <ItemTemplate>
                                                <h5><a href="ExamDetails.aspx?st=EX STUDENT&c=<%# Eval("COURSE") %>&p=<%# Eval("PART") %>&y=<%# Eval("REGISTRATION_YEAR") %>" class="badge badge-pill badge-success"><%# Eval("EX") %></a></h5>
                                            </ItemTemplate>
                                            <HeaderStyle HorizontalAlign="Left" />
                                        </asp:TemplateField>
                                        <asp:TemplateField HeaderText="SUPPLEMENTARY">
                                            <ItemTemplate>
                                                <h5><a href="ExamDetails.aspx?st=SUPPLEMENTARY&c=<%# Eval("COURSE") %>&p=<%# Eval("PART") %>&y=<%# Eval("REGISTRATION_YEAR") %>" class="badge badge-pill badge-danger"><%# Eval("SUPPLEMENTARY") %></a></h5>
                                            </ItemTemplate>
                                            <HeaderStyle HorizontalAlign="Left" />
                                        </asp:TemplateField>
                                        <asp:TemplateField HeaderText="TOTAL">
                                            <ItemTemplate>
                                                <h5><a href="ExamDetails.aspx?st=TOTAL&c=<%# Eval("COURSE") %>&p=<%# Eval("PART") %>&y=<%# Eval("REGISTRATION_YEAR") %>" class="badge badge-pill badge-dark"><%# Eval("TOTAL") %></a></h5>
                                            </ItemTemplate>
                                            <HeaderStyle HorizontalAlign="Left" />
                                        </asp:TemplateField>
                                        <%--<asp:BoundField DataField="REGISTRATIONS" HeaderText="REGISTRATIONS"></asp:BoundField>--%>
                                    </Columns>
                                </asp:GridView>
                                    </div>
                            </div>
                        </div>
                    </div>



                </div>
                <!-- [ horizontal-layout ] end -->
            </div>
            <!-- [ Main Content ] end -->

        </div>
    </div>

</asp:Content>

