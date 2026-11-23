// 文件路径：/Repositories/Impl/LogRepository.cs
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
    }
}