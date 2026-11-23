// 文件路径：/Repositories/ILogRepository.cs
using ExamDemo.Models.Entity;

namespace ExamDemo.Repositories
{
    /// <summary>操作日志数据访问</summary>
    public interface ILogRepository
    {
        /// <summary>新增一条日志并立即保存</summary>
        void Add(OperationLog log);
    }
}