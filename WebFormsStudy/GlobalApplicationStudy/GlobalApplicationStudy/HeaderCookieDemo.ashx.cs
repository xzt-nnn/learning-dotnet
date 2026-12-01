using System;
using System.Web;
using Newtonsoft.Json;

namespace GlobalApplicationStudy
{
    public class HeaderCookieDemoHandler : IHttpHandler
    {
        public void ProcessRequest(HttpContext context)
        {
            HttpRequest request = context.Request;

            // 通过 ?theme=dark 设置一个 Cookie，方便验证
            string themeParam = request.QueryString["theme"];
            if (!string.IsNullOrEmpty(themeParam))
            {
                HttpCookie themeToSet = new HttpCookie("Theme", themeParam);
                themeToSet.HttpOnly = true;
                themeToSet.Path = "/";
                themeToSet.Expires = DateTime.Now.AddDays(7);
                context.Response.Cookies.Add(themeToSet);
            }

            // 记录上次访问时间
            HttpCookie lastVisit = new HttpCookie("LastVisit", DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss"));
            lastVisit.HttpOnly = true;
            lastVisit.Path = "/";
            lastVisit.Expires = DateTime.Now.AddDays(7);
            context.Response.Cookies.Add(lastVisit);

            HttpCookie themeCookie = request.Cookies["Theme"];
            HttpCookie lastVisitCookie = request.Cookies["LastVisit"];

            object result = new
            {
                userAgent = request.Headers["User-Agent"],
                acceptLanguage = request.Headers["Accept-Language"],
                referer = request.Headers["Referer"],
                customToken = request.Headers["X-Token"],
                forwardedFor = request.Headers["X-Forwarded-For"],
                clientIp = request.UserHostAddress,
                themeCookie = themeCookie == null ? null : themeCookie.Value,
                lastVisitCookie = lastVisitCookie == null ? null : lastVisitCookie.Value,
                rawCookieHeader = request.Headers["Cookie"]
            };

            context.Response.ContentType = "application/json; charset=utf-8";
            context.Response.Write(JsonConvert.SerializeObject(result));
        }

        public bool IsReusable
        {
            get { return false; }
        }
    }
}