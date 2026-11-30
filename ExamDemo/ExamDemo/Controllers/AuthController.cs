// 文件路径：/Controllers/AuthController.cs
using System.Linq;
using System.Web.Mvc;
using ExamDemo.Infrastructure;
using ExamDemo.Models.Common;
using ExamDemo.Models.DTO;
using ExamDemo.Services;

namespace ExamDemo.Controllers
{
    /// <summary>认证接口：图形验证码、注册</summary>
    public class AuthController : Controller
    {
        private readonly IAuthService _authService;
        private readonly ILogService _logService;

        public AuthController(IAuthService authService, ILogService logService)
        {
            _authService = authService;
            _logService = logService;
        }

        /// <summary>获取图形验证码（匿名）</summary>
        [HttpGet]
        public ActionResult GetCaptcha()
        {
            //JsonRequestBehavior.AllowGet：解决老版本MVC不允许Json()方法在Get请求返回Json
            return Json(_authService.GetCaptcha(), JsonRequestBehavior.AllowGet);
        }

        /// <summary>注册页（GET /Auth/Register）</summary>
        [HttpGet]
        public ActionResult Register()
        {
            return View();
        }

        /// <summary>注册接口（POST /Auth/Register，匿名）</summary>
        [HttpPost]
        [ValidateAntiForgeryToken]//防跨站请求伪造（CSRF）校验特性
        public ActionResult Register(RegisterRequest request)
        {
            // 参数校验失败也要写日志（需求：无论注册成功与否都记录）
            if (!ModelState.IsValid)
            {
                var messages = ModelState.Values //拿到 MVC 模型验证里所有字段的验证状态（表单提交后，模型校验失败时存错误的地方）
                    .SelectMany(v => v.Errors) //把每一个字段对应的多条错误摊开，得到全部错误集合
                    .Select(e => e.ErrorMessage) //只取出错误文本 ErrorMessage
                    .Where(m => !string.IsNullOrWhiteSpace(m))//过滤掉空、空格、空白字符串的无效错误消息
                    .Distinct()//去重，相同的提示只保留一条
                    .ToArray();//最后转成字符串数组 string[]

                var message = messages.Length == 0 ? "参数校验失败" : string.Join("；", messages);

                // 未进入 Service 的失败路径同样要作废验证码，避免 Redis 残留一次性 Key
                _authService.RemoveCaptcha(request.CaptchaId);

                //写入日志表
                _logService.Write(null, request.UserName, OperationTypeEnum.Register,
                    Request.RawUrl, GetClientIp(), "参数校验失败：" + message, false);

                return Json(Result.Fail(400, message));
            }

            return Json(_authService.Register(request, GetClientIp(), Request.RawUrl));
        }

        /// <summary>
        /// 为 WebForms 页面签发 CSRF Token（返回隐藏域 HTML）。
        /// WebForms 无法直接调用 MVC 的 HtmlHelper.AntiForgeryToken()，由页面加载后请求本接口注入。
        /// </summary>
        [HttpGet]
        public ActionResult CsrfToken()
        {
            return PartialView("~/Views/Auth/_Csrf.cshtml");
        }

        /// <summary>登录页（GET /Auth/Login）</summary>
        [HttpGet]
        public ActionResult Login()
        {
            return View();
        }

        /// <summary>登录接口（POST /Auth/Login，匿名）</summary>
        [HttpPost]
        [ValidateAntiForgeryToken]//防跨站请求伪造（CSRF）校验特性
        public ActionResult Login(LoginRequest request)
        {
            if (!ModelState.IsValid)
            {
                var messages = ModelState.Values
                    .SelectMany(v => v.Errors)
                    .Select(e => e.ErrorMessage)
                    .Where(m => !string.IsNullOrWhiteSpace(m))
                    .Distinct()
                    .ToArray();

                //兜底，怕没拿到错误信息
                var message = messages.Length == 0 ? "参数校验失败" : string.Join("；", messages);

                _logService.Write(null, request.UserName, OperationTypeEnum.Login,
                    Request.RawUrl, GetClientIp(), "参数校验失败：" + message, false);

                return Json(Result.Fail(400, message));
            }

            var result = _authService.Login(request, GetClientIp(), Request.RawUrl);

            // 仅登录成功才签发登录态；Service 层不接触 HttpContext
            if (result.Code == 200 && result.Data != null)
            {
                //生成标签
                FormsAuthHelper.SignIn(result.Data.UserId, result.Data.UserName);
            }

            return Json(result);
        }

        /// <summary>退出登录（POST /Auth/Logout）</summary>
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Logout()
        {
            long userId;
            string userName;
            bool isLoggedIn = FormsAuthHelper.TryGet(out userId, out userName);

            // 先清票据，无论之前是否有效都执行（票据过期时也能正常回到登录页）
            FormsAuthHelper.SignOut();

            if (isLoggedIn)
            {
                _logService.Write(userId, userName, OperationTypeEnum.Logout,
                    Request.RawUrl, GetClientIp(), "退出登录", true);
            }

            return RedirectToAction("Login", "Auth");
        }

        /// <summary>取客户端 IP，日志落库用</summary>
        private string GetClientIp()
        {
            //浏览器访问https://localhost：很多系统优先走 IPv6，服务端拿到::1
            return string.IsNullOrEmpty(Request.UserHostAddress) ? "unknown" : Request.UserHostAddress;
        }
    }
}
