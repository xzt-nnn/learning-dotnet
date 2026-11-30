using System;
using System.Diagnostics;
using System.IO;
using System.Security.Principal;
using System.Threading;
using System.Web;
using System.Web.Hosting;
using System.Web.Optimization;
using System.Web.Routing;

namespace GlobalApplicationStudy
{
    public class Global : System.Web.HttpApplication
    {
        // 静态字段：Application_End 执行时 HttpContext 可能已不可用，用静态字段更稳
        private static DateTime _appStartTime;

        // ==================== 应用启动 ====================

        protected void Application_Start(object sender, EventArgs e)
        {
            _appStartTime = DateTime.Now;
            Debug.WriteLine("===== Application_Start =====");
            Debug.WriteLine($"启动时间：{_appStartTime:yyyy-MM-dd HH:mm:ss}");
            WriteLog("Application_Start：应用启动");

            // 1. 注册脚本捆绑（包含 ScriptManager 的 jquery 映射）
            BundleConfig.RegisterBundles(BundleTable.Bundles);

            // 2. 注册路由（当前未启用 FriendlyUrls）
            RouteConfig.RegisterRoutes(RouteTable.Routes);

            // 3. 初始化全局共享数据
            Application["StartTime"] = _appStartTime;
            Application["VisitCount"] = 0;
        }

        // ==================== 请求管线（按执行顺序从上往下） ====================

        // 每个请求最先触发。适合做统一入口处理，比如日志、跳转、编码、URL 规则。此时 Session 还不可用
        protected void Application_BeginRequest(object sender, EventArgs e)
        {
            Debug.WriteLine($"BeginRequest: {Request.Url}");
            WriteLog($"BeginRequest：{Request.HttpMethod} {Request.Url}");

            // 记录开始时间，供 EndRequest 计算耗时
            Context.Items["RequestStart"] = DateTime.Now;
        }

        // 认证阶段。认证模块（如 Forms 认证）会在这里从票据/Cookie/Windows 身份里解析用户
        protected void Application_AuthenticateRequest(object sender, EventArgs e)
        {
            string userName = "null";
            if (Context.User != null && Context.User.Identity != null)
            {
                userName = Context.User.Identity.Name;
            }

            Debug.WriteLine($"AuthenticateRequest：{Request.RawUrl}，IsAuthenticated={Request.IsAuthenticated}，User={userName}");
            WriteLog($"AuthenticateRequest：{Request.RawUrl}，IsAuthenticated={Request.IsAuthenticated}，User={userName}");
        }

        // 认证完成之后。这里读取身份最稳妥，常见做法是把身份包装成带角色的 `GenericPrincipal`
        protected void Application_PostAuthenticateRequest(object sender, EventArgs e)
        {
            // 学习演示用：访问 ?demoUser=tom 模拟一个已登录用户，验证完请删掉
            string demoUser = Request.QueryString["demoUser"];
            if (!string.IsNullOrEmpty(demoUser))
            {
                GenericIdentity demoIdentity = new GenericIdentity(demoUser);
                GenericPrincipal demoPrincipal = new GenericPrincipal(demoIdentity, new string[] { "User", "Admin" });
                Context.User = demoPrincipal;
                Thread.CurrentPrincipal = demoPrincipal;
                Debug.WriteLine($"PostAuthenticateRequest：模拟用户={demoUser}，角色=User,Admin");
                WriteLog($"PostAuthenticateRequest：模拟用户={demoUser}，角色=User,Admin");
                return;
            }

            if (!Request.IsAuthenticated)
            {
                return;
            }

            // 真实项目常见写法：角色来自数据库或票据 UserData，这里先用固定角色演示
            string[] roles = new string[] { "User" };
            GenericPrincipal principal = new GenericPrincipal(Context.User.Identity, roles);
            Context.User = principal;
            Thread.CurrentPrincipal = principal;

            Debug.WriteLine($"PostAuthenticateRequest：用户={principal.Identity.Name}，角色={string.Join(",", roles)}");
            WriteLog($"PostAuthenticateRequest：用户={principal.Identity.Name}，角色={string.Join(",", roles)}");
        }

        // 授权阶段
        protected void Application_AuthorizeRequest(object sender, EventArgs e)
        {
            string userName = "匿名";
            if (Context.User != null && Context.User.Identity != null && Context.User.Identity.IsAuthenticated)
            {
                userName = Context.User.Identity.Name;
            }

            Debug.WriteLine($"AuthorizeRequest：{Request.RawUrl}，用户={userName}");
            WriteLog($"AuthorizeRequest：{Request.RawUrl}，用户={userName}");

            // 学习演示：未认证访问 /admin 时返回 403（项目里没有这个页面，正好用来观察）
            if (Request.RawUrl.IndexOf("/admin", StringComparison.OrdinalIgnoreCase) >= 0
                && !Request.IsAuthenticated)
            {
                Debug.WriteLine("AuthorizeRequest：未认证访问 /admin，返回 403");
                WriteLog("AuthorizeRequest：未认证访问 /admin，返回 403");
                Response.StatusCode = 403;
                Response.StatusDescription = "Forbidden";
                Response.SuppressContent = true;
                CompleteRequest();
            }
        }

        // 授权已通过，处理程序还没执行，适合观察结果
        protected void Application_PostAuthorizeRequest(object sender, EventArgs e)
        {
            Debug.WriteLine($"PostAuthorizeRequest：{Request.RawUrl}，已通过授权检查");
            WriteLog($"PostAuthorizeRequest：{Request.RawUrl}，已通过授权检查");
        }

        // 在授权之后、处理程序之前。输出缓存模块在这里查找有没有可用的缓存响应；命中就直接返回，跳过页面执行
        protected void Application_ResolveRequestCache(object sender, EventArgs e)
        {
            Debug.WriteLine($"ResolveRequestCache：{Request.RawUrl}，开始查找输出缓存");
            WriteLog($"ResolveRequestCache：{Request.RawUrl}，开始查找输出缓存");
        }

        // ASP.NET 根据扩展名/路由选择处理程序（`.aspx` 走 Page，`.css`/`.js` 走静态文件处理程序）
        protected void Application_MapRequestHandler(object sender, EventArgs e)
        {
            Debug.WriteLine($"MapRequestHandler：{Request.RawUrl}，开始选择处理程序");
            WriteLog($"MapRequestHandler：{Request.RawUrl}，开始选择处理程序");
        }

        protected void Application_PostMapRequestHandler(object sender, EventArgs e)
        {
            string handlerType = Context.Handler == null ? "null" : Context.Handler.GetType().FullName;
            Debug.WriteLine($"PostMapRequestHandler：{Request.RawUrl}，处理程序={handlerType}");
            WriteLog($"PostMapRequestHandler：{Request.RawUrl}，处理程序={handlerType}");
        }

        // ASP.NET 加载本次请求的状态（Session 等），在这里开始可以正常读写 `Session`
        protected void Application_AcquireRequestState(object sender, EventArgs e)
        {
            Debug.WriteLine("===== AcquireRequestState =====");

            if (Context.Session != null)
            {
                Debug.WriteLine($"SessionID={Session.SessionID}，IsNewSession={Session.IsNewSession}");

                int count = Session["VisitCount"] == null ? 0 : (int)Session["VisitCount"];
                count++;
                Session["VisitCount"] = count;

                Debug.WriteLine($"当前会话访问次数={count}");
            }
            else
            {
                Debug.WriteLine("当前请求没有可用 Session");
            }
        }

        // 新会话第一次请求时触发（在 AcquireRequestState 阶段附近），此时 Session 可用，适合初始化会话数据
        protected void Session_Start(object sender, EventArgs e)
        {
            Session["LoginTime"] = DateTime.Now;

            Application.Lock();
            int onlineCount = Application["OnlineCount"] == null ? 0 : (int)Application["OnlineCount"];
            Application["OnlineCount"] = onlineCount + 1;
            Application.UnLock();

            Debug.WriteLine($"Session_Start：SessionID={Session.SessionID}，在线={Application["OnlineCount"]}");
            WriteLog($"Session_Start：SessionID={Session.SessionID}，在线={Application["OnlineCount"]}");
        }

        // 此处会进入 PreRequestHandlerExecute → 页面生命周期 → PostRequestHandlerExecute

        protected void Application_ReleaseRequestState(object sender, EventArgs e)
        {
            Debug.WriteLine("===== ReleaseRequestState =====");
            Debug.WriteLine($"释放请求状态：{Request.RawUrl}");
        }

        // 页面执行完、响应生成之后，输出缓存模块在这里把结果写入缓存
        protected void Application_UpdateRequestCache(object sender, EventArgs e)
        {
            Debug.WriteLine($"UpdateRequestCache：{Request.RawUrl}，响应已写入输出缓存");
            WriteLog($"UpdateRequestCache：{Request.RawUrl}，响应已写入输出缓存");
        }

        // IIS 写请求日志之前
        protected void Application_LogRequest(object sender, EventArgs e)
        {
            Debug.WriteLine($"LogRequest：{Request.RawUrl}，StatusCode={Response.StatusCode}");
            WriteLog($"LogRequest：{Request.RawUrl}，StatusCode={Response.StatusCode}");
        }

        // IIS 写请求日志之后
        protected void Application_PostLogRequest(object sender, EventArgs e)
        {
            Debug.WriteLine($"PostLogRequest：{Request.RawUrl}");
            WriteLog($"PostLogRequest：{Request.RawUrl}");
        }

        // 每个请求最后触发。适合做收尾，比如统计耗时、释放资源。此时 Session 已释放，响应头也可能已发送，不能再改输出内容
        protected void Application_EndRequest(object sender, EventArgs e)
        {
            object value = Context.Items["RequestStart"];
            DateTime startTime = value is DateTime ? (DateTime)value : DateTime.Now;
            double elapsedMs = (DateTime.Now - startTime).TotalMilliseconds;

            Debug.WriteLine($"EndRequest: {Request.RawUrl} {Response.StatusCode} {elapsedMs:F0}ms");
            WriteLog($"EndRequest：{Request.HttpMethod} {Request.RawUrl} → {Response.StatusCode}，耗时 {elapsedMs:F0} ms");
        }

        // 响应头最后修改机会：加自定义头
        protected void Application_PreSendRequestHeaders(object sender, EventArgs e)
        {
            Response.AddHeader("X-App-Name", "GlobalApplicationStudy");

            object value = Context.Items["RequestStart"];
            DateTime startTime = value is DateTime ? (DateTime)value : DateTime.Now;
            double elapsedMs = (DateTime.Now - startTime).TotalMilliseconds;
            Response.AddHeader("X-Elapsed-Ms", elapsedMs.ToString("F0"));

            Debug.WriteLine($"PreSendRequestHeaders：{Request.RawUrl}，StatusCode={Response.StatusCode}");
            WriteLog($"PreSendRequestHeaders：{Request.RawUrl}，StatusCode={Response.StatusCode}");
        }

        // 正文即将发送，之后就不能再改响应头
        protected void Application_PreSendRequestContent(object sender, EventArgs e)
        {
            Debug.WriteLine($"PreSendRequestContent：{Request.RawUrl}，ContentType={Response.ContentType}");
            WriteLog($"PreSendRequestContent：{Request.RawUrl}，ContentType={Response.ContentType}");
        }

        // ==================== 异常与生命周期收尾 ====================

        // 请求过程中出现未处理异常时触发，不固定发生在某个顺序位置
        protected void Application_Error(object sender, EventArgs e)
        {
            Exception ex = Server.GetLastError();
            Exception baseEx = ex == null ? null : ex.GetBaseException();
            string message = baseEx == null ? "未知异常" : baseEx.Message;

            Debug.WriteLine($"Application_Error：{Request.RawUrl}，{message}");
            WriteLog($"Application_Error：{Request.RawUrl}，{message}{Environment.NewLine}{baseEx?.StackTrace}");

            // 这里不调用 Server.ClearError()，让 ASP.NET 继续显示默认错误页
        }

        // 会话结束（超时或 Session.Abandon()）时触发，不固定发生在某个请求里
        protected void Session_End(object sender, EventArgs e)
        {
            Application.Lock();
            int onlineCount = Application["OnlineCount"] == null ? 0 : (int)Application["OnlineCount"];
            if (onlineCount > 0)
            {
                onlineCount--;
            }
            Application["OnlineCount"] = onlineCount;
            Application.UnLock();

            Debug.WriteLine($"Session_End：在线={onlineCount}");
            WriteLog($"Session_End：在线={onlineCount}");
        }

        // 应用关闭时触发
        protected void Application_End(object sender, EventArgs e)
        {
            Debug.WriteLine("===== Application_End =====");
            Debug.WriteLine($"关闭原因：{HostingEnvironment.ShutdownReason}");
            Debug.WriteLine($"运行时长：{DateTime.Now - _appStartTime}");
            WriteLog($"Application_End：应用关闭，原因={HostingEnvironment.ShutdownReason}，运行时长={DateTime.Now - _appStartTime}");

            // 这里适合释放全局资源：定时器、后台线程、连接池等
        }

        // ==================== 日志辅助 ====================

        private static void WriteLog(string message)
        {
            string dir = HttpRuntime.AppDomainAppPath + "App_Data";
            Directory.CreateDirectory(dir);
            File.AppendAllText(Path.Combine(dir, "app.log"),
                $"{DateTime.Now:yyyy-MM-dd HH:mm:ss} {message}{Environment.NewLine}");
        }
    }
}
