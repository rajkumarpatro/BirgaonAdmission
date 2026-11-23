<%@ Page Title="TC Details" Language="C#" MasterPageFile="~/Admin.master" AutoEventWireup="true" CodeFile="DateWiseTcDetails.aspx.cs" Inherits="DateWiseTcDetails" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="Server">
</asp:Content>

<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="Server">
    <div class="pcoded-main-container">
        <div class="pcoded-content">
            <div class="page-wrapper">
                <div class="row">
                    <div class="col-sm-12">
                        <div class="card">
                            <div class="card-header">
                                <h5>Student TC/CC Issued List</h5>
                            </div>
                            <div class="card-body">
                                <div class="table-responsive">
                                    <asp:GridView ID="grid_tc_details" runat="server" AutoGenerateColumns="False" 
                                        CssClass="table table-striped table-bordered text-uppercase" Width="100%">
                                        <Columns>
                                            <asp:TemplateField HeaderText="SN">
                                                <ItemTemplate>
                                                    <%# Container.DataItemIndex + 1 %>
                                                </ItemTemplate>
                                                <HeaderStyle Width="50px" />
                                            </asp:TemplateField>

                                            <asp:BoundField DataField="REGISTRATION_ID" HeaderText="REG ID" />
                                            <asp:BoundField DataField="STUDENT_NAME" HeaderText="STUDENT NAME" />
                                            <asp:BoundField DataField="FATHERNAME" HeaderText="FATHER NAME" />
                                            <asp:BoundField DataField="CLASS_WITH_SEM" HeaderText="CLASS WITH SEM & SESSION" />
                                            <asp:BoundField DataField="DOB" HeaderText="DOB" />

                                            <%-- Print Action Button --%>
                                            <asp:TemplateField HeaderText="ACTION">
                                                <ItemTemplate>
                                                    <a href='PrintTc.aspx?ids=<%# Eval("REGISTRATION_ID") %>' 
                                                       target="_blank" 
                                                       class="btn btn-sm btn-primary">
                                                        <i class="feather icon-printer"></i> PRINT TC
                                                    </a>
                                                </ItemTemplate>
                                                <ItemStyle HorizontalAlign="Center" />
                                            </asp:TemplateField>
                                        </Columns>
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