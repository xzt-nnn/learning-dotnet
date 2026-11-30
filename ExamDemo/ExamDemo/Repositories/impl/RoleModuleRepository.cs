// 文件路径：/Repositories/impl/RoleModuleRepository.cs
using ExamDemo.Models.Entity;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace ExamDemo.Repositories
{
    public class RoleModuleRepository : IRoleModuleRepository
    {
        private readonly PermissionDbContext _dbContext;

        public RoleModuleRepository(PermissionDbContext dbContext)
        {
            _dbContext = dbContext;
        }

        public IList<long> GetModuleIdsByRole(long roleId)
        {
            string sql = "SELECT ModuleId FROM RoleModule WHERE RoleId = @p0";
            // 手写 SQL
            return _dbContext.Database
                .SqlQuery<long>(sql, roleId)
                .ToList();

            // 原 LINQ 写法（保留对比）
            //return _dbContext.RoleModules
            //    .Where(rm => rm.RoleId == roleId)
            //    .Select(rm => rm.ModuleId)
            //    .ToList();
        }

        public void Replace(long roleId, IList<long> moduleIds)
        {
            List<long> ids = moduleIds == null ? new List<long>() : moduleIds.ToList();
            DateTime now = DateTime.Now;

            // 手写 SQL：先删后插，两条语句包在一个事务里
            using (var tx = _dbContext.Database.BeginTransaction())
            {
                _dbContext.Database.ExecuteSqlCommand(
                    "DELETE FROM RoleModule WHERE RoleId = @p0", roleId);

                if (ids.Count > 0)
                {
                    StringBuilder sql = new StringBuilder("INSERT INTO RoleModule (RoleId, ModuleId, CreateTime) VALUES ");
                    List<object> parameters = new List<object>();

                    for (int i = 0; i < ids.Count; i++)
                    {
                        if (i > 0)
                        {
                            sql.Append(", ");
                        }

                        sql.Append("(@p" + (i * 3) + ", @p" + (i * 3 + 1) + ", @p" + (i * 3 + 2) + ")");
                        parameters.Add(roleId);
                        parameters.Add(ids[i]);
                        parameters.Add(now);
                    }

                    _dbContext.Database.ExecuteSqlCommand(sql.ToString(), parameters.ToArray());
                }

                tx.Commit();
            }

            // 原 LINQ 写法（保留对比）
            //List<RoleModule> old = _dbContext.RoleModules
            //    .Where(rm => rm.RoleId == roleId)
            //    .ToList();
            //_dbContext.RoleModules.RemoveRange(old);

            //foreach (long moduleId in ids)
            //{
            //    _dbContext.RoleModules.Add(new RoleModule
            //    {
            //        RoleId = roleId,
            //        ModuleId = moduleId,
            //        CreateTime = DateTime.Now
            //    });
            //}

            //// 同一次 SaveChanges，EF 会自动包一个事务
            //_dbContext.SaveChanges();
        }

        public IList<Role> GetRolesByModule(long moduleId)
        {
            // 手写 SQL：两表 join，@p0 为参数占位符
            const string sql =
                "SELECT r.* FROM RoleModule rm " +
                "INNER JOIN Roles r ON rm.RoleId = r.Id " +
                "WHERE rm.ModuleId = @p0 " +
                "ORDER BY r.Id";

            return _dbContext.Database.SqlQuery<Role>(sql, moduleId).ToList();

            // 原 LINQ 写法（保留对比）
            //return (from rm in _dbContext.RoleModules
            //        join r in _dbContext.Roles on rm.RoleId equals r.Id
            //        where rm.ModuleId == moduleId
            //        orderby r.Id
            //        select r).ToList();
        }

        public bool Remove(long roleId, long moduleId)
        {
            // 手写 SQL：一条 DELETE 搞定，受影响行数 > 0 说明删掉了
            int affected = _dbContext.Database.ExecuteSqlCommand(
                "DELETE FROM RoleModule WHERE RoleId = @p0 AND ModuleId = @p1",
                roleId, moduleId);

            return affected > 0;

            // 原 LINQ 写法（保留对比）
            //RoleModule roleModule = _dbContext.RoleModules
            //    .FirstOrDefault(rm => rm.RoleId == roleId && rm.ModuleId == moduleId);
            //if (roleModule == null)
            //{
            //    return false;
            //}

            //_dbContext.RoleModules.Remove(roleModule);
            //_dbContext.SaveChanges();
            //return true;
        }
    }
}
