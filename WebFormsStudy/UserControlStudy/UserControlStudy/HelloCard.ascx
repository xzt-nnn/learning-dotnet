<%@ Control Language="C#" AutoEventWireup="true" CodeBehind="HelloCard.ascx.cs" Inherits="UserControlStudy.HelloCard" %>
<div style="border:1px solid orange;padding:15px;width:300px;">
    <h4><asp:Literal ID="litTitle" runat="server"></asp:Literal></h4>
    <%--<p>消息：<asp:Literal ID="litMsg" runat="server"></asp:Literal></p>--%>
    <ul>
        <asp:Repeater ID="rptList" runat="server" EnableViewState="false">
            <ItemTemplate>
                <li><%# Container.DataItem %></li>
            </ItemTemplate>
        </asp:Repeater>
        <asp:Button ID="btnChange" runat="server" Text="点我改变标题" OnClick="btnChange_Click"/>
    </ul>
</div>
