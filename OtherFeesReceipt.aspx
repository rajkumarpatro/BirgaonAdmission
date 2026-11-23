<%@ Page Title="" Language="C#" MasterPageFile="~/Home.master" AutoEventWireup="true" CodeFile="OtherFeesReceipt.aspx.cs" Inherits="OtherFeesReceipt" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="Server">
    <style>
        .receipt-box {
            background: #fff;
            border: 2px solid #ffc107;
            border-radius: 8px;
            padding: 25px;
            box-shadow: 0 4px 12px rgba(0,0,0,0.1);
        }
        .receipt-header {
            border-bottom: 2px solid #eee;
            padding-bottom: 15px;
            margin-bottom: 20px;
            text-align: center;
        }
    </style>
</asp:Content>

<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="Server">
    <div class="row justify-content-center my-4">
        <div class="col-md-8">
            <div class="receipt-box">
                <div class="receipt-header">
                    <h4 class="text-dark fw-bold mb-1">Forwarding Fees Receipt</h4>  
                </div>

                <div class="row mb-3">
                    <div class="col-md-6">
                        <strong>Registration ID:</strong> <span class="text-secondary"><asp:Label ID="lbl_id" runat="server"></asp:Label></span>
                    </div>
                    <div class="col-md-6 text-md-end">
                        <strong>Payment Date:</strong> <span class="text-secondary"><asp:Label ID="lbl_feesDate" runat="server"></asp:Label></span>
                    </div>
                </div>

                <hr />

                <div class="row g-3 mb-4" style="font-size: 14px; line-height: 1.8;">
                    <div class="col-md-6">
                        <strong>Student Name:</strong> <%= studentName %><br />
                        <strong>Father's Name:</strong> <%= fathersName %><br />
                        <strong>Course / Class:</strong> <%= studentClass %> (Sem - <%= studentPart %>)
                    </div>
                    <div class="col-md-6">
                        <strong>Permanent Reg. No:</strong> <%= permanentRegistrationNo %><br />
                        <strong>ATKT Selected:</strong> <span class="text-danger fw-bold"><%= atktDetails %></span><br />
                        <strong>Mobile No:</strong> <%= mobileNo %>
                    </div>
                </div>

                <div class="table-responsive mb-4">
                    <table class="table table-bordered">
                        <thead class="table-light">
                            <tr>
                                <th>Fee Description</th>
                                <th class="text-end">Amount Paid</th>
                            </tr>
                        </thead>
                        <tbody>
                            <tr>
                                <td>Forwarding Fees Charges</td>
                                <td class="text-end fw-bold">₹<%= paidAmount %></td>
                            </tr>
                            <tr>
                                <td class="fw-bold">Total Paid Amount</td>
                                <td class="text-end fw-bold text-success">₹<%= paidAmount %></td>
                            </tr>
                        </tbody>
                    </table>
                </div>

                <div class="row mb-4" style="font-size: 13px;">
                    <div class="col-md-12 text-muted">
                        <strong>Transaction ID:</strong> <%= transactionId %><br />
                        <strong>Razorpay Payment ID:</strong> <%= razorpayPaymentId %>
                    </div>
                </div>

                <div class="text-center d-print-none">
                    <button type="button" class="btn btn-primary px-4 fw-bold" onclick="window.print();">
                        <i class="fas fa-print me-1"></i> Print Receipt
                    </button>
                    <% 
                        string backUrl = (Request.QueryString["type"] != null && Request.QueryString["type"].Equals("Private", StringComparison.OrdinalIgnoreCase)) 
                            ? "PVTStudent.aspx?rid=" + Request.QueryString["rid"] 
                            : "Student.aspx?rid=" + Request.QueryString["rid"];
                    %>
                    <a href="<%= backUrl %>" class="btn btn-secondary px-4 ms-2">Back to Profile</a>
                </div>
            </div>
        </div>
    </div>
</asp:Content>