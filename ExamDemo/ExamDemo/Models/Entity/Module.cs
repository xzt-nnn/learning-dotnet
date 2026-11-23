// 文件路径：/Models/Entity/Module.cs
using System;

namespace ExamDemo.Models.Entity
{
    /// <summary>业务模块实体，对应 Modules 表，支持多级（ParentId 为空表示顶级）</summary>
    public class Module
    {
        public long Id { get; set; }
        public string ModuleName { get; set; }
        public string ModuleCode { get; set; }
        public long? ParentId { get; set; }
        public int Sort { get; set; }
        public bool IsEnabled { get; set; }
        public string Remark { get; set; }
        public DateTime CreateTime { get; set; }
        public DateTime UpdateTime { get; set; }
    }
}
