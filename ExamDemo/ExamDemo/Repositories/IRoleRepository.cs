// 文件路径：/Repositories/IRoleRepository.cs
using ExamDemo.Models.Entity;
using System.Collections.Generic;

namespace ExamDemo.Repositories
{
    /// <summary>角色数据访问</summary>
    public interface IRoleRepository
    {
        /// <summary>按角色编码查询角色</summary>
        Role GetByRoleCode(string roleCode);

        /// <summary>获取全部角色，按主键排序</summary>
        IList<Role> GetAll();

        /// <summary>按主键查询，不存在返回 null</summary>
        Role GetById(long id);
    }
}