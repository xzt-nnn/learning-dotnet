// 文件路径：/Pages/Admin/AdminPageBase.cs
using System;
using System.Web.Mvc;
using System.Web.Security;
using System.Web.UI;
using ExamDemo.Models.Common;
using ExamDemo.Repositories;

namespace ExamDemo.Pages.Admin
{
    /// <summary>
    /// 后台页面基类：统一校验登录态与管理员角色。
    /// 未登录跳转登录页，已登录但无管理员角色跳转无权限页。
    /// </summary>
    public abstract class AdminPageBase : Page
    {
        protected override void OnInit(EventArgs e)
        {
            base.OnInit(e);

            if (Context.User == null || !Context.User.Identity.IsAuthenticated)
            {
                Response.Redirect(ResolveUrl(FormsAuthentication.LoginUrl), true);
                return;
            }

            if (!HasAdminRole())
            {
                Response.Redirect(ResolveUrl("~/Pages/Admin/NoPermission.aspx"), true);
            }
        }

        //判断是不是管理员
        private bool HasAdminRole()
        {
            FormsIdentity identity = Context.User.Identity as FormsIdentity;
            if (identity == null)
            {
                return false;
            }

            // UserData 格式：userId|userName
            string[] parts = identity.Ticket.UserData.Split('|');
            long userId;
            if (parts.Length == 0 || !long.TryParse(parts[0], out userId))
            {
                return false;
            }

            IUserRepository userRepository = DependencyResolver.Current.GetService<IUserRepository>();
            if (userRepository == null)
            {
                return false;
            }

            return userRepository.HasAnyRole(userId, RoleCodes.SuperAdmin, RoleCodes.Admin);
        }
    }
}
