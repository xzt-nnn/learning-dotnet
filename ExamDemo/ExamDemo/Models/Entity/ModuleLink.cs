// 文件路径：/Models/Entity/ModuleLink.cs
using System;

namespace ExamDemo.Models.Entity
{
    /// <summary>模块与链接关联实体，对应 ModuleLink 表（多对多）</summary>
    public class ModuleLink
    {
        public long Id { get; set; }
        public long ModuleId { get; set; }
        public long LinkId { get; set; }
        public DateTime CreateTime { get; set; }
    }
}
