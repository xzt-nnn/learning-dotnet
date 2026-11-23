<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="Login.aspx.cs" Inherits="ExamDemo.Pages.Login" MasterPageFile="~/Pages/Site.Master" %>

<asp:Content ID="TitleContent" ContentPlaceHolderID="TitleContent" runat="server">登录</asp:Content>

<asp:Content ID="MainContent" ContentPlaceHolderID="MainContent" runat="server">
    <h1 class="auth-card-title">欢迎登录</h1>
    <p class="auth-card-sub">请使用系统账号登录</p>

    <form id="loginForm" class="auth-form" autocomplete="off" data-redirect="/Home/Index">

        <div class="form-field">
            <label for="loginUserName">用户名 <span class="required">*</span></label>
            <input id="loginUserName" name="UserName" type="text" class="form-control" placeholder="请输入用户名" maxlength="20" />
            <div class="field-error" data-for="UserName"></div>
        </div>

        <div class="form-field">
            <label for="loginPassword">密码 <span class="required">*</span></label>
            <input id="loginPassword" name="Password" type="password" class="form-control" placeholder="请输入密码" maxlength="20" />
            <div class="field-error" data-for="Password"></div>
        </div>

        <div class="form-field" id="loginCaptchaField" style="display: none;">
            <label for="loginCaptchaCode">图形验证码 <span class="required">*</span></label>
            <div class="captcha-row">
                <input id="loginCaptchaCode" name="CaptchaCode" type="text" class="form-control" placeholder="请输入验证码" maxlength="4" />
                <img id="loginCaptchaImg" class="captcha-img" alt="验证码" title="点击刷新验证码" />
            </div>
            <input type="hidden" id="loginCaptchaId" name="CaptchaId" value="" />
            <div class="field-error" data-for="CaptchaCode"></div>
        </div>

        <div class="auth-extra">
            <a class="auth-link" href="<%= ResolveUrl("~/Pages/Register.aspx") %>">还没有账号？立即注册</a>
        </div>

        <button type="submit" class="btn-auth" id="loginBtn">登 录</button>
        <div id="formMsg" class="auth-alert"></div>
    </form>

    <!--<p class="auth-footnote">登录后即可访问有权限的业务模块</p>-->
</asp:Content>

<asp:Content ID="ScriptContent" ContentPlaceHolderID="ScriptContent" runat="server">
    <script src="<%= ResolveUrl("~/Scripts/auth-login.js") %>"></script>
</asp:Content>
