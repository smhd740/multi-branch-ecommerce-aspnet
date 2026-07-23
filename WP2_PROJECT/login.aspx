<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="login.aspx.cs" Inherits="WP2_PROJECT.login" %>
<!DOCTYPE html>
<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    <meta charset="utf-8" />
    <meta name="viewport" content="width=device-width, initial-scale=1.0" />
    <title>Login - Store Management System</title>
    <link href="https://fonts.googleapis.com/css2?family=Inter:wght@400;600;700&display=swap" rel="stylesheet" />
    <style>
        * {
            margin: 0;
            padding: 0;
            box-sizing: border-box;
        }

        body {
            font-family: 'Inter', sans-serif;
            background: linear-gradient(135deg, #667eea 0%, #764ba2 100%);
            min-height: 100vh;
            display: flex;
            align-items: center;
            justify-content: center;
            padding: 20px;
            position: relative;
            overflow: hidden;
        }

        body::before,
        body::after {
            content: '';
            position: absolute;
            border-radius: 50%;
            background: rgba(255, 255, 255, 0.1);
            animation: float 6s ease-in-out infinite;
        }

        body::before {
            width: 300px;
            height: 300px;
            top: -100px;
            left: -100px;
        }

        body::after {
            width: 400px;
            height: 400px;
            bottom: -150px;
            right: -150px;
            animation-delay: 3s;
        }

        @keyframes float {
            0%, 100% {
                transform: translateY(0) scale(1);
            }
            50% {
                transform: translateY(-20px) scale(1.05);
            }
        }

        .container {
            max-width: 450px;
            width: 100%;
            background: white;
            border-radius: 20px;
            box-shadow: 0 20px 60px rgba(0, 0, 0, 0.3);
            overflow: hidden;
            animation: slideUp 0.6s ease-out;
            position: relative;
            z-index: 1;
        }

        @keyframes slideUp {
            from {
                opacity: 0;
                transform: translateY(30px);
            }
            to {
                opacity: 1;
                transform: translateY(0);
            }
        }

        .header {
            background: linear-gradient(135deg, #667eea 0%, #764ba2 100%);
            color: white;
            padding: 50px 40px;
            text-align: center;
            position: relative;
            overflow: hidden;
        }

        .header::before {
            content: '';
            position: absolute;
            top: -50%;
            left: -50%;
            width: 200%;
            height: 200%;
            background: radial-gradient(circle, rgba(255,255,255,0.1) 0%, transparent 70%);
            animation: pulse 4s ease-in-out infinite;
        }

        @keyframes pulse {
            0%, 100% {
                transform: scale(1);
                opacity: 0.5;
            }
            50% {
                transform: scale(1.1);
                opacity: 0.8;
            }
        }

        .header-icon {
            font-size: 3.5em;
            margin-bottom: 15px;
            display: inline-block;
            animation: bounce 2s ease-in-out infinite;
        }

        @keyframes bounce {
            0%, 100% {
                transform: translateY(0);
            }
            50% {
                transform: translateY(-10px);
            }
        }

        .header h3 {
            font-size: 2em;
            font-weight: 700;
            margin: 0;
            position: relative;
            z-index: 1;
        }

        .header p {
            font-size: 0.95em;
            opacity: 0.95;
            margin-top: 8px;
            position: relative;
            z-index: 1;
        }

        .form-content {
            padding: 45px 40px;
        }

        .welcome-text {
            text-align: center;
            margin-bottom: 30px;
        }

        .welcome-text h4 {
            font-size: 1.3em;
            color: #2d3748;
            margin-bottom: 5px;
        }

        .welcome-text p {
            color: #718096;
            font-size: 0.9em;
        }

        label {
            display: block;
            margin-bottom: 8px;
            font-weight: 600;
            color: #2d3748;
            font-size: 0.95em;
        }

        .input-group {
            position: relative;
            margin-bottom: 25px;
        }

        .input-icon {
            position: absolute;
            left: 15px;
            top: 50%;
            transform: translateY(-50%);
            font-size: 1.2em;
            color: #a0aec0;
            z-index: 1;
        }

        .form-control {
            width: 100%;
            padding: 14px 15px 14px 45px;
            border: 2px solid #e2e8f0;
            border-radius: 10px;
            font-size: 1em;
            font-family: 'Inter', sans-serif;
            transition: all 0.3s ease;
            background: #f7fafc;
        }

        .form-control:focus {
            outline: none;
            border-color: #667eea;
            background: white;
            box-shadow: 0 0 0 3px rgba(102, 126, 234, 0.1);
        }

        .form-control:hover {
            border-color: #cbd5e0;
        }

        .lgnbtn {
            width: 100%;
            padding: 15px;
            border: none;
            border-radius: 10px;
            font-size: 1.1em;
            font-weight: 600;
            cursor: pointer;
            transition: all 0.3s ease;
            font-family: 'Inter', sans-serif;
            background: linear-gradient(135deg, #667eea 0%, #764ba2 100%);
            color: white;
            box-shadow: 0 5px 15px rgba(102, 126, 234, 0.3);
            margin-bottom: 12px;
        }

        .lgnbtn:hover {
            transform: translateY(-2px);
            box-shadow: 0 8px 25px rgba(102, 126, 234, 0.4);
        }

        .lgnbtn:active {
            transform: translateY(0);
        }

        .cnbtn {
            width: 100%;
            padding: 15px;
            border: none;
            border-radius: 10px;
            font-size: 1.1em;
            font-weight: 600;
            cursor: pointer;
            transition: all 0.3s ease;
            font-family: 'Inter', sans-serif;
            background: #e2e8f0;
            color: #2d3748;
        }

        .cnbtn:hover {
            background: #cbd5e0;
            transform: translateY(-2px);
        }

        .cnbtn:active {
            transform: translateY(0);
        }

        /* Message Styles - IMPORTANT */
        .error-message {
            background: #fed7d7;
            color: #742a2a;
            padding: 12px;
            border-radius: 8px;
            margin-bottom: 20px;
            border-left: 4px solid #f56565;
            font-size: 0.9em;
            text-align: center;
            animation: slideDown 0.3s ease-out;
        }

        @keyframes slideDown {
            from {
                opacity: 0;
                transform: translateY(-10px);
            }
            to {
                opacity: 1;
                transform: translateY(0);
            }
        }

        .success-message {
            background: #c6f6d5;
            color: #22543d;
            padding: 12px;
            border-radius: 8px;
            margin-bottom: 20px;
            border-left: 4px solid #48bb78;
            font-size: 0.9em;
            text-align: center;
        }

        .info-text {
            text-align: center;
            margin-top: 20px;
            padding-top: 20px;
            border-top: 1px solid #e2e8f0;
        }

        .info-text p {
            color: #718096;
            font-size: 0.85em;
            line-height: 1.6;
        }

        @media (max-width: 480px) {
            .container {
                border-radius: 15px;
            }

            .header {
                padding: 40px 25px;
            }

            .header h3 {
                font-size: 1.6em;
            }

            .form-content {
                padding: 35px 25px;
            }

            .welcome-text h4 {
                font-size: 1.1em;
            }
        }
    </style>
</head>
<body>
    <form id="form1" runat="server">
        <div class="container">
            <div class="header">
                <div class="header-icon">🏪</div>
                <h3>Store Management System</h3>
                <p>Employee Login Portal</p>
            </div>
            <div class="form-content">
                <div class="welcome-text">
                    <h4>Welcome Back!</h4>
                    <p>Please login to your account</p>
                </div>

                <!-- ⭐ IMPORTANT: Error/Success Message Label ⭐ -->
                <asp:Label ID="lblMessage" runat="server" CssClass="error-message" Visible="false"></asp:Label>

                <label>Username</label>
                <div class="input-group">
                    <span class="input-icon">👤</span>
                    <asp:TextBox runat="server" ID="txt_Username" CssClass="form-control" 
                                 placeholder="Enter your username"></asp:TextBox>
                </div>
                
                <label>Password</label>
                <div class="input-group">
                    <span class="input-icon">🔒</span>
                    <asp:TextBox runat="server" ID="txt_password" TextMode="Password" 
                                 CssClass="form-control" placeholder="Enter your password"></asp:TextBox>
                </div>
                
                <asp:Button runat="server" ID="btn_Login" CssClass="lgnbtn" 
                           Text="Login" OnClick="btn_Login_Click" />
                <asp:Button runat="server" ID="btn_cancel" Text="Cancel" 
                           CssClass="cnbtn" OnClick="btn_cancel_Click" />

                <div class="info-text">
                    <p>🔐 Secure login protected by encryption</p>
                </div>
            </div>
        </div>
    </form>
</body>
</html>