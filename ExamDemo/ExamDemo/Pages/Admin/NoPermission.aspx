<%@ Page Language="C#" Title="无权限访问" MasterPageFile="~/Pages/Admin/Admin.Master" %>
<%-- 文件路径：/Pages/Admin/NoPermission.aspx
     纯静态提示页，不继承 AdminPageBase，避免权限校验死循环。 --%>
<asp:Content ID="MainContent" ContentPlaceHolderID="MainContent" runat="server">
    <div class="admin-page-head">
        <h1 class="admin-page-title">无权限访问</h1>
    </div>
    <div class="alert alert-warning" role="alert">
        当前账号没有后台管理权限，仅超级管理员和普通管理员可以访问日志管理。
    </div>
    <a class="btn btn-primary" href="<%= ResolveUrl("~/Home/Index") %>">返回首页</a>
</asp:Content>
