<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="Register.aspx.cs" Inherits="ExamDemo.Pages.Register" MasterPageFile="~/Pages/Site.Master" %>

<asp:Content ID="TitleContent" ContentPlaceHolderID="TitleContent" runat="server">注册</asp:Content>

<asp:Content ID="MainContent" ContentPlaceHolderID="MainContent" runat="server">
    <h1 class="auth-card-title">注册账号</h1>
    <%--<p class="auth-card-sub">注册成功后默认分配「普通用户」角色</p>--%>

    <form id="registerForm" class="auth-form" autocomplete="off" data-redirect="<%= ResolveUrl("~/Pages/Login.aspx") %>">

        <div class="form-field">
            <label for="regUserName">用户名 <span class="required">*</span></label>
            <input id="regUserName" name="UserName" type="text" class="form-control" placeholder="3-20 位字符" maxlength="20" />
            <div class="field-error" data-for="UserName"></div>
        </div>

        <div class="form-field">
            <label for="regPassword">密码 <span class="required">*</span></label>
            <input id="regPassword" name="Password" type="password" class="form-control" placeholder="6-20 位字母、数字或下划线" maxlength="20" />
            <div class="field-error" data-for="Password"></div>
        </div>

        <div class="form-field">
            <label for="regConfirmPassword">确认密码 <span class="required">*</span></label>
            <input id="regConfirmPassword" name="ConfirmPassword" type="password" class="form-control" placeholder="请再次输入密码" maxlength="20" />
            <div class="field-error" data-for="ConfirmPassword"></div>
        </div>

        <div class="form-field">
            <label for="regCaptchaCode">图形验证码 <span class="required">*</span></label>
            <div class="captcha-row">
                <input id="regCaptchaCode" name="CaptchaCode" type="text" class="form-control" placeholder="请输入验证码" maxlength="4" />
                <img id="captchaImg" class="captcha-img" alt="验证码" title="点击刷新验证码" />
            </div>
            <input type="hidden" id="CaptchaId" name="CaptchaId" value="" />
            <div class="field-error" data-for="CaptchaCode"></div>
        </div>

        <button type="submit" class="btn-auth" id="registerBtn">注 册</button>
        <div id="formMsg" class="auth-alert"></div>
    </form>

    <p class="auth-footnote">已有账号？<a class="auth-link" href="<%= ResolveUrl("~/Pages/Login.aspx") %>">返回登录</a></p>
</asp:Content>

<asp:Content ID="ScriptContent" ContentPlaceHolderID="ScriptContent" runat="server">
    <script src="<%= ResolveUrl("~/Scripts/auth-register.js") %>"></script>
</asp:Content>
