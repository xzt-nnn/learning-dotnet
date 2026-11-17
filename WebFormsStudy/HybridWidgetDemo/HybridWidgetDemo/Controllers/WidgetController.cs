using System.Web.Mvc;
using HybridWidgetDemo.Models;
using HybridWidgetDemo.Services;

namespace HybridWidgetDemo.Controllers
{
    public class WidgetController : Controller
    {
        private readonly IUserWidgetService _svc = new UserWidgetService();

        public ActionResult ShowWidget(int widgetId)
        {
            WidgetInfoModel model = _svc.GetWidgetData(widgetId);
            // 返回局部视图
            return PartialView("_WidgetPartial", model);
        }

        // 一个完整MVC页面，用来展示这个局部视图
        public ActionResult MvcDemo()
        {
            return View();
        }
    }
}
