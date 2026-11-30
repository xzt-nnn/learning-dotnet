using ExamDemo.Models.Entity;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace ExamDemo.Repositories
{
    public class LinkRepository:ILinkRepository
    {
        public readonly PermissionDbContext _dbContext;

        public LinkRepository(PermissionDbContext dbContext)
        {
            _dbContext = dbContext;
        }

        public void Add(Link link)
        {
            _dbContext.Links.Add(link);
            _dbContext.SaveChanges();
        }

        public bool ExistsCode(string linkCode, long excludeId = 0)
        {
            return _dbContext.Links.Any(l => l.LinkCode == linkCode 
            && l.Id != excludeId);
        }

        public IList<Link> Query(int pageIndex, int pageSize, out int totalCount)
        {
            totalCount = _dbContext.Links.Count();
            return _dbContext.Links
                .OrderByDescending(l => l.Id)
                .Skip((pageIndex - 1) * pageSize)
                .Take(pageSize)
                .ToList();
        }

        public Link GetById(long id)
        {
            return _dbContext.Links.FirstOrDefault(l => l.Id == id);
        }

        public bool Delete(long id)
        {
            Link link = _dbContext.Links.FirstOrDefault(l => l.Id == id);
            if (link == null)
            {
                return false;
            }

            _dbContext.Links.Remove(link);
            _dbContext.SaveChanges();
            return true;
        }

        public int CountModuleLinks(long linkId)
        {
            return _dbContext.ModuleLinks.Count(ml => ml.LinkId == linkId);
        }

        public IList<long> GetExistingIds(IList<long> linkIds)
        {
            return _dbContext.Links
                .Where(l => linkIds.Contains(l.Id))
                .Select(l => l.Id)
                .ToList();
        }

        public void Update(Link link)
        {
            _dbContext.SaveChanges();
        }

    }
}