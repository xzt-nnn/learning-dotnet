// 文件路径：/Repositories/Impl/LogRepository.cs
using System;
using System.Collections.Generic;
using System.Data.Entity;
using System.Linq;
using ExamDemo.Models.DTO;
using ExamDemo.Models.Entity;

namespace ExamDemo.Repositories.Impl
{
    /// <summary>操作日志数据访问实现</summary>
    public class LogRepository : ILogRepository
    {
        private readonly PermissionDbContext _dbContext;

        public LogRepository(PermissionDbContext dbContext)
        {
            _dbContext = dbContext;
        }

        public void Add(OperationLog log)
        {
            _dbContext.OperationLogs.Add(log);
            _dbContext.SaveChanges();
        }

        public IList<OperationLog> Query(LogQuery query, out int totalCount)
        {
            IQueryable<OperationLog> source = _dbContext.OperationLogs.AsNoTracking();

            if (query.StartTime.HasValue)
            {
                source = source.Where(l => l.CreateTime >= query.StartTime.Value);
            }

            if (query.EndTime.HasValue)
            {
                // 结束日期按“含当天”处理，避免漏掉当天数据
                DateTime endExclusive = query.EndTime.Value.Date.AddDays(1);
                source = source.Where(l => l.CreateTime < endExclusive);
            }

            if (!string.IsNullOrWhiteSpace(query.UserName))
            {
                string userName = query.UserName.Trim();
                source = source.Where(l => l.UserName.Contains(userName));
            }

            if (query.OperationType.HasValue)
            {
                source = source.Where(l => l.OperationType == query.OperationType.Value);
            }

            if (!string.IsNullOrWhiteSpace(query.Result))
            {
                string result = query.Result.Trim();
                source = source.Where(l => l.Result == result);
            }

            if (!string.IsNullOrWhiteSpace(query.ClientIp))
            {
                string clientIp = query.ClientIp.Trim();
                source = source.Where(l => l.ClientIp.Contains(clientIp));
            }

            if (!string.IsNullOrWhiteSpace(query.Keyword))
            {
                string keyword = query.Keyword.Trim();
                source = source.Where(l => l.LogContent.Contains(keyword));
            }

            totalCount = source.Count();

            return source
                .OrderByDescending(l => l.CreateTime)
                .ThenByDescending(l => l.Id)
                .Skip((query.PageIndex - 1) * query.PageSize)
                .Take(query.PageSize)
                .ToList();
        }

        public OperationLog GetById(long id)
        {
            return _dbContext.OperationLogs.AsNoTracking().FirstOrDefault(l => l.Id == id);
        }
    }
}