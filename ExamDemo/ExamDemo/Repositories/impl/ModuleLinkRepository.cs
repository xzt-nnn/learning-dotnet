using ExamDemo.Models.Entity;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace ExamDemo.Repositories
{
    public class ModuleLinkRepository : IModuleLinkRepository
    {
        private readonly PermissionDbContext _dbContext;

        public ModuleLinkRepository(PermissionDbContext dbContext)
        {
            _dbContext = dbContext;
        }

        public bool Exists(long moduleId, long linkId)
        {
            return _dbContext.ModuleLinks.Any(ml => ml.ModuleId == moduleId && ml.LinkId == linkId);
        }

        public void AddRange(IEnumerable<ModuleLink> moduleLinks)
        {
            List<ModuleLink> items = moduleLinks == null
                ? new List<ModuleLink>()
                : moduleLinks.ToList();

            if (items.Count == 0)
            {
                return;
            }

            // 手写 SQL：拼成一条多行 INSERT，全程使用 @pN 参数占位符
            StringBuilder sql = new StringBuilder("INSERT INTO ModuleLink (ModuleId, LinkId, CreateTime) VALUES ");
            List<object> parameters = new List<object>();

            for (int i = 0; i < items.Count; i++)
            {
                if (i > 0)
                {
                    sql.Append(", ");
                }

                sql.Append("(@p" + (i * 3) + ", @p" + (i * 3 + 1) + ", @p" + (i * 3 + 2) + ")");
                parameters.Add(items[i].ModuleId);
                parameters.Add(items[i].LinkId);
                parameters.Add(items[i].CreateTime);
            }

            _dbContext.Database.ExecuteSqlCommand(sql.ToString(), parameters.ToArray());
        }

        public IList<Module> GetModulesByLink(long linkId)
        {
            // 手写 SQL：两表 join，@p0 为参数占位符（禁止字符串拼接）
            const string sql =
                "SELECT m.* FROM ModuleLink ml " +
                "INNER JOIN Modules m ON ml.ModuleId = m.Id " +
                "WHERE ml.LinkId = @p0 " +
                "ORDER BY m.ModuleName";

            return _dbContext.Database.SqlQuery<Module>(sql, linkId).ToList();
        }

        public bool Remove(long moduleId, long linkId)
        {
            // 手写 SQL：一条 DELETE 搞定，受影响行数 > 0 说明删掉了
            int affected = _dbContext.Database.ExecuteSqlCommand(
                "DELETE FROM ModuleLink WHERE ModuleId = @p0 AND LinkId = @p1",
                moduleId, linkId);

            return affected > 0;
        }
    }
}