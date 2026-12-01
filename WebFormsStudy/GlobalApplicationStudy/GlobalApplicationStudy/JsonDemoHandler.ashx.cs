using System;
using System.IO;
using System.Web;
using Newtonsoft.Json;
using Newtonsoft.Json.Linq;

namespace GlobalApplicationStudy
{
    public class JsonDemoHandler : IHttpHandler
    {
        public void ProcessRequest(HttpContext context)
        {
            if (!string.Equals(context.Request.HttpMethod, "POST", StringComparison.OrdinalIgnoreCase))
            {
                WriteJson(context, 405, new { ok = false, message = "只支持 POST" });
                return;
            }

            if (context.Request.ContentLength > 1024 * 1024)
            {
                WriteJson(context, 413, new { ok = false, message = "请求体不能超过 1MB" });
                return;
            }

            string body;
            using (StreamReader reader = new StreamReader(context.Request.InputStream, context.Request.ContentEncoding))
            {
                body = reader.ReadToEnd();
            }

            if (string.IsNullOrWhiteSpace(body))
            {
                WriteJson(context, 400, new { ok = false, message = "请求体不能为空" });
                return;
            }

            JObject json;
            try
            {
                json = JObject.Parse(body);
            }
            catch (JsonReaderException)
            {
                WriteJson(context, 400, new { ok = false, message = "JSON 格式不正确" });
                return;
            }

            string userName = json["userName"] == null ? null : json["userName"].ToString();
            string age = json["age"] == null ? null : json["age"].ToString();

            WriteJson(context, 200, new
            {
                ok = true,
                userName = userName,
                age = age,
                rawLength = body.Length,
                contentType = context.Request.ContentType
            });
        }

        private static void WriteJson(HttpContext context, int statusCode, object data)
        {
            context.Response.TrySkipIisCustomErrors = true;
            context.Response.StatusCode = statusCode;
            context.Response.ContentType = "application/json; charset=utf-8";
            context.Response.Write(JsonConvert.SerializeObject(data));
        }

        public bool IsReusable
        {
            get { return false; }
        }
    }
}