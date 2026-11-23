/* 文件路径：/Scripts/auth.js
   登录 / 注册页共用脚本：验证码加载、按钮状态、提示信息 */
(function ($) {
    'use strict';
    //window.Auth:把工具挂载到全局，页面上直接Auth.xxx()调用
    window.Auth = {
        /* 加载图形验证码，写入图片与隐藏域 */
        loadCaptcha: function (imgSelector, idSelector) {
            $.ajax({
                url: '/Auth/GetCaptcha',
                type: 'GET',
                cache: false,
                dataType: 'json'
            }).done(function (res) {
                if (res && res.Code === 200 && res.Data) {
                    $(imgSelector).attr('src', 'data:image/png;base64,' + res.Data.ImageBase64);
                    $(idSelector).val(res.Data.CaptchaId);
                }
            });
        },

        /* 提交按钮禁用与文案切换 */
        setLoading: function (selector, loading, loadingText) {
            var $btn = $(selector);
            if (loading) {
                if (!$btn.data('originalText')) {
                    $btn.data('originalText', $btn.text());
                }
                $btn.prop('disabled', true).text(loadingText || '处理中...');
            } else {
                $btn.prop('disabled', false).text($btn.data('originalText'));
            }
        },

        /* 表单级提示 */
        showAlert: function (selector, message, type) {
            $(selector)
                .removeClass('is-error is-success')
                .addClass(type === 'success' ? 'is-success' : 'is-error')
                .text(message || '');
        },

        clearAlert: function (selector) {
            $(selector).removeClass('is-error is-success').text('');
        },

        /* 字段级错误 */
        showFieldError: function ($form, fieldName, message) {
            $form.find('.field-error[data-for="' + fieldName + '"]').text(message || '');
            if (message) {
                $form.find('[name="' + fieldName + '"]').addClass('is-invalid');
            }
        },

        /* WebForms 页面无法使用 Html.AntiForgeryToken()，需先向接口取一次隐藏域 */
        ensureCsrfToken: function ($form) {
            //判断表单里面有没有__RequestVerificationToken隐藏域，有就不处理
            if ($form.find('input[name="__RequestVerificationToken"]').length > 0) {
                return;
            }
            //没有的话，请求/Auth/CsrfToken接口，获取一段<input ...>的html
            $.get('/Auth/CsrfToken', function (html) {
                $form.prepend(html);
            });
        },

        hasCsrfToken: function ($form) {
            return $form.find('input[name="__RequestVerificationToken"]').length > 0;
        },

        clearFieldErrors: function ($form) {
            $form.find('.field-error').text('');
            $form.find('.form-control').removeClass('is-invalid');
        }
    };
})(jQuery);
