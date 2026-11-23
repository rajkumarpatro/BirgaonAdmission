<%@ Page Title="" Language="C#" MasterPageFile="~/Home.master" AutoEventWireup="true" CodeFile="upload_certificate.aspx.cs" Inherits="upload_certificate" %>
<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="Server">
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="Server">
                <div class="row">
                    <div class="col-sm-12">
                        <h5><asp:label runat="server" id="lbl_name" CssClass="text-capitalize"></asp:label></h5> 
                    </div>
                </div>

                <div class="row">
                    <div class="col-sm-12">
                        <h6 class="text-danger">यदि प्रमाण पत्र उपलब्ध नहीं है तो Back बटन पर क्लिक करके अपनी Handicapped (विकलांगता) / Category (वर्ग) में जाकर चेंज करे
                            उसके बाद पुन : सबमिट बटन पर क्लिक करे |<br />
                            
                                                
                        </h6>
                    </div>
                </div>
                <div class="row">
                    <div class="col-sm-6">
                        <div class="text-center">
                            <asp:Button ID="btn_back" Width="150" runat="server" Text="Back" class="btn btn-dark btn-sm mt-3 has-ripple" OnClick="btn_back_Click" />
                        </div>
                    </div>
                    <div class="col-sm-6">
                        <div class="text-center">
                            <asp:Button ID="btn_next" runat="server" Text="Submit Your Application" class="btn btn-primary btn-sm mt-3 has-ripple" OnClick="btn_next_Click" />
                        </div>
                    </div>
                </div><br />
                <div class="row" runat="server" id="dv_handicapped" style="background-color:#cee2fe; padding:5px; margin:5px; border-width:1px; border-style:solid; border-color:#025fe0; font-weight:bold;">
                    <div class="col-sm-12">
                        <div class="md-input-wrapper text-center">
                            विकलांगता प्रमाण पत्र अपलोड करें 
                            (Upload Your Handicapped Certificate) <span style="color:red;">&nbsp;File size should be less than 1MB</span><br /><br />
                            <asp:FileUpload ID="file_handi" runat="server"/>
                            <span runat="server" id="span_handi"></span>
                            <br />
                            <asp:Button ID="btn_submit_handicapped" runat="server" Text="Upload Certificate" class="btn btn-success btn-sm mt-3 has-ripple" OnClick="btn_submit_handicapped_Click" />
                            <asp:Button ID="btn_change_handicapped" runat="server" Text="Change Certificate" class="btn btn-danger btn-sm mt-3 has-ripple" OnClick="btn_change_handicapped_Click" />
                        </div>
                    </div>
                      <hr />                  
                </div>
                
                <div class="row" runat="server" id="dv_category" style="background-color:#fbcdcd; padding:5px; margin:5px; border-width:1px; border-style:solid; border-color:#ff0000; font-weight:bold;">
                    <div class="col-sm-12">
                        <div class="md-input-wrapper text-center">
                                जाति प्रमाण पत्र अपलोड करें 
                            (Upload Your Cast Certificate) <span style="color:red;">&nbsp;File size should be less than 1MB</span><br /><br />
                            <asp:FileUpload ID="file_cast" runat="server" />
                            <span runat="server" id="span_category"></span>
                            <br />
                            <asp:Button ID="btn_submit_cast" runat="server" Text="Upload Certificate" class="btn btn-success btn-sm mt-3 has-ripple"  OnClick="btn_submit_cast_Click" />
                            <asp:Button ID="btn_change_cast" runat="server" Text="Change Certificate" class="btn btn-danger btn-sm mt-3 has-ripple"  OnClick="btn_change_cast_Click" />
                        </div>
                    </div>
                    <hr />
                </div>
                <div class="row" runat="server" id="dv_sports" style="background-color:#fef2aa; padding:5px; margin:5px; border-width:1px; border-style:solid; border-color:#e4c300; font-weight:bold;">
                        <div class="col-sm-12">
                        <div class="md-input-wrapper text-center">
                                NCC/NSS/Sports/Other प्रमाण पत्र अपलोड करें 
                            (Upload Your NCC/NSS/Sports/Other Certificate) <span style="color:red;">&nbsp;File size should be less than 1MB</span><br /><br />
                            <asp:FileUpload ID="file_sports" runat="server"/>
                            <span runat="server" id="span_sports"></span>
                            <br />
                            <asp:Button ID="btn_submit_sports" runat="server" Text="Upload Certificate" class="btn btn-success btn-sm mt-3 has-ripple" OnClick="btn_submit_sports_Click" />
                            <asp:Button ID="btn_change_sports" runat="server" Text="Change Certificate" class="btn btn-danger btn-sm mt-3 has-ripple"  OnClick="btn_change_sports_Click" />
                        </div>
                    </div>
                    <hr />
                </div>
                <div class="row" runat="server" id="dv_gap" style="background-color:#fef2aa; padding:5px; margin:5px; border-width:1px; border-style:solid; border-color:#e4c300; font-weight:bold;">
                        <div class="col-sm-12">
                        <div class="md-input-wrapper text-center">
                                गैप प्रमाण पत्र अपलोड करें 
                            (Upload Your Gap Certificate) <span style="color:red;">&nbsp;File size should be less than 1MB</span><br /><br />
                            <asp:FileUpload ID="file_gap" runat="server"/>
                            <span runat="server" id="span_gap"></span>
                            <br />
                            <asp:Button ID="btn_submit_gap" runat="server" Text="Upload Certificate" class="btn btn-success btn-sm mt-3 has-ripple" OnClick="btn_submit_gap_Click" />
                            <asp:Button ID="btn_change_gap" runat="server" Text="Change Certificate" class="btn btn-danger btn-sm mt-3 has-ripple"  OnClick="btn_change_gap_Click" />
                        </div>
                    </div>
                    <hr />
                </div>
                
    </asp:Content>