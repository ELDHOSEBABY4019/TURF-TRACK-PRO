<%@ Page Title="" Language="C#" MasterPageFile="~/admin/admin.Master" AutoEventWireup="true" CodeBehind="maxcust.aspx.cs" Inherits="turfbookingproject.admin.maxcust" %>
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
                        <h6 class="mb-4">CUSTOMER REPORT</h6>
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
                                            <th>Customer Name</th>
                                            <th>No. of bookings</th>
                                            
                                        </tr>
                                    </thead>
                                    <tbody>
                            </HeaderTemplate>
                            <ItemTemplate>
                                <tr>
                                    <td><%# Eval("username") %></td>  
                                    <td><%# Eval("cno") %></td>
                                </tr>
                            </ItemTemplate>
                            <FooterTemplate>
                                </tbody>
                                       </table>
                            </FooterTemplate>
                        </asp:Repeater>
                        <br>
                        <%--<h3>
                            Number of Bookings :<asp:Label ID="Label1" runat="server" Text="Label"></asp:Label></h3>--%>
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
