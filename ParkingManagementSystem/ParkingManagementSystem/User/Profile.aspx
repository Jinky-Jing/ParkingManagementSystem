<%@ Page Title="个人资料" Language="C#" MasterPageFile="~/User.Master" AutoEventWireup="true" CodeBehind="Profile.aspx.cs" Inherits="ParkingManagementSystem.User.Profile" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
    <style>
        .profile-section {
            background-color: #fff;
            padding: 25px;
            border-radius: 8px;
            box-shadow: 0 2px 8px rgba(0,0,0,0.1);
            margin-bottom: 30px;
        }
        .profile-section h2 {
            margin-top: 0;
            color: #005A9C;
            border-bottom: 2px solid #f0f0f0;
            padding-bottom: 10px;
        }
        .form-row {
            margin-bottom: 15px;
        }
        .form-row label {
            display: inline-block;
            width: 120px;
            font-weight: bold;
        }
        .form-row .asp-textbox { /* 给TextBox一个通用类 */
            width: 250px;
            padding: 8px;
            border: 1px solid #ccc;
            border-radius: 4px;
        }
        .form-row .asp-label { /* 给Label一个通用类 */
             color: #555;
        }
        .validator-error {
            color: #d9534f;
            font-size: 0.9em;
            margin-left: 5px;
        }
    </style>
</asp:Content>

<asp:Content ID="Content2" ContentPlaceHolderID="MainContent" runat="server">
    <h1>个人资料管理</h1>
    <p>您可以在此页面更新您的个人信息和登录密码。</p>
    
    <asp:Label ID="lblMessage" runat="server" EnableViewState="false" style="display:block; margin-bottom:15px; font-weight:bold;"></asp:Label>

    <%-- 第一个板块：更新基本信息 --%>
    <div class="profile-section">
        <h2>基本信息</h2>
        <div class="form-row">
            <label>用户名:</label>
            <asp:Label ID="lblUsername" runat="server" CssClass="asp-label"></asp:Label>
        </div>
        <div class="form-row">
            <label>真实姓名:</label>
            <asp:Label ID="lblFullName" runat="server" CssClass="asp-label"></asp:Label>
        </div>
        <div class="form-row">
            <label for="txtLicensePlate">车牌号:</label>
            <asp:TextBox ID="txtLicensePlate" runat="server" CssClass="asp-textbox"></asp:TextBox>
        </div>
        <div class="form-row" style="padding-left: 125px;">
            <asp:Button ID="btnUpdateInfo" runat="server" Text="更新车牌号" OnClick="btnUpdateInfo_Click" CssClass="asp-button" />
        </div>
    </div>

    <%-- 第二个板块：修改密码 --%>
    <div class="profile-section">
        <h2>修改密码</h2>
        <div class="form-row">
            <label for="txtOldPassword">旧密码:</label>
            <asp:TextBox ID="txtOldPassword" runat="server" TextMode="Password" CssClass="asp-textbox"></asp:TextBox>
        </div>
        <div class="form-row">
            <label for="txtNewPassword">新密码:</label>
            <asp:TextBox ID="txtNewPassword" runat="server" TextMode="Password" CssClass="asp-textbox"></asp:TextBox>
        </div>
        <div class="form-row">
            <label for="txtConfirmNewPassword">确认新密码:</label>
            <asp:TextBox ID="txtConfirmNewPassword" runat="server" TextMode="Password" CssClass="asp-textbox"></asp:TextBox>
            <asp:CompareValidator ID="cvNewPassword" runat="server" ControlToCompare="txtNewPassword" ControlToValidate="txtConfirmNewPassword"
                ErrorMessage="* 两次输入的新密码不一致" Operator="Equal" Display="Dynamic" CssClass="validator-error"></asp:CompareValidator>
        </div>
        <div class="form-row" style="padding-left: 125px;">
            <asp:Button ID="btnChangePassword" runat="server" Text="确认修改密码" OnClick="btnChangePassword_Click" CssClass="asp-button" />
        </div>
    </div>

</asp:Content>