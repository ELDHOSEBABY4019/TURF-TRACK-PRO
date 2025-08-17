<%@ Page Title="" Language="C#" MasterPageFile="~/admin/admin.Master" AutoEventWireup="true" CodeBehind="dailyreports.aspx.cs" Inherits="turfbookingproject.admin.dailyreports" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
    <style type="text/css">
        .auto-style1 {
            margin-left: 168;
        }
    </style>
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">
    <table class="w-100">
        <tr>
            <td>&nbsp;</td>
            <td>
                <h1>Daily Reports</h1>
            </td>
        </tr>
        <tr>
            <td>&nbsp;</td>
            <td>&nbsp;&nbsp;<center>
                <h3>Date</h3>
            </center>
            </td>
        </tr>
        <tr>
            <td>&nbsp;</td>
            <td>
                <center>
                    <asp:TextBox ID="TextBox1" runat="server" class="form-control" TextMode="Date" CssClass="auto-style1" Width="255px"></asp:TextBox><center>
                &nbsp;</td>
        </tr>
        <tr>
            <td>&nbsp;</td>
            <td>
                <center>
                    <asp:Button ID="Button1" runat="server" class="btn btn-primary" Text="Search" OnClick="Button1_Click" /></center>
            </td>
        </tr>
        <tr>
            <td>&nbsp;</td>
            <td>
                <div class="container-fluid pt-4 px-4">
                    <div class="row g-4">
                        <div class="col-xl-12 col-sm-12">
                            <div class="bg-secondary rounded h-100 p-4">
                                <asp:Repeater ID="Repeater1" runat="server">
                                    <HeaderTemplate>
                                        <table border="1" id="example" class="table table-hover">
                                            <thead>
                                                <tr>
                                                    <th>Customer Name</th>
                                                    <th>Turf Name</th>
                                                    <th>Place</th>
                                                    <th>Rate</th>
                                                </tr>
                                            </thead>
                                            <tbody>
                                    </HeaderTemplate>
                                    <ItemTemplate>
                                        <tr>
                                            <td><%# Eval("username") %></td>
                                            <td><%# Eval("turfname") %></td>
                                            <td><%# Eval("location") %></td>
                                            <td><%# Eval("rate") %></td>
                                        </tr>
                                    </ItemTemplate>
                                    <FooterTemplate>
                                        </tbody>
                                       </table>
                                    </FooterTemplate>
                                </asp:Repeater>

                                <br>
                                <h3>Total Amount =
                                <asp:Label ID="Label1" runat="server" Text="Label"></asp:Label><br>
                                    Number of bookings =
                                    <asp:Label ID="Label2" runat="server" Text="Label"></asp:Label>
                                </h3>
                            </div>
                        </div>
                    </div>
                </div>
            </td>
        </tr>
        </table>
</asp:Content>
