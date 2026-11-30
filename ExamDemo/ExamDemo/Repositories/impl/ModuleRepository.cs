using ExamDemo.Models.Entity;
using System.Collections.Generic;
using System.Linq;

namespace ExamDemo.Repositories
{
    public class ModuleRepository : IModuleRepository
    {

        private readonly PermissionDbContext _dbContext;

        public ModuleRepository(PermissionDbContext dbContext)
        {
            _dbContext = dbContext;
        }

        public void Add(Module module)
        {
            _dbContext.Modules.Add(module);
            _dbContext.SaveChanges();
        }

        public bool ExistsName(string moduleName, long excludeId = 0)
        {
            return _dbContext.Modules.Any(m => m.ModuleName == moduleName && m.Id != excludeId);
        }

        public Module GetById(long id)
        {
            return _dbContext.Modules.Find(id);
        }

        public void Update(Module module)
        {
            _dbContext.Entry(module).State = System.Data.Entity.EntityState.Modified;
            _dbContext.SaveChanges();
        }

        public bool Delete(long id)
        {
            Module module = _dbContext.Modules.Find(id);
            if (module == null)
            {
                return false;
            }

            _dbContext.Modules.Remove(module);
            _dbContext.SaveChanges();
            return true;
        }

        public int CountRoleModules(long moduleId)
        {
            return _dbContext.RoleModules.Count(rm => rm.ModuleId == moduleId);
        }

        public int CountModuleLinks(long moduleId)
        {
            return _dbContext.ModuleLinks.Count(ml => ml.ModuleId == moduleId);
        }

        public IList<Module> Query(int pageIndex, int pageSize, out int totalCount)
        {
            totalCount = _dbContext.Modules.Count();
            return _dbContext.Modules
                .OrderByDescending(m => m.Id)
                .Skip((pageIndex - 1) * pageSize)
                .Take(pageSize)
                .ToList();
        }

        public IList<Module> GetAll()
        {
            return _dbContext.Modules.OrderBy(m => m.ModuleName).ToList();
        }
    }
}
