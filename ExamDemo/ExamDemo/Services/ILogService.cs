// 文件路径：/Services/ILogService.cs
using ExamDemo.Models.Common;
using ExamDemo.Models.DTO;

namespace ExamDemo.Services
{
    /// <summary>操作日志服务</summary>
    public interface ILogService
    {
        /// <summary>
        /// 同步写入操作日志，内部吞掉写入异常，不影响主流程
        /// </summary>
        void Write(long? userId, string userName, OperationTypeEnum operationType,
            string requestUrl, string clientIp, string content, bool success);

        /// <summary>按条件分页查询日志</summary>
        PagedResult<LogListItemVO> QueryLogs(LogQuery query);

        /// <summary>按主键查询日志详情，不存在返回 null</summary>
        LogDetailVO GetLog(long id);
    }
}