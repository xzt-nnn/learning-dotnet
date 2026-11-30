// 文件路径：/Models/Entity/Link.cs
using System;

namespace ExamDemo.Models.Entity
{
    /// <summary>链接实体，对应 Links 表</summary>
    public class Link
    {
        public long Id { get; set; }
        public string LinkName { get; set; }
        public string LinkCode { get; set; }
        public string Url { get; set; }
        public DateTime CreateTime { get; set; }
        public DateTime UpdateTime { get; set; }
    }
}