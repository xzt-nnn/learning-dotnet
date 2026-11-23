// 文件路径：/Models/Entity/Role.cs
using System;

namespace ExamDemo.Models.Entity
{
    /// <summary>角色实体，对应 Roles 表</summary>
    public class Role
    {
        public long Id { get; set; }
        public string RoleName { get; set; }
        public string RoleCode { get; set; }
        public bool IsSystemBuilt { get; set; }
        public string Remark { get; set; }
        public DateTime CreateTime { get; set; }
        public DateTime UpdateTime { get; set; }
    }
}