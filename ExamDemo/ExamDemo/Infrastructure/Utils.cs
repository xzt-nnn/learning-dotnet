using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Security;

namespace ExamDemo.Infrastructure
{
    public class Utils
    {
        //获取ip
        public static string GetClientIp()
        {
            HttpContext context = HttpContext.Current;
            if (context == null || context.Request == null)
            {
                return "unknown";
            }

            string ip = context.Request.UserHostAddress;
            return string.IsNullOrEmpty(ip) ? "unknown" : ip;
        }

        public static string[] getUserContent()
        {
            HttpContext context = HttpContext.Current;
            if (context == null || context.User == null)
            {
                return new string[0];
            }

            FormsIdentity identity = context.User.Identity as FormsIdentity;
            if (identity == null)
            {
                return new string[0];
            }

            return identity.Ticket.UserData.Split('|');
        }
    }
}