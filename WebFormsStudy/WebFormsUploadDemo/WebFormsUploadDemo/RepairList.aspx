<%@ Page Title="报修列表" Language="C#" MasterPageFile="~/Admin.Master" AutoEventWireup="true" CodeBehind="RepairList.aspx.cs" Inherits="WebFormsUploadDemo.RepairList" %>

<asp:Content ID="Content1" ContentPlaceHolderID="HeadContent" runat="server">
    <style>
        table{border-collapse:collapse;width:100%}
        td,th{border:1px solid #ccc;padding:6px}
    </style>
</asp:Content>

<asp:Content ID="Content" ContentPlaceHolderID="MainContent" runat="server">
    <h2>报修工单列表</h2>
    <table>
        <tr>
            <th>工单编号</th>
            <th>报修人</th>
            <th>状态</th>
        </tr>
        <tr>
            <td>W2026001</td>
            <td>张三</td>
            <td>待处理</td>
        </tr>
    </table>
</asp:Content>
