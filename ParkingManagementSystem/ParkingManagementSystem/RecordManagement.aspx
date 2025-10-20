<%@ Page Title="记录管理" Language="C#" MasterPageFile="~/Admin/Admin.Master" AutoEventWireup="true" CodeBehind="RecordManagement.aspx.cs" Inherits="ParkingManagementSystem.Admin.RecordManagement" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
    <style>
        .filter-section {
            display: flex;
            flex-wrap: wrap;
            gap: 15px;
            align-items: center;
            background-color: #f8f9fa;
            padding: 15px;
            border-radius: 8px;
            margin-bottom: 20px;
        }
        .filter-section .asp-textbox {
            padding: 8px;
        }
        .data-grid a {
            background-color: none;
            color: white;
            font-weight: bold;
        }

    </style>
</asp:Content>

<asp:Content ID="Content2" ContentPlaceHolderID="MainContent" runat="server">
    <h1>停车记录管理</h1>
    <p>搜索和查看系统中所有的停车记录。</p>

    <div class="filter-section">
        <asp:TextBox ID="txtSearchTerm" runat="server" placeholder="用户名/姓名/车牌号..." CssClass="asp-textbox"></asp:TextBox>
        <label>入场日期:</label>
        <asp:TextBox ID="txtStartDate" runat="server" TextMode="Date" CssClass="asp-textbox"></asp:TextBox>
        <span>至</span>
        <asp:TextBox ID="txtEndDate" runat="server" TextMode="Date" CssClass="asp-textbox"></asp:TextBox>
        <asp:Button ID="btnSearch" runat="server" Text="查询" OnClick="btnSearch_Click" CssClass="asp-button" />
        <asp:Button ID="btnClear" runat="server" Text="清空筛选" OnClick="btnClear_Click" CssClass="asp-button" CausesValidation="false" />
        <asp:Button ID="btnExport" runat="server" Text="导出 Excel" OnClick="btnExport_Click" CssClass="asp-button" />
    </div>

    <asp:Label ID="lblMessage" runat="server" ForeColor="Red"></asp:Label>

    <asp:GridView ID="gvRecords" runat="server"
        AutoGenerateColumns="False"
        CssClass="data-grid"
        AllowPaging="True" PageSize="10"
        AllowSorting="True"
        DataKeyNames="RecordID"
        OnPageIndexChanging="gvRecords_PageIndexChanging"
        OnRowDataBound="gvRecords_RowDataBound"
        OnSorting="gvRecords_Sorting">

        <Columns>
            <asp:BoundField DataField="RecordID" HeaderText="记录ID" SortExpression="RecordID" />
            <asp:BoundField DataField="Username" HeaderText="用户名" SortExpression="Username" />
            <asp:BoundField DataField="FullName" HeaderText="姓名" SortExpression="FullName" />
            <asp:BoundField DataField="LicensePlate" HeaderText="车牌号" SortExpression="LicensePlate" />
            <asp:BoundField DataField="SpaceNumber" HeaderText="车位号" SortExpression="SpaceNumber" />
            <asp:BoundField DataField="EntryTime" HeaderText="入场时间" DataFormatString="{0:yyyy-MM-dd HH:mm}" SortExpression="EntryTime" />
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
        </Columns>

        <PagerStyle CssClass="gridview-pager" />
        <EmptyDataTemplate>没有找到符合条件的停车记录。</EmptyDataTemplate>
    </asp:GridView>
</asp:Content>
