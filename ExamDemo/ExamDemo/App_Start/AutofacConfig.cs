// 文件路径：/App_Start/AutofacConfig.cs
using System.Linq;
using System.Web.Mvc;
using Autofac;
using Autofac.Integration.Mvc;
using ExamDemo.Infrastructure;
using ExamDemo.Models.Entity;

namespace ExamDemo.App_Start
{
    /// <summary>Autofac 容器配置</summary>
    public static class AutofacConfig
    {
        /// <summary>构建容器并接管 MVC 依赖解析</summary>
        public static IContainer Register()
        {
            var builder = new ContainerBuilder();
            var assembly = typeof(AutofacConfig).Assembly;

            // 控制器：每请求一个实例
            builder.RegisterControllers(assembly);

            // Service / Repository：按命名约定批量扫描，接口与实现自动匹配
            builder.RegisterAssemblyTypes(assembly)
                .Where(t => t.Name.EndsWith("Service") && !t.IsAbstract && !t.IsInterface)
                .AsImplementedInterfaces()
                .InstancePerRequest();

            builder.RegisterAssemblyTypes(assembly)
                .Where(t => t.Name.EndsWith("Repository") && !t.IsAbstract && !t.IsInterface)
                .AsImplementedInterfaces()
                .InstancePerRequest();

            // EF 上下文：每请求一个，保证同一请求内事务与跟踪一致
            builder.RegisterType<PermissionDbContext>().AsSelf().InstancePerRequest();

            // Redis：全局单例，复用连接
            builder.RegisterType<RedisHelper>().As<IRedisHelper>().SingleInstance();

            var container = builder.Build();
            DependencyResolver.SetResolver(new AutofacDependencyResolver(container));
            return container;
        }
    }
}
