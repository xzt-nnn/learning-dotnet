using ExamDemo.Models.Common;
using ExamDemo.Models.DTO;
using ExamDemo.Models.Entity;
using System.Collections.Generic;

namespace ExamDemo.Services
{
    public interface IRoleService
    {
        /// <summary>全部角色</summary>
        IList<Role> GetRoles();

        /// <summary>全部模块（分配弹窗的候选项）</summary>
        IList<Module> GetAllModules();

        /// <summary>角色 Id → 已分配模块 Id 集合</summary>
        IDictionary<long, IList<long>> GetRoleModuleMap();

        /// <summary>全量同步角色的模块权限</summary>
        Result AssignModules(AssignModulesRequest request, long operatorId, string operatorName,
            string clientIp, string requestUrl);
    }
}