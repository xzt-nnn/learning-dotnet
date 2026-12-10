using BookDemo.Data;
using BookDemo.Filters;
using BookDemo.Models;
using BookDemo.Repository;
using BookDemo.Services;
using BookDemo.Services.Impl;
using BookDemo.Utils;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.RateLimiting;
using Microsoft.EntityFrameworkCore;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.IdentityModel.Tokens;
using Microsoft.OpenApi.Models;
using Swashbuckle.AspNetCore.SwaggerGen;
using System.Text;
using BookDemo.Middleware;
using BookDemo.Options;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
builder.Services.AddControllersWithViews(options =>
{
    options.Filters.Add<VisitLogFilter>();
});

builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen(ConfigureSwaggerGen);
//统一错误响应格式
builder.Services.AddProblemDetails();
//强类型配置 + 启动校验
//把appsettins.json里Jwt那一节配置绑定到JwtOptions类上、用数据注解校验、启动时检查
builder.Services.AddOptions<JwtOptions>()
    .Bind(builder.Configuration.GetSection("Jwt"))
    .ValidateDataAnnotations()
    .ValidateOnStart();
//健康检查服务
builder.Services.AddHealthChecks();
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
//注册Jwt
builder.Services.AddScoped<JwtTokenService>();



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

        //API请求不要跳登录页，返回401
        options.Events.OnRedirectToLogin = context =>
        {
            if (context.Request.Path.StartsWithSegments("/api"))
            {
                context.Response.StatusCode = StatusCodes.Status401Unauthorized;
                return Task.CompletedTask;
            }
            context.Response.Redirect(context.RedirectUri);
            return Task.CompletedTask;
        };

        // 已登录但没权限：API 返回 403，MVC 页面照常跳转
        options.Events.OnRedirectToAccessDenied = context =>
        {
            if (context.Request.Path.StartsWithSegments("/api"))
            {
                context.Response.StatusCode = StatusCodes.Status403Forbidden;
                return Task.CompletedTask;
            }

            context.Response.Redirect(context.RedirectUri);
            return Task.CompletedTask;
        };
    }).AddJwtBearer(JwtBearerDefaults.AuthenticationScheme, ConfigureJwtBearer);

var app = builder.Build();

app.UseMiddleware<RequestLogginMiddleware>();

// 把没有响应体的 4xx/5xx 状态转成 ProblemDetails JSON
app.UseStatusCodePages();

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
app.UseStaticFiles();

app.UseRouting();

//这里解密Cookie，重新还原成Claim对象，放到HttpContext.User中
app.UseAuthentication();
app.UseAuthorization();

//启动限流策略
app.UseRateLimiter();

app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Book}/{action=Index}/{id?}");
app.MapControllers();

app.MapHealthChecks("/health");

//验证token信息是否准确
void ConfigureJwtBearer(JwtBearerOptions options)
{
    //string secretKey = builder.Configuration["Jwt:SecretKey"]!;
    //string issuer = builder.Configuration["Jwt:Issuer"]!;
    //string audience = builder.Configuration["Jwt:Audience"]!;

    JwtOptions jwt = builder.Configuration.GetSection("Jwt").Get<JwtOptions>()!;
    string secretKey = jwt.SecretKey;
    string issuer = jwt.Issuer;
    string audience = jwt.Audience;


    options.TokenValidationParameters = new TokenValidationParameters
    {
        //true：表示这一项要检查
        ValidateIssuer = true,
        ValidateAudience = true,
        ValidateLifetime = true,
        ValidateIssuerSigningKey = true,
        ValidIssuer = issuer,
        ValidAudience = audience,
        IssuerSigningKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(secretKey))
    };
}


//给swagger用的，让你能在页面上输入 token
void ConfigureSwaggerGen(SwaggerGenOptions options)
{
    OpenApiSecurityScheme scheme = new OpenApiSecurityScheme
    {
        Description = "输入你的合法令牌",
        Name = "Authorization",
        In = ParameterLocation.Header,
        Type = SecuritySchemeType.Http,
        Scheme = "Bearer",
        BearerFormat = "JWT"
    };
    //
    options.AddSecurityDefinition("Bearer", scheme);

    OpenApiSecurityScheme reference = new OpenApiSecurityScheme();
    reference.Reference = new OpenApiReference
    {
        Type = ReferenceType.SecurityScheme,
        Id = "Bearer"
    };
    OpenApiSecurityRequirement requirement = new OpenApiSecurityRequirement();
    requirement.Add(reference, new List<string>());
    options.AddSecurityRequirement(requirement);
}


app.Run();
