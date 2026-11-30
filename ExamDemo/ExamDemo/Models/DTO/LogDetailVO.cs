// 文件路径：/Models/DTO/LogDetailVO.cs
using System;

namespace ExamDemo.Models.DTO
{
    /// <summary>日志详情数据</summary>
    public class LogDetailVO
    {
        public long Id { get; set; }

        /// <summary>操作人用户 ID，游客为 null</summary>
        public long? UserId { get; set; }

        /// <summary>操作人用户名，游客可能为空</summary>
        public string UserName { get; set; }

        /// <summary>操作类型值</summary>
        public int OperationType { get; set; }

        /// <summary>操作类型显示名称</summary>
        public string OperationTypeName { get; set; }

        /// <summary>请求地址</summary>
        public string RequestUrl { get; set; }

        /// <summary>客户端 IP</summary>
        public string ClientIp { get; set; }

        /// <summary>日志详情</summary>
        public string LogContent { get; set; }

        /// <summary>操作结果：成功 / 失败</summary>
        public string Result { get; set; }

        /// <summary>操作时间</summary>
        public DateTime CreateTime { get; set; }
    }
}
