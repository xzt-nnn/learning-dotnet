<%@ Control Language="C#" Inherits="System.Web.Mvc.ViewUserControl<ExamDemo.Models.Common.PagerModel>" %>
<%-- 文件路径：/Views/Shared/_AdminPager.ascx
     通用分页条：MVC 专用 .ascx 公共控件（继承 ViewUserControl），仅供 .cshtml 通过 Html.Partial 调用 --%>
<% if (Model != null && Model.TotalPages > 1) { %>
<%
    int startPage = System.Math.Max(1, Model.PageIndex - 2);
    int endPage = System.Math.Min(Model.TotalPages, startPage + 4);
    startPage = System.Math.Max(1, endPage - 4);
%>
<div class="admin-pager">
    <a class="page-btn <%= Model.PageIndex <= 1 ? "disabled" : string.Empty %>"
       href="<%: Url.Action(Model.Action, Model.Controller, new { pageIndex = Model.PageIndex - 1, pageSize = Model.PageSize }) %>">上一页</a>
    <% for (int i = startPage; i <= endPage; i++) { %>
    <a class="page-btn <%= i == Model.PageIndex ? "active" : string.Empty %>"
       href="<%: Url.Action(Model.Action, Model.Controller, new { pageIndex = i, pageSize = Model.PageSize }) %>"><%= i %></a>
    <% } %>
    <a class="page-btn <%= Model.PageIndex >= Model.TotalPages ? "disabled" : string.Empty %>"
       href="<%: Url.Action(Model.Action, Model.Controller, new { pageIndex = Model.PageIndex + 1, pageSize = Model.PageSize }) %>">下一页</a>
    <span class="page-info">共 <%= Model.TotalCount %> 条 / <%= Model.TotalPages %> 页</span>
</div>
<% } %>
