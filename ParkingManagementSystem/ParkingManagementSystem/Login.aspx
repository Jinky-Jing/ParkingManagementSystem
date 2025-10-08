<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="Login.aspx.cs" Inherits="ParkingManagementSystem.Login" %>

<!DOCTYPE html>

<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
<meta http-equiv="Content-Type" content="text/html; charset=utf-8"/>
    <meta name="viewport" content="width=device-width, initial-scale=1.0" />
    <title>登录 - 停车场管理系统</title>
    <link href="Styles/Main.css" rel="stylesheet" />
    <link href="Styles/LoginRegister.css" rel="stylesheet" />
    <link rel="stylesheet" href="https://cdnjs.cloudflare.com/ajax/libs/font-awesome/5.15.4/css/all.min.css" />
</head>
<body class="login-page">
    <form id="form1" runat="server">
        <div class="auth-container">
            <div class="login-icon">
                <i class="fas fa-parking"></i>
            </div>
            
            <h2>停车场管理系统</h2>
            <p class="auth-subtitle">欢迎回来！请登录您的账号</p>
            
            <%-- 用于显示错误信息，如"用户名或密码错误" --%>
            <asp:Label ID="lblMessage" runat="server" CssClass="error-message" Visible="false"></asp:Label>
            <asp:Label ID="lblDebug" runat="server" CssClass="error-message" Visible="false"></asp:Label>
            
            <div class="form-group">
                <div class="input-with-icon">
                    <i class="fas fa-user"></i>
                    <asp:TextBox ID="txtUsername" runat="server" CssClass="form-control" placeholder="请输入用户名"></asp:TextBox>
                </div>
            </div>
            
            <div class="form-group">
                <div class="input-with-icon">
                    <i class="fas fa-lock"></i>
                    <asp:TextBox ID="txtPassword" runat="server" TextMode="Password" CssClass="form-control" placeholder="请输入密码"></asp:TextBox>
                </div>
            </div>
            
            <div class="remember-me">
                <asp:CheckBox ID="chkRemember" runat="server" Text="记住我" />
            </div>

            <div class="form-group">
                <asp:Button ID="btnLogin" runat="server" Text="登 录" OnClick="btnLogin_Click" CssClass="auth-button" />
            </div>

            <div class="switch-action">
                还没有账号？<a href="Register.aspx">立即注册</a>
            </div>
        </div>
    </form>
</body>
</html>