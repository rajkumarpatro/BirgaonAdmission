<%@ Page Title="" Language="C#" MasterPageFile="~/AnualExam.master" AutoEventWireup="true" CodeFile="AnualExamStudentLogin.aspx.cs" Inherits="AnualExamStudentLogin" %>

<%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit" TagPrefix="asp" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="Server">
    <style type="text/css">
        .blinking {
            font-size: 16px;
            animation: blinkingText 0.9s infinite;
        }

        @keyframes blinkingText {
            0% {
                color: #f00;
            }

            25% {
                color: #f00;
            }

            49% {
                color: transparent;
            }

            50% {
                color: #f00;
            }

            99% {
                color: transparent;
            }

            75% {
                color: #f00;
            }

            100% {
                color: #f00;
            }
        }
    </style>
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="Server">
    <asp:ToolkitScriptManager ID="ToolkitScriptManager1" runat="server"></asp:ToolkitScriptManager>
    <asp:UpdatePanel ID="UpdatePanel1" runat="server">
        <ContentTemplate>
            <div class="row">
                
                <div class="col-sm-6">
                    <div class="form-group fill">
                        <div class="row">
                            <div class="col-sm-12">
                                <h6>Online Admission Login</h6>
                                <p>
                                    आवेदन में किसी भी प्रकार की त्रुटी को सुधारने के लिये आवेदक अपना विश्वविद्यालय आवेदन क्र. तथा पासवर्ड की सहायता से लॉग इन करके आवेदन में सुधार कर सकते है, अथवा प्रिंट आउट ले सकते है| 
                            <br />
                                    <br />
                                    पासवर्ड भूल जाने की स्तिथि में Forgot Password क्लिक करें तथा अपना पंजीकृत विश्वविद्यालय आवेदन क्र. प्रविष्ट करें, उसके बाद Forgot Password बटन पर क्लिक करने पर पासवर्ड आपको प्राप्त होगा|
                                </p>
                                <br />
                                <span class="blinking font-weight-bold">तृतीय सेमेस्टर के परीक्षार्थी विश्वविद्यालय आवेदन क्र. में अपने रोल नंबर की प्रविष्टि करें।</span> <span class="text-danger">*</span><br/></br/>
                            </div>
                        </div>
                        <hr />
                        <div class="row">
                            <div class="col-sm-12">
                                <div class="form-group fill">
                                    <labe>Enter Your University Application No. <span class="text-danger">*</span></label>
                                    <asp:TextBox ID="txt_mobile" runat="server" CssClass="form-control" placeholder="University Application No."></asp:TextBox>
                                    
                                    <asp:RequiredFieldValidator ID="RequiredFieldValidator17" ForeColor="Red" runat="server" ErrorMessage="Please Enter Your Registration No." ControlToValidate="txt_mobile" ValidationGroup="g1" Display="Dynamic" Text="Please Enter Your Registration No."></asp:RequiredFieldValidator>
                                </div>
                            </div>
                        </div>
                        <div class="row">
                            <div class="col-sm-12">
                                <div class="form-group fill">
                                    <label>Enter Your Password <span class="text-danger">*</span></label>
                                    <asp:TextBox ID="txt_password" runat="server" CssClass="form-control" TextMode="Password" placeholder="Password"></asp:TextBox>
                                    <asp:RequiredFieldValidator ID="RequiredFieldValidator1" ForeColor="Red" runat="server" ErrorMessage="Please Enter Your Password" ControlToValidate="txt_password" ValidationGroup="g1" Display="Dynamic" Text="Please Enter Your Password"></asp:RequiredFieldValidator>
                                </div>
                            </div>
                        </div>
                        
                        <br />
                        <div class="row">
                            <div class="col-sm-12">
                                <asp:Button ID="btn_login" ValidationGroup="g1" runat="server" Text="Login" OnClick="btn_login_Click" class="btn btn-success btn-sm mt-3 has-ripple" />
                                <a href="StudentRegistration.aspx" class="btn btn-primary btn-sm mt-3 has-ripple">New  Registration</a>
                            </div>
                        </div>
                        <br />
                        <asp:LinkButton ID="lnk_forgot" runat="server" OnClick="lnk_forgot_Click">Forgot Password</asp:LinkButton><br />
                        <br />
                        <div id="dv_forgot" runat="server">
                            <div class="row">
                                <div class="col-sm-8">
                                    <div class="form-group fill">
                                    <asp:TextBox ID="txt_forgot" runat="server" ClientIDMode="Static" Width="100%" CssCssClass="form-control" PlaceHolder="Please Enter Your University Application No."></asp:TextBox>

                                    
                                    <asp:RequiredFieldValidator ID="RequiredFieldValidator2" ForeColor="Red" runat="server" ErrorMessage="Please Enter Your Registered Mobile No." ControlToValidate="txt_forgot" ValidationGroup="g2" Display="Dynamic" Text="Please Enter Your Registered Mobile No."></asp:RequiredFieldValidator>
                                    </div>
                                </div>
                                <div class="col-sm-4">
                                    <asp:Button ID="btn_send" ValidationGroup="g2" runat="server" Text="Send Password" class="btn btn-warning btn-sm has-ripple" OnClick="btn_send_Click" />
                                </div>
                            </div>

                        </div>
                        <div class="row">
                            <div class="col-sm-12">
                                <asp:Label ID="lbl_msg" runat="server"></asp:Label>
                            </div>
                        </div>
                    </div>
                </div>
                <div class="col-sm-6">
                    
                </div>
            </div>
        </ContentTemplate>
    </asp:UpdatePanel>
</asp:Content>
