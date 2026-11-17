using HybridWidgetDemo.Models;
namespace HybridWidgetDemo.Services
{
    public interface IUserWidgetService
    {
        WidgetInfoModel GetWidgetData(int widgetId);
    }
}
