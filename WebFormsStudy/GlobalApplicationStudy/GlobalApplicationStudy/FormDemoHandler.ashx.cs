using System;
using System.Collections.Specialized;
using System.Web;
using Newtonsoft.Json;

namespace GlobalApplicationStudy
{
    public class FormDemoHandler : IHttpHandler
    {
        public void ProcessRequest(HttpContext context)
        {
            HttpRequest request = context.Request;
            NameValueCollection form = request.Form;

            string[] hobbies = form.GetValues("hobby");

            object result = new
            {
                httpMethod = request.HttpMethod,
                hasFormContentType = request.RequestType,
                userName = form["userName"],
                age = form["age"],
                hobbies = hobbies,
                hobbyCount = hobbies == null ? 0 : hobbies.Length,
                fieldCount = form.Count,
                allKeys = form.AllKeys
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