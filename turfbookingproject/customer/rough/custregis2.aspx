<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="custregis2.aspx.cs" Inherits="turfbookingproject.customer.custregis2" %>

<!DOCTYPE html>

<html xmlns="http://www.w3.org/1999/xhtml">
<head>
    <meta charset="UTF-8">
    <meta name="viewport" content="width=device-width, initial-scale=1.0">
    <meta http-equiv="X-UA-Compatible" content="ie=edge">
    <title>Sign Up Form by Colorlib</title>

    <!-- Font Icon -->
    <link rel="stylesheet" href="registration/fonts/material-icon/css/material-design-iconic-font.min.css">

    <!-- Main css -->
    <link rel="stylesheet" href="registration/css/style.css">
    <style type="text/css">
        .auto-style2 {
            margin-bottom: 23px;
            position: relative;
            left: 16px;
            top: 0px;
            width: 527px;
        }
    </style>
</head>
<body>
    <div class="main">
        <div class="container">
            <div class="signup-content">
                <div class="signup-img">
                    <img src="registration/images/custregispic.jpg" alt="">
                </div>
                <div class="signup-form">
                    <form id="form1" runat="server" class="register-form">
                        <h2>Sign Up Page</h2>
                        <div class="form-row">
                            <div class="auto-style2">
                                <label for="name">Username :</label>
                                <asp:TextBox ID="TextBox1" runat="server" placeholder="Enter your username"></asp:TextBox>


                                <asp:RequiredFieldValidator ID="RequiredFieldValidator1" runat="server" ControlToValidate="TextBox1" ErrorMessage="*Username is required" ForeColor="#FF3300"></asp:RequiredFieldValidator>
                                <asp:RegularExpressionValidator ID="RegularExpressionValidator1" runat="server" ControlToValidate="TextBox1" ErrorMessage="*Use characters only for username" ValidationExpression="^[a-zA-Z\s]+$" ForeColor="#FF3300"></asp:RegularExpressionValidator>
                            </div>
                        </div>
                        <div class="form-group">
                            <label for="email">Email ID :</label>
                            <asp:TextBox ID="TextBox2" runat="server" placeholder="Enter your E-mail ID"></asp:TextBox>
                            <asp:RequiredFieldValidator ID="RequiredFieldValidator5" runat="server" ControlToValidate="TextBox2" ErrorMessage="Email ID is required" ForeColor="#FF3300"></asp:RequiredFieldValidator>
                        </div>
                        <div class="form-radio">
                        </div>

                        <div class="form-group">
                            <label for="password">Password :</label>
                            <asp:TextBox ID="TextBox3" runat="server" TextMode="Password" placeholder="Enter your password"></asp:TextBox>
                            <asp:RequiredFieldValidator ID="RequiredFieldValidator2" runat="server" ControlToValidate="TextBox3" ErrorMessage="Password is required" ForeColor="#FF3300"></asp:RequiredFieldValidator>

                        </div>
                        <div class="form-group">
                            <label for="cpassword">Confirm Password :</label>
                            <asp:TextBox ID="TextBox4" runat="server" TextMode="Password" placeholder="Re-enter the password"></asp:TextBox>
                            <asp:RequiredFieldValidator ID="RequiredFieldValidator3" runat="server" ControlToValidate="TextBox4" ErrorMessage="Re-enter your password here" ForeColor="#FF3300"></asp:RequiredFieldValidator>
                        </div>
                        <div class="form-group">
                            <label for="phno">Mobile Number :</label>
                            <asp:TextBox ID="TextBox5" runat="server" placeholder="Enter your mobile number"></asp:TextBox>
                            <asp:RequiredFieldValidator ID="RequiredFieldValidator4" runat="server" ControlToValidate="TextBox5" ErrorMessage="Phone number is required" ForeColor="#FF3300"></asp:RequiredFieldValidator>
                        </div>
                        <div class="form-submit">
                            <asp:Button ID="Button2" runat="server" Text="Reset All" OnClick="Button2_Click" class="submit" Width="131px" BackColor="#FF6600" />
                            <asp:Button ID="Button1" runat="server" Text="Submit Form" OnClick="Button1_Click" class="submit" BackColor="#FF6600" />
                            <br />
                            <br />
                            <asp:Label ID="Label1" runat="server" ForeColor="#FF3300" Text="Label"></asp:Label>
                            <br />

                            <br />

                        </div>
                    </form>
                </div>
            </div>
        </div>
    </div>
    <!-- JS -->
    <script src="registration/vendor/jquery/jquery.min.js"></script>
    <script src="registration/js/main.js"></script>
</body>
</html>
