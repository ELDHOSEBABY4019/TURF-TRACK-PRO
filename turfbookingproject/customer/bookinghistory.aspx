<%@ Page Title="" Language="C#" MasterPageFile="~/customer/customer.Master" AutoEventWireup="true" CodeBehind="bookinghistory.aspx.cs" Inherits="turfbookingproject.customer.bookinghistory" %>
<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
    <style type="text/css">
        .auto-style1 {
            width: 100%;
        }
    </style>
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">
    <table class="auto-style1">
        <tr>
            <td>&nbsp;</td>
            <td>&nbsp;</td>
        </tr>
        <tr>
            <td>&nbsp;</td>
            <td>Booking Details</td>
        </tr>
        <tr>
            <td>&nbsp;</td>
            <td>
                <asp:Repeater ID="Repeater1" runat="server">
                   <HeaderTemplate>
                                        <table border="1" id="example" class="table table-hover">
                                            <thead>
                                                <tr>
                                                    <th>Turf Name</th>
                                                    <th>Booking Date</th>
                                                    <th>Time</th>
                                                    <th>Location</th>
                                                    <th>Playing Date</th>
                                                                                                        
                                                </tr>
                                            </thead>
                                            <tbody>
                                    </HeaderTemplate>
                                    <ItemTemplate>
                                        <tr>
                                            <td><%# Eval("turfname") %></td>
                                            <td><%# Eval("currentdate") %></td>
                                            <td><%# Eval("timeshow") %></td>
                                            <td><%# Eval("location") %></td>
                                            
                                            <td><%# Eval("gamedate") %></td>
                                           
                                             </tr>
                                    </ItemTemplate>
                                    <FooterTemplate>
                                        </tbody>
                                       </table>
                                    </FooterTemplate>
                </asp:Repeater>
            </td>
        </tr>
        <tr>
            <td>&nbsp;</td>
            <td>&nbsp;</td>
        </tr>
        <tr>
            <td>&nbsp;</td>
            <td>Cancelled Bookings</td>
        </tr>
        <tr>
            <td>&nbsp;</td>
            <td>
                <asp:Repeater ID="Repeater2" runat="server">
                   <HeaderTemplate>
                                        <table border="1" id="example0" class="table table-hover">
                                            <thead>
                                                <tr>
                                                    <th>Turf Name</th>
                                                    <th>Booking Date</th>
                                                    <th>Time</th>
                                                    <th>Location</th>
                                                    <th>Playing Date</th>
                                                                                                        
                                                </tr>
                                            </thead>
                                            <tbody>
                                    </HeaderTemplate>
                                    <ItemTemplate>
                                        <tr>
                                            <td><%# Eval("turfname") %></td>
                                            <td><%# Eval("currentdate") %></td>
                                            <td><%# Eval("timeshow") %></td>
                                            <td><%# Eval("location") %></td>
                                            
                                            <td><%# Eval("gamedate") %></td>
                                           
                                             </tr>
                                    </ItemTemplate>
                                    <FooterTemplate>
                                        </tbody>
                                       </table>
                                    </FooterTemplate>
                </asp:Repeater>
            </td>
        </tr>
    </table>
</asp:Content>
