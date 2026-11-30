using ExamDemo.Infrastructure;
using ExamDemo.Models.Common;
using ExamDemo.Repositories;
using System;
using System.Web.Mvc;
using System.Web.Security;

namespace ExamDemo.Filters
{
    /// <summary>管理员权限过滤器：校验登录态和 SuperAdmin / Admin 角色</summary>
    public class AdminAuthorizeAttribute : ActionFilterAttribute
    {
        public bool isCheck { get; set; } = true;
        public override void OnActionExecuting(ActionExecutingContext filterContext)
        {
            long userId;
            string userName;
            if (!FormsAuthHelper.TryGet(out userId, out userName))
            {
                Deny(filterContext, 401, "登录已失效，请重新登录", FormsAuthentication.LoginUrl);
                return;
            }

            IUserRepository userRepository = DependencyResolver.Current.GetService<IUserRepository>();
            bool hasAdminRole = userRepository != null &&
                userRepository.HasAnyRole(userId, RoleCodes.SuperAdmin, RoleCodes.Admin);

            if (!hasAdminRole)
            {
                Deny(filterContext, 403, "无权限执行该操作", "~/Pages/Admin/NoPermission.aspx");
            }
        }

        /// <summary>接口请求返回统一结构，页面请求跳转对应提示页</summary>
        private static void Deny(ActionExecutingContext filterContext, int code, string message, string redirectUrl)
        {
            if (IsPost(filterContext))
            {
                filterContext.Result = new JsonResult
                {
                    Data = Result.Fail(code, message)
                };
            }
            else
            {
                filterContext.Result = new RedirectResult(redirectUrl);
            }
        }

        private static bool IsPost(ActionExecutingContext filterContext)
        {
            return string.Equals(filterContext.HttpContext.Request.HttpMethod, "POST",
                StringComparison.OrdinalIgnoreCase);
        }
    }
}