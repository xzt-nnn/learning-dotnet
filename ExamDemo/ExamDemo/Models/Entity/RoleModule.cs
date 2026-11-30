// 文件路径：/Models/Entity/RoleModule.cs
using System;

namespace ExamDemo.Models.Entity
{
    /// <summary>角色模块关联实体，对应 RoleModule 表</summary>
    public class RoleModule
    {
        public long Id { get; set; }
        public long RoleId { get; set; }
        public long ModuleId { get; set; }
        public DateTime CreateTime { get; set; }
    }
}
