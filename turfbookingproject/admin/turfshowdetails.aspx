<%@ Page Title="" Language="C#" MasterPageFile="~/admin/admin.Master" AutoEventWireup="true" CodeBehind="turfshowdetails.aspx.cs" Inherits="turfbookingproject.admin.turfshowdetails" %>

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
            <td>
                <h1>All Turf Details</h1>
            </td>
        </tr>
        <tr>
            <td>&nbsp;</td>
        </tr>
        <tr>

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
                                                    <th>District</th>
                                                    <th>Place</th>                                                   
                                                    <th>Category</th>                                                   
                                                    <th>Image</th>                                                    
                                                    <th>Action</th>
                                                    <th>Action</th>
                                                </tr>
                                            </thead>
                                            <tbody>
                                    </HeaderTemplate>
                                    <ItemTemplate>
                                        <tr>
                                            <td><%# Eval("turfname") %></td>
                                            <td><%# Eval("districtname") %></td>
                                            <td><%# Eval("placename") %></td>

                                            <td><%# Eval("categoryname") %></td>

                                            <td>
                                                <asp:Image ID="Image1" runat="server" Height="70px" ImageUrl='<%# "data:image/png;base64,"+Convert.ToBase64String((byte[])Eval("dimage"),0,((byte[])Eval("dimage")).Length) %>' Width="124px" /></td>

                                            <td>
                                                <asp:Button ID="btn_view" OnClick="btn_view_Click" CommandName='<%# Eval("turfid") %>' runat="server" class="btn btn-outline-info m-2" Text="View" /></td>
                                            <td>
                                                <asp:Button ID="btn_delete" OnClick="btn_delete_Click" CommandName='<%# Eval("turfid") %>' runat="server" class="btn btn-outline-danger m-2" Text="Delete" /></td>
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
        </tr>
        <tr>
            <td>&nbsp;</td>
        </tr>
        <tr>
            <td></td>
        </tr>
        <tr>
            <td>&nbsp;</td>
        </tr>
    </table>
</asp:Content>
