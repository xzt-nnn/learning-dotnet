//using Microsoft.AspNetCore.Mvc;
//using Microsoft.AspNetCore.Mvc.Controllers;
//using Microsoft.AspNetCore.Mvc.Filters;
//using System.Reflection;

//namespace SecondCoreDemo.Filters
//{
//    public class LoginCheckFilter : IAuthorizationFilter
//    {
//        //AuthorizationFilterContext：记录了装着这次请求“当前要执行哪个Action完整描述
//        //public void OnAuthorization(AuthorizationFilterContext context)
//        //{
//        //    // 登录页、错误页等放行
//        //    //ActionDescriptor：里面记录了控制器名、方法名
//        //    //EndpointMetadata（IList<object>）：记录了所有标记对象，包括控制器上，Action上铁的各种特性,比如：[HttpGet]
//        //    //OfType<AllowAnonymousAttribute>()：筛选出所有AllowAnonymousAttribute类型的对象
//        //    //Any()：判断是否有对象符合筛选
//        //    //如果有，返回true
//        //    //如果没有，返回false
//        //    var allowAnonymous = context.ActionDescriptor.EndpointMetadata
//        //        .OfType<AllowAnonymousAttribute>().Any();

//        //    // bool allowAnonymous = false;
//        //    // foreach (var meta in context.ActionDescriptor.EndpointMetadata)
//        //    // {
//        //    //     if (meta is AllowAnonymousAttribute)
//        //    //     {
//        //    //         allowAnonymous = true;
//        //    //         break;
//        //    //     }
//        //    // }
//        //    if (allowAnonymous) return; //贴了这个标记的Action，直接跳过登录校验

//        //    if (context.HttpContext.Session.GetInt32("UserId") == null)
//        //    {
//        //        var returnUrl = context.HttpContext.Request.Path + context.HttpContext.Request.QueryString;
//        //        context.Result = new RedirectToActionResult(
//        //            "Login", "Account", new { returnUrl = returnUrl.ToString() });
//        //    }
//        //}

//        public void OnAuthorization(AuthorizationFilterContext context)
//        {
//            //是不是控制器里的Action。如果不是，就不管了
//            if (context.ActionDescriptor is not ControllerActionDescriptor cad) return;

//            //cad.MethodInfo:Action方法本身的反射信息
//            var onMethod = cad.MethodInfo.GetCustomAttribute<AllowAnonymousAttribute>(true);
//            //cad.ControllerTypeInfo：控制器类的放射信息
//            var onClass = cad.ControllerTypeInfo.GetCustomAttribute<AllowAnonymousAttribute>(true);

//            // 方法级优先；没贴方法级才看类级
//            //bool allow = onMethod != null ? onMethod.Enabled : (onClass?.Enabled ?? false);
//            bool allow;
//            //如果在方法上贴了-》只看方法上的Enable参数，可否定类级
//            if (onMethod != null)
//            {
//                allow = onMethod.Enabled;
//            }
//            //方法上没贴，看类上的Enabled
//            else
//            {
//                //?.:空条件运算符 onClass不为null，才取Enabled
//                //如果左边的值是 null，就用右边的值替补
//                allow = onClass?.Enabled ?? false;
//            }

//            if (allow) return;

//            //if (context.HttpContext.Session.GetInt32("UserId") == null)
//            //{
//            //    var returnUrl = context.HttpContext.Request.Path + context.HttpContext.Request.QueryString;
//            //    context.Result = new RedirectToActionResult(
//            //        "Login", "Account", new { returnUrl = returnUrl.ToString() });
//            //}
//            if (context.HttpContext.Session.GetInt32("UserId") == null)
//            {
//                // 请求路径以 /api 开头 → 这是接口请求
//                if (context.HttpContext.Request.Path.StartsWithSegments("/api"))
//                {
//                    context.Result = new UnauthorizedObjectResult(new ProblemDetails
//                    {
//                        Title = "未登录",
//                        Status = StatusCodes.Status401Unauthorized,
//                        Detail = "请先登录后再访问该接口"
//                    });
//                }
//                else
//                {
//                    // 页面请求，保持原来的跳转行为
//                    var returnUrl = context.HttpContext.Request.Path + context.HttpContext.Request.QueryString;
//                    context.Result = new RedirectToActionResult(
//                        "Login", "Account", new { returnUrl = returnUrl.ToString() });
//                }
//            }
//        }
//    }
//}
