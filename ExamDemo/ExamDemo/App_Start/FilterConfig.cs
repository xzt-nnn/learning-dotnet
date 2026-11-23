// 文件路径：/App_Start/FilterConfig.cs
using System.Web.Mvc;
using ExamDemo.Filters;

namespace ExamDemo.App_Start
{
    /// <summary>全局过滤器注册</summary>
    public static class FilterConfig
    {
        public static void RegisterGlobalFilters(GlobalFilterCollection filters)
        {
            // CSRF 校验失败统一返回 400 JSON，而不是 500
            filters.Add(new AntiForgeryExceptionFilter());
        }
    }
}
