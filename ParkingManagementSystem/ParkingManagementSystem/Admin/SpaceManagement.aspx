<%@ Page Title="车位管理" Language="C#" MasterPageFile="~/Admin/Admin.Master" AutoEventWireup="true" CodeBehind="SpaceManagement.aspx.cs" Inherits="ParkingManagementSystem.Admin.SpaceManagement" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
    <style>
        .management-section {
            background-color: #fff;
            padding: 25px;
            border-radius: 8px;
            box-shadow: 0 2px 8px rgba(0,0,0,0.1);
            margin-bottom: 30px;
        }
        .management-section h2 {
            margin-top: 0;
            color: #005A9C;
            border-bottom: 2px solid #f0f0f0;
            padding-bottom: 10px;
        }
        .form-row { margin-bottom: 15px; }
        .form-row label { display: inline-block; width: 100px; font-weight: bold; }
        .form-row .asp-textbox { width: 250px; padding: 8px; border: 1px solid #ccc; border-radius: 4px; }
        .validator-error { color: #d9534f; }
        .status-available { color: #28a745; font-weight: bold; }
        .status-occupied { color: #dc3545; font-weight: bold; }
    </style>
</asp:Content>

<asp:Content ID="Content2" ContentPlaceHolderID="MainContent" runat="server">
    <h1>车位管理</h1>
    <p>您可以在此页面添加新车位，或管理现有车位的状态。</p>

    <asp:Label ID="lblMessage" runat="server" EnableViewState="false" style="display:block; margin-bottom:15px;"></asp:Label>

    <div class="management-section">
        <h2>添加新车位</h2>
        <div class="form-row">
            <label for="txtNewSpaceNumber">车位编号:</label>
            <asp:TextBox ID="txtNewSpaceNumber" runat="server" CssClass="asp-textbox" placeholder="例如: D01"></asp:TextBox>
            <asp:RequiredFieldValidator ID="rfvSpaceNumber" runat="server" 
                ControlToValidate="txtNewSpaceNumber" 
                ErrorMessage="* 编号不能为空" 
                CssClass="validator-error" 
                Display="Dynamic"
                ValidationGroup="AddSpace"></asp:RequiredFieldValidator>
        </div>
        <div class="form-row">
            <label for="txtNewLocationArea">所属区域:</label>
            <asp:TextBox ID="txtNewLocationArea" runat="server" CssClass="asp-textbox" placeholder="例如: D区"></asp:TextBox>
            <asp:RequiredFieldValidator ID="rfvLocationArea" runat="server" 
                ControlToValidate="txtNewLocationArea" 
                ErrorMessage="* 区域不能为空" 
                CssClass="validator-error" 
                Display="Dynamic"
                ValidationGroup="AddSpace"></asp:RequiredFieldValidator>
        </div>
        <div class="form-row" style="padding-left: 105px;">
            <asp:Button ID="btnAddNewSpace" runat="server" 
                Text="确认添加" 
                OnClick="btnAddNewSpace_Click" 
                CssClass="asp-button"
                ValidationGroup="AddSpace" />
        </div>
    </div>

    <div class="management-section">
        <h2>车位列表</h2>
        <asp:GridView ID="gvSpaces" runat="server"
            AutoGenerateColumns="False"
            CssClass="data-grid"
            DataKeyNames="SpaceID"
            OnRowCommand="gvSpaces_RowCommand"
            OnRowDataBound="gvSpaces_RowDataBound">
            <Columns>
                <asp:BoundField DataField="SpaceID" HeaderText="ID" />
                <asp:BoundField DataField="SpaceNumber" HeaderText="车位编号" />
                <asp:BoundField DataField="LocationArea" HeaderText="所属区域" />
                <asp:TemplateField HeaderText="当前状态">
                    <ItemTemplate>
                        <asp:Label ID="lblStatus" runat="server"></asp:Label>
                    </ItemTemplate>
                </asp:TemplateField>
                <asp:TemplateField HeaderText="操作">
                    <ItemTemplate>
                        <asp:LinkButton ID="btnToggleStatus" runat="server" 
                            CommandName="ToggleStatus" 
                            CommandArgument='<%# Eval("SpaceID") + "," + Eval("IsOccupied") %>'
                            CausesValidation="false">切换状态</asp:LinkButton>
                    </ItemTemplate>
                </asp:TemplateField>
            </Columns>
        </asp:GridView>
    </div>
</asp:Content>