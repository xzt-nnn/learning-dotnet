using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Filters;
using System.Diagnostics;

namespace SecondCoreDemo.Filters
{
    public class ActionTimeFilter : IActionFilter
    {

        private readonly ILogger<ActionTimeFilter> _logger;
        private Stopwatch _stopwatch;

        public ActionTimeFilter(ILogger<ActionTimeFilter> logger)
        {
            _logger = logger;
        }

        public void OnActionExecuting(ActionExecutingContext context)
        {
            // Action执行之前
            _stopwatch = Stopwatch.StartNew();
        }

        public void OnActionExecuted(ActionExecutedContext context)
        {
            // Action执行完毕之后
            _stopwatch.Stop();
            var ms = _stopwatch.ElapsedMilliseconds;
            //Console.WriteLine($"【{context.ActionDescriptor.DisplayName}】执行耗时：{ms} ms");
            _logger.LogInformation($"【{context.ActionDescriptor.DisplayName}】执行耗时：{ms} ms");
        }
    }
}
