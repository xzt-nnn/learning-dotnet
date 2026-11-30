// 文件路径：/Controllers/HomeController.cs
using System.Web.Mvc;
using System.Web.Security;
using ExamDemo.Infrastructure;

namespace ExamDemo.Controllers
{
    /// <summary>登录后的首页</summary>
    public class HomeController : Controller
    {
        [HttpGet]
        public ActionResult Index()
        {
            long userId;
            string userName;
            if (!FormsAuthHelper.TryGet(out userId, out userName))
            {
                return Redirect(FormsAuthentication.LoginUrl);
            }

            return View();
        }
    }
}
