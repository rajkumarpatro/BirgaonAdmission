<%@ Page Title="" Language="C#" MasterPageFile="~/Admin.master" AutoEventWireup="true" CodeFile="RegistrationIdSemesterPromotion.aspx.cs" Inherits="RegistrationIdSemesterPromotion" %>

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
                                <h5>Promote by Registration Id Next Sem</h5>
                            </div>
                            <div class="card-body">
                                <asp:UpdateProgress ID="UpdateProgress1" runat="server">
                                    <ProgressTemplate>
                                        <img src="assets/images/loading.gif" style="left: 50%; top: 10%; position: absolute;" alt="Loading..." />
                                    </ProgressTemplate>
                                </asp:UpdateProgress>
                                <asp:ToolkitScriptManager ID="ToolkitScriptManager1" runat="server"></asp:ToolkitScriptManager>
                                <div class="row">
                                    <div class="col-md-4">
                                        <div class="form-group fill">
                                            <label>Search By Name/Registration Id<span class="text-danger"></span></label>
                                            <asp:TextBox ID="lbl_regid" runat="server" CssClass="form-control"></asp:TextBox>
                                            <asp:Label ID="lbl_regsubjectid" runat="server" Visible="false"></asp:Label>
                                        </div>
                                    </div>
                                    <div class="col-sm-2">
                                        <asp:Button ID="btn_submit" ValidationGroup="g1" runat="server" Text="Search" class="btn btn-success btn-sm mt-3 has-ripple" OnClick="btn_search_Click" />
                                    </div>
                                </div>
                                <div id="dv_search" runat="server" visible="false" style="overflow: auto; height: 1000px;">

                                    <%--start here--%>
                                    <div class="col-md-12">
                                        <div class="border border-primary p-10" style="font-size: 14px; line-height: 1.6em;">
                                            <div class="row">
                                                <div class="col-md-2">Application Status</div>
                                                <div class="col-md-4"><strong>: <%= registrationStatus %></strong></div>

                                                <div class="col-md-2">Registration No.</div>
                                                <div class="col-md-4"><strong>: <%= permanentregistrationNumber %></strong></div>
                                            </div>
                                            <div class="row">
                                                <div class="col-md-2">Student Name</div>
                                                <div class="col-md-4"><strong>: <%= studentName %></strong></div>

                                                <div class="col-md-2">Gender</div>
                                                <div class="col-md-4"><strong>: <%= gender %></strong></div>
                                            </div>
                                            <div class="row">


                                                <div class="col-md-2">Father's Name</div>
                                                <div class="col-md-4"><strong>: <%= fathersName %></strong></div>

                                                <div class="col-md-2">Category</div>
                                                <div class="col-md-4"><strong>: <%= category %></strong></div>
                                            </div>
                                            <div class="row">


                                                <div class="col-md-2">Mobile No.</div>
                                                <div class="col-md-4"><strong>: <%= mobileNumber %></strong></div>

                                                <div class="col-md-2">Class</div>
                                                <div class="col-md-4">
                                                    <strong>: <%= studentClass %></strong>
                                                    Semester <strong>: <%= studentPart %></strong>
                                                </div>
                                            </div>
                                            <div class="row">
                                                <div class="col-md-6" runat="server" id="dv_applicationnumber">
                                                    <div class="row">
                                                        <div class="col-md-4">University Application No.</div>
                                                        <div class="col-md-8"><strong>: <%= universityApplicationNo %></strong></div>
                                                    </div>
                                                </div>
                                                <div class="col-md-6">
                                                    <div runat="server" id="dv_reciept">
                                                        <h5 class="text-success">Fees Paid: <%= feesTobePaid %></h5>
                                                        <%
                                                            UIHelper uiHelper = new UIHelper();
                                                            string encriptid = uiHelper.encrypt(registrationid);
                                                        %>
                                                        
                                                    </div>
                                                    <div runat="server" id="dv_fees">
                                                        <h5 class="text-danger">Fees to be paid: <%= feesTobePaid %></h5>
                                                       
                                                    </div>
                                                </div>

                                            </div>
                                            <hr />
                                            <div class="row">
                                                <div class="col-md-6">
                                                    <div class="row" runat="server">
                                                        <div class="col-md-6">
                                                            <span runat="server" id="btn_subject" style="font-weight: 700; color: #000000; text-transform: capitalize; text-underline-position;"></span>
                                                        </div>
                                                    </div>
                                                </div>
                                            </div>
                                            <hr />
                                            <div class="row">

                                                <div class="col-sm-2" id="DSE" runat="server">
                                                    <div class="form-group fill">
                                                        <label>DSE Subject<span class="text-danger">*</span></label>
                                                        <asp:DropDownList ID="ddl_DSE_select" runat="server" CssClass="form-control" ClientIDMode="Static"></asp:DropDownList>
                                                    </div>
                                                </div>


                                                <div class="col-sm-2" id="SEC" runat="server">
                                                    <div class="form-group fill">
                                                        <label>SEC Subject<span class="text-danger">*</span></label>
                                                        <asp:DropDownList ID="ddl_SEC_Select" runat="server" CssClass="form-control" ClientIDMode="Static"></asp:DropDownList>
                                                    </div>
                                                </div>
                                                <div class="col-sm-2" id="AEC" runat="server">
                                                    <div class="form-group fill">
                                                        <label>AEC Subject<span class="text-danger">*</span></label>
                                                        <asp:DropDownList ID="ddl_AEC_Select" runat="server" CssClass="form-control" ClientIDMode="Static"></asp:DropDownList>
                                                    </div>
                                                </div>
                                                <div class="col-sm-2" id="VAC" runat="server">
                                                    <div class="form-group fill">
                                                        <label>VAC Subject<span class="text-danger">*</span></label>
                                                        <asp:DropDownList ID="ddl_VAC_Select" runat="server" CssClass="form-control" ClientIDMode="Static"></asp:DropDownList>
                                                    </div>
                                                </div>
                                                <div class="col-sm-2" id="GE" runat="server">
                                                    <div class="form-group fill">
                                                        <label>GE Subject<span class="text-danger">*</span></label>
                                                        <asp:DropDownList ID="ddl_GE_Select" runat="server" CssClass="form-control" ClientIDMode="Static"></asp:DropDownList>
                                                    </div>
                                                </div>
                                                <div class="col-md-4">
                                                    <asp:Button ID="btN_update" runat="server" Text="Update Subject" class="btn btn-dark btn-sm mt-3 has-ripple mb-3" OnClick="btn_update_Click" />
                                                    <%--<asp:Button ID="btn_Edit_subject" Visible="false" runat="server" Text="Edit Subject" class="btn btn-dark btn-sm mt-3 has-ripple mb-3" OnClick="btn_EditReg_subject" />--%>
                                                </div>
                                            </div>
                                        </div>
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

