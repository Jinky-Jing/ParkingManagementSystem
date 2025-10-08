<%@ Page Title="用户首页" Language="C#" MasterPageFile="~/User.Master" AutoEventWireup="true" CodeBehind="UserDashboard.aspx.cs" Inherits="ParkingManagementSystem.User.UserDashboard" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
    <%-- 此页面可以添加特定的CSS样式 --%>
    <style>
        .dashboard-panel {
            background-color: #ffffff;
            padding: 25px;
            border-radius: 8px;
            box-shadow: 0 2px 8px rgba(0,0,0,0.1);
            margin-top: 20px;
        }
        .dashboard-panel h2 {
            margin-top: 0;
            color: #005A9C;
            border-bottom: 2px solid #f0f0f0;
            padding-bottom: 10px;
        }
        .status-info p {
            font-size: 1.1em;
            line-height: 1.8;
        }
        .status-info strong {
            color: #333;
            min-width: 100px;
            display: inline-block;
        }
    </style>
</asp:Content>

<asp:Content ID="Content2" ContentPlaceHolderID="MainContent" runat="server">
    
    <%-- 动态的欢迎标题 --%>
    <h1><asp:Literal ID="ltlWelcomeMessage" runat="server"></asp:Literal></h1>
    <p>欢迎使用停车场管理系统，您可以在这里查看您的停车状态和历史记录。</p>

    <div class="dashboard-panel">
        <h2>我的当前停车状态</h2>

        <%-- 当用户有车辆在场时，显示这个Panel --%>
        <asp:Panel ID="pnlIsParked" runat="server" Visible="false" CssClass="status-info">
            <p><strong>车 位 号:</strong> <asp:Label ID="lblSpaceNumber" runat="server"></asp:Label></p>
            <p><strong>入场时间:</strong> <asp:Label ID="lblEntryTime" runat="server"></asp:Label></p>
            <p><strong>已停时长:</strong> <asp:Label ID="lblDuration" runat="server"></asp:Label></p>
        </asp:Panel>

        <%-- 当用户没有车辆在场时，显示这个Panel --%>
        <asp:Panel ID="pnlNotParked" runat="server" Visible="false" CssClass="status-info">
            <p>您当前没有车辆停放在本停车场。</p>
            <p><a href="ParkingStatus.aspx">点击这里</a> 查看当前可用车位。</p>
        </asp:Panel>

        <%-- 用于显示可能出现的错误信息 --%>
        <asp:Label ID="lblMessage" runat="server" ForeColor="Red"></asp:Label>
    </div>

</asp:Content>