using System.Web;
using System.Web.Mvc;
using System.Web.Security;
using LibraryDemo.Models;
using LibraryDemo.Services;
using LibraryDemo.ViewModels;

namespace LibraryDemo.Controllers
{
    public class AccountController : Controller
    {
        private readonly IAuthService _authService;

        public AccountController(IAuthService authService)
        {
            _authService = authService;
        }

        [AllowAnonymous]//允许不登录访问
        // GET: Account
        public ActionResult Index()
        {
            return View();
        }

        //如何
        [AllowAnonymous]
        public ActionResult Login(string returnUrl)
        {
            if (User.Identity.IsAuthenticated)
                return RedirectToLocal(returnUrl);

            return View(new LoginVm { ReturnUrl = returnUrl });
        }

        [HttpPost]
        [AllowAnonymous]
        [ValidateAntiForgeryToken]
        public ActionResult Login(LoginVm vm)
        {
            if (!ModelState.IsValid) return View(vm);

            var user = _authService.Authenticate(vm.UserName, vm.Password);

            if (user == null)
            {
                ModelState.AddModelError(string.Empty, "用户名或密码错误，或该账号已经停用");
                return View(vm);
            }

            var minutes = vm.RememberMe ? 7 * 24 * 60 : 30;
            var ticket = new FormsAuthenticationTicket(
                    1,//版本号
                    user.UserName,//身份主体。登录后所有页面的User.Identity.Name就是它
                    System.DateTime.Now,//签发时间
                    System.DateTime.Now.AddMinutes(minutes),//票据的失效时间
                    vm.RememberMe,
                    user.DisplayName ?? user.UserName
                );

            //生成cookie
            var cookie = new HttpCookie(
                FormsAuthentication.FormsCookieName,
                FormsAuthentication.Encrypt(ticket)
                )
            {
                HttpOnly =true
            };

            if (vm.RememberMe)
            {
                cookie.Expires = ticket.Expiration;
            }

            Response.Cookies.Add(cookie);
            return RedirectToLocal(vm.ReturnUrl);

        }

        private ActionResult RedirectToLocal(string returnUrl)
        {
            if (Url.IsLocalUrl(returnUrl)) return Redirect(returnUrl);
            return RedirectToAction("Index", "Book");
        }
    }
}