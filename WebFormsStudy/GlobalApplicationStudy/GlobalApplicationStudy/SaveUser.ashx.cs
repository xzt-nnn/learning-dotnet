using System;
using System.Web;
using Newtonsoft.Json;

namespace GlobalApplicationStudy
{
    public class SaveUserHandler : IHttpHandler
    {
        public void ProcessRequest(HttpContext context)
        {
            if (!string.Equals(context.Request.HttpMethod, "POST", 
                StringComparison.OrdinalIgnoreCase))
            {
                context.Response.StatusCode = 405;
                WriteJson(context, new { ok = false, message = "只支持 POST" });
                return;
            }

            string userName = context.Request.Form["userName"];
            string ageText = context.Request.Form["age"];

            if (string.IsNullOrWhiteSpace(userName))
            {
                context.Response.StatusCode = 400;
                WriteJson(context, new { ok = false, message = "userName 不能为空" });
                return;
            }

            int age = 0;
            if (!int.TryParse(ageText, out age) || age <= 0)
            {
                context.Response.StatusCode = 400;
                WriteJson(context, new { ok = false, message = "age 必须是正整数" });
                return;
            }

            // 真实项目里这里写数据库，这里先返回结果
            WriteJson(context, new
            {
                ok = true,
                message = "保存成功",
                userName = userName,
                age = age,
                time = DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss")
            });
        }

        private static void WriteJson(HttpContext context, object data)
        {
            // 防止 IIS 把 400/500 的 JSON 替换成 HTML 错误页
            context.Response.TrySkipIisCustomErrors = true;
            context.Response.ContentType = "application/json; charset=utf-8";
            context.Response.Write(JsonConvert.SerializeObject(data));
        }

        public bool IsReusable
        {
            get { return false; }
        }
    }
}