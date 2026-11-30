using ExamDemo.Filters;
using ExamDemo.Infrastructure;
using ExamDemo.Models.Common;
using ExamDemo.Models.DTO;
using ExamDemo.Models.Entity;
using ExamDemo.Services;
using System.Linq;
using System.Web.Mvc;

namespace ExamDemo.Controllers
{
    public class UserController : Controller
    {
        private readonly IUserService _userService;

        public UserController(IUserService userService)
        {
            _userService = userService;
        }

        [HttpGet]
        [AdminAuthorize]
        public ActionResult Index(int pageIndex = 1, int pageSize = 10)
        {
            PagedResult<User> page = _userService.GetPage(pageIndex, pageSize);
            ViewBag.Roles = _userService.GetAllRoles();
            ViewBag.UserRoleMap = _userService.GetUserRoleMap(page.Items.Select(u => u.Id).ToList());
            return View(page);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        [AdminAuthorize]
        public ActionResult Assign(AssignRolesRequest request)
        {
            long userId;
            string userName;
            if (!FormsAuthHelper.TryGet(out userId, out userName))
            {
                return Json(Result.Fail(401, "登录已失效，请重新登录"));
            }

            return Json(_userService.AssignRoles(request, userId, userName,
                Utils.GetClientIp(), Request.RawUrl));
        }
    }
}