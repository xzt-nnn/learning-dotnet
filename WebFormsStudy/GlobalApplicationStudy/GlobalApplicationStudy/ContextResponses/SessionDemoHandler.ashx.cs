using System;
using System.Web;
using System.Web.SessionState;
using Newtonsoft.Json;

namespace GlobalApplicationStudy.ContextResponses
{
    public class SessionDemoHandler : IHttpHandler, IRequiresSessionState
    {
        public void ProcessRequest(HttpContext context)
        {
            string mode = context.Request.QueryString["mode"];

            if (mode == "clear")
            {
                context.Session.Clear();

                object clearResult = new
                {
                    ok = true,
                    message = "Session 已清空",
                    sessionId = context.Session.SessionID
                };

                context.Response.ContentType = "application/json; charset=utf-8";
                context.Response.Write(JsonConvert.SerializeObject(clearResult));
                return;
            }

            int count = context.Session["DemoCount"] == null ? 0 : (int)context.Session["DemoCount"];
            count++;
            context.Session["DemoCount"] = count;

            object result = new
            {
                sessionId = context.Session.SessionID,
                isNewSession = context.Session.IsNewSession,
                demoCount = count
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