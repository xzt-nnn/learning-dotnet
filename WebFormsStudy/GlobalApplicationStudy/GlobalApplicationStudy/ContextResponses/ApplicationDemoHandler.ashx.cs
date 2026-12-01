using System;
using System.Web;
using Newtonsoft.Json;

namespace GlobalApplicationStudy.ContextResponses
{
    public class ApplicationDemoHandler : IHttpHandler
    {
        public void ProcessRequest(HttpContext context)
        {
            string mode = context.Request.QueryString["mode"];

            if (mode == "reset")
            {
                //Application是全站共享的键值集合，所有用户、所有请求看到同一份
                context.Application.Lock();
                context.Application["Counter"] = 0;
                context.Application.UnLock();

                WriteResult(context, "已重置", 0);
                return;
            }

            if (mode == "inc")
            {
                context.Application.Lock();
                int counter = context.Application["Counter"] == null ? 0 : (int)context.Application["Counter"];
                counter++;
                context.Application["Counter"] = counter;
                context.Application.UnLock();

                WriteResult(context, "已加一", counter);
                return;
            }

            int current = context.Application["Counter"] == null ? 0 : (int)context.Application["Counter"];
            WriteResult(context, "当前值", current);
        }

        private static void WriteResult(HttpContext context, string message, int counter)
        {
            object result = new
            {
                message = message,
                counter = counter,
                appStartTime = context.Application["StartTime"] == null ? null : context.Application["StartTime"].ToString(),
                siteName = context.Application["SiteName"] == null ? null : context.Application["SiteName"].ToString(),
                processId = System.Diagnostics.Process.GetCurrentProcess().Id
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