<%@ Page Title="" Language="C#" MasterPageFile="~/customer/customer.Master" AutoEventWireup="true" CodeBehind="bookingp3.aspx.cs" Inherits="turfbookingproject.customer.bookingp3" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
    <style type="text/css">
        .auto-style1 {
            width: 100%;
        }
        .auto-style2 {
            height: 32px;
        }
    </style>
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">
  <table class="auto-style1">
        <tr>
            <td>&nbsp;</td>
            <td colspan="3">&nbsp;</td>
            <td colspan="2">&nbsp;</td>
        </tr>
        <tr>
            <td>&nbsp;</td>
            <td colspan="3">&nbsp;</td>
            <td colspan="2">
                <asp:Label ID="Label8" runat="server" Text="Label" Visible="False"></asp:Label>
            &nbsp;<asp:Label ID="Label7" runat="server" Text="Label" Visible="False"></asp:Label>
            &nbsp;<asp:Label ID="Label15" runat="server" Text="Label" Visible="False"></asp:Label>
            </td>
        </tr>
        <tr>
            <td class="auto-style2"></td>
            <td colspan="3" class="auto-style2"></td>
            <td colspan="2" class="auto-style2">&nbsp;&nbsp;&nbsp;
                &nbsp;&nbsp;&nbsp;
            </td>
        </tr>
        <tr>
            <td rowspan="10">&nbsp;</td>
            <td rowspan="10">
                &nbsp;</td>
            <td colspan="2">
                <asp:Image ID="Image2" runat="server" Height="220px" Width="299px" />
            </td>
            <td rowspan="4">Select Date To Book:</td>
            <td rowspan="4">
                <asp:TextBox ID="TextBox1" runat="server" TextMode="Date"></asp:TextBox>
                <asp:RequiredFieldValidator ID="RequiredFieldValidator1" runat="server" ControlToValidate="TextBox1" ForeColor="Red" ErrorMessage="*select a date"></asp:RequiredFieldValidator>

              
                <asp:RangeValidator ID="RangeValidator1" runat="server" ErrorMessage="*please select a valid date" ForeColor="Red" ControlToValidate="TextBox1"></asp:RangeValidator><br><br>
                <asp:Button ID="Button2" runat="server" OnClick="Button2_Click" class="btn btn-success" Text="View Available Slots" />
            </td>
             
        </tr>
        <tr>
            <td>
                Name</td>
            <td>
                :<asp:Label ID="Label9" runat="server" Text="Label"></asp:Label>
            </td>
        </tr>
        <tr>
            <td>
                District</td>
            <td>
                :<asp:Label ID="Label10" runat="server" Text="Label"></asp:Label>
            </td>
        </tr>
        <tr>
            <td>
                Place</td>
            <td>
                :<asp:Label ID="Label11" runat="server" Text="Label"></asp:Label>
            </td>
        </tr>
        <tr>
            <td>
                Category</td>
            <td>
                :<asp:Label ID="Label12" runat="server" Text="Label"></asp:Label>
            </td>
            <td rowspan="2">Select your slot(time)</td>
            <td rowspan="2">
                <asp:DropDownList ID="DropDownList1" runat="server" class="btn btn-secondary dropdown-toggle">
                </asp:DropDownList><asp:Label ID="Label1" runat="server"  ForeColor="Red" Text="Label"></asp:Label>
            </td>
        </tr>
        <tr>
            <td>
                Price</td>
            <td>
                :<asp:Label ID="Label13" runat="server" Text="Label"></asp:Label>
            </td>
        </tr>
        
        <tr>
            <td colspan="2">
                &nbsp;</td>
            <td>&nbsp;</td>
            <td>
                <asp:Button ID="Button1" runat="server" OnClick="Button1_Click" Text="Book Now" class="btn btn-primary" />
            &nbsp;&nbsp;&nbsp;&nbsp;
            </td>
            <td rowspan="2">
                &nbsp;</td>
            <td rowspan="3">&nbsp;</td>
        </tr>
        <tr>
            <td colspan="2">
                
            </td>
        </tr>
        <tr>
            <td colspan="2">
                &nbsp;</td>
            <td>
               



                 <%-- <asp:RangeValidator ID="RangeValidator1" runat="server" ErrorMessage="RangeValidator">
                    TextBox1.Text=DateTime.Now.ToString("yyyy-MM-dd");
                    rvDate.MaximumValue = DateTime.Now.AddDays(7).ToString("yyyy-MM-dd");
                    MinimumValue=DateTime.Now.ToString("yyyy-MM-dd");
                </asp:RangeValidator>--%>
                <asp:Label ID="Label16" runat="server" Text="Label" ForeColor="Red"></asp:Label>
            </td>
        </tr>
        </table>
</asp:Content>
