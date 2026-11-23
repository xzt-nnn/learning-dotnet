// 文件路径：/Services/Impl/LogService.cs
using System;
using System.Diagnostics;
using ExamDemo.Models.Common;
using ExamDemo.Models.Entity;
using ExamDemo.Repositories;

namespace ExamDemo.Services.Impl
{
    /// <summary>操作日志服务实现</summary>
    public class LogService : ILogService
    {
        private readonly ILogRepository _logRepository;

        public LogService(ILogRepository logRepository)
        {
            _logRepository = logRepository;
        }

        public void Write(long? userId, string userName, OperationTypeEnum operationType,
            string requestUrl, string clientIp, string content, bool success)
        {
            try
            {
                _logRepository.Add(new OperationLog
                {
                    UserId = userId,
                    UserName = userName,
                    OperationType = (int)operationType,
                    RequestUrl = requestUrl,
                    ClientIp = string.IsNullOrWhiteSpace(clientIp) ? "unknown" : clientIp,
                    LogContent = content,
                    Result = success ? "成功" : "失败",
                    CreateTime = DateTime.Now
                });
            }
            catch (Exception ex)
            {
                // 日志写入失败不影响主流程，仅输出到跟踪日志
                Trace.WriteLine("[LogService] 写入操作日志失败：" + ex);
            }
        }
    }
}