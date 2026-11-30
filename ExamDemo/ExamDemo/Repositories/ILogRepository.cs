// 文件路径：/Repositories/ILogRepository.cs
using System.Collections.Generic;
using ExamDemo.Models.DTO;
using ExamDemo.Models.Entity;

namespace ExamDemo.Repositories
{
    /// <summary>操作日志数据访问</summary>
    public interface ILogRepository
    {
        /// <summary>新增一条日志并立即保存</summary>
        void Add(OperationLog log);

        /// <summary>按条件分页查询，倒序返回当前页数据</summary>
        /// <param name="query">查询条件，页码从 1 开始</param>
        /// <param name="totalCount">符合条件总记录数</param>
        IList<OperationLog> Query(LogQuery query, out int totalCount);

        /// <summary>按主键查询单条日志</summary>
        OperationLog GetById(long id);
    }
}