// 文件路径：/Models/Entity/UserRole.cs
using System;

namespace ExamDemo.Models.Entity
{
    /// <summary>用户角色关联实体，对应 UserRole 表</summary>
    public class UserRole
    {
        public long Id { get; set; }
        public long UserId { get; set; }
        public long RoleId { get; set; }
        public DateTime CreateTime { get; set; }

        public virtual User User { get; set; }
        public virtual Role Role { get; set; }
    }
}