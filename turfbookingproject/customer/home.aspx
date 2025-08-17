<%@ Page Title="" Language="C#" MasterPageFile="~/customer/customer.Master" AutoEventWireup="true" CodeBehind="home.aspx.cs" Inherits="turfbookingproject.customer.home" %>
<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">
    <table class="w-100">
        <tr>
            <td>&nbsp;</td>
            <td>&nbsp;</td>
        </tr>
        <tr>
            <td>&nbsp;</td>
            <td>
                <asp:DataList ID="DataList1" runat="server" RepeatDirection="Horizontal" RepeatColumns="5">
                    <ItemTemplate>
                        <table class="w-100">
                            <tr>
                                <td colspan="2">
                                    <asp:Image ID="Image1" runat="server" Height="170px" ImageUrl='<%# "data:image/png;base64,"+Convert.ToBase64String((byte[])Eval("dimage"),0,((byte[])Eval("dimage")).Length) %>' Width="271px" />
                                </td>
                            </tr>
                            <tr>
                                <td>&nbsp;</td>
                                <td>&nbsp;</td>
                            </tr>
                            <tr>
                                <td>Name</td>
                                <td>
                                    <asp:Label ID="Label1" runat="server" Text='<%# Eval("turfname") %>'></asp:Label>
                                </td>
                            </tr>
                            <tr>
                                <td>Place</td>
                                <td>
                                    <asp:Label ID="Label2" runat="server" Text='<%# Eval("placename") %>'></asp:Label>
                                </td>
                            </tr>
                            <tr>
                                <td>&nbsp;</td>
                                <td>&nbsp;</td>
                            </tr>
                            <tr>
                                <td>&nbsp;</td>
                                <td>
                                    &nbsp;</td>
                            </tr>
                        </table>
                    </ItemTemplate>
                </asp:DataList>
            </td>
        </tr>
    </table>
</asp:Content>
