<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="feedback3.aspx.cs" Inherits="turfbookingproject.customer.feedback3" %>

<!DOCTYPE html>

<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
     <meta charset="UTF-8">
    <meta name="viewport" content="width=device-width, initial-scale=1.0">
    <title>Feedback Submitted</title>
    <style>
        body {
            font-family: Arial, sans-serif;
            background-color: #f3f3f3;
            margin: 0;
            padding: 0;
            display: flex;
            justify-content: center;
            align-items: center;
            height: 100vh;
        }

        .container {
            background-color: #fff;
            max-width: 400px;
            padding: 20px;
            border-radius: 10px;
            box-shadow: 0 0 10px rgba(0, 0, 0, 0.2);
            text-align: center;
        }

        .icon {
            font-size: 80px;
            color: #ff4000;
        }

        h1 {
            color: #ff4000;
            margin-top: 10px;
        }

        .message {
            font-size: 24px;
            margin-bottom: 20px;
        }

        .btn {
            display: inline-block;
            padding: 10px 20px;
            background-color: #ff4000;
            color: #fff;
            text-decoration: none;
            border-radius: 5px;
            margin-top: 20px;
            transition: background-color 0.3s;
        }

        .btn:hover {
            background-color: #ff6200;
        }
    </style>
</head>
<body>
    <div class="container">
        <span class="icon">&#10004;</span>
        <h1>Feedback Submitted</h1>
        <p class="message">Thank you for your feedback!</p>
        <p>Your input is valuable to us and will help us improve our services.</p>
        <a href="home.aspx" class="btn">Back to Home</a>
    </div>
</body>
</html>

