/* 文件路径：/Scripts/auth-register.js
   注册页脚本：两端共用，提交到 POST /Auth/Register */
$(function () {
    var $form = $('#registerForm');
    var $captchaImg = $('#captchaImg');

    Auth.ensureCsrfToken($form);

    Auth.loadCaptcha('#captchaImg', '#CaptchaId');
    $captchaImg.on('click', function () {
        Auth.loadCaptcha('#captchaImg', '#CaptchaId');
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
        var confirmPassword = $form.find('[name="ConfirmPassword"]').val();
        var captchaCode = $.trim($form.find('[name="CaptchaCode"]').val());
        var valid = true;

        if (!userName) {
            Auth.showFieldError($form, 'UserName', '用户名不能为空');
            valid = false;
        } else if (userName.length < 3 || userName.length > 20) {
            Auth.showFieldError($form, 'UserName', '用户名长度必须为 3-20 位');
            valid = false;
        }

        if (!password) {
            Auth.showFieldError($form, 'Password', '密码不能为空');
            valid = false;
        } else if (!/^[A-Za-z0-9_]{6,20}$/.test(password)) {
            Auth.showFieldError($form, 'Password', '密码必须为 6-20 位字母、数字或下划线');
            valid = false;
        }

        if (!confirmPassword) {
            Auth.showFieldError($form, 'ConfirmPassword', '确认密码不能为空');
            valid = false;
        } else if (confirmPassword !== password) {
            Auth.showFieldError($form, 'ConfirmPassword', '两次输入的密码不一致');
            valid = false;
        }

        if (!captchaCode) {
            Auth.showFieldError($form, 'CaptchaCode', '请输入验证码');
            valid = false;
        } else if (!$('#CaptchaId').val()) {
            Auth.showFieldError($form, 'CaptchaCode', '验证码已失效，请点击图片刷新');
            valid = false;
        }

        if (!valid) {
            return;
        }

        Auth.setLoading('#registerBtn', true, '注册中...');

        $.ajax({
            url: '/Auth/Register',
            type: 'POST',
            data: $form.serialize(),
            dataType: 'json'
        }).done(function (res) {
            if (res.Code === 200) {
                Auth.showAlert('#formMsg', '注册成功，正在前往登录页...', 'success');
                setTimeout(function () {
                    location.href = $form.data('redirect') || '/Pages/Login.aspx';
                }, 1200);
            } else {
                Auth.showAlert('#formMsg', res.Message || '注册失败', 'error');
                // 验证码一次性，失败后立即换新
                Auth.loadCaptcha('#captchaImg', '#CaptchaId');
                $form.find('[name="CaptchaCode"]').val('');
            }
        }).fail(function () {
            Auth.showAlert('#formMsg', '网络异常，请稍后重试', 'error');
            Auth.loadCaptcha('#captchaImg', '#CaptchaId');
        }).always(function () {
            Auth.setLoading('#registerBtn', false);
        });
    });
});
