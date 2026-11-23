<%-- 文件路径：/Controls/RegisterBox.ascx
     注册框公共控件：MVC 通过 Html.Partial 渲染，WebForms 通过 <%@ Register %> 引用。
     约束：只允许静态 HTML + jQuery，禁止 runat="server" 服务端控件、
           禁止依赖 ViewData / IsPostBack，否则只能被一端使用。 --%>
<%@ Control Language="C#" Inherits="System.Web.Mvc.ViewUserControl" %>

<h2>用户注册</h2>
<form id="registerForm">
    <%-- 两端通用写法：生成隐藏域 + 防伪 Cookie，MVC 的 ValidateAntiForgeryToken 可直接校验 --%>
    <%= System.Web.Helpers.AntiForgery.GetHtml() %>
    <p>用户名：<input type="text" name="UserName" /></p>
    <p>密　码：<input type="password" name="Password" /></p>
    <p>确认密码：<input type="password" name="ConfirmPassword" /></p>
    <p>验证码：<input type="text" name="CaptchaCode" maxlength="4" style="width:80px;" />
        <img id="regCaptchaImg" alt="验证码" title="点击刷新" style="cursor:pointer;vertical-align:middle;" /></p>
    <input type="hidden" name="CaptchaId" id="regCaptchaId" />
    <p><button type="submit">注册</button></p>
</form>
<div id="regMsg" style="color:#c00;"></div>
<script>
    function loadRegisterCaptcha() {
        $.ajax({
            url: '/Auth/GetCaptcha',
            type: 'GET',
            cache: false,
            data: { _t: Date.now() },
            //浏览器Get请求的时候，会自动缓存结果，防止拿取本地的旧验证码
            dataType: 'json',
            success: function (res) {
                if (res.Code === 200) {
                    $('#regCaptchaImg').attr('src', 'data:image/png;base64,' + res.Data.ImageBase64);
                    $('#regCaptchaId').val(res.Data.CaptchaId);
                } else {
                    $('#regMsg').text(res.Message);
                }
            },
            error: function () { $('#regMsg').text('获取验证码失败'); }
        });
    }

    $(function () {
        loadRegisterCaptcha();
        $('#regCaptchaImg').on('click', loadRegisterCaptcha);

        $('#registerForm').on('submit', function (e) {
            e.preventDefault();
            $.ajax({
                url: '/Auth/Register',
                type: 'POST',
                data: $(this).serialize(),   // 已包含 __RequestVerificationToken
                //$(this).serialize():会把用户名、密码、确认密码等参数打包发给接口
                dataType: 'json',
                success: function (res) {
                    $('#regMsg').text(res.Message);
                    if (res.Code === 200) {
                        $('#regMsg').text('注册成功，正在跳转登录页...');
                        location.href = '/Auth/Login';
                    } else {
                        // 验证码一次性，失败后必须换新
                        loadRegisterCaptcha();
                    }
                },
                error: function () {
                    $('#regMsg').text('请求失败');
                    loadRegisterCaptcha();
                }
            });
        });
    });
</script>
