<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="LogDetail.aspx.cs" Inherits="ExamDemo.Pages.Admin.LogDetail" Title="日志详情" MasterPageFile="~/Pages/Admin/Admin.Master" %>

<asp:Content ID="MainContent" ContentPlaceHolderID="MainContent" runat="server">
    <div class="admin-page-head">
        <h1 class="admin-page-title">日志详情</h1>
        <p class="admin-page-desc">查看单条操作日志的完整信息</p>
    </div>

    <asp:Panel ID="pnlDetail" runat="server" Visible="false">
        <div class="admin-detail">
            <dl class="row mb-0">
                <dt class="col-sm-2">日志 ID</dt>
                <dd class="col-sm-10"><asp:Literal ID="litId" runat="server" Mode="Encode" /></dd>

                <dt class="col-sm-2">操作时间</dt>
                <dd class="col-sm-10"><asp:Literal ID="litCreateTime" runat="server" Mode="Encode" /></dd>

                <dt class="col-sm-2">用户名</dt>
                <dd class="col-sm-10"><asp:Literal ID="litUserName" runat="server" Mode="Encode" /></dd>

                <dt class="col-sm-2">用户 ID</dt>
                <dd class="col-sm-10"><asp:Literal ID="litUserId" runat="server" Mode="Encode" /></dd>

                <dt class="col-sm-2">操作类型</dt>
                <dd class="col-sm-10"><asp:Literal ID="litOperationType" runat="server" Mode="Encode" /></dd>

                <dt class="col-sm-2">操作结果</dt>
                <dd class="col-sm-10"><asp:Literal ID="litResult" runat="server" Mode="Encode" /></dd>

                <dt class="col-sm-2">客户端 IP</dt>
                <dd class="col-sm-10"><asp:Literal ID="litClientIp" runat="server" Mode="Encode" /></dd>

                <dt class="col-sm-2">请求地址</dt>
                <dd class="col-sm-10"><asp:Literal ID="litRequestUrl" runat="server" Mode="Encode" /></dd>

                <dt class="col-sm-2">日志内容</dt>
                <dd class="col-sm-10">
                    <div class="admin-log-content"><asp:Literal ID="litLogContent" runat="server" Mode="Encode" /></div>
                </dd>
            </dl>
        </div>
    </asp:Panel>

    <asp:Panel ID="pnlNotFound" runat="server" Visible="false">
        <div class="alert alert-warning" role="alert">日志不存在或已被清理。</div>
    </asp:Panel>

    <div class="mt-3">
        <a class="btn btn-outline-secondary" href="<%= ResolveUrl("~/Pages/Admin/LogList.aspx") %>">返回列表</a>
    </div>
</asp:Content>
