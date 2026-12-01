using System;
using System.Web;
using System.Web.Caching;
using Newtonsoft.Json;

namespace GlobalApplicationStudy.ContextResponses
{
    public class CacheDemoHandler : IHttpHandler
    {
        public void ProcessRequest(HttpContext context)
        {
            string mode = context.Request.QueryString["mode"];

            if (mode == "remove")
            {
                object removed = context.Cache.Remove("SiteConfig");

                object removeResult = new
                {
                    removed = removed != null,
                    message = "缓存已移除"
                };

                WriteJson(context, removeResult);
                return;
            }

            object cached = context.Cache["SiteConfig"];
            bool hit = cached != null;

            if (!hit)
            {
                cached = "配置生成于 " + DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss");
                context.Cache.Insert(
                    "SiteConfig",
                    cached,
                    null,
                    DateTime.Now.AddSeconds(30),
                    Cache.NoSlidingExpiration);
            }

            object result = new
            {
                hit = hit,
                value = cached.ToString(),
                expiresInSeconds = 30
            };

            WriteJson(context, result);
        }

        private static void WriteJson(HttpContext context, object data)
        {
            context.Response.ContentType = "application/json; charset=utf-8";
            context.Response.Write(JsonConvert.SerializeObject(data));
        }

        public bool IsReusable
        {
            get { return false; }
        }
    }
}