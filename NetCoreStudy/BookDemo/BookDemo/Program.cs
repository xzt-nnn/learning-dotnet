using BookDemo.Data;
using BookDemo.Filters;
using BookDemo.Models;
using BookDemo.Repository;
using BookDemo.Services;
using BookDemo.Services.Impl;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.RateLimiting;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
builder.Services.AddControllersWithViews(options =>
{
    options.Filters.Add<VisitLogFilter>();
});
//连接数据库
string? connectionString = builder.Configuration.GetConnectionString("SqlServerConn");
builder.Services.AddDbContext<AppDbContext>(options => options.UseSqlServer(connectionString));

builder.Services.AddMemoryCache();

builder.Services.AddScoped<IUserRepository, UserRepository>();
builder.Services.AddScoped<IBookRepository, BookRepository>();
builder.Services.AddScoped<IAccountService, AccountServiceImpl>();
builder.Services.AddScoped<IBookService, BookServiceImpl>();
builder.Services.AddScoped<IUserService, UserServiceImpl>();
builder.Services.AddScoped<IPasswordHasher<User>, PasswordHasher<User>>();


builder.Services.AddRateLimiter(options =>
{
    options.RejectionStatusCode = StatusCodes.Status429TooManyRequests;

    options.OnRejected = async (context, cancellationToken) =>
    {
        context.HttpContext.Response.ContentType = "text/html; charset=utf-8";

        string html = """
            <!DOCTYPE html>
            <html lang="zh-CN">
            <head>
                <meta charset="utf-8" />
                <title>访问过于频繁</title>
            </head>
            <body>
                <h2>访问太频繁了，请稍后再试</h2>
                <p>登录和注册每 30 秒只能尝试 1 次，请稍后重试。</p>
                <p><a href="/Account/Login">返回登录页</a></p>
            </body>
            </html>
            """;

        await context.HttpContext.Response.WriteAsync(html, cancellationToken);
    };

    //限流策略
    options.AddTokenBucketLimiter("login", limiterOptions =>
    {
        limiterOptions.TokenLimit = 5;//桶容量
        limiterOptions.TokensPerPeriod = 1;//每周期补一个
        limiterOptions.ReplenishmentPeriod = TimeSpan.FromSeconds(30);//每30秒补一次
        limiterOptions.AutoReplenishment = true; //true表示自动补充，false表示不自动补充需要我们自己手动写逻辑补充
        limiterOptions.QueueLimit = 0;//排队队列长度，如果没有令牌了，先进入队列等待令牌补充，0代表不排队，直接拒绝
    });
});

builder.Services.AddAuthentication(CookieAuthenticationDefaults.AuthenticationScheme)
    .AddCookie(options =>
    {
        options.LoginPath = "/Account/Login";
        options.ExpireTimeSpan = TimeSpan.FromHours(8);
        options.SlidingExpiration = true;
    });

var app = builder.Build();

// Configure the HTTP request pipeline.
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
}
app.UseStaticFiles();

app.UseRouting();

app.UseAuthentication();
app.UseAuthorization();

//启动限流策略
app.UseRateLimiter();

app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Book}/{action=Index}/{id?}");

app.Run();
