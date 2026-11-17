using HybridWidgetDemo.Models;
using System.Collections.Generic;
namespace HybridWidgetDemo.Services
{
    public class UserWidgetService : IUserWidgetService
    {
        // 这里是唯一的业务逻辑，WebForms和MVC都调用它
        public WidgetInfoModel GetWidgetData(int widgetId)
        {
            // 模拟数据库查询，你后面可以换成EF查询
            return new WidgetInfoModel
            {
                Title = $"控件编号：{widgetId}",
                Count = 5,
                Items = new List<string> { "项目A", "项目B", "项目C", "项目D", "项目E" }
            };
        }
    }
}
