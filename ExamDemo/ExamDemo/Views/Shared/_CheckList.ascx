<%@ Control Language="C#" Inherits="System.Web.Mvc.ViewUserControl<ExamDemo.Models.Common.CheckListModel>" %>
<%-- 文件路径：/Views/Shared/_CheckList.ascx
     通用多选列表：MVC 专用 .ascx 公共控件（继承 ViewUserControl），仅供 .cshtml 通过 Html.Partial 调用 --%>
<% if (Model == null || Model.Items == null || Model.Items.Count == 0) { %>
<p class="text-muted mb-0"><%: string.IsNullOrEmpty(Model == null ? null : Model.EmptyText) ? "暂无可选项" : Model.EmptyText %></p>
<% } else { %>
<% foreach (var item in Model.Items) { %>
<div class="form-check">
    <input class="form-check-input <%= Model.CssClass %>" type="checkbox"
           value="<%= item.Value %>" id="<%= Model.IdPrefix %>_<%= item.Value %>"
           <%= item.Checked ? "checked=\"checked\"" : string.Empty %> />
    <label class="form-check-label" for="<%= Model.IdPrefix %>_<%= item.Value %>"><%: item.Text %></label>
</div>
<% } %>
<% } %>
