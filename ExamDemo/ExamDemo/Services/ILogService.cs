// 文件路径：/Services/ILogService.cs
using ExamDemo.Models.Common;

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
    }
}