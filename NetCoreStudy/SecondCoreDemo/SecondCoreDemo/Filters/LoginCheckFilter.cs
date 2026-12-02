using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Filters;

namespace SecondCoreDemo.Filters
{
    public class LoginCheckFilter : IAuthorizationFilter
    {
        //AuthorizationFilterContext：记录了装着这次请求“当前要执行哪个Action完整描述
        public void OnAuthorization(AuthorizationFilterContext context)
        {
            // 登录页、错误页等放行
            //ActionDescriptor：里面记录了控制器名、方法名
            //EndpointMetadata（IList<object>）：记录了所有标记对象，包括控制器上，Action上铁的各种特性,比如：[HttpGet]
            //OfType<AllowAnonymousAttribute>()：筛选出所有AllowAnonymousAttribute类型的对象
            //Any()：判断是否有对象符合筛选
            //如果有，返回true
            //如果没有，返回false
            var allowAnonymous = context.ActionDescriptor.EndpointMetadata
                .OfType<AllowAnonymousAttribute>().Any();

            // bool allowAnonymous = false;
            // foreach (var meta in context.ActionDescriptor.EndpointMetadata)
            // {
            //     if (meta is AllowAnonymousAttribute)
            //     {
            //         allowAnonymous = true;
            //         break;
            //     }
            // }
            if (allowAnonymous) return; //贴了这个标记的Action，直接跳过登录校验

            if (context.HttpContext.Session.GetInt32("UserId") == null)
            {
                var returnUrl = context.HttpContext.Request.Path + context.HttpContext.Request.QueryString;
                context.Result = new RedirectToActionResult(
                    "Login", "Account", new { returnUrl = returnUrl.ToString() });
            }
        }
    }
}
