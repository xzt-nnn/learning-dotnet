using ExamDemo.Filters;
using ExamDemo.Infrastructure;
using ExamDemo.Models.Common;
using ExamDemo.Models.DTO;
using ExamDemo.Models.Entity;
using ExamDemo.Services;
using System.Web.Mvc;

namespace ExamDemo.Controllers
{
    public class ModuleController : Controller
    {
        private readonly IModuleService _moduleService;

        public ModuleController(IModuleService moduleService)
        {
            _moduleService = moduleService;
        }

        [HttpGet]
        [AdminAuthorize]
        public ActionResult Index(int pageIndex = 1, int pageSize = 10)
        {
            return View(_moduleService.GetPage(pageIndex, pageSize));
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        [AdminAuthorize]
        public ActionResult Add(ModuleAddRequest request)
        {
            long userId;
            string userName;
            if (!TryGetOperator(out userId, out userName))
            {
                return Json(Result.Fail(401, "登录已失效，请重新登录"));
            }

            return Json(_moduleService.AddModule(request, userId, userName,
                Utils.GetClientIp(), Request.RawUrl));
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        [AdminAuthorize]
        public ActionResult Update(long id, ModuleAddRequest request)
        {
            long userId;
            string userName;
            if (!TryGetOperator(out userId, out userName))
            {
                return Json(Result.Fail(401, "登录已失效，请重新登录"));
            }

            return Json(_moduleService.UpdateModule(id, request, userId, userName,
                Utils.GetClientIp(), Request.RawUrl));
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        [AdminAuthorize]
        public ActionResult Delete(long id)
        {
            long userId;
            string userName;
            if (!TryGetOperator(out userId, out userName))
            {
                return Json(Result.Fail(401, "登录已失效，请重新登录"));
            }

            return Json(_moduleService.DeleteModule(id, userId, userName,
                Utils.GetClientIp(), Request.RawUrl));
        }

        [HttpGet]
        [AdminAuthorize]
        public ActionResult Detail(long id)
        {
            Module module = _moduleService.GetById(id);
            if (module == null)
            {
                return RedirectToAction("Index");
            }

            ViewBag.Roles = _moduleService.GetRolesByModule(id);
            return View(module);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        [AdminAuthorize]
        public ActionResult UnbindRole(long moduleId, long roleId)
        {
            long userId;
            string userName;
            if (!TryGetOperator(out userId, out userName))
            {
                return Json(Result.Fail(401, "登录已失效，请重新登录"));
            }

            return Json(_moduleService.UnbindRole(moduleId, roleId, userId, userName,
                Utils.GetClientIp(), Request.RawUrl));
        }

        /// <summary>从登录票据中取当前操作人</summary>
        private static bool TryGetOperator(out long userId, out string userName)
        {
            userId = 0;
            userName = null;

            string[] userContent = Utils.getUserContent();
            if (userContent.Length < 2 || !long.TryParse(userContent[0], out userId))
            {
                return false;
            }

            userName = userContent[1];
            return true;
        }
    }
}
