<%@ Page Title="" Language="C#" MasterPageFile="~/Admin.master" AutoEventWireup="true" CodeFile="Dashboard.aspx.cs" Inherits="Dashboard" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="Server">
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="Server">
    <div class="pcoded-main-container">
        <div class="pcoded-content">
            <div class="page-wrapper">
                <div class="card">
                    <div class="card-body">
                        <!-- [ Main Content ] start -->
                        <div class="row" hidden="hidden">
                             <div class="col-sm-6">
                                <a href="StudentRegistration.aspx">
                                    <h6 class="text-primary">ऑनलाइन प्रवेश फॉर्म के लिए यहाँ क्लिक करें<br />
                                        For Online Admission Form Click Here</h6>
                                    <div class="btn btn-primary btn-sm mt-3 has-ripple mb-3">Click here for New Registration</div>
                                </a>
                            </div>
                            <div class="col-sm-6">
                                <a href="EditApplication.aspx">
                                    <h6 style="color:#000000;font-weight:700;">ऑनलाइन प्रवेश फॉर्म में संशोधन करने के लिए यहाँ क्लिक करें<br />
                                        For Edit Online Admission Form Click Here</h6>
                                    <div class="btn btn-dark btn-sm mt-3 has-ripple mb-3">Click here for Modify Registration Details</div>
                                </a>
                            </div>
                        </div>
                        <div class="row">
                            <div class="col-sm-8">
                                <h5>Class Wise Admission Form, Verified, Paid & Not Paid</h5>
                            </div>
                            <div class="col-sm-2">
                                <div class="form-group fill">
                                    <label>Student Type<span class="text-danger"></span></label>
                                    <asp:DropDownList ID="ddl_StudentType" class="form-control" runat="server" AutoPostBack="true" ClientIDMode="Static" OnSelectedIndexChanged="ddl_StudentType_SelectedIndexChanged">
                                        <asp:ListItem Text="Regular" Value="Regular" Selected="True" />
                                        <asp:ListItem Text="Private" Value="Private" />
                                    </asp:DropDownList>
                                </div>
                            </div>
                            <div class="col-sm-2">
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
                                        <asp:BoundField DataField="COURSE_NAME" HeaderText="COURSE_NAME"></asp:BoundField>
                                        <asp:BoundField DataField="PART" HeaderText="PART"></asp:BoundField>
                                        <asp:TemplateField HeaderText="REGISTRATIONS">
                                            <ItemTemplate>
                                                <h5><a href="ApplicationStatus.aspx?st=Registered&c=<%# Eval("COURSE") %>&p=<%# Eval("PART") %>&y=<%# Eval("REGISTRATION_YEAR") %>" class="badge badge-pill badge-primary"><%# Eval("REG") %></a></h5>
                                            </ItemTemplate>
                                            <HeaderStyle HorizontalAlign="Left" />
                                        </asp:TemplateField>
                                        <asp:TemplateField HeaderText="VERIFIED">
                                            <ItemTemplate>
                                                <h5><a href="ApplicationStatus.aspx?st=Verified&c=<%# Eval("COURSE") %>&p=<%# Eval("PART") %>&y=<%# Eval("REGISTRATION_YEAR") %>" class="badge badge-pill badge-warning"><%# Eval("VERIFIED") %></a></h5>
                                            </ItemTemplate>
                                            <HeaderStyle HorizontalAlign="Left" />
                                        </asp:TemplateField>
                                        <asp:TemplateField HeaderText="ADMITTED">
                                            <ItemTemplate>
                                                <h5><a href="ClassWiseFeesDetails.aspx?cl=<%# Eval("ADMISSION_COURSE_ID") %>&year=<%# Eval("REGISTRATION_YEAR") %>&clsn=<%# Eval("COURSE_NAME") %>&part=<%# Eval("PART") %>" class="badge badge-pill badge-success"><%# Eval("ADMITTED") %></a></h5>
                                            </ItemTemplate>
                                            <HeaderStyle HorizontalAlign="Left" />
                                        </asp:TemplateField>
                                        <asp:TemplateField HeaderText="NOTPAID">
                                            <ItemTemplate>
                                                <h5><a href="ApplicationStatus.aspx?st=Unpaid&c=<%# Eval("COURSE") %>&p=<%# Eval("PART") %>&y=<%# Eval("REGISTRATION_YEAR") %>" class="badge badge-pill badge-danger"><%# Eval("NOTPAID") %></a></h5>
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

