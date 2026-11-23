<%-- 文件路径：/Controls/LoginBox.ascx
     登录框公共控件：MVC 与 WebForms 共用。
     约束：只允许静态 HTML + jQuery，禁止 runat="server" 服务端控件与 ViewData 依赖。 --%>
<%@ Control Language="C#" Inherits="System.Web.Mvc.ViewUserControl" %>

<h2>用户登录</h2>
<form id="loginForm">
    <%-- 两端通用写法：生成隐藏域 + 防伪 Cookie --%>
    <%= System.Web.Helpers.AntiForgery.GetHtml() %>
    <p>用户名：<input type="text" name="UserName" /></p>
    <p>密　码：<input type="password" name="Password" /></p>
    <div id="loginCaptchaArea" style="display:none;">
        <p>验证码：<input type="text" name="CaptchaCode" id="loginCaptchaCode" maxlength="4" style="width:80px;" />
            <img id="loginCaptchaImg" alt="验证码" title="点击刷新" style="cursor:pointer;vertical-align:middle;" /></p>
        <input type="hidden" name="CaptchaId" id="loginCaptchaId" />
    </div>
    <p><button type="submit">登录</button></p>
    <p><a href="/Auth/Register">没有账号？去注册</a></p>
</form>
<div id="loginMsg" style="color:#c00;"></div>
<script>
    function loadLoginCaptcha() {
        $.ajax({
            url: '/Auth/GetCaptcha',
            type: 'GET',
            cache: false,
            data: { _t: Date.now() },
            dataType: 'json',
            success: function (res) {
                if (res.Code === 200) {
                    $('#loginCaptchaImg').attr('src', 'data:image/png;base64,' + res.Data.ImageBase64);
                    $('#loginCaptchaId').val(res.Data.CaptchaId);
                } else {
                    $('#loginMsg').text(res.Message);
                }
            },
            error: function () { $('#loginMsg').text('获取验证码失败'); }
        });
    }

    $(function () {
        $('#loginCaptchaImg').on('click', loadLoginCaptcha);

        $('#loginForm').on('submit', function (e) {
            e.preventDefault();
            $.ajax({
                url: '/Auth/Login',
                type: 'POST',
                data: $(this).serialize(),   // 已包含 __RequestVerificationToken
                dataType: 'json',
                success: function (res) {
                    $('#loginMsg').text(res.Message);

                    if (res.Code === 200) {
                        location.href = (res.Data && res.Data.RedirectUrl) ? res.Data.RedirectUrl : '/';
                        return;
                    }

                    // 失败次数达到阈值后展示验证码；之后每次失败都换新验证码
                    var needCaptcha = !!(res.Data && res.Data.NeedCaptcha);
                    if (needCaptcha) {
                        $('#loginCaptchaArea').show();
                        loadLoginCaptcha();
                    } else {
                        $('#loginCaptchaArea').hide();
                        $('#loginCaptchaId').val('');
                        $('#loginCaptchaCode').val('');
                    }
                },
                error: function () { $('#loginMsg').text('请求失败'); }
            });
        });
    });
</script>
