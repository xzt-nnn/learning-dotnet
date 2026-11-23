// 文件路径：/Controllers/HomeController.cs
using System.Web.Mvc;

namespace ExamDemo.Controllers
{
    /// <summary>
    /// TODO: 临时测试页，仅用于验证登录成功后的登录态，正式首页实现后删除或替换。
    /// </summary>
    public class HomeController : Controller
    {
        [HttpGet]
        public ActionResult Index()
        {
            return View();
        }
    }
}
