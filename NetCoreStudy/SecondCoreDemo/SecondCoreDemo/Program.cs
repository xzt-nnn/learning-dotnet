//创建应用构建器，所有服务注册都在这里弄
var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
//向DI容器注册MVC控制器+视图服务（不写这句就不能用MVC）
builder.Services.AddControllersWithViews();

//构建WebApplication对象，中间件管道都在这里配置
var app = builder.Build();

// Configure the HTTP request pipeline.
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
}

//启用静态文件中间件，默认会去wwwroot目录下找静态文件
app.UseStaticFiles();

//启动路由中间件
app.UseRouting();

//启用授权中间件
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
