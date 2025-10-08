<%@ Page Title="手动停车" Language="C#" MasterPageFile="~/Admin/Admin.Master" AutoEventWireup="true" CodeBehind="ManualParking.aspx.cs" Inherits="ParkingManagementSystem.Admin.ManualParking" %>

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
        .form-row .asp-textbox, .form-row .asp-dropdown { width: 250px; padding: 8px; border: 1px solid #ccc; border-radius: 4px; }
    </style>
</asp:Content>

<asp:Content ID="Content2" ContentPlaceHolderID="MainContent" runat="server">
    <h1>手动停车管理</h1>
    <p>为临时访客或未注册用户办理车辆的入场和出场。</p>
    
    <asp:Label ID="lblMessage" runat="server" EnableViewState="false" style="display:block; margin-bottom:15px; font-weight: bold;"></asp:Label>

    <%-- 手动入场 --%>
    <div class="management-section">
        <h2>手动车辆入场</h2>
        <div class="form-row">
            <label>选择车位:</label>
            <asp:DropDownList ID="ddlAvailableSpaces" runat="server" CssClass="asp-dropdown"></asp:DropDownList>
        </div>
        <div class="form-row">
            <label>输入车牌:</label>
            <asp:TextBox ID="txtEntryLicensePlate" runat="server" CssClass="asp-textbox" placeholder="请输入车辆的车牌号"></asp:TextBox>
            <asp:RequiredFieldValidator runat="server" ControlToValidate="txtEntryLicensePlate" ErrorMessage="* 车牌号不能为空" ForeColor="Red" Display="Dynamic"></asp:RequiredFieldValidator>
        </div>
        <div class="form-row" style="padding-left: 105px;">
            <asp:Button ID="btnManualEntry" runat="server" Text="确认入场" OnClick="btnManualEntry_Click" CssClass="asp-button" />
        </div>
    </div>
    
    <%-- 手动出场 --%>
    <div class="management-section">
        <h2>手动车辆出场</h2>
        <p>以下是当前所有在场车辆列表。点击“结算出场”以完成操作。</p>
        <asp:GridView ID="gvParkedVehicles" runat="server"
            AutoGenerateColumns="False" CssClass="data-grid"
            DataKeyNames="RecordID" OnRowCommand="gvParkedVehicles_RowCommand">
            <Columns>
                <asp:BoundField DataField="SpaceNumber" HeaderText="车位号" />
                <asp:BoundField DataField="LicensePlate" HeaderText="车牌号" />
                <asp:BoundField DataField="EntryTime" HeaderText="入场时间" DataFormatString="{0:yyyy-MM-dd HH:mm}" />
                <asp:TemplateField HeaderText="操作">
                    <ItemTemplate>
                        <asp:LinkButton ID="btnExit" runat="server" 
                            CommandName="ManualExit" 
                            CommandArgument='<%# Eval("RecordID") %>'
                            OnClientClick="return confirm('确认要为该车辆办理出场结算吗？');">结算出场</asp:LinkButton>
                    </ItemTemplate>
                </asp:TemplateField>
            </Columns>
            <EmptyDataTemplate>
                当前没有车辆在场。
            </EmptyDataTemplate>
        </asp:GridView>
    </div>
</asp:Content>