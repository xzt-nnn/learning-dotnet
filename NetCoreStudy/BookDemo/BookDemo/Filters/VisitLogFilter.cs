using BookDemo.Data;
using BookDemo.Models;
using Microsoft.AspNetCore.Mvc.Controllers;
using Microsoft.AspNetCore.Mvc.Filters;

namespace BookDemo.Filters
{
    public class VisitLogFilter:IAsyncActionFilter
    {
        private readonly AppDbContext _db;
        private readonly ILogger<VisitLogFilter> _logger;

        public VisitLogFilter(AppDbContext db, ILogger<VisitLogFilter> logger)
        {
            _db = db;
            _logger = logger;
        }

        public async Task OnActionExecutionAsync(ActionExecutingContext context, ActionExecutionDelegate next)
        {
            try
            {
                //先让Action正常执行，日志不影响业务
                await next();
            }
            finally
            {
                //即使Action跑异常，也照样登记
                await WriteLogAsync(context);
            }
        }

        private async Task WriteLogAsync(ActionExecutingContext context)
        {
            ControllerActionDescriptor? descriptor = context.ActionDescriptor as ControllerActionDescriptor;

            if (descriptor == null)
            {
                return;
            }

            //获取用户名，未登录时为null
            string? userName = context.HttpContext.User.Identity?.Name;

            //获取控制器和动作名
            string actionName = descriptor.ControllerName + "/" + descriptor.ActionName;

            OperationLog log = new OperationLog();
            log.UserName = userName;
            log.RequestPath = actionName;
            log.CreatedAt = DateTime.Now;

            try
            {
                _db.OperationLogs.Add(log);
                await _db.SaveChangesAsync();
            }
            catch(Exception ex)
            {
                _logger.LogError(ex, "写入访问日志失败，动作：{ActionName}", actionName);

                _db.Entry(log).State = Microsoft.EntityFrameworkCore.EntityState.Detached;
            }
        }

    }
}
