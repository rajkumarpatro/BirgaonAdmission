<%@ Page Title="" Language="C#" MasterPageFile="~/Admin.master" AutoEventWireup="true" CodeFile="DayWiseChart.aspx.cs" Inherits="DayWiseChart" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="Server">

</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="Server">
    <div class="pcoded-main-container">
        <div class="pcoded-content">
            <div class="page-wrapper">
                <div class="card">
                    <div class="card-body">
                        <!-- [ Main Content ] start -->
                        <div class="row">
                            <div class="col-sm-9">
                                <h5>Class Wise Admission Form, Verified, Paid & Not Paid</h5>
                            </div>
                        </div>
                        
                        <div class="row">
                            <!-- [ horizontal-layout ] start -->

                            <div class="col-sm-12">
                                <div id="chart-highchart-bar1" style="width: 100%; height: 450px;"></div>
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

