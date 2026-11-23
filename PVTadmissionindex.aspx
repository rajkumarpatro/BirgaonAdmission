<%@ Page Title="" Language="C#" MasterPageFile="~/PVTHome.master" AutoEventWireup="true" CodeFile="PVTadmissionindex.aspx.cs" Inherits="PVTadmissionindex" %>

<%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit" TagPrefix="asp" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="Server">
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="Server">
    <asp:ToolkitScriptManager ID="ToolkitScriptManager1" runat="server"></asp:ToolkitScriptManager>
    <asp:UpdatePanel ID="UpdatePanel1" runat="server">
        <ContentTemplate>
            <div class="row">
                <div class="col-sm-12">
                    <div class="form-group fill">
                        <%--<div class="row">
                            <div class="col-md-12 text-center">
                                <h5 class="text-success">Only for 2nd & 3rd Year/Semester Students<br />
                                    केवल द्वितीय एवं तृतीय सेमेस्टर के छात्रों/छात्राओं के लिए
                                </h5>
                            </div>
                        </div>--%>
                        <div class="row">
                            <div class="col-sm-6">
                                <a href="PVTStudentRegistration.aspx">
                                    <h6 class="text-primary">ऑनलाइन प्रवेश फॉर्म के लिए यहाँ क्लिक करें<br />
                                        For Online Private Admission Form Click Here</h6>
                                    <div class="btn btn-primary btn-sm mt-3 has-ripple mb-3">Click here for New Registration</div>
                                </a>
                                
                            </div>
                            <div class="col-sm-6">
                                <a href="PVTStudentLogin.aspx">
                                    <h6 class="text-danger">लॉग इन करने के लिए यहाँ क्लिक करें<br />
                                        Click here for Private Login</h6>
                                    <div class="btn btn-danger btn-sm mt-3 has-ripple">Click here for Login</div>
                                </a>
                            </div>
                        </div>

                        <hr />

                        <div class="row">
                            <div class="col-sm-12">
                                <h6 class="text-danger">फॉर्म भरने से पूर्व दिशा निर्देश अवश्य पढ़ें:<br />Please read the instructions before filling the form</h6>
                                <span id="span_instruction" runat="server"></span>
                            </div>
                        </div>
                    </div>
                </div>
                
            </div>
        </ContentTemplate>
    </asp:UpdatePanel>
</asp:Content>
