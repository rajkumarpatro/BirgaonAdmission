<%@ Page Title="Upload Photo and Sign" Language="C#" MasterPageFile="~/PVTHome.master" AutoEventWireup="true" CodeFile="PVTadmissionphoto.aspx.cs" Inherits="PVTadmissionphoto" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="Server">


    <style type="text/css">
    #dvPreviewphoto
{
    filter: progid:DXImageTransform.Microsoft.AlphaImageLoader(sizingMethod=image);
    max-height: 300px;
    max-width: 200px;
    display: none;
}

    img{
        max-width:200px;
    }

</style>
    <script type="text/javascript" src="http://ajax.googleapis.com/ajax/libs/jquery/1.8.3/jquery.min.js"></script>
<script language="javascript" type="text/javascript">
    $(function () {
        $("#fileuploadphoto").change(function () {
            $("#dvPreviewphoto").html("");
            var regex = /^([a-zA-Z0-9\s_\\.\-:])+(.jpg|.jpeg|.gif|.png|.bmp)$/;
            if (regex.test($(this).val().toLowerCase())) {
                if ($.browser.msie && parseFloat(jQuery.browser.version) <= 9.0) {
                    $("#dvPreviewphoto").show();
                    $("#dvPreviewphoto")[0].filters.item("DXImageTransform.Microsoft.AlphaImageLoader").src = $(this).val();
                }
                else {
                    if (typeof (FileReader) != "undefined") {
                        $("#dvPreviewphoto").show();
                        $("#dvPreviewphoto").append("<img />");
                        var reader = new FileReader();
                        reader.onload = function (e) {
                            $("#dvPreviewphoto img").attr("src", e.target.result);
                        }
                        reader.readAsDataURL($(this)[0].files[0]);
                    } else {
                        alert("This browser does not support FileReader.");
                    }
                }
            } else {
                alert("Please upload a valid image file.");
            }
        });

        $("#fileuploadsign").change(function () {
            $("#dvPreviewsign").html("");
            var regex = /^([a-zA-Z0-9\s_\\.\-:])+(.jpg|.jpeg|.gif|.png|.bmp)$/;
            if (regex.test($(this).val().toLowerCase())) {
                if ($.browser.msie && parseFloat(jQuery.browser.version) <= 9.0) {
                    $("#dvPreviewsign").show();
                    $("#dvPreviewsign")[0].filters.item("DXImageTransform.Microsoft.AlphaImageLoader").src = $(this).val();
                }
                else {
                    if (typeof (FileReader) != "undefined") {
                        $("#dvPreviewsign").show();
                        $("#dvPreviewsign").append("<img />");
                        var reader = new FileReader();
                        reader.onload = function (e) {
                            $("#dvPreviewsign img").attr("src", e.target.result);
                        }
                        reader.readAsDataURL($(this)[0].files[0]);
                    } else {
                        alert("This browser does not support FileReader.");
                    }
                }
            } else {
                alert("Please upload a valid image file.");
            }
        });
    });

    function ValidateSize(file) {
        var FileSize = file.files[0].size / 1024; // size in KB
        if (FileSize > 200) {
            alert('File size exceeds 200KB');
            file.value = ''; // clear the file input
        }
    }
</script>
t>

</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="Server">
    <div class="row">
        <div class="col-sm-12">
            <%--Uncomment this if photo and sign both required--%>
            <%--<h6 class="text-danger">पहले पासपोर्ट साइज़ फोटो अपलोड करें फिर हस्ताक्षर अपलोड करें| (First Upload Your Passport Size Photo then Your Signature)<br />
                <br />
                फोटो तथा हस्ताक्षर का साइज़ 10MB अथवा उससे कम होंना अनिवार्य है| (Image size should not be exceed 10MB.)
                                                
            </h6>--%>
            <h6 class="text-danger">पहले पासपोर्ट साइज़ फोटो अपलोड करें| (Upload Your Passport Size Photo)<br />
                <br />
                फोटो का साइज़ 200KB अथवा उससे कम होंना अनिवार्य है| (Image size should not be exceed 200KB.)
                                                
            </h6>
        </div>
    </div>
    <div class="row">
        <div class="col-sm-12">
            <div class="text-center">
                <asp:Button ID="btn_next" runat="server" Text="Print Your Application" class="btn btn-primary btn-sm mt-3 has-ripple" OnClick="btn_next_Click" />
            </div>
        </div>
    </div>
    <div class="row">
        <div class="col-sm-6">
            <div class="md-input-wrapper text-center">
                पासपोर्ट साइज़ फोटो अपलोड करें<br />
                (Upload Your Passport Size Photo)<br />
                <br />
                <asp:FileUpload ID="fileuploadphoto" runat="server" onchange="ValidateSize(this)" />
                <div id="dvPreviewphoto">
                </div>
                <asp:Image ID="img_photo" runat="server" CssClass="img-fluid" /><br />
                <br />
                <asp:Button ID="btn_submitphoto" runat="server" Text="Upload Photo" class="btn btn-success btn-sm mt-3 has-ripple" ValidationGroup="g1" OnClick="btn_submitphoto_Click" />
                <asp:Button ID="btn_changephoto" runat="server" Text="Change Photo" class="btn btn-danger btn-sm mt-3 has-ripple" ValidationGroup="g1" OnClick="btn_changephoto_Click" />
            </div>
        </div>
        <div class="col-sm-6" style="visibility:hidden;">
            <div class="md-input-wrapper text-center">
                हस्ताक्षर अपलोड करें<br />
                (Upload Your Scan Sign)<br />
                <br />
                <asp:FileUpload ID="fileuploadsign" runat="server" onchange="ValidateSize(this)" />

                <br />
                <br />
                <div id="dvPreviewsign">
                </div>
                <asp:Image ID="img_sign" runat="server" CssClass="img-fluid" /><br />
                <br />
                <asp:Button ID="btn_submitsign" runat="server" Text="Upload Sign" class="btn btn-success btn-sm mt-3 has-ripple" ValidationGroup="g1" OnClick="btn_submitsign_Click" />
                <asp:Button ID="btn_changesign" runat="server" Text="Change Sign" class="btn btn-danger btn-sm mt-3 has-ripple" ValidationGroup="g1" OnClick="btn_changesign_Click" />
            </div>
        </div>
    </div>




</asp:Content>
