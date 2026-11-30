<%@ Control Language="C#" Inherits="System.Web.Mvc.ViewUserControl" %>
<div class="login-box" id="loginBox" data-api="/mvc/Account/Login">
    <h4>用户登录</h4>
    <div>
        <label>用户名</label>
        <input type="text" name="userName" />
    </div>
    <div>
        <label>密码</label>
        <input type="password" name="password" />
    </div>
    <button type="button">登录</button>
    <div class="login-msg"></div>
</div>

<style>
    .login-box { border: 1px solid #ccc; padding: 16px; width: 280px; font-family: "Microsoft YaHei"; }
    .login-box h4 { margin: 0 0 12px; }
    .login-box div { margin-bottom: 8px; }
    .login-box label { display: inline-block; width: 60px; }
    .login-box input { width: 180px; }
    .login-msg { margin-top: 8px; font-size: 13px; }
</style>

<script src="/Scripts/jquery-3.7.0.min.js"></script>
<script>
    $(function () {
        var $box = $('#loginBox');
        var $msg = $box.find('.login-msg');

        $box.find('button').on('click', function () {
            $msg.css('color', '#666').text('登录中...');

            $.ajax({
                url: $box.data('api'),
                type: 'POST',
                dataType: 'json',
                data: {
                    userName: $box.find('[name=userName]').val(),
                    password: $box.find('[name=password]').val()
                }
            })
            .done(function (data) {
                $msg.css('color', data.success ? 'green' : 'red').text(data.message);
            })
            .fail(function () {
                $msg.css('color', 'red').text('请求失败，请检查接口地址');
            });
        });
    });
</script>