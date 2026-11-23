// 文件路径：/Repositories/IModuleRepository.cs
using System.Collections.Generic;
using ExamDemo.Models.Entity;

namespace ExamDemo.Repositories
{
    /// <summary>模块数据访问</summary>
    public interface IModuleRepository
    {
        /// <summary>按角色 Id 集合取启用模块 Id（多角色取并集）</summary>
        List<long> GetEnabledModuleIdsByRoleIds(List<long> roleIds);

        /// <summary>取全部启用模块（超管与菜单使用）</summary>
        List<Module> GetEnabledModules();

        /// <summary>取全部模块（含禁用，用于组装菜单树时补全祖先节点）</summary>
        List<Module> GetAllModules();
    }
}
