// 文件路径：/Infrastructure/FormsAuthHelper.cs
using System;
using System.Web;
using System.Web.Configuration;
using System.Web.Security;

namespace ExamDemo.Infrastructure
{
    /// <summary>
    /// 登录态签发/清除。使用 FormsAuthentication 加密票据，
    /// UserData 存 "userId|userName"，后续权限校验与日志可直接使用。
    /// </summary>
    public static class FormsAuthHelper
    {
        /// <summary>登录标志最大有效期（天），与 Web.config 的 forms timeout=4320 一致</summary>
        public const int TicketDays = 3;

        /// <summary>签发登录票据</summary>
        public static void SignIn(long userId, string userName)
        {
            var now = DateTime.Now;
            var ticket = new FormsAuthenticationTicket(
                2,
                userName,
                now,
                now.AddDays(TicketDays),
                false,
                userId + "|" + userName,
                FormsAuthentication.FormsCookiePath);

            var cookie = new HttpCookie(FormsAuthentication.FormsCookieName,
                FormsAuthentication.Encrypt(ticket))
            {
                HttpOnly = true,
                Path = FormsAuthentication.FormsCookiePath,
                Expires = ticket.Expiration
            };

            HttpContext.Current.Response.Cookies.Add(cookie);
        }

        /// <summary>清除登录票据</summary>
        public static void SignOut()
        {
            FormsAuthentication.SignOut();
        }

        //获取当前登录用户
        public static bool TryGet(out long userId, out string userName)
        {
            userId = 0;
            userName = null;
            HttpContext context = HttpContext.Current;
            if (context == null || context.User==null 
                || !context.User.Identity.IsAuthenticated)
            {
                return false;
            }
            FormsIdentity identity = context.User.Identity as FormsIdentity;
            if (identity == null)
            {
                return false;
            }

            string[] userContent = identity.Ticket.UserData.Split('|');
            if (userContent.Length < 2 || !long.TryParse(userContent[0], out userId))
            {
                return false;
            }

            userName = userContent[1];
            return true;
        }
    }
}
