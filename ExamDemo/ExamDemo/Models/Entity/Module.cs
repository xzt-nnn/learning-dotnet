// 文件路径：/Models/Entity/Module.cs
using System;

namespace ExamDemo.Models.Entity
{
    /// <summary>模块实体，对应 Modules 表</summary>
    public class Module
    {
        public long Id { get; set; }
        public string ModuleName { get; set; }
        public string Remark { get; set; }
        public DateTime CreateTime { get; set; }
        public DateTime UpdateTime { get; set; }
    }
}