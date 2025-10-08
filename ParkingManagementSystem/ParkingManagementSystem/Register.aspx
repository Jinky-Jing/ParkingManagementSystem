<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="Register.aspx.cs" Inherits="ParkingManagementSystem.Register" %>

<!DOCTYPE html>

<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
<meta http-equiv="Content-Type" content="text/html; charset=utf-8"/>
    <meta name="viewport" content="width=device-width, initial-scale=1.0" />
    <title>新用户注册 - 停车场管理系统</title>
    <link href="Styles/Main.css" rel="stylesheet" />
    <link href="Styles/LoginRegister.css" rel="stylesheet" />
    <link rel="stylesheet" href="https://cdnjs.cloudflare.com/ajax/libs/font-awesome/5.15.4/css/all.min.css" />
</head>
<body class="register-page">
    <form id="form1" runat="server">
        <div class="auth-container">
            <div class="register-icon">
                <i class="fas fa-user-plus"></i>
            </div>
        
            <h2>新用户注册</h2>
            <p class="auth-subtitle">创建您的账号以使用停车场管理系统</p>
            
            <%-- 用于显示操作结果，如"注册成功"或"用户名已存在" --%>
            <asp:Label ID="lblMessage" runat="server" EnableViewState="false" Visible="false"></asp:Label>
            
            <div class="form-group">
                <div class="input-with-icon">
                    <i class="fas fa-user"></i>
                    <asp:TextBox ID="txtUsername" runat="server" CssClass="form-control" placeholder="请输入用户名（至少3个字符）"></asp:TextBox>
                </div>
                <asp:RequiredFieldValidator ID="rfvUsername" runat="server" ControlToValidate="txtUsername"
                    ErrorMessage="* 用户名不能为空" Display="Dynamic" CssClass="validator-error"></asp:RequiredFieldValidator>
            </div>
            
            <div class="form-group">
                <div class="input-with-icon">
                    <i class="fas fa-lock"></i>
                    <asp:TextBox ID="txtPassword" runat="server" TextMode="Password" CssClass="form-control" placeholder="请输入密码（至少6个字符）"></asp:TextBox>
                </div>
                <asp:RequiredFieldValidator ID="rfvPassword" runat="server" ControlToValidate="txtPassword"
                    ErrorMessage="* 密码不能为空" Display="Dynamic" CssClass="validator-error"></asp:RequiredFieldValidator>
            </div>

            <div class="form-group">
                <div class="input-with-icon">
                    <i class="fas fa-lock"></i>
                    <asp:TextBox ID="txtConfirmPassword" runat="server" TextMode="Password" CssClass="form-control" placeholder="请再次输入密码"></asp:TextBox>
                </div>
                <asp:CompareValidator ID="cvPassword" runat="server" ControlToValidate="txtConfirmPassword" ControlToCompare="txtPassword"
                     ErrorMessage="* 两次输入的密码不一致" Operator="Equal" Display="Dynamic" CssClass="validator-error"></asp:CompareValidator>
            </div>

            <div class="form-group">
                <div class="input-with-icon">
                    <i class="fas fa-id-card"></i>
                    <asp:TextBox ID="txtFullName" runat="server" CssClass="form-control" placeholder="请输入真实姓名，例如：张三"></asp:TextBox>
                </div>
                <asp:RequiredFieldValidator ID="rfvFullName" runat="server" ControlToValidate="txtFullName"
                    ErrorMessage="* 真实姓名不能为空" Display="Dynamic" CssClass="validator-error"></asp:RequiredFieldValidator>
            </div>

            <div class="form-group">
                <div class="input-with-icon">
                    <i class="fas fa-car"></i>
                    <asp:TextBox ID="txtLicensePlate" runat="server" CssClass="form-control" placeholder="请输入车牌号，例如：京A88888"></asp:TextBox>
                </div>
                <asp:RequiredFieldValidator ID="rfvLicensePlate" runat="server" ControlToValidate="txtLicensePlate"
                    ErrorMessage="* 车牌号不能为空" Display="Dynamic" CssClass="validator-error"></asp:RequiredFieldValidator>
            </div>

            <div class="form-group">
                <asp:Button ID="btnRegister" runat="server" Text="立即注册" OnClick="btnRegister_Click" CssClass="auth-button" />
            </div>

            <div class="switch-action">
                已有账号？<a href="Login.aspx">返回登录</a>
            </div>
        </div>
    </form>
</body>
</html>