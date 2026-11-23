// 文件路径：/App_Start/RouteConfig.cs
using System.Web.Mvc;
using System.Web.Routing;

namespace ExamDemo.App_Start
{
    /// <summary>MVC 路由注册</summary>
    public static class RouteConfig
    {
        public static void RegisterRoutes(RouteCollection routes)
        {
            //告诉MVC不要拦截这些axd请求，不走MVC路由匹配，不交给Controller处理，不然会报404
            routes.IgnoreRoute("{resource}.axd/{*pathInfo}");

            routes.MapRoute(
                name: "Default",
                url: "{controller}/{action}/{id}",
                defaults: new { controller = "Home", action = "Index", id = UrlParameter.Optional });
        }
    }
}
