<%@ Page Title="" Language="C#" MasterPageFile="~/Home.master" AutoEventWireup="true" CodeFile="admissionpayment.aspx.cs" Inherits="admissionpayment" %>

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
                        <div class="row">
                            <div class="col-sm-6">
                                <a href="admissionindex.aspx">
                                    <h6 class="text-primary">द्वितीय एवं तृतीय सेमेस्टर के छात्र/छात्रा ऑनलाइन शुल्क भुगतान हेतु यहाँ क्लिक करें<br />
                                        2nd & 3rd Year/Semester Student Click Here For Online Fees Payment</h6>
                                    <div class="btn btn-primary btn-sm mt-3 has-ripple mb-5">2nd & 3rd Year/Semester Student Click Here</div>
                                </a>
                            </div>
                            <div class="col-sm-6">
                                <a href="StudentLoginPart1.aspx">
                                    <h6 class="text-danger">प्रथम सेमेस्टर के छात्र/छात्रा शुल्क भुगतान हेतु यहाँ क्लिक करें<br />
                                        1st Year/Semester Student Click Here For Online Fees Payment</h6>
                                    <div class="btn btn-danger btn-sm mt-3 has-ripple">1st Year/Semester Student Click Here</div>
                                </a>
                            </div>
                        </div>

                        
                    </div>
                </div>
                
            </div>
        </ContentTemplate>
    </asp:UpdatePanel>
</asp:Content>
