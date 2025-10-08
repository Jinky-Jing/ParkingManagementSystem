<%@ Page Title="我的记录" Language="C#" MasterPageFile="~/User.Master" AutoEventWireup="true" CodeBehind="MyRecords.aspx.cs" Inherits="ParkingManagementSystem.User.MyRecords" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
    <style>
        .status-parked {
            color: #28a745; /* 绿色 */
            font-weight: bold;
        }
        .status-finished {
            color: #6c757d; /* 灰色 */
        }
    </style>
</asp:Content>

<asp:Content ID="Content2" ContentPlaceHolderID="MainContent" runat="server">
    <h1>我的停车记录</h1>
    <p>这里列出了您所有已完成和正在进行的停车记录。</p>

    <asp:Label ID="lblMessage" runat="server" ForeColor="Red" EnableViewState="false"></asp:Label>
    
    <%-- GridView用于以表格形式展示数据 --%>
    <asp:GridView ID="gvMyRecords" runat="server" 
        AutoGenerateColumns="False" 
        CssClass="data-grid" 
        GridLines="None"
        AllowPaging="True" PageSize="10" OnPageIndexChanging="gvMyRecords_PageIndexChanging"
        OnRowDataBound="gvMyRecords_RowDataBound">
        <Columns>
            <asp:BoundField DataField="SpaceNumber" HeaderText="车位号" />
            <asp:BoundField DataField="LocationArea" HeaderText="所在区域" />
            <asp:BoundField DataField="EntryTime" HeaderText="入场时间" DataFormatString="{0:yyyy-MM-dd HH:mm}" />
            <%-- 使用TemplateField可以自定义列的显示逻辑 --%>
            <asp:TemplateField HeaderText="出场时间">
                <ItemTemplate>
                    <asp:Label ID="lblExitTime" runat="server"></asp:Label>
                </ItemTemplate>
            </asp:TemplateField>
            <asp:TemplateField HeaderText="费用(元)">
                <ItemTemplate>
                     <asp:Label ID="lblFee" runat="server"></asp:Label>
                </ItemTemplate>
            </asp:TemplateField>
            <asp:TemplateField HeaderText="状态">
                <ItemTemplate>
                    <asp:Label ID="lblStatus" runat="server"></asp:Label>
                </ItemTemplate>
            </asp:TemplateField>
        </Columns>
        <PagerStyle CssClass="gridview-pager" />
        <EmptyDataTemplate>
            <div style="text-align: center; padding: 20px;">
                没有找到您的停车记录。
            </div>
        </EmptyDataTemplate>
    </asp:GridView>

</asp:Content>