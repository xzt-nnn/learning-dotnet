// 文件路径：/Repositories/IUserRepository.cs
using ExamDemo.Models.Entity;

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
    }
}