<%@ Page Title="" Language="C#" MasterPageFile="~/admin/admin.Master" AutoEventWireup="true" CodeBehind="categoryshow.aspx.cs" Inherits="turfbookingproject.admin.categoryshow" %>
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
            <td colspan="2"><h1>All Category Available</h1></td>
            <td>&nbsp;</td>
        </tr>
        <tr>
            <td>
                &nbsp;</td>
            <td colspan="2">
                &nbsp;</td>
        </tr>
        <tr>
            <td>
                &nbsp;</td>
            <td>
                <div class="container-fluid pt-4 px-4">
                <div class="row g-4">
                    <div class="col-xl-12 col-sm-12">
                        <div class="bg-secondary rounded h-100 p-4">
                <asp:Repeater ID="Repeater1" runat="server" >
                    <HeaderTemplate>
                        <table border="1" class="table table-hover">
                            <tr> 
                                <th>Category ID</th>  
                                <th>Category name</th>                                
                                <th>Action</th> 
                                <th>Action</th> 
                            </tr>
                    </HeaderTemplate>
                    <ItemTemplate>
                        <tr>
                            <td><%# Eval("categoryid") %></td>
                            <td><%# Eval("categoryname") %></td> 
                            <td>                                
                                <asp:Button ID="cat_edit" OnClick="cat_edit_Click" CommandName='<%# Eval("categoryid") %>' class="btn btn-outline-warning m-2" runat="server" Text="Edit"  />
                            </td>                           
                            <td>                                
                                <asp:Button ID="cat_delete" OnClick="cat_delete_Click" CommandName='<%# Eval("categoryid") %>' class="btn btn-outline-danger m-2" runat="server" Text="Delete"  />
                            </td>                                                           
                             </tr>                           
                    </ItemTemplate>
                    <FooterTemplate>
                        </table>
                    </FooterTemplate>
                </asp:Repeater>
                    </div>
                        </div>
                    </div>
                    </div>
                
            </td>
            <td>&nbsp;</td>
        </tr>
        <tr>
            <td>
                &nbsp;</td>
            <td>
                &nbsp;</td>
            <td>&nbsp;</td>
        </tr>
        <tr>
            <td>
                &nbsp;</td>
            <td>
                &nbsp;</td>
            <td>&nbsp;</td>
        </tr>
    </table>
</asp:Content>
