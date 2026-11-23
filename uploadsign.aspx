<%@ Page Title="Upload Photo and Sign" Language="C#" MasterPageFile="~/Home.master" AutoEventWireup="true" CodeFile="uploadsign.aspx.cs" Inherits="admissionphoto" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="Server">
     
    <script type="text/javascript" src="https://code.jquery.com/jquery-1.8.2.js"></script>
    <script src="Scripts/jquery.Jcrop.js" type="text/javascript"></script>
    <link href="CSS/jquery.Jcrop.css" rel="stylesheet" />
    <script language="javascript" type="text/javascript">
        $(document).ready(function () {
            $('#<%=imgToCrop.ClientID%>').Jcrop({
                onSelect: getAreaToCrop,
                setSelect: [50, 200, 300, 50],
                boxWidth: 300,   //Maximum width you want for your bigger images
                boxHeight: 300,  //Maximum Height for your bigger images
            });
        });
        function getAreaToCrop(c) {
            //debugger;
            $('#XCoordinate').val(parseInt(c.x));
            $('#YCoordinate').val(parseInt(c.y));
            $('#Width').val(parseInt(c.w));
            $('#Height').val(parseInt(c.h));

            $('#lbl_x').val(parseInt(c.x));
            $('#lbl_y').val(parseInt(c.y));
            $('#lbl_w').val(parseInt(c.w));
            $('#lbl_h').val(parseInt(c.h));
        }
    </script>

</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="Server">
    <div class="row">
        <div class="col-sm-12">
            <h6 class="text-danger"><%--पहले पासपोर्ट साइज़ फोटो अपलोड करें फिर हस्ताक्षर अपलोड करें| (First Upload Your Passport Size Photo then Your Signature)<br />
                <br />--%>
                हस्ताक्षर का साइज़ 1MB अथवा उससे कम होंना अनिवार्य है| (Image size should not be exceed 1MB.)
                                                
            </h6>
        </div>
    </div>
    <div class="row">
                <div class="col-sm-12">
                    <div class="text-center">
                        <div class="alert alert-danger" role="alert">
							<h6 class="text-danger">Note: Please Crop Your Sign in Proper Size Shape<br />
                                नोट: कृपया अपना हस्ताक्षर सही साइज आकार में क्रॉप करें
							</h6>
						</div>
                    </div>
                </div>
            </div>
    
    <div class="row">
        <div class="col-sm-6">
            <div class="md-input-wrapper text-center">
                <h5 class="text-danger">
                    हस्ताक्षर अपलोड करें<br />
                (Upload Your Scan Sign)<br />
                </h5>
               
                <br />
                <div class="row">
                    <div class="col-md-6"><asp:Label ID="lbl_id" runat="server" ClientIDMode="Static" Visible="false"></asp:Label>
                        <asp:FileUpload ID="fileuploadphoto" runat="server" />
                        <asp:Image ID="imgCropped" runat="server" CssClass="img-fluid" />
                    </div>
                    <div class="col-md-6">
                        <asp:Button ID="btnUpload" runat="server" Text="Upload Photo" class="btn btn-warning btn-sm mt-3 has-ripple" ValidationGroup="g1" OnClick="btnUpload_Click" />
                         <asp:Button ID="btn_changephoto" runat="server" Text="Change Photo" class="btn btn-danger btn-sm mt-3 has-ripple" ValidationGroup="g1" OnClick="btn_changephoto_Click" />
                        <asp:Button ID="btn_rotateleft" runat="server" Text="Rotate Right" class="btn btn-primary btn-sm mt-3 has-ripple" OnClick="btn_rotateleft_Click"></asp:Button >
                    </div>
                </div>

                <asp:Button ID="btnReset" runat="server" Text="Change Photo" class="btn btn-danger btn-sm mt-3 has-ripple" Visible="false" OnClick="btnReset_Click" />
                <asp:Panel ID="pnlCrop" runat="server" Visible="false">
                    <div class="row">
                        <div class="col-md-12">
                            <asp:Image ID="imgToCrop" runat="server" />
                        </div>
                    </div>
                    <div class="row">
                        <div class="col-md-12">
                            <asp:Button ID="btnCrop" runat="server" Text="Crop & Save" class="btn btn-success btn-sm mt-3 has-ripple" OnClick="btnCrop_Click" />
                            <asp:Label ID="lbl_x" runat="server" ClientIDMode="Static"></asp:Label>
                            <asp:Label ID="lbl_y" runat="server" ClientIDMode="Static"></asp:Label>
                            <asp:Label ID="lbl_w" runat="server" ClientIDMode="Static"></asp:Label>
                            <asp:Label ID="lbl_h" runat="server" ClientIDMode="Static"></asp:Label>
                            <input id="XCoordinate" type="hidden" runat="server"  ClientIDMode="Static"/>
                            <input id="YCoordinate" type="hidden" runat="server"  ClientIDMode="Static"/>
                            <input id="Width" type="hidden" runat="server"  ClientIDMode="Static"/>
                            <input id="Height" type="hidden" runat="server"  ClientIDMode="Static"/>
                        </div>
                    </div>
                </asp:Panel>
            </div>
        </div>
        <div class="col-sm-6">
            <asp:Label ID="lblMsg" runat="server" ForeColor="Red" />
            <div class="row">
                <div class="col-sm-12">
                    <div class="text-center">
                        <asp:Button ID="btn_next" runat="server" Text="Next" Width="150" class="btn btn-primary btn-sm mt-3 has-ripple" OnClick="btn_next_Click" />
                    </div>
                </div>
            </div><br />
            <br />
            <%--<div class="row">
                <div class="col-sm-12">
                    <div class="text-center">
                        <div class="alert alert-danger" role="alert">
							<h6 class="text-danger">Note: Please Crop Your Photo in Passport Size Shape</h6>
						</div>
                    </div>
                </div>
            </div>--%>
        </div>
    </div>
    

</asp:Content>
