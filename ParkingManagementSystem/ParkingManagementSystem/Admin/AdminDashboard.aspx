<%@ Page Title="管理首页" Language="C#" MasterPageFile="~/Admin/Admin.Master" AutoEventWireup="true" CodeBehind="AdminDashboard.aspx.cs" Inherits="ParkingManagementSystem.Admin.AdminDashboard" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
    <style>
        .stats-container {
            display: flex;
            flex-wrap: wrap;
            gap: 20px;
        }
        .stat-card {
            flex-grow: 1;
            background-color: #fff;
            padding: 20px;
            border-radius: 8px;
            box-shadow: 0 2px 8px rgba(0,0,0,0.1);
            text-align: center;
            min-width: 200px;
        }
        .stat-card .stat-title {
            font-size: 1.1em;
            color: #6c757d;
        }
        .stat-card .stat-number {
            font-size: 2.5em;
            font-weight: bold;
            color: #005A9C;
            margin: 10px 0;
        }
    </style>
</asp:Content>

<asp:Content ID="Content2" ContentPlaceHolderID="MainContent" runat="server">
    <h1>系统概览</h1>
    <p>欢迎您，<asp:Literal ID="ltlAdminName" runat="server"></asp:Literal>！这里是当前系统的核心数据统计。</p>
    
    <asp:Label ID="lblMessage" runat="server" ForeColor="Red"></asp:Label>
    
    <div class="stats-container">
        <div class="stat-card">
            <div class="stat-title">总车位数</div>
            <div class="stat-number"><asp:Literal ID="ltlTotalSpaces" runat="server">0</asp:Literal></div>
        </div>
        <div class="stat-card">
            <div class="stat-title">已用车位</div>
            <div class="stat-number"><asp:Literal ID="ltlOccupiedSpaces" runat="server">0</asp:Literal></div>
        </div>
        <div class="stat-card">
            <div class="stat-title">可用车位</div>
            <div class="stat-number"><asp:Literal ID="ltlAvailableSpaces" runat="server">0</asp:Literal></div>
        </div>
        <div class="stat-card">
            <div class="stat-title">车位占用率</div>
            <div class="stat-number"><asp:Literal ID="ltlOccupancyRate" runat="server">0%</asp:Literal></div>
        </div>
        <div class="stat-card">
            <div class="stat-title">注册用户总数</div>
            <div class="stat-number"><asp:Literal ID="ltlTotalUsers" runat="server">0</asp:Literal></div>
        </div>
    </div>
</asp:Content>