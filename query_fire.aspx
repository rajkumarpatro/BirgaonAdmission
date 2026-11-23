<%@ Page Language="C#" MasterPageFile="~/Admin.master" AutoEventWireup="true" CodeFile="query_fire.aspx.cs" Inherits="query_fire" Title="Untitled Page" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="Server">
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="Server">

    <div class="container-fluid">

        <div class="row">
            <div class="col-sm-12 p-0">
                <div class="main-header">
                    <h4>Dashboard</h4>
                </div>
            </div>
        </div>

        <div class="row">
            <div style="font-family: Calibri; font-family: 12px;">
                <table width="100%" cellpadding="0" cellspacing="0">
                    <tr>
                        <td>
                            <asp:TextBox ID="txt_query" runat="server" Height="170px" TextMode="MultiLine"
                                Width="900"></asp:TextBox>
                            &nbsp;&nbsp;
            
                        </td>
                        <td>
                            <asp:Button ID="Button1" runat="server" OnClick="Button1_Click" Text="Get Data"
                                Width="75px" /><br />
                            <br />
                            <asp:Button ID="Button2" runat="server" OnClick="Button2_Click" Text="Action"
                                Width="75px" /><br />
                            <br />
                            <asp:Button ID="btn_export" runat="server" OnClick="btn_export_Click" Text="Export"
                                Width="75px" /><br />
                            <br />
                            <a href="TableStructure.aspx" target="_blank">Tables</a>
                        </td>
                    </tr>
                    <tr>
                        <td colspan="2">
                            <asp:Label ID="lbl_info" runat="server" ForeColor="Red"></asp:Label>
                            &nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;
            <asp:Label ID="lbl_count" runat="server" ForeColor="#339933"></asp:Label>
                        </td>
                    </tr>
                    <tr>
                        <td colspan="2">&nbsp;</td>
                    </tr>
                    <tr>
                        <td colspan="2">
                            <div style="width:1200px; overflow-x:scroll;">
                            <asp:GridView runat="server" EnableModelValidation="True" ID="gv_admission" BackColor="White" BorderColor="#999999" BorderStyle="Solid" BorderWidth="1px" CellPadding="3" ForeColor="Black" GridLines="Vertical" CssClass="text-uppercase">
                                <AlternatingRowStyle BackColor="#CCCCCC" />

                                <FooterStyle BackColor="#CCCCCC" />
                                <HeaderStyle BackColor="Black" Font-Bold="True" ForeColor="White" />
                                <PagerStyle BackColor="#999999" ForeColor="Black" HorizontalAlign="Center" />
                                <SelectedRowStyle BackColor="#000099" Font-Bold="True" ForeColor="White" />
                            </asp:GridView>
                            </div>
                        </td>
                    </tr>
                </table>
            </div>
        </div>
    </div>
</asp:Content>

