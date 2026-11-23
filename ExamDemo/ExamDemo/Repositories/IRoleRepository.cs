// 文件路径：/Repositories/IRoleRepository.cs
using System.Collections.Generic;
using ExamDemo.Models.Entity;

namespace ExamDemo.Repositories
{
    /// <summary>角色数据访问</summary>
    public interface IRoleRepository
    {
        /// <summary>按角色编码查询角色</summary>
        Role GetByRoleCode(string roleCode);

        /// <summary>取用户绑定的角色 Id 集合</summary>
        List<long> GetRoleIdsByUserId(long userId);

        /// <summary>取用户绑定的角色编码集合</summary>
        List<string> GetRoleCodesByUserId(long userId);
    }
}