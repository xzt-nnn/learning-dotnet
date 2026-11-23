// 文件路径：/Repositories/Impl/ModuleRepository.cs
using System.Collections.Generic;
using System.Linq;
using ExamDemo.Models.Entity;

namespace ExamDemo.Repositories.Impl
{
    /// <summary>模块数据访问实现</summary>
    public class ModuleRepository : IModuleRepository
    {
        private readonly PermissionDbContext _dbContext;

        public ModuleRepository(PermissionDbContext dbContext)
        {
            _dbContext = dbContext;
        }

        public List<long> GetEnabledModuleIdsByRoleIds(List<long> roleIds)
        {
            if (roleIds == null || roleIds.Count == 0)
            {
                return new List<long>();
            }

            // 禁用模块视为无权，因此这里直接过滤 IsEnabled
            return (from rm in _dbContext.RoleModules
                    join m in _dbContext.Modules on rm.ModuleId equals m.Id
                    where roleIds.Contains(rm.RoleId) && m.IsEnabled
                    select rm.ModuleId).Distinct().ToList();
        }

        public List<Module> GetEnabledModules()
        {
            return _dbContext.Modules.Where(m => m.IsEnabled).ToList();
        }

        public List<Module> GetAllModules()
        {
            return _dbContext.Modules.ToList();
        }
    }
}
