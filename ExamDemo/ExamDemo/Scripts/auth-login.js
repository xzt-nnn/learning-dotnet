/* 文件路径：/Scripts/auth-login.js
   登录页脚本：两端共用，提交到 POST /Auth/Login。
   累计失败达到阈值后，后端返回 NeedCaptcha=true，页面自动展示验证码。 */
$(function () {
    //选在页面上"id=loginForm的对象"，返回一个jQuery对象
    var $form = $('#loginForm');
    var $captchaField = $('#loginCaptchaField');
    var $captchaImg = $('#loginCaptchaImg');

    //防止Csrf
    Auth.ensureCsrfToken($form);

    //判断是否要展示验证码
    function captchaVisible() {
        return $captchaField.is(':visible');
    }

    function showCaptcha() {
        if (!captchaVisible()) {
            $captchaField.show();
        }
        Auth.loadCaptcha('#loginCaptchaImg', '#loginCaptchaId');
    }

    $captchaImg.on('click', function () {
        Auth.loadCaptcha('#loginCaptchaImg', '#loginCaptchaId');
    });

    $form.on('submit', function (e) {
        e.preventDefault();
        Auth.clearAlert('#formMsg');
        Auth.clearFieldErrors($form);

        if (!Auth.hasCsrfToken($form)) {
            Auth.showAlert('#formMsg', '页面正在初始化，请稍候重试', 'error');
            Auth.ensureCsrfToken($form);
            return;
        }

        var userName = $.trim($form.find('[name="UserName"]').val());
        var password = $form.find('[name="Password"]').val();
        var captchaCode = $.trim($form.find('[name="CaptchaCode"]').val());
        var valid = true;

        if (!userName) {
            Auth.showFieldError($form, 'UserName', '用户名不能为空');
            valid = false;
        }
        if (!password) {
            Auth.showFieldError($form, 'Password', '密码不能为空');
            valid = false;
        }
        if (captchaVisible() && !captchaCode) {
            Auth.showFieldError($form, 'CaptchaCode', '请输入验证码');
            valid = false;
        }
        if (!valid) {
            return;
        }

        Auth.setLoading('#loginBtn', true, '登录中...');

        $.ajax({
            url: '/Auth/Login',
            type: 'POST',
            data: $form.serialize(),
            dataType: 'json'
        }).done(function (res) {
            if (res.Code === 200) {
                Auth.showAlert('#formMsg', '登录成功，正在进入系统...', 'success');
                var target = (res.Data && res.Data.RedirectUrl)
                    ? res.Data.RedirectUrl
                    : ($form.data('redirect') || '/');
                setTimeout(function () {
                    location.href = target;
                }, 600);
            } else {
                Auth.showAlert('#formMsg', res.Message || '登录失败', 'error');
                if (res.Data && res.Data.NeedCaptcha) {
                    showCaptcha();
                    $form.find('[name="CaptchaCode"]').val('');
                }
            }
        }).fail(function () {
            Auth.showAlert('#formMsg', '网络异常，请稍后重试', 'error');
        }).always(function () {
            Auth.setLoading('#loginBtn', false);
        });
    });
});
