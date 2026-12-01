using System;
using System.Web;
using Newtonsoft.Json;

namespace GlobalApplicationStudy
{
    public class ServerDemoHandler : IHttpHandler
    {
        public void ProcessRequest(HttpContext context)
        {
            string mode = context.Request.QueryString["mode"];

            if (mode == "mappath")
            {
                string physicalPath = context.Server.MapPath("~/Content");
                context.Response.ContentType = "text/plain; charset=utf-8";
                context.Response.Write("物理路径：" + physicalPath);
                return;
            }

            if (mode == "encode")
            {
                string text = context.Request.QueryString["text"];
                if (text == null)
                {
                    text = "Tom & Jerry 你好";
                }

                object result = new
                {
                    original = text,
                    htmlEncoded = context.Server.HtmlEncode(text),
                    urlEncoded = context.Server.UrlEncode(text)
                };

                context.Response.ContentType = "application/json; charset=utf-8";
                context.Response.Write(JsonConvert.SerializeObject(result));
                return;
            }

            if (mode == "transfer")
            {
                context.Server.Transfer("~/Default.aspx");
                return;
            }

            context.Response.ContentType = "text/plain; charset=utf-8";
            context.Response.Write("用法：?mode=mappath / encode / transfer");
        }

        public bool IsReusable
        {
            get { return false; }
        }
    }
}