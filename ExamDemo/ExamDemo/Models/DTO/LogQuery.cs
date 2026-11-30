// 文件路径：/Models/DTO/LogQuery.cs
using System;

namespace ExamDemo.Models.DTO
{
    /// <summary>操作日志查询条件</summary>
    public class LogQuery
    {
        /// <summary>页码，从 1 开始</summary>
        public int PageIndex { get; set; }

        /// <summary>每页条数</summary>
        public int PageSize { get; set; }

        /// <summary>开始日期（含）</summary>
        public DateTime? StartTime { get; set; }

        /// <summary>结束日期（含当天）</summary>
        public DateTime? EndTime { get; set; }

        /// <summary>操作人用户名，模糊匹配</summary>
        public string UserName { get; set; }

        /// <summary>操作类型，空表示全部</summary>
        public int? OperationType { get; set; }

        /// <summary>操作结果：成功 / 失败，空表示全部</summary>
        public string Result { get; set; }

        /// <summary>客户端 IP，模糊匹配</summary>
        public string ClientIp { get; set; }

        /// <summary>日志内容关键字，模糊匹配</summary>
        public string Keyword { get; set; }
    }
}
