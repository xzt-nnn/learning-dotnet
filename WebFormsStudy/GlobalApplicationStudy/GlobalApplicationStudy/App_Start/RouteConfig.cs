using System.Web.Routing;

namespace GlobalApplicationStudy
{
    public static class RouteConfig
    {
        public static void RegisterRoutes(RouteCollection routes)
        {
            // FriendlyUrls 已关闭：访问 / 会直接由 Default.aspx 处理，不再经过 TransferRequestHandler
        }
    }
}
