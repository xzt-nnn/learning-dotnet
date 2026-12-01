using System;
using System.IO;
using System.Text;
using System.Web;

namespace GlobalApplicationStudy.ContextResponses
{
    public class FileDemoHandler : IHttpHandler
    {
        public void ProcessRequest(HttpContext context)
        {
            string mode = context.Request.QueryString["mode"];

            if (mode == "image")
            {
                string physicalPath = context.Server.MapPath("~/Content/logo.png");
                if (!File.Exists(physicalPath))
                {
                    context.Response.TrySkipIisCustomErrors = true;
                    context.Response.StatusCode = 404;
                    context.Response.ContentType = "text/plain; charset=utf-8";
                    context.Response.Write("图片不存在：" + physicalPath);
                    return;
                }

                byte[] imageBytes = File.ReadAllBytes(physicalPath);
                context.Response.ContentType = "image/png";
                context.Response.BinaryWrite(imageBytes);//直接把图片字节写入响应
                return;
            }

            if (mode == "download")
            {
                byte[] textBytes = Encoding.UTF8.GetBytes("这是通过 BinaryWrite 下载的文本文件。");
                string fileName = "测试文件.txt";

                context.Response.ContentType = "application/octet-stream";
                context.Response.AddHeader("Content-Disposition",
                    "attachment; filename=\"download.txt\"; filename*=UTF-8''" + HttpUtility.UrlEncode(fileName));
                context.Response.BinaryWrite(textBytes);//直接把字节写入响应
                return;
            }

            context.Response.ContentType = "text/plain; charset=utf-8";
            context.Response.Write("用法：?mode=image 或 ?mode=download");
        }

        public bool IsReusable
        {
            get { return false; }
        }
    }
}