<%@ Page Title="Home Page" Language="C#" MasterPageFile="~/Site.Master" AutoEventWireup="true" CodeBehind="Default.aspx.cs" Inherits="GlobalApplicationStudy._Default" %>

<asp:Content ID="BodyContent" ContentPlaceHolderID="MainContent" runat="server">

    <main>
        <section class="row" aria-labelledby="aspnetTitle">
            <h1 id="aspnetTitle">ASP.NET</h1>
            <p class="lead">ASP.NET is a free web framework for building great Web sites and Web applications using HTML, CSS, and JavaScript.</p>
            <p><a href="http://www.asp.net" class="btn btn-primary btn-md">Learn more &raquo;</a></p>
        </section>

        <div class="row">
            <section class="col-md-4" aria-labelledby="gettingStartedTitle">
                <h2 id="gettingStartedTitle">Getting started</h2>
                <p>
                    ASP.NET Web Forms lets you build dynamic websites using a familiar drag-and-drop, event-driven model.
                A design surface and hundreds of controls and components let you rapidly build sophisticated, powerful UI-driven sites with data access.
                </p>
                <p>
                    <a class="btn btn-default" href="https://go.microsoft.com/fwlink/?LinkId=301948">Learn more &raquo;</a>
                </p>
            </section>
            <section class="col-md-4" aria-labelledby="librariesTitle">
                <h2 id="librariesTitle">Get more libraries</h2>
                <p>
                    NuGet is a free Visual Studio extension that makes it easy to add, remove, and update libraries and tools in Visual Studio projects.
                </p>
                <p>
                    <a class="btn btn-default" href="https://go.microsoft.com/fwlink/?LinkId=301949">Learn more &raquo;</a>
                </p>
            </section>
            <section class="col-md-4" aria-labelledby="hostingTitle">
                <h2 id="hostingTitle">Web Hosting</h2>
                <p>
                    You can easily find a web hosting company that offers the right mix of features and price for your applications.
                </p>
                <p>
                    <a class="btn btn-default" href="https://go.microsoft.com/fwlink/?LinkId=301950">Learn more &raquo;</a>
                </p>
            </section>
        </div>
    </main>
<button id="btnGetUser" type="button">请求接口</button>
<div id="userResult"></div>

<script>
document.getElementById("btnGetUser").addEventListener("click", function () {
    fetch("/GetUser.ashx?id=1")
        .then(function (response) {
            return response.json();
        })
        .then(function (data) {
            document.getElementById("userResult").textContent = data.name + " - " + data.time;
        })
        .catch(function (error) {
            document.getElementById("userResult").textContent = "请求失败：" + error;
        });
});
</script>

    <input id="txtUserName" type="text" placeholder="用户名" />
<input id="txtAge" type="text" placeholder="年龄" />
<button id="btnSaveUser" type="button">保存用户</button>
<div id="saveResult"></div>

<script>
document.getElementById("btnSaveUser").addEventListener("click", function () {
    var body = new URLSearchParams();
    body.append("userName", document.getElementById("txtUserName").value);
    body.append("age", document.getElementById("txtAge").value);

    fetch("/SaveUser.ashx", {
        method: "POST",
        body: body
    }).then(function (response) {
            return response.json();
        }).then(function (data) {
            document.getElementById("saveResult").textContent = data.message;
        }).catch(function (error) {
            document.getElementById("saveResult").textContent = "请求失败：" + error;
        });

    fetch("/ContextResponses/RedirectHeaderDemoHandler.ashx").then(function (response) {
        return response.text();
    }).then(function (data) {
        console.log("RedirectHeaderDemoHandler response:", data);
    }).catch(function (error) {
        console.error("RedirectHeaderDemoHandler request failed:", error);
    });

    fetch("/ServerDemoHandler.ashx").then(function (response) {
        return response.text();
    }).then(function (data) {
        console.log("ServerDemoHandler response:", data);
    }).catch(function (error) {
        console.error("ServerDemoHandler request failed:", error);
    });

    fetch("/ContextResponses/SessionDemoHandler.ashx").then(function (response) {
        return response.text();
    }).then(function (data) {
        console.log("SessionDemoHandler response:", data);
    }).catch(function (error) {
        console.error("SessionDemoHandler request failed:", error);
    });

});
</script>
</asp:Content>
