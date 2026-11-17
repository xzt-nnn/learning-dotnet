<%@ Control Language="C#" AutoEventWireup="true" CodeBehind="WidgetControl.ascx.cs" Inherits="HybridWidgetDemo.WidgetControl" %>
<!--
    <%@ Control %>与·aspx的<%@ Page %>对应，ascx必须用，代表这是一个用户控件，不是完整页面
    CodeBehind：绑定的后台cs文件
    Inherits：对应的后台类名
    -->
<div style="border:1px solid #ccc;padding:10px;margin:5px;">
    <h4><asp:Literal ID="litTitle" runat="server"></asp:Literal></h4>
    <p>总数：<asp:Literal ID="litCount" runat="server"></asp:Literal></p>
    <ul>
        <asp:Repeater ID="rptItems" runat="server">
            <ItemTemplate>
                <li><%# Container.DataItem %></li>
            </ItemTemplate>
        </asp:Repeater>
    </ul>
</div>
