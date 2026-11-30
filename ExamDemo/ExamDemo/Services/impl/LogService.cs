// 文件路径：/Services/Impl/LogService.cs
using System;
using System.Collections.Generic;
using System.Diagnostics;
using ExamDemo.Models.Common;
using ExamDemo.Models.DTO;
using ExamDemo.Models.Entity;
using ExamDemo.Repositories;

namespace ExamDemo.Services.Impl
{
    /// <summary>操作日志服务实现</summary>
    public class LogService : ILogService
    {
        private const int DefaultPageSize = 20;
        private static readonly int[] AllowedPageSizes = new[] { 20, 50, 100 };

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

        public PagedResult<LogListItemVO> QueryLogs(LogQuery query)
        {
            if (query == null)
            {
                query = new LogQuery();
            }

            if (query.PageIndex < 1)
            {
                query.PageIndex = 1;
            }

            //合法的pageSize
            if (Array.IndexOf(AllowedPageSizes, query.PageSize) < 0)
            {
                query.PageSize = DefaultPageSize;
            }

            int totalCount;
            IList<OperationLog> logs = _logRepository.Query(query, out totalCount);

            // 页码越界时回退到最后一页，避免出现空白页
            int totalPages = (totalCount + query.PageSize - 1) / query.PageSize;
            if (logs.Count == 0 && totalCount > 0 && query.PageIndex > totalPages)
            {
                query.PageIndex = totalPages;
                logs = _logRepository.Query(query, out totalCount);
            }

            PagedResult<LogListItemVO> result = new PagedResult<LogListItemVO>
            {
                TotalCount = totalCount,
                PageIndex = query.PageIndex,
                PageSize = query.PageSize
            };

            foreach (OperationLog log in logs)
            {
                result.Items.Add(ToListItem(log));
            }

            return result;
        }

        public LogDetailVO GetLog(long id)
        {
            OperationLog log = _logRepository.GetById(id);
            if (log == null)
            {
                return null;
            }

            return new LogDetailVO
            {
                Id = log.Id,
                UserId = log.UserId,
                UserName = log.UserName,
                OperationType = log.OperationType,
                OperationTypeName = OperationTypeHelper.GetName(log.OperationType),
                RequestUrl = log.RequestUrl,
                ClientIp = log.ClientIp,
                LogContent = log.LogContent,
                Result = log.Result,
                CreateTime = log.CreateTime
            };
        }

        private static LogListItemVO ToListItem(OperationLog log)
        {
            return new LogListItemVO
            {
                Id = log.Id,
                UserName = log.UserName,
                OperationType = log.OperationType,
                OperationTypeName = OperationTypeHelper.GetName(log.OperationType),
                RequestUrl = log.RequestUrl,
                ClientIp = log.ClientIp,
                LogContent = log.LogContent,
                Result = log.Result,
                CreateTime = log.CreateTime
            };
        }
    }
}