<%@ Page Title="" Language="C#" MasterPageFile="~/customer/customer.Master" AutoEventWireup="true" CodeBehind="feedback1.aspx.cs" Inherits="turfbookingproject.customer.feedback1" %>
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
            <td>&nbsp;</td>
        </tr>
        <tr>
            <td>&nbsp;</td>
            <td>
    <asp:Repeater ID="Repeater1" runat="server" >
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
                                            <td>                                
                                <asp:Button ID="feebackid" OnClick="feebackid_Click" CommandName='<%# Eval("bid") %>' runat="server" class="btn btn-primary btn-sm" Text="Feedback"  />
                            </td> 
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
