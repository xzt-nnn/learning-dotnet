// 文件路径：/Repositories/Impl/LinkRepository.cs
using System.Collections.Generic;
using System.Linq;
using ExamDemo.Models.Entity;

namespace ExamDemo.Repositories.Impl
{
    /// <summary>链接数据访问实现</summary>
    public class LinkRepository : ILinkRepository
    {
        private readonly PermissionDbContext _dbContext;

        public LinkRepository(PermissionDbContext dbContext)
        {
            _dbContext = dbContext;
        }

        public List<Link> GetEnabledLinksByUrl(string normalizedUrl)
        {
            // Url 全小写比较，避免大小写差异导致误判
            return _dbContext.Links
                .Where(l => l.IsEnabled && l.Url.ToLower() == normalizedUrl)
                .ToList();
        }

        public List<long> GetModuleIdsByLinkIds(List<long> linkIds)
        {
            if (linkIds == null || linkIds.Count == 0)
            {
                return new List<long>();
            }

            // 链接绑定的模块被禁用时同样视为无权
            return (from ml in _dbContext.ModuleLinks
                    join m in _dbContext.Modules on ml.ModuleId equals m.Id
                    where linkIds.Contains(ml.LinkId) && m.IsEnabled
                    select ml.ModuleId).Distinct().ToList();
        }
    }
}
