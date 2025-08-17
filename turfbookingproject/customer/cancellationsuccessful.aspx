<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="cancellationsuccessful.aspx.cs" Inherits="turfbookingproject.customer.cancellationsuccessful" %>

<!DOCTYPE html>

<html xmlns="http://www.w3.org/1999/xhtml">
<head>
    <meta charset="UTF-8">
    <meta name="viewport" content="width=device-width, initial-scale=1.0">
    <title>Cancellation Successful</title>
    <style>
        body {
            font-family: Arial, sans-serif;
            background-color: #f4f4f4;
            margin: 0;
            padding: 0;
            display: flex;
            justify-content: center;
            align-items: center;
            min-height: 100vh;
        }

        .container {
            text-align: center;
            background-color: #fff;
            padding: 20px;
            border-radius: 5px;
            box-shadow: 0px 0px 10px rgba(0, 0, 0, 0.2);
        }

        h1 {
            color: #333;
        }

        p {
            color: #666;
        }

        .success-icon {
            font-size: 48px;
            color: #ff4000;
            margin-bottom: 20px;
        }

        .btn-back {
            background-color: #ff4000;
            color: #fff;
            border: none;
            padding: 10px 20px;
            text-align: center;
            text-decoration: none;
            display: inline-block;
            font-size: 16px;
            margin-top: 20px;
            cursor: pointer;
            border-radius: 3px;
        }

            .btn-back:hover {
                background-color: #ff6200;
            }
    </style>
</head>
<body>
    <form id="form1" runat="server">
        <div class="container">
            <i class="fas fa-check-circle success-icon"></i>
            <h1>Cancellation Successful</h1>
            <p>Your booking has been successfully canceled.<br>Your money will be refunded soon</p>
            <a href="home.aspx" class="btn-back">Back to Homepage</a>
        </div>

    </form>
</body>
</html>
