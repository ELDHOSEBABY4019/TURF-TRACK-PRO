<%@ Page Title="" Language="C#" MasterPageFile="~/customer/customer.Master" AutoEventWireup="true" CodeBehind="profileviewingpage.aspx.cs" Inherits="turfbookingproject.customer.profileviewingpage" %>
<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">
    <table class="auto-style1">
        <%--<tr>
            <td>&nbsp;</td>
            <td>&nbsp;</td>
            <td>&nbsp;</td>
        </tr>
        <tr>
            <td>&nbsp;</td>
            <td>Your Profile</td>
            <td>&nbsp;</td>
        </tr>
        <tr>
            <td>&nbsp;</td>
            <td>&nbsp;</td>
            <td>&nbsp;</td>
        </tr>
        <tr>
            <td>&nbsp;</td>
            <td>User Name</td>
            <td>
                :
                <asp:Label ID="Label1" runat="server" Text="Label"></asp:Label>
            </td>
        </tr>
        <tr>
            <td>&nbsp;</td>
            <td>&nbsp;</td>
            <td>&nbsp;</td>
        </tr>
        <tr>
            <td>&nbsp;</td>
            <td>E-Mail ID</td>
            <td>
                :
                <asp:Label ID="Label2" runat="server" Text="Label"></asp:Label>
            </td>
        </tr>
        <tr>
            <td>&nbsp;</td>
            <td>&nbsp;</td>
            <td>&nbsp;</td>
        </tr>
        <tr>
            <td>&nbsp;</td>
            <td>Mobile Number</td>
            <td>
                :
                <asp:Label ID="Label3" runat="server" Text="Label"></asp:Label>
            </td>
        </tr>
        <tr>
            <td>&nbsp;</td>
            <td>&nbsp;</td>
            <td>
                &nbsp;</td>
        </tr>
        <tr>
            <td>&nbsp;</td>
            <td>&nbsp;</td>
            <td>
                <asp:Button ID="Button1" runat="server" Text="Edit Your Profile" />
            </td>
        </tr>
        <tr>
            <td>&nbsp;</td>
            <td>&nbsp;</td>
            <td>
                &nbsp;</td>
        </tr>--%>
        <div class="card">
                            <form class="form-horizontal">
                                <div class="card-body">
                                    <h4 class="card-title">Personal Info</h4>
                                    <div class="form-group row">
                                        <label for="fname" class="col-sm-3 text-right control-label col-form-label">User Name</label>
                                        <div class="col-sm-9">
                                            <%--<input type="text" class="form-control" id="fname" placeholder="First Name Here">--%>
                                            <asp:TextBox ID="TextBox1" class="form-control" placeholder="First Name Here" runat="server" Enabled="True" ReadOnly="True"></asp:TextBox>
                                        </div>
                                    </div>
                                   
                                   
                                    <div class="form-group row">
                                        <label for="email1" class="col-sm-3 text-right control-label col-form-label">Email</label>
                                        <div class="col-sm-9">
                                           <%-- <input type="text" class="form-control" id="email1" placeholder="Company Name Here">--%>
                                             <asp:TextBox ID="TextBox2" class="form-control" placeholder="First Name Here" runat="server" Enabled="True" ReadOnly="True"></asp:TextBox>
                                        </div>
                                    </div>
                                    <div class="form-group row">
                                        <label for="cono1" class="col-sm-3 text-right control-label col-form-label">Contact No</label>
                                        <div class="col-sm-9">
                                            <%--<input type="text" class="form-control" id="cono1" placeholder="Contact No Here">--%>
                                            <asp:TextBox ID="TextBox3" class="form-control" placeholder="First Name Here" runat="server" Enabled="True" ReadOnly="True"></asp:TextBox>
                                        </div>
                                    </div>                                   
                                </div>
                                <div class="border-top">
                                    <div class="card-body">
                                        <%--<button type="button" class="btn btn-primary">Submit</button>--%>
                                        <asp:Button ID="Button1" runat="server" class="btn btn-primary" OnClick="Button1_Click" Text="Edit" />

                                    </div>
                                </div>
                            </form>
                        </div>
        </table>
</asp:Content>
