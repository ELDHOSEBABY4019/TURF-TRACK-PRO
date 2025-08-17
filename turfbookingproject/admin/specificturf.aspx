<%@ Page Title="" Language="C#" MasterPageFile="~/admin/admin.Master" AutoEventWireup="true" CodeBehind="specificturf.aspx.cs" Inherits="turfbookingproject.admin.specificturf" %>
<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
    <style type="text/css">
        .auto-style1 {
            width: 100%;
        }
        .auto-style2 {
            height: 118px;
        }
        .auto-style3 {
            height: 26px;
        }
        .auto-style4 {
            width: 261%;
            height: 597px;
        }
        .auto-style5 {
            height: 57px;
        }
        .auto-style6 {
            height: 55px;
        }
        .auto-style8 {
            height: 57px;
            width: 74px;
        }
        .auto-style9 {
            height: 55px;
            width: 74px;
        }
        .auto-style10 {
            height: 26px;
            width: 74px;
        }
        .auto-style11 {
            height: 26px;
            width: 250px;
        }
        .auto-style12 {
            height: 57px;
            width: 250px;
        }
        .auto-style13 {
            height: 55px;
            width: 250px;
        }
        .auto-style14 {
            width: 250px;
        }
        .auto-style15 {
            width: 61px;
        }
        .auto-style16 {
            width: 74px;
        }
    </style>
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">
    <table class="auto-style1">
        <tr>
            <td>Turf Details</td>
        </tr>
        <tr>
            <td>&nbsp;</td>
        </tr>
        <tr>
            <td>&nbsp;</td>
        </tr>
        <tr>
            <td class="auto-style2">
                <asp:DataList ID="DataList1" runat="server">
                    <ItemTemplate>
                        <table class="auto-style4">
                            <tr>
                                <td class="auto-style16"></td>
                                <td class="auto-style3">&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;
                                    <asp:Image ID="Image1" runat="server" Height="249px" ImageUrl='<%# "data:image/png;base64,"+Convert.ToBase64String((byte[])Eval("dimage"),0,((byte[])Eval("dimage")).Length) %>' Width="304px" />
                                    &nbsp;</td>
                            </tr>
                            <tr>
                                <td class="auto-style8">&nbsp;</td>
                                <td class="auto-style12">Name</td>
                                <td class="auto-style5">
                                    <asp:Label ID="Label1" runat="server" Text='<%# Eval("turfname") %>'></asp:Label>
                                </td>
                            </tr>
                            <tr>
                                <td class="auto-style9">&nbsp;</td>
                                <td class="auto-style13">District</td>
                                <td class="auto-style6">
                                    <asp:Label ID="Label2" runat="server" Text='<%# Eval("district") %>'></asp:Label>
                                </td>
                            </tr>
                            <tr>
                                <td class="auto-style16">&nbsp;</td>
                                <td class="auto-style14">Place</td>
                                <td>
                                    <asp:Label ID="Label3" runat="server" Text='<%# Eval("placename") %>'></asp:Label>
                                </td>
                            </tr>
                            <tr>
                                <td class="auto-style10">&nbsp;</td>
                                <td class="auto-style11">Category</td>
                                <td class="auto-style3">
                                    <asp:Label ID="Label4" runat="server" Text='<%# Eval("category") %>'></asp:Label>
                                </td>
                            </tr>
                            <tr>
                                <td class="auto-style16">&nbsp;</td>
                                <td class="auto-style14">Price</td>
                                <td>
                                    <asp:Label ID="Label5" runat="server" Text='<%# Eval("price") %>'></asp:Label>
                                    /hr</td>
                            </tr>
                            <tr>
                                <td class="auto-style16">&nbsp;</td>
                                <td class="auto-style14">Working Time</td>
                                <td>
                                    <asp:Label ID="Label6" runat="server" Text='<%# Eval("wtime") %>'></asp:Label>
                                </td>
                            </tr>
                            <tr>
                                <td class="auto-style16">&nbsp;</td>
                                <td class="auto-style14">Contact No.</td>
                                <td>
                                    <asp:Label ID="Label7" runat="server" Text='<%# Eval("phno") %>'></asp:Label>
                                </td>
                            </tr>
                        </table>
                    </ItemTemplate>
                </asp:DataList>
            </td>
        </tr>
        <tr>
            <td>&nbsp;</td>
        </tr>
        <tr>
            <td>&nbsp;</td>
        </tr>
        <tr>
            <td>&nbsp;</td>
        </tr>
        <tr>
            <td>&nbsp;</td>
        </tr>
        <tr>
            <td>&nbsp;</td>
        </tr>
        <tr>
            <td>&nbsp;</td>
        </tr>
    </table>
</asp:Content>
