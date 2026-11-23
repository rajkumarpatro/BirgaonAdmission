<%@ Page Title="" Language="C#" MasterPageFile="~/Admin.master" AutoEventWireup="true" CodeFile="SummarizedAdmissionReport.aspx.cs" Inherits="SummarizedAdmissionReport" %>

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
                            <div class="col-sm-9">
                                <h5>Class Wise Admission Form, Verified, Paid & Not Paid</h5>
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
                                        
                                        <asp:BoundField DataField="COURSE_SHORT_NAME" HeaderText="SHORT NAME"></asp:BoundField>
                                        <asp:BoundField DataField="PART" HeaderText="PART"></asp:BoundField>
                                        <asp:BoundField DataField="REG" HeaderText="REGISTRATIONS"></asp:BoundField>                                        
                                        <asp:BoundField DataField="VERIFIED" HeaderText="VERIFIED"></asp:BoundField>  
                                        <asp:BoundField DataField="ADMITTED" HeaderText="ADMITTED"></asp:BoundField>  
                                        <asp:BoundField DataField="NOTPAID" HeaderText="NOTPAID"></asp:BoundField>  
                                        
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

