<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="LoginAjaxDemo.aspx.cs" Inherits="UserControlStudy.WebFormsPages.LoginAjaxDemo" %>
<!--
    AutoEventWireup="true":自动绑定页面声明周期事件(Page_Load、Page_Init等事件)
    CodeBehind="LoginAjaxDemo.aspx.cs"：告诉编译器：后置代码在这个文件
    Inherits=""：运行时页面要继承的类全名（命名空间 + 类名）
    ASP .NET解析aspx的时候，会动态生成一个页面类，继承你Inherits指定的这个类
    这个是运行时核心，写错就报[未能加载类型]
    -->
<%@ Register Src="~/Controls/LoginBoxAjax.ascx" TagPrefix="uc" TagName="LoginBoxAjax" %>
<!DOCTYPE html>
<html>
<head runat="server"><title>WebForms 登录（共用 Controller API）</title></head>
<body>
    <h3>WebForms 页面</h3>

    <uc:LoginBoxAjax runat="server"/>

    <p>当前登录用户：<%= Session["LoginUser"] ?? "未登录" %></p>
    <p><a href="/mvc/Account">打开 MVC 端，看同一个登录框和同一个登录态</a></p>
</body>
</html>
