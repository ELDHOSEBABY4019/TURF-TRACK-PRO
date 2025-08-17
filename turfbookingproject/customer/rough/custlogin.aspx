<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="custlogin.aspx.cs" Inherits="turfbookingproject.customer.custlogin" %>

<!DOCTYPE html>

<html xmlns="http://www.w3.org/1999/xhtml">
<head>
    <title>Login Page</title>
    <meta charset="utf-8">
    <meta name="viewport" content="width=device-width, initial-scale=1, shrink-to-fit=no">

    <link href="https://fonts.googleapis.com/css?family=Lato:300,400,700&display=swap" rel="stylesheet">

    <link rel="stylesheet" href="https://stackpath.bootstrapcdn.com/font-awesome/4.7.0/css/font-awesome.min.css">

    <link rel="stylesheet" href="css/style.css">
</head>
<body class="img js-fullheight" style="background-image: url(images/football_theme_image_03_hd_pictures_168218.jpg);">
    <section class="ftco-section">
        <div class="container">
            <div class="row justify-content-center">
                <div class="col-md-6 text-center mb-5">
                    <h2 class="heading-section">&nbsp;</h2>
                </div>
            </div>
            <div class="row justify-content-center">
                <div class="col-md-6 col-lg-4">
                    <div class="login-wrap p-0">
                        <h3 class="mb-4 text-center">Have an account?</h3>
                        <form id="form1" runat="server" class="signin-form">
                            <div class="form-group">
                                <asp:TextBox ID="TextBox1" runat="server" placeholder="Enter your email id" class="form-control" Width="348px"></asp:TextBox>
                            </div>
                            <div class="form-group">
                                <asp:TextBox ID="TextBox2" runat="server" placeholder="Enter your password" TextMode="Password" class="form-control" Width="348px"></asp:TextBox>
                            </div>
                            <div class="form-group">
                                <asp:Button ID="Button1" runat="server"  Text="Sign In" style="height: 29px" class="form-control btn btn-primary submit px-3" OnClick="Button1_Click" />
                                
                            </div>
                            <div class="form-group d-md-flex">
                                <div class="w-50">
                                   
                                </div>
                                <div class="w-50 text-md-right">
                                    <a href="customer/custregis2.aspx" style="color: #fff">Don't have an account?</a>
                                </div>
                            </div>                       
                        <div class="social d-flex text-center">
                            &nbsp;&nbsp;&nbsp;&nbsp;&nbsp;
                            <asp:Label ID="Label1" runat="server" ForeColor="White" Text="Label"></asp:Label>
                        </div>
                        </form>
                    </div>
                </div>
            </div>
        </div>
    </section>

    <script src="js/jquery.min.js"></script>
    <script src="js/popper.js"></script>
    <script src="js/bootstrap.min.js"></script>
    <script src="js/main.js"></script>
</body>
</html>
