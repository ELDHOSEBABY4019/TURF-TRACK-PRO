<%@ Page Title="" Language="C#" MasterPageFile="~/admin/admin.Master" AutoEventWireup="true" CodeBehind="viewselectedturf.aspx.cs" Inherits="turfbookingproject.admin.viewselectedturf" %>
<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
    <style type="text/css">
        .auto-style1 {
            width: 100%;
        }
        .auto-style4 {
            width: 272px;
        }
        .auto-style5 {
            width: 272px;
            height: 32px;
        }
        .auto-style7 {
            height: 32px;
        }
        .auto-style8 {
            width: 135px;
        }
        .auto-style9 {
            width: 135px;
            height: 32px;
        }
    </style>
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">
    <table class="auto-style1">
        <tr>
            <td>&nbsp;</td>
        </tr>
        <tr>
            <td>&nbsp;</td>
        </tr>
        <tr>
            <td>
                <asp:DataList ID="DataList1" runat="server" RepeatColumns="3" RepeatDirection="Horizontal">
                    <ItemTemplate>
                        <table class="w-100">
                            <tr>
                                <td class="auto-style4">&nbsp;</td>
                                <td colspan="2">
                                    <asp:Image ID="Image2" runat="server" Height="223px" ImageUrl='<%# "data:image/png;base64,"+Convert.ToBase64String((byte[])Eval("dimage"),0,((byte[])Eval("dimage")).Length) %>' Width="355px" />
                                </td>
                            </tr>
                            <tr>
                                <td class="auto-style4">&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp; </td>
                                <td class="auto-style8">&nbsp;</td>
                                <td>&nbsp;</td>
                            </tr>
                            <tr>
                                <td class="auto-style4">&nbsp;</td>
                                <td class="auto-style8">Name&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp; </td>
                                <td>:<asp:Label ID="Label1" runat="server" Text='<%# Eval("turfname") %>'></asp:Label>
                                </td>
                            </tr>
                            <tr>
                                <td class="auto-style4">&nbsp;</td>
                                <td class="auto-style8">District&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp; </td>
                                <td>:<asp:Label ID="Label2" runat="server" Text='<%# Eval("districtname") %>'></asp:Label>
                                </td>
                            </tr>
                            <tr>
                                <td class="auto-style4">&nbsp;</td>
                                <td class="auto-style8">Place&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp; </td>
                                <td>:<asp:Label ID="Label3" runat="server" Text='<%# Eval("placename") %>'></asp:Label>
                                </td>
                            </tr>
                            <tr>
                                <td class="auto-style4">&nbsp;</td>
                                <td class="auto-style8">Pincode</td>
                                <td>:<asp:Label ID="Label8" runat="server" Text='<%# Eval("pincode") %>'></asp:Label>
                                </td>
                            </tr>
                            <tr>
                                <td class="auto-style4">&nbsp;</td>
                                <td class="auto-style8">Category&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp; </td>
                                <td>:<asp:Label ID="Label4" runat="server" Text='<%# Eval("categoryname") %>'></asp:Label>
                                </td>
                            </tr>
                            <tr>
                                <td class="auto-style4">&nbsp;</td>
                                <td class="auto-style8">Price&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;</td>
                                <td>:<asp:Label ID="Label5" runat="server" Text='<%# Eval("price") %>'></asp:Label>
                                </td>
                            </tr>
                           
                            <tr>
                                <td class="auto-style4">&nbsp;</td>
                                <td class="auto-style8">Contact Number&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;</td>
                                <td>:<asp:Label ID="Label7" runat="server" Text='<%# Eval("phno") %>'></asp:Label>
                                </td>
                            </tr>
                            <tr>
                                <td class="auto-style4">&nbsp;</td>
                                <td class="auto-style8">&nbsp;</td>
                                <td>&nbsp;</td>
                            </tr>
                            <tr>
                                <td class="auto-style5"></td>
                                <td class="auto-style9">
                                    <asp:Button ID="btn_edit" runat="server" class="btn btn-outline-warning m-2" CommandName='<%# Eval("turfid") %>' OnClick="btn_edit_Click" Text="Edit Details" Width="157px" />
                                </td>
                                <td class="auto-style7">
                                    <asp:Button ID="btn_addcat" runat="server" class="btn btn-outline-light m-2" CommandName='<%# Eval("turfid") %>' OnClick="btn_addcat_Click" Text="Add Category" Width="158px" />
                                </td>
                            </tr>
                            <tr>
                                <td class="auto-style5"></td>
                                <td class="auto-style9">
                                    <asp:Button ID="btn_changecat" runat="server" class="btn btn-outline-danger m-2" CommandName='<%# Eval("turfid") %>' OnClick="btn_changecat_Click" Text="Change Category" Width="159px" />
                                </td>
                                <td class="auto-style7">&nbsp;</td>
                            </tr>
                            <tr>
                                <td class="auto-style5">&nbsp;</td>
                                <td class="auto-style9">&nbsp;</td>
                                <td class="auto-style7">&nbsp;</td>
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
    </table>
</asp:Content>
