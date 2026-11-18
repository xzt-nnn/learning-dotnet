<%@ Control Language="C#" Inherits="UserControlStudy.Views.HelloCardViewUserControl" %>
<%@ Import Namespace="UserControlStudy.Models" %>

<div style="border:1px solid orange;padding:15px;width:300px;">
    <h4><%: Model.CardTitle %></h4>
    <ul>
        <% foreach (var item in Model.Items) { %>
            <li><%: item %></li>
        <% } %>
    </ul>
</div>