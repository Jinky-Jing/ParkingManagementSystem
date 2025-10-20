<%@ Page Title="用户管理" Language="C#" MasterPageFile="~/Admin/Admin.Master" AutoEventWireup="true" CodeBehind="UserManagement.aspx.cs" Inherits="ParkingManagementSystem.Admin.UserManagement" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
    <style>
        .search-bar {
            margin-bottom: 20px;
        }
        .search-bar .asp-textbox {
            width: 300px;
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
    <h1>用户管理</h1>
    <p>在这里管理系统的所有注册用户。</p>

    <div class="search-bar">
        <asp:TextBox ID="txtSearchUser" runat="server" placeholder="按用户名、姓名或车牌搜索..." CssClass="asp-textbox"></asp:TextBox>
        <asp:Button ID="btnSearch" runat="server" Text="搜索" OnClick="btnSearch_Click" CssClass="asp-button" />
        <asp:Button ID="btnClearSearch" runat="server" Text="清空" OnClick="btnClearSearch_Click" CssClass="asp-button" CausesValidation="false" />
        <asp:Button ID="btnExport" runat="server" Text="导出到 Excel" OnClick="btnExport_Click" CssClass="asp-button" />

    </div>

    <asp:Label ID="lblMessage" runat="server" EnableViewState="false"></asp:Label>

    <asp:GridView ID="gvUsers" runat="server" 
        AutoGenerateColumns="False" 
        CssClass="data-grid" 
        GridLines="None"
        AllowPaging="True"     
        AllowSorting="True"      
        PageSize="10" 
        OnPageIndexChanging="gvUsers_PageIndexChanging"
        OnRowDataBound="gvUsers_RowDataBound"
        OnRowCommand="gvUsers_RowCommand" 
        OnRowDeleting="gvUsers_RowDeleting"
        OnSorting="gvUsers_Sorting"
        DataKeyNames="UserID">

        <Columns>
            <asp:BoundField DataField="UserID" HeaderText="ID" SortExpression="UserID"/>
            <asp:BoundField DataField="Username" HeaderText="用户名" SortExpression="Username" />
            <asp:BoundField DataField="FullName" HeaderText="姓名" SortExpression="FullName" />
            <asp:BoundField DataField="LicensePlate" HeaderText="车牌号" SortExpression="LicensePlate" />
            <asp:BoundField DataField="RegistrationDate" HeaderText="注册日期" DataFormatString="{0:yyyy-MM-dd}" SortExpression="RegistrationDate" />
            <asp:BoundField DataField="Role" HeaderText="角色" />
            <asp:TemplateField HeaderText="操作">
                <ItemTemplate>
                    <asp:LinkButton ID="btnDelete" runat="server" 
                        CommandName="Delete" 
                        CommandArgument='<%# Eval("UserID") %>'
                        OnClientClick="return confirm('警告：删除用户将同时删除其所有停车记录，确认要删除吗？');"
                        Visible='<%# Session["UserID"] != null && Convert.ToInt32(Eval("UserID")) != Convert.ToInt32(Session["UserID"]) %>'
                        ForeColor="Red">删除</asp:LinkButton>
                </ItemTemplate>
            </asp:TemplateField>
        </Columns>

        <PagerStyle CssClass="gridview-pager" />
        <EmptyDataTemplate>没有找到符合条件的用户。</EmptyDataTemplate>
    </asp:GridView>
</asp:Content>
