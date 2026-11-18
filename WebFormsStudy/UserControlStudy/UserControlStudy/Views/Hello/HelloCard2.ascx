<%@ Control Language="C#" Inherits="UserControlStudy.Views.GroupCardViewUserControl" %>
<%@ Import Namespace="UserControlStudy.Models" %>

<div style="border:1px solid orange;padding:15px;width:300px;">
    <h4><%: Model.Name  %></h4>
    <ul>
        <% foreach (var item in Model.Members) { %>
            <li><%: item %></li>
        <% } %>
    </ul>
</div>