// 文件路径：/Models/Common/OperationTypeEnum.cs
namespace ExamDemo.Models.Common
{
    /// <summary>操作日志类型，值写入 OperationLog.OperationType</summary>
    public enum OperationTypeEnum
    {
        Register = 1,          // 注册
        Login = 2,             // 登录
        Logout = 3,            // 退出
        VisitPage = 4,         // 访问页面
        RoleAssign = 5,        // 角色分配
        ModuleManage = 6,      // 模块管理
        LinkManage = 7,        // 链接管理
        RoleModuleAssign = 8,  // 角色模块分配
        UserRoleAssign = 9,    // 用户角色分配
        UserBan = 10,          // 用户封禁/解封
        ConfigManage = 11      // 基础配置
    }
}