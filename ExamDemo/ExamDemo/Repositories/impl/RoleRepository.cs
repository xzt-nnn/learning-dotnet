// 文件路径：/Repositories/Impl/RoleRepository.cs
using System.Collections.Generic;
using System.Linq;
using ExamDemo.Models.Entity;

namespace ExamDemo.Repositories.Impl
{
    /// <summary>角色数据访问实现</summary>
    public class RoleRepository : IRoleRepository
    {
        private readonly PermissionDbContext _dbContext;

        public RoleRepository(PermissionDbContext dbContext)
        {
            _dbContext = dbContext;
        }

        public Role GetByRoleCode(string roleCode)
        {
            return _dbContext.Roles.FirstOrDefault(r => r.RoleCode == roleCode);
        }

        public List<long> GetRoleIdsByUserId(long userId)
        {
            return _dbContext.UserRoles
                .Where(ur => ur.UserId == userId)
                .Select(ur => ur.RoleId)
                .Distinct()
                .ToList();
        }

        public List<string> GetRoleCodesByUserId(long userId)
        {
            return (from ur in _dbContext.UserRoles
                    join r in _dbContext.Roles on ur.RoleId equals r.Id
                    where ur.UserId == userId
                    select r.RoleCode).Distinct().ToList();
        }
    }
}