// 文件路径：/Filters/AntiForgeryExceptionFilter.cs
using System.Web.Mvc;
using ExamDemo.Models.Common;

namespace ExamDemo.Filters
{
    /// <summary>
    /// 将 CSRF 校验失败转换为统一的 400 JSON 响应，避免抛出 500。
    /// 注意：MVC 防伪令牌与当前登录身份绑定，登录前渲染的令牌在登录后复用会校验失败。
    /// </summary>
    public class AntiForgeryExceptionFilter : FilterAttribute, IExceptionFilter
    {
        public void OnException(ExceptionContext filterContext)
        {
            //只处理CSRF校验失败的异常，别的异常直接放过，交给别的逻辑处理
            if (!(filterContext.Exception is HttpAntiForgeryException))
            {
                return;
            }

            filterContext.Result = new JsonResult
            {
                Data = Result.Fail(400, "页面已失效，请刷新后重试"),
                JsonRequestBehavior = JsonRequestBehavior.AllowGet
            };
            //不走浏览器黄页
            filterContext.ExceptionHandled = true;
            filterContext.HttpContext.Response.StatusCode = 200;
        }
    }
}
