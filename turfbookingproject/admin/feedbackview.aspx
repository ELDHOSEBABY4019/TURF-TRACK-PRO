<%@ Page Title="" Language="C#" MasterPageFile="~/admin/admin.Master" AutoEventWireup="true" CodeBehind="feedbackview.aspx.cs" Inherits="turfbookingproject.admin.feedbackview" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">
    <table class="w-100">
        <tr>
            <td>&nbsp;</td>
            <td>
                <h1>All Feedbacks Reported</h1>
            </td>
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
                                        <table border="1" class="table table-hover">
                                            <thead>
                                                <tr>
                                                    <%--<th>BookingID</th>
                                                    <th>Customer ID</th>--%>
                                                    <th>Customer Name</th>
                                                    <th>Customer Email</th>
                                                    <th>Feedback</th>

                                                </tr>
                                            </thead>
                                            <tbody>
                                    </HeaderTemplate>
                                    <ItemTemplate>
                                        <tr>
                                            <%--<td><%# Eval("bid") %></td>
                                            <td><%# Eval("custid") %></td>--%>
                                            <td><%# Eval("username") %></td>
                                            <td><%# Eval("mailid") %></td>
                                            <td><%# Eval("feedback") %></td>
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
        <tr>
            <td>&nbsp;</td>
            <td>&nbsp;</td>
        </tr>
    </table>
</asp:Content>
