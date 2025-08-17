<%@ Page Title="" Language="C#" MasterPageFile="~/admin/admin.Master" AutoEventWireup="true" CodeBehind="turftotalamount.aspx.cs" Inherits="turfbookingproject.admin.turftotalamount" %>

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
            <td><h1>Each Turf Total Earnings</h1></td>
        </tr>
        <tr>
            <td>&nbsp;</td>
            <td>&nbsp;</td>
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
                                                    <th>Turf Name</th>
                                                    <th>Place</th>
                                                    <%--<th>Pincode</th>--%>
                                                    <th>Total amount</th>


                                                </tr>
                                            </thead>
                                            <tbody>
                                    </HeaderTemplate>
                                    <ItemTemplate>
                                        <tr>
                                            <td><%# Eval("turfname") %></td>
                                            <td><%# Eval("location") %></td>
                                            <%-- <td><%# Eval("pincode") %></td>  --%>
                                            <td><%# Eval("total_amount") %></td>
                                        </tr>
                                    </ItemTemplate>
                                    <FooterTemplate>
                                        </tbody>
                                       </table>
                                    </FooterTemplate>
                                </asp:Repeater>
                                <br>                                 
                                <h3>Total Amount =
                                <asp:Label ID="Label1" runat="server" Text="Label"></asp:Label></h3>
                            </div>
                        </div>
                    </div>
                </div>
            </td>
        </tr>
        <tr>
            <td>&nbsp;</td>
            <td></td>
        </tr>
        <tr>
            <td>&nbsp;</td>
            <td>&nbsp;</td>
        </tr>
    </table>
</asp:Content>
