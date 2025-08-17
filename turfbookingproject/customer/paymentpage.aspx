<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="paymentpage.aspx.cs" Inherits="turfbookingproject.customer.paymentpage" %>

<!DOCTYPE html>

<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    <meta charset="UTF-8">
    <title>Document</title>
    <link href="https://fonts.googleapis.com/css?family=Montserrat:400,700" rel="stylesheet">
    <link rel="stylesheet" href="style.css">
    <meta name="robots" content="noindex,follow" />
</head>
<body>

    <div class="checkout-panel">
        <div class="panel-body">
            <h2 class="title">Checkout</h2>

            <div class="progress-bar">
                <div class="step active"></div>
                <div class="step active"></div>
                <div class="step"></div>
                <div class="step"></div>
            </div>

            <form id="form1" runat="server">

            <div class="payment-method">
                <label for="card" class="method card">
                    <div class="card-logos">
                        <img src="img/visa_logo.png" />
                        <img src="img/mastercard_logo.png" />
                    </div>

                    <div class="radio-input">
                        <input id="card" type="radio" name="payment">
                        Pay ₹<asp:Label ID="Label2" runat="server" Text="Label"></asp:Label>
&nbsp;with credit card
                    </div>
                </label>

                <label for="paypal" class="method paypal">
                    <img src="img/paypal_logo.png" />
                    <div class="radio-input">
                        <input id="paypal" type="radio" name="payment">
                        Pay ₹<asp:Label ID="Label1" runat="server" Text="Label"></asp:Label>
&nbsp;with PayPal
                    </div>
                </label>
            </div>
                <div>
                    <div class="input-fields">
                        <div class="column-1">
                            <label for="cardholder">Cardholder's Name</label>
                            <%--<input type="text" id="cardholder" />--%>
                            <asp:TextBox ID="TextBox1" runat="server"></asp:TextBox><br>
                            <asp:RequiredFieldValidator ID="RequiredFieldValidator1" runat="server" ErrorMessage="*This field is required" ControlToValidate="TextBox1"></asp:RequiredFieldValidator>
                            <div class="small-inputs">
                                <div>
                                    <label for="date">Valid thru</label>
                                   <%-- <input type="text" id="date" placeholder="MM " />--%>
                                    <asp:TextBox ID="TextBox3" runat="server" placeholder="MM" MaxLength="2"></asp:TextBox><br>
                                     <asp:RequiredFieldValidator ID="RequiredFieldValidator2" runat="server" ErrorMessage="*This field is required" ControlToValidate="TextBox3"></asp:RequiredFieldValidator>
                                    <%--<input type="text" id="date" placeholder="YY" />--%>
                                    <asp:TextBox ID="TextBox4" runat="server" placeholder="YY" MaxLength="2"></asp:TextBox><br>
                                     <asp:RequiredFieldValidator ID="RequiredFieldValidator3" runat="server" ErrorMessage="*This field is required" ControlToValidate="TextBox4"></asp:RequiredFieldValidator>
                                </div>



                                <div>
                                    <label for="verification">CVV / CVC *</label>
                                    <%--<input type="password" id="verification" />--%>
                                    <asp:TextBox ID="TextBox5" runat="server" TextMode="Password" MaxLength="3"></asp:TextBox><br>
                                     <asp:RequiredFieldValidator ID="RequiredFieldValidator4" runat="server" ErrorMessage="*This field is required" ControlToValidate="TextBox5"></asp:RequiredFieldValidator>

                                </div>
                            </div>

                        </div>
                        <div class="column-2">
                            <label for="cardnumber">Card Number</label>
                             <asp:TextBox ID="TextBox2" runat="server" TextMode="Password" MaxLength="16"></asp:TextBox><br>
                            <%--<asp:RequiredFieldValidator ID="RequiredFieldValidator5" runat="server" ErrorMessage="*This field is required" ControlToValidate="TextBox2"></asp:RequiredFieldValidator>--%>
                            <asp:Label ID="Label3" runat="server" Text="Enter a valid card number"></asp:Label>

                            <span class="info">* CVV or CVC is the card security code, unique three digits number on the back of your card separate from its number.</span>
                        </div>
                    </div>

                    <div class="panel-footer">
                       <%-- <button class="btn back-btn">Back</button>--%>
                        <asp:Button ID="Button1" runat="server" class="btn back-btn" OnClick="Button1_Click" Text="Back" />
                        <asp:Button ID="Button2" runat="server" class="btn next-btn" OnClick="Button2_Click" Text="Pay" />
                        <%--<button class="btn next-btn">Next Step</button>--%>

                    </div>
                </div>
            </form>
        </div>
    </div>




    <%--<script src="https://cdnjs.cloudflare.com/ajax/libs/jquery/3.1.1/jquery.min.js"></script>--%>
    <script src="script.js"></script>
</body>
</html>
