// 文件路径：/Repositories/IUserRepository.cs
using ExamDemo.Models.Entity;
using System.Collections.Generic;

namespace ExamDemo.Repositories
{
    /// <summary>用户数据访问</summary>
    public interface IUserRepository
    {
        /// <summary>用户名是否已存在</summary>
        bool ExistsUserName(string userName);

        /// <summary>按用户名查询用户（含角色）</summary>
        User GetByUserName(string userName);

        /// <summary>新增用户并立即保存（含用户角色关系）</summary>
        void Add(User user);

        /// <summary>更新最近登录时间</summary>
        void UpdateLastLoginTime(long userId, System.DateTime lastLoginTime);

        /// <summary>用户是否拥有指定角色编码中的任意一个</summary>
        bool HasAnyRole(long userId, params string[] roleCodes);

        /// <summary>按主键查询用户，不存在返回 null</summary>
        User GetById(long id);

        /// <summary>分页查询用户，totalCount 返回总数</summary>
        IList<User> Query(int pageIndex, int pageSize, out int totalCount);
    }
}