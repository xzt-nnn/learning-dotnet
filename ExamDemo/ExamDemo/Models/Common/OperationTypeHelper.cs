// 文件路径：/Models/Common/OperationTypeHelper.cs
namespace ExamDemo.Models.Common
{
    /// <summary>操作类型显示名称转换</summary>
    public static class OperationTypeHelper
    {
        /// <summary>按枚举值获取中文显示名称</summary>
        public static string GetName(int operationType)
        {
            switch ((OperationTypeEnum)operationType)
            {
                case OperationTypeEnum.Register:
                    return "注册";
                case OperationTypeEnum.Login:
                    return "登录";
                case OperationTypeEnum.Logout:
                    return "退出";
                case OperationTypeEnum.VisitPage:
                    return "访问页面";
                case OperationTypeEnum.RoleAssign:
                    return "角色分配";
                case OperationTypeEnum.ModuleManage:
                    return "模块管理";
                case OperationTypeEnum.LinkManage:
                    return "链接管理";
                case OperationTypeEnum.RoleModuleAssign:
                    return "角色模块分配";
                case OperationTypeEnum.UserRoleAssign:
                    return "用户角色分配";
                case OperationTypeEnum.UserBan:
                    return "用户封禁";
                case OperationTypeEnum.ConfigManage:
                    return "基础配置";
                default:
                    return "未知类型";
            }
        }
    }
}
