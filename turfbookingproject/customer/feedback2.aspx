<%@ Page Title="" Language="C#" MasterPageFile="~/customer/customer.Master" AutoEventWireup="true" CodeBehind="feedback2.aspx.cs" Inherits="turfbookingproject.customer.feedback2" %>
<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">
      <div class="card">
                            <form class="form-horizontal">
                                <div class="card-body">
                                    <h4 class="card-title">Feedback</h4>                          
                                    <div class="form-group row">
                                        <label for="cono1" class="col-sm-3 text-right control-label col-form-label">Message</label>
                                        <div class="col-sm-9">
                                            <%--<textarea class="form-control"></textarea>--%>
                                            <asp:TextBox ID="TextBox1" runat="server" class="form-control" TextMode="MultiLine"></asp:TextBox>
                                        </div>
                                       
                                    </div>
                                </div>
                                <div class="border-top">
                                    <div class="card-body">
                                        <%--<button type="button" class="btn btn-primary">Submit</button>--%>
                                        <asp:Button ID="Button1" runat="server" Text="Submit" class="btn btn-primary" OnClick="Button1_Click" />
                                    </div>
                                </div>
                            </form>
                        </div>

</asp:Content>
