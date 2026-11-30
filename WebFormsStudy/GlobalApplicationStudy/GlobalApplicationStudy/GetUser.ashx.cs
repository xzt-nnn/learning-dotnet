using System;
using System.Web;
using Newtonsoft.Json;

namespace GlobalApplicationStudy
{
    public class GetUserHandler : IHttpHandler
    {
        public void ProcessRequest(HttpContext context)
        {
            string id = context.Request.QueryString["id"];

            object result = new
            {
                id = id,
                name = "Tom",
                time = DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss")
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