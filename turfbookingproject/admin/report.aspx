<%@ Page Title="" Language="C#" MasterPageFile="~/admin/admin.Master" AutoEventWireup="true" CodeBehind="report.aspx.cs" Inherits="turfbookingproject.admin.report" %>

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
                <div class="col-sm-12 col-xl-6">
                    <div class="bg-secondary rounded h-100 p-4">
                        <h6 class="mb-4">BOOKING REPORTS</h6>
                        <form>
                            <div class="mb-3">
                                From Date:&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp; 
                                &nbsp;
                                <br />
                                <asp:TextBox ID="TextBox1" runat="server" class="form-control" TextMode="Date" Width="294px" MaxLength="6"></asp:TextBox>
                                <asp:RangeValidator ID="RangeValidator1" runat="server" ErrorMessage="*Enter a proper date" ControlToValidate="TextBox1"></asp:RangeValidator>
                            </div>
                            <div class="mb-3">
                                To Date:<br />
                                <asp:TextBox ID="TextBox2" runat="server" class="form-control" TextMode="Date" Width="295px" MaxLength="6"></asp:TextBox>
                                <asp:RangeValidator ID="RangeValidator2" runat="server" ErrorMessage="*Enter a proper date" ControlToValidate="TextBox2"></asp:RangeValidator>

                                &nbsp;
                                <br>
                                <asp:Button ID="Button1" runat="server" class="btn btn-primary" Text="Find" Width="301px" OnClick="Button1_Click" /><br><br>
                                <asp:Button ID="Button2" runat="server" class="btn btn-primary" Text="Clear" Width="301px" OnClick="Button2_Click" />
                                <br />
                                <br />
                            </div>
                        </form>
                    </div>
                </div>
                <br>
                <div class="col-sm-12 col-xl-12">
                    <div class="bg-secondary rounded h-100 p-4">
                        <asp:Repeater ID="Repeater1" runat="server">
                            <HeaderTemplate>
                                <table border="1" id="example" class="table table-hover">
                                    <thead>
                                        <tr>
                                            <th>Booking ID</th>
                                            <%--<th>Customer Name</th>--%>
                                            <th>Playing Date</th>
                                            <th>Turf Name</th>
                                            <%--<th>Time</th>
                                            <th>Location</th>
                                            <th>Playing Date</th>--%>
                                            <th>Rate</th>
                                             <th>Action</th>
                                        </tr>
                                    </thead>
                                    <tbody>
                            </HeaderTemplate>
                            <ItemTemplate>
                                <tr>
                                    <td><%# Eval("bid") %></td>                                  
                                    <td><%# Eval("gamedate") %></td>
                                    <td><%# Eval("turfname") %></td>
                                   <%-- <td><%# Eval("timeshow") %></td>
                                    <td><%# Eval("location") %></td>
                                    <td><%# Eval("gamedate") %></td>--%>
                                    <td><%# Eval("rate") %></td>
                                    <td>
                                       <asp:Button ID="btn_view" OnClick="btn_view_Click" CommandName='<%# Eval("bid") %>' runat="server" class="btn btn-outline-info m-2" Text="View" /></td>                                    
                                </tr>
                            </ItemTemplate>
                            <FooterTemplate>
                                </tbody>
                                       </table>
                            </FooterTemplate>
                        </asp:Repeater>
                        <br>
                        <h3>
                            Number of Bookings :<asp:Label ID="Label1" runat="server" Text="Label"></asp:Label></h3>
                    </div>
                </div>
            </td>
        </tr>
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
            <td></div>
                </div>
            </td>
        </tr>
        <tr>
            <td>&nbsp;</td>
            <td>&nbsp;</td>
        </tr>
        
    </table>
</asp:Content>
