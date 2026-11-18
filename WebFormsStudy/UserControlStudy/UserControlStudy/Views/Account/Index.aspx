<%@ Page Language="C#" Inherits="System.Web.Mvc.ViewPage" %>
<%@ Register Src="~/Controls/LoginBoxAjax.ascx" TagPrefix="uc" TagName="LoginBoxAjax" %>
<!DOCTYPE html>
<html>
<head runat="server"><title>MVC 登录（共用 Controller API）</title></head>
<body>
    <h3>MVC 视图</h3>

    <uc:LoginBoxAjax runat="server" Title="MVC 登录" />

    <p>当前登录用户：<%= Session["LoginUser"] ?? "未登录" %></p>
    <p><a href="/WebFormsPages/LoginAjaxDemo.aspx">回到 WebForms 端</a></p>
</body>
</html>