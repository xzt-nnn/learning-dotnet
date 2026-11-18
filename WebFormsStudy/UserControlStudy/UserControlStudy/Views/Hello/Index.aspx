<%@ Page Language="C#" Inherits="System.Web.Mvc.ViewPage" %>
<%@ Import Namespace="System.Web.Mvc.Html" %>
<%@ Import Namespace="UserControlStudy.Models" %>

<!DOCTYPE html>
<html>
<head runat="server"><title>MVC 分部视图示例</title></head>
<body>
    <h3>用 Html.RenderPartial 复用分部视图</h3>

    <% Html.RenderPartial("HelloCard", (HelloCardModel)ViewData["Fruit"]); %>
    <br />
    <% Html.RenderPartial("HelloCard", (HelloCardModel)ViewData["Veg"]); %>
    <br />
    <% Html.RenderPartial("HelloCard", (HelloCardModel)ViewData["Toy"]);%>
    <br />
    <%Html.RenderPartial("HelloCard2", (Groups)ViewData["Boy"]);%>
</body>
</html>