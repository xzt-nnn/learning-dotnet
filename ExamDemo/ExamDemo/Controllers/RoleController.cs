using ExamDemo.Filters;
using ExamDemo.Infrastructure;
using ExamDemo.Models.Common;
using ExamDemo.Models.DTO;
using ExamDemo.Services;
using System.Web.Mvc;

namespace ExamDemo.Controllers
{
    public class RoleController : Controller
    {
        private readonly IRoleService _roleService;

        public RoleController(IRoleService roleService)
        {
            _roleService = roleService;
        }

        [HttpGet]
        [AdminAuthorize]
        public ActionResult Index()
        {
            ViewBag.Roles = _roleService.GetRoles();
            ViewBag.Modules = _roleService.GetAllModules();
            ViewBag.RoleModuleMap = _roleService.GetRoleModuleMap();
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        [AdminAuthorize]
        public ActionResult Assign(AssignModulesRequest request)
        {
            long userId;
            string userName;
            if (!FormsAuthHelper.TryGet(out userId, out userName))
            {
                return Json(Result.Fail(401, "登录已失效，请重新登录"));
            }

            return Json(_roleService.AssignModules(request, userId, userName,
                Utils.GetClientIp(), Request.RawUrl));
        }
    }
}