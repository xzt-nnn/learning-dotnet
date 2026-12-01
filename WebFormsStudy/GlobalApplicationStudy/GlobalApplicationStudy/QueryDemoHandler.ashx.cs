using System;
using System.Collections.Specialized;
using System.Web;
using Newtonsoft.Json;

namespace GlobalApplicationStudy
{
    public class QueryDemoHandler : IHttpHandler
    {
        public void ProcessRequest(HttpContext context)
        {
            NameValueCollection query = context.Request.QueryString;

            string name = query["name"];
            string[] tags = query.GetValues("tag");

            object result = new
            {
                name = name,
                nameIsNull = name == null,
                emptyValue = query["empty"],
                tags = tags,
                tagCount = tags == null ? 0 : tags.Length,
                keyCount = query.Count,
                allKeys = query.AllKeys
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