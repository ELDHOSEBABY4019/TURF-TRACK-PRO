<%@ Page Title="" Language="C#" MasterPageFile="~/admin/admin.Master" AutoEventWireup="true" CodeBehind="districtadding.aspx.cs" Inherits="turfbookingproject.admin.districtadding" %>
<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
    <style type="text/css">
        .auto-style1 {
            width: 100%;
        }
        .auto-style2 {
            height: 29px;
        }
    </style>
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">
     <div class="row g-4">
        <div class="col-sm-12 col-xl-12">
            <div class="bg-secondary rounded h-100 p-4">
    <table class="auto-style1">
        <tr>
            <td colspan="2"><b><h1>All Districts Available</h1></b></td>
        </tr>
        <tr>
            <td>&nbsp;</td>
            <td>&nbsp;</td>
        </tr>
        <tr>
            <td class="auto-style2">District Name</td>
            <td class="auto-style2">
                <asp:TextBox ID="TextBox1" runat="server" class="form-control"></asp:TextBox>
            </td>
        </tr>
        <tr>
            <td>&nbsp;</td>
            <td>&nbsp;</td>
        </tr>
        <tr>
            <td>&nbsp;</td>
            <td>
                <asp:Button ID="Button1" runat="server" class="btn btn-outline-light m-2" OnClick="Button1_Click" Text="Add" />
            </td>
        </tr>
        <tr>
            <td>&nbsp;</td>
            <td>&nbsp;</td>
        </tr>
        <tr>
            <td>&nbsp;</td>
            <td>
                <asp:Repeater ID="Repeater1" runat="server">
                    <HeaderTemplate>
                        <table border="1">
                            <tr> 
                                <th>District ID</th>
                                <th>District name</th>   
                            </tr>
                    </HeaderTemplate>
                    <ItemTemplate>
                        <tr>
                             <td><%# Eval("districtid") %></td>
                            <td><%# Eval("districtname") %></td>                                                       
                             </tr>                           
                    </ItemTemplate>
                    <FooterTemplate>
                        </table>
                    </FooterTemplate>
                </asp:Repeater>
            </td>
        </tr>
    </table>
                </div>
            </div>
</asp:Content>
