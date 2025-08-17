<%@ Page Title="" Language="C#" MasterPageFile="~/customer/customer.Master" AutoEventWireup="true" CodeBehind="changepassword.aspx.cs" Inherits="turfbookingproject.customer.changepassword" %>
<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">
    <table class="auto-style1">
        <div class="preloader">
            <div class="lds-ripple">
                <div class="lds-pos"></div>
                <div class="lds-pos"></div>
            </div>
        </div>
        <div class="card">
            <form class="form-horizontal">
                <div class="card-body">
                    <h4 class="card-title">Change Password</h4>
                    <div class="form-group row">
                        <label for="curpass" class="col-sm-3 text-right control-label col-form-label">Current Password</label><br>
                        <div class="col-sm-9">
                            <%--<input type="text" class="form-control" id="fname" placeholder="First Name Here">--%>
                            <asp:TextBox ID="TextBox1" class="form-control" runat="server" placeholder="Enter your current password" Enabled="True" TextMode="Password"></asp:TextBox>
                        </div>
                    </div>


                    <div class="form-group row">
                        <label for="newpass1" class="col-sm-3 text-right control-label col-form-label">New Password</label><br>
                        <div class="col-sm-9">
                            <%-- <input type="text" class="form-control" id="email1" placeholder="Company Name Here">--%>
                            <asp:TextBox ID="TextBox2" class="form-control" runat="server" placeholder="Enter your new password" Enabled="True" TextMode="Password"></asp:TextBox>
                        </div>
                    </div>
                    <div class="form-group row">
                        <label for="cono1" class="col-sm-3 text-right control-label col-form-label">Confirm Password</label><br>
                        <div class="col-sm-9">
                            <%--<input type="text" class="form-control" id="cono1" placeholder="Contact No Here">--%>
                            <asp:TextBox ID="TextBox3" class="form-control" runat="server" placeholder="Confirm your new password" Enabled="True" TextMode="Password"></asp:TextBox>
                        </div>
                    </div>
                </div>
                <div class="border-top">
                    <div class="card-body">
                        <%--<button type="button" class="btn btn-primary">Submit</button>--%>
                        <asp:Button ID="Button1" runat="server" class="btn btn-primary" OnClick="Button1_Click" Text="Get Password" />
                    </div>
                </div>
            </form>

            <asp:Label ID="Label1" runat="server" Text="Label"></asp:Label>
        </div>


    </table>
</asp:Content>
