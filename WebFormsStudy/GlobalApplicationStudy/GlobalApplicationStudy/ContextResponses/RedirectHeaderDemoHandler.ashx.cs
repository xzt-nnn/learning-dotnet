using System;
using System.Web;

namespace GlobalApplicationStudy.ContextResponses
{
    public class RedirectHeaderDemoHandler : IHttpHandler
    {
        public void ProcessRequest(HttpContext context)
        {
            string mode = context.Request.QueryString["mode"];

            if (mode == "redirect302")
            {
                //Server.Transfer("~/Default.aspx", true); //返回200，URL不变
                //返回302，让浏览器重新请求新地址，URL会变
                context.Response.Redirect("~/Default.aspx", false);
                context.ApplicationInstance.CompleteRequest();
                return;
            }

            if (mode == "redirect301")
            {
                //返回301，浏览器会长期缓存
                context.Response.RedirectPermanent("~/Default.aspx");
                return;
            }

            if (mode == "headers")
            {
                context.Response.AddHeader("X-Demo-Header", "hello");
                context.Response.AddHeader("X-Request-Id", Guid.NewGuid().ToString("N"));
                context.Response.Headers["Cache-Control"] = "no-store";
                context.Response.ContentType = "text/plain; charset=utf-8";
                context.Response.Write("响应头已添加，打开 Network 查看");
                return;
            }

            context.Response.ContentType = "text/plain; charset=utf-8";
            context.Response.Write("用法：?mode=redirect302 / redirect301 / headers");
        }

        public bool IsReusable
        {
            get { return false; }
        }
    }
}