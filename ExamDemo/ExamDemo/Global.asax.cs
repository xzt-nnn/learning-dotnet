// 文件路径：/Global.asax.cs
using System.Web;
using System.Web.Mvc;
using System.Web.Routing;
using ExamDemo.App_Start;

namespace ExamDemo
{
    /// <summary>应用入口</summary>
    public class MvcApplication : HttpApplication
    {
        protected void Application_Start()
        {
            // 先构建 DI 容器，再注册路由
            AutofacConfig.Register();

            // Razor 优先渲染 .cshtml；WebForms 引擎用于渲染 .ascx 公共控件（两端共用）
            ViewEngines.Engines.Clear();
            ViewEngines.Engines.Add(new RazorViewEngine());
            ViewEngines.Engines.Add(new WebFormViewEngine());

            FilterConfig.RegisterGlobalFilters(GlobalFilters.Filters);

            RouteConfig.RegisterRoutes(RouteTable.Routes);
        }

        protected void Application_Error(object sender, System.EventArgs e)
        {
            var ex = Server.GetLastError();
            try
            {
                var dir = Server.MapPath("~/App_Data");
                if (!System.IO.Directory.Exists(dir))
                {
                    System.IO.Directory.CreateDirectory(dir);
                }

                System.IO.File.AppendAllText(System.IO.Path.Combine(dir, "app_error.log"),
                    System.DateTime.Now + " " + ex + System.Environment.NewLine);
            }
            catch
            {
                // 异常日志写入失败不影响主流程
            }
        }
    }
}
