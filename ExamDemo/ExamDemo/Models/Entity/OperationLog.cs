// 文件路径：/Models/Entity/OperationLog.cs
using System;

namespace ExamDemo.Models.Entity
{
    /// <summary>操作日志实体，对应 OperationLog 表</summary>
    public class OperationLog
    {
        public long Id { get; set; }
        public long? UserId { get; set; }
        public string UserName { get; set; }
        public int OperationType { get; set; }
        public string RequestUrl { get; set; }
        public string ClientIp { get; set; }
        public string LogContent { get; set; }
        /// <summary>成功 / 失败</summary>
        public string Result { get; set; }
        public DateTime CreateTime { get; set; }
    }
}