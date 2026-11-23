<%@ Page Title="" Language="C#" MasterPageFile="~/Home.master" AutoEventWireup="true" CodeFile="Test.aspx.cs" Inherits="Test" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="Server">
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="Server">
    
    <span id="orderdetails" runat="server"></span><br />
    <asp:Label ID="amt" runat="server" Text="Label"></asp:Label><br />
    <asp:Label ID="orderid" runat="server" Text="Label"></asp:Label><br />
</asp:Content>
