using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace GlobalApplicationStudy
{
    /// <summary>
    /// GlobalApplicationStudy 的摘要说明
    /// </summary>
    public class GlobalApplicationStudy : IHttpHandler
    {

        public void ProcessRequest(HttpContext context)
        {
            context.Response.ContentType = "text/plain";
            context.Response.Write("Hello World");
        }

        public bool IsReusable
        {
            get
            {
                return false;
            }
        }
    }
}