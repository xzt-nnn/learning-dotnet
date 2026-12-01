using System;
using System.Web;
using Newtonsoft.Json;

namespace GlobalApplicationStudy
{
    public class RequestInfoHandler : IHttpHandler
    {
        public void ProcessRequest(HttpContext context)
        {
            HttpRequest request = context.Request;

            object result = new
            {
                httpMethod = request.HttpMethod,
                url = request.Url == null ? "" : request.Url.ToString(),
                rawUrl = request.RawUrl,
                path = request.Path,
                appRelativePath = request.AppRelativeCurrentExecutionFilePath,
                queryName = request.QueryString["name"],
                formUserName = request.Form["userName"],
                paramsName = request.Params["name"],
                userAgent = request.UserAgent,
                clientIp = request.UserHostAddress,
                contentType = request.ContentType,
                isSecure = request.IsSecureConnection,
                isLocal = request.IsLocal,
                referrer = request.UrlReferrer == null ? "" : request.UrlReferrer.ToString()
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