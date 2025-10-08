<%@ Page Title="实时车位" Language="C#" MasterPageFile="~/User.Master" AutoEventWireup="true" CodeBehind="ParkingStatus.aspx.cs" Inherits="ParkingManagementSystem.User.ParkingStatus" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
    <style>
        .parking-lot {
            display: flex;
            flex-wrap: wrap;
            gap: 15px; /* 车位之间的间距 */
            background-color: #f9f9f9;
            padding: 20px;
            border-radius: 8px;
        }

        .parking-space {
            width: 120px;
            height: 70px;
            border: 2px solid #ccc;
            border-radius: 5px;
            display: flex;
            justify-content: center;
            align-items: center;
            font-size: 1.2em;
            font-weight: bold;
            color: #fff;
            transition: transform 0.2s;
        }

        .parking-space:hover {
            transform: scale(1.05);
        }

        .parking-space.available {
            background-color: #28a745; /* 绿色 - 可用 */
            border-color: #218838;
        }

        .parking-space.occupied {
            background-color: #dc3545; /* 红色 - 已占用 */
            border-color: #c82333;
        }

        .legend {
            margin-top: 20px;
            padding: 10px;
        }

        .legend-item {
            display: inline-block;
            margin-right: 20px;
            font-size: 1.1em;
        }

        .legend-color {
            display: inline-block;
            width: 20px;
            height: 20px;
            vertical-align: middle;
            margin-right: 8px;
            border-radius: 4px;
        }
    </style>
</asp:Content>

<asp:Content ID="Content2" ContentPlaceHolderID="MainContent" runat="server">
    <h1>实时车位状态</h1>
    <p>以下是停车场所有车位的当前状态。绿色代表可用，红色代表已占用。</p>
    
    <div class="legend">
        <div class="legend-item">
            <span class="legend-color" style="background-color: #28a745;"></span>可用
        </div>
        <div class="legend-item">
            <span class="legend-color" style="background-color: #dc3545;"></span>已占用
        </div>
    </div>
    
    <hr />

    <div class="parking-lot">
        <%-- Repeater控件用于循环生成车位 --%>
        <asp:Repeater ID="rptParkingSpaces" runat="server">
            <ItemTemplate>
                <%-- 
                  根据IsOccupied字段的值（True/False）动态设置CSS类 
                  IsOccupied为True时，class="parking-space occupied"
                  IsOccupied为False时，class="parking-space available"
                --%>
                <div class='parking-space <%# Convert.ToBoolean(Eval("IsOccupied")) ? "occupied" : "available" %>'>
                    <%-- 显示车位号 --%>
                    <span><%# Eval("SpaceNumber") %></span>
                </div>
            </ItemTemplate>
        </asp:Repeater>
    </div>

    <asp:Label ID="lblError" runat="server" ForeColor="Red" Visible="false"></asp:Label>
</asp:Content>