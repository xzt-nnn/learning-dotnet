//创建应用构建器，所有服务注册都在这里弄
using Azure;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc.Authorization;
using Microsoft.EntityFrameworkCore;
using SecondCoreDemo.Data;
using SecondCoreDemo.Filters;
using SecondCoreDemo.Options;
using SecondCoreDemo.Services;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
//向DI容器注册MVC控制器+视图服务（不写这句就不能用MVC）
//builder.Services.AddControllersWithViews();

//整个应用程序启动后，第一次用到这个服务时创建，整个Web应用程序生命周期内都只创建一次，全程就这一个实例，所有请求公用一个对象（线程安全）
//builder.Services.AddSingleton<IStudentService, StudentService>();

//一次HTTP请求进来，第一次使用服务时创建
//请求处理完毕，相应返回浏览器之后，自动销毁
builder.Services.AddScoped<IStudentService, StudentService>();

//每次从容器获取这个服务时都会创建一个新的实例，使用完就销毁
//builder.Services.AddTransient<IStudentService, StudentService>();

//builder.Services.AddScoped<ITestService, TestService>();
//builder.Services.AddSingleton<ITestService, TestService>();
builder.Services.AddTransient<ITestService, TestService>();
builder.Services.AddScoped<IBookService, BookService>();
builder.Services.AddScoped<ActionTimeFilter>();

builder.Services.AddDbContext<AppDbContext>(options =>
{
    options.UseSqlServer(builder.Configuration.GetConnectionString("SqlServerConn"));
});

//1. Session依赖的缓存
builder.Services.AddDistributedMemoryCache(); // 启用内存缓存
//2. 注册Session+Cookie参数
builder.Services.AddAuthentication(CookieAuthenticationDefaults.AuthenticationScheme)
    .AddCookie(options =>
    {
        //options.LoginPath = "/Account/Login":这一步凭借了returnUrl参数
        //string loginPath = "/Account/Login";
        //string currentUrl = "/Book/Index";
        //Response.Redirect(loginPath + "?ReturnUrl=" + Uri.EscapeDataString(currentUrl));
        options.LoginPath = "/Account/Login";
        options.AccessDeniedPath = "/Account/Denied";
        options.ExpireTimeSpan = TimeSpan.FromMinutes(30);
        options.SlidingExpiration = true;
        options.Cookie.HttpOnly = true;
        options.Cookie.SameSite = SameSiteMode.Lax;

        // 关键：API 请求返回 401，而不是跳到登录页
        options.Events.OnRedirectToLogin = ctx =>
        {
            if (ctx.Request.Path.StartsWithSegments("/api"))
            {
                ctx.Response.StatusCode = StatusCodes.Status401Unauthorized;
                return Task.CompletedTask;
            }
            ctx.Response.Redirect(ctx.RedirectUri);
            return Task.CompletedTask;
        };
        options.Events.OnRedirectToAccessDenied = ctx =>
        {
            if (ctx.Request.Path.StartsWithSegments("/api"))
            {
                ctx.Response.StatusCode = StatusCodes.Status403Forbidden;
                return Task.CompletedTask;
            }
            ctx.Response.Redirect(ctx.RedirectUri);
            return Task.CompletedTask;
        };
    });

builder.Services.AddAuthorization();
//3.登录校验过滤器注册
//builder.Services.AddScoped<LoginCheckFilter>();
//builder.Services.AddControllersWithViews(options =>
//{
//    //全局注册登录校验过滤器
//    options.Filters.AddService<LoginCheckFilter>();
//});

builder.Services.AddControllersWithViews(options =>
{
    var policy = new AuthorizationPolicyBuilder().RequireAuthenticatedUser().Build();
    options.Filters.Add(new AuthorizeFilter(policy));
});

builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();


//添加缓存
builder.Services.AddMemoryCache();


//获取配置文件的字段
builder.Services.Configure<BookListOptions>(
    builder.Configuration.GetSection("BookList"));


//构建WebApplication对象，中间件管道都在这里配置
var app = builder.Build();

//Console.WriteLine($"ContentRoot: {app.Environment.ContentRootPath}");
//Console.WriteLine($"ViewExists: {File.Exists(Path.Combine(app.Environment.ContentRootPath, "Views", "Book", "Index.cshtml"))}");

// Configure the HTTP request pipeline.
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
}
else
{
    app.UseSwagger();
    app.UseSwaggerUI();
}


//启用静态文件中间件，默认会去wwwroot目录下找静态文件
app.UseStaticFiles();

//启动路由中间件
app.UseRouting();



//app.UseSession(); //启用Session中间件

//启用授权中间件
app.UseAuthentication();   // ← 新增，必须在 UseAuthorization 之前
app.UseAuthorization();

//默认路由规则
app.MapControllerRoute(
    name: "default2",
    pattern: "{controller=Exercise}/{action=Index}/{id?}");

app.MapControllerRoute(
    name: "default1",
    pattern: "{controller=Home}/{action=Index}/{id?}");

//启动Web服务，监听请求
app.Run();
