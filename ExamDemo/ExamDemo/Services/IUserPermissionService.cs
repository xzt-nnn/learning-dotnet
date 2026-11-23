// 文件路径：/Services/IUserPermissionService.cs
using System.Collections.Generic;
using ExamDemo.Models.DTO;

namespace ExamDemo.Services
{
    /// <summary>用户权限查询服务：权限判定与可访问模块</summary>
    public interface IUserPermissionService
    {
        /// <summary>是否超级管理员（RoleCode = SuperAdmin）</summary>
        bool IsSuperAdmin(long userId);

        /// <summary>用户有权限的模块 Id 集合（多角色并集，超管为全部启用模块）</summary>
        HashSet<long> GetUserModuleIds(long userId);

        /// <summary>判断用户是否有权访问指定地址（未登记、链接/模块禁用、无交集一律拒绝）</summary>
        bool HasUrlPermission(long userId, string url);

        /// <summary>取用户有权访问的模块树，供首页菜单使用</summary>
        List<ModuleVO> GetUserModuleTree(long userId);
    }
}
