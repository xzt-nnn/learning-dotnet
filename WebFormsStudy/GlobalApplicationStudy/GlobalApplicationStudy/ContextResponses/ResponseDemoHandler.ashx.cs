using System;
using System.Web;

namespace GlobalApplicationStudy
{
    public class ResponseDemoHandler : IHttpHandler
    {
        public void ProcessRequest(HttpContext context)
        {
            string mode = context.Request.QueryString["mode"];

            if (mode == "json")
            {
                context.Response.StatusCode = 200;
                context.Response.ContentType = "application/json; charset=utf-8";
                context.Response.Write("{\"ok\":true,\"message\":\"json 正常\"}");
                return;
            }

            if (mode == "notfound")
            {
                context.Response.TrySkipIisCustomErrors = true;// 防止 IIS 把 404 的 JSON 替换成 HTML 错误页
                context.Response.StatusCode = 404;
                context.Response.ContentType = "text/plain; charset=utf-8";
                context.Response.Write("你要找的资源不存在");
                return;
            }

            if (mode == "error")
            {
                context.Response.TrySkipIisCustomErrors = true;
                context.Response.StatusCode = 500;
                context.Response.ContentType = "text/plain; charset=utf-8";
                context.Response.Write("服务器内部错误");
                return;
            }

            if (mode == "empty")
            {
                context.Response.StatusCode = 204;
                return;
            }

            context.Response.StatusCode = 200;
            context.Response.ContentType = "text/plain; charset=utf-8";
            context.Response.Write("默认返回：Hello Response");
        }

        public bool IsReusable
        {
            get { return false; }
        }
    }
}