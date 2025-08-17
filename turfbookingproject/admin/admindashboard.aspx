<%@ Page Title="" Language="C#" MasterPageFile="~/admin/admin.Master" AutoEventWireup="true" CodeBehind="admindashboard.aspx.cs" Inherits="turfbookingproject.admin.admindashboard" %>
<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">
    <div class="container-fluid pt-4 px-4">
        <b><h1>Dashboard</h1></b>
                <div class="row g-4">
                    <div class="col-sm-6 col-xl-6">
                        <div class="bg-secondary rounded d-flex align-items-center justify-content-between p-4">
                            <i class="fas fa-futbol fa-6x text-primary"></i>
                            <div class="ms-3">
                                <h3><p class="mb-2">Total No. of turfs</p><h3>
                                <h4 class="mb-0" align="right">
                                    <asp:Label ID="Label1" runat="server" Text="Label"></asp:Label>
                                </h4>
                            </div>
                        </div>
                    </div>
                    <div class="col-sm-6 col-xl-6">
                        <div class="bg-secondary rounded d-flex align-items-center justify-content-between p-4">
                            <i class="fas fa-user fa-6x text-primary customer-icon"></i>
                            <div class="ms-3">
                                <h3><p class="mb-2">Total No. of Customers</p></h3>
                                <h4 class="mb-0" align="right">
                                    <asp:Label ID="Label2" runat="server" Text="Label"></asp:Label>
                                </h4>
                            </div>
                        </div>
                    </div> 
                    <br><br>
                   <div class="col-sm-6 col-xl-6">
                        <div class="bg-secondary rounded d-flex align-items-center justify-content-between p-4">
                         <i class="fas fa-calendar fa-6x text-primary calendar-icon"></i>
                            <div class="ms-3">
                                <h3><p class="mb-2">Total No. of Bookings</p></h3>
                                <h4 class="mb-0" align="right">
                                    <asp:Label ID="Label3" runat="server" Text="Label"></asp:Label>
                                </h4>
                            </div>
                        </div>
                    </div>  
                    <div class="col-sm-6 col-xl-6">
                        <div class="bg-secondary rounded d-flex align-items-center justify-content-between p-4">
                            <i class="fas fa-comment-alt fa-6x text-primary feedback-icon"></i>
                            <div class="ms-3">
                                <h3><p class="mb-2">Feedbacks</p></h3>
                                <h4 class="mb-0" align="right">
                                    <asp:Label ID="Label4" runat="server" Text="Label"></asp:Label>
                                </h4>
                            </div>
                        </div>
                    </div> 
                    <div class="col-sm-6 col-xl-6">
                        <div class="bg-secondary rounded d-flex align-items-center justify-content-between p-4">
                           <i class="fa fa-chart-line fa-6x text-primary"></i>
                            <div class="ms-3">
                                <h3><p class="mb-2">Total Amount</p></h3>
                                <h4 class="mb-0" align="right">
                                    <asp:Label ID="Label5" runat="server" Text="Label"></asp:Label>
                                </h4>
                            </div>
                        </div>
                    </div> 
                    <div class="col-sm-6 col-xl-6">
                        <div class="bg-secondary rounded d-flex align-items-center justify-content-between p-4">
                            <i class="fas fa-times-circle fa-6x text-danger cancel-booking-icon"></i>
                            <div class="ms-3">
                                <h3><p class="mb-2">Cancelled Bookings</p></h3>
                                <h4 class="mb-0" align="right">
                                    <asp:Label ID="Label6" runat="server" Text="Label"></asp:Label>
                                </h4>
                            </div>
                        </div>
                    </div> 
                </div>
            </div>
       <!-- Footer Start -->
            <div class="container-fluid pt-4 px-4">
                <div class="bg-secondary rounded-top p-4">
                    <div class="row">
                        <div class="col-12 col-sm-6 text-center text-sm-start">
                            &copy; <a href="#">www.turftrackpro.com</a>, All Right Reserved. 
                        </div>
                        <div class="col-12 col-sm-6 text-center text-sm-end">
                            <!--/*** This template is free as long as you keep the footer author’s credit link/attribution link/backlink. If you'd like to use the template without the footer author’s credit link/attribution link/backlink, you can purchase the Credit Removal License from "https://htmlcodex.com/credit-removal". Thank you for your support. ***/-->
                            
                        </div>
                    </div>
                </div>
            </div>
            <!-- Footer End -->
    
</asp:Content>
