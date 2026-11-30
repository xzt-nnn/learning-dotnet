// 文件路径：/Repositories/Impl/RoleRepository.cs
using ExamDemo.Models.Entity;
using System.Collections.Generic;
using System.Linq;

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

        public IList<Role> GetAll()
        {
            return _dbContext.Roles.OrderBy(r => r.Id).ToList();
        }

        public Role GetById(long id)
        {
            return _dbContext.Roles.FirstOrDefault(r => r.Id == id);
        }
    }
}