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
</div>`

<style>
    .login-box { border: 1px solid #ccc; padding: 16px; width: 280px; font-family: "Microsoft YaHei"; }
    .login-box h4 { margin: 0 0 12px; }
    .login-box div { margin-bottom: 8px; }
    .login-box label { display: inline-block; width: 60px; }
    .login-box input { width: 180px; }
    .login-msg { margin-top: 8px; font-size: 13px; }
</style>

<script>
    (function () {
        var box = document.getElementById('loginBox');
        var msg = box.querySelector('.login-msg');
        var btn = box.querySelector('button');

        btn.addEventListener('click', function () {
            var userName = box.querySelector('[name=userName]').value;
            var password = box.querySelector('[name=password]').value;
            var body = 'userName=' + encodeURIComponent(userName)
                     + '&password=' + encodeURIComponent(password);

            msg.style.color = '#666';
            msg.textContent = '登录中...';

            fetch(box.getAttribute('data-api'), {
                method: 'POST',
                headers: { 'Content-Type': 'application/x-www-form-urlencoded' },
                body: body,
                credentials: 'same-origin'
            })
            .then(function (r) { return r.json(); })
            .then(function (data) {
                msg.style.color = data.success ? 'green' : 'red';
                msg.textContent = data.message;
            })
            .catch(function () {
                msg.style.color = 'red';
                msg.textContent = '请求失败，请检查接口地址';
            });
        });
    })();
</script>