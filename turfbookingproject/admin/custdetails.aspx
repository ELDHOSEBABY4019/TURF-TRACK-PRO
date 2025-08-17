<%@ Page Title="" Language="C#" MasterPageFile="~/admin/admin.Master" AutoEventWireup="true" CodeBehind="custdetails.aspx.cs" Inherits="turfbookingproject.admin.custdetails" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
    <style type="text/css">
        .auto-style1 {
            width: 100%;
        }

        .auto-style2 {
            height: 21px;
        }
    </style>
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">
    <table class="auto-style1">
        <tr>
            <td class="auto-style2" colspan="2"><h1>All Customers Details</h1></td>
        </tr>
        <tr>
            <td>&nbsp;</td>
            <td>&nbsp;</td>
        </tr>
        <tr>
            <td colspan="2">
                <div class="container-fluid pt-4 px-4">
                    <div class="row g-4">
                        <div class="col-xl-12 col-sm-12">
                            <div class="bg-secondary rounded h-100 p-4">
                                <asp:Repeater ID="Repeater1" runat="server">
                                    <HeaderTemplate>
                                        <table border="1" id="example" class="table table-hover">
                                            <thead>
                                                <tr>
                                                    <th>Customer ID</th>
                                                    <th>User Name</th>
                                                    <th>E-mail ID</th>
                                                    <th>Password</th>                                                    
                                                    <th>Phone number</th>

                                                </tr>
                                            </thead>
                                            <tbody>
                                    </HeaderTemplate>
                                    <ItemTemplate>
                                        <tr>
                                            <td><%# Eval("custid") %></td>
                                            <td><%# Eval("username") %></td>
                                            <td><%# Eval("mailid") %></td>
                                            <td><%# Eval("password") %></td>                                            
                                            <td><%# Eval("phonenum") %></td>
                                        </tr>
                                    </ItemTemplate>
                                    <FooterTemplate>
                                        </tbody>
                        </table>
                                    </FooterTemplate>
                                </asp:Repeater>
                            </div>
                        </div>
                    </div>
                </div>
            </td>
        </tr>
    </table>
</asp:Content>
