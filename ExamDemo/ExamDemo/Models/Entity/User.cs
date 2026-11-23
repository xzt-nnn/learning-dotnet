// 文件路径：/Models/Entity/User.cs
using System;
using System.Collections.Generic;

namespace ExamDemo.Models.Entity
{
    /// <summary>用户实体，对应 Users 表</summary>
    public class User
    {
        public long Id { get; set; }
        public string UserName { get; set; }
        /// <summary>BCrypt 哈希值，禁止明文</summary>
        public string Password { get; set; }
        public bool IsBanned { get; set; }
        public DateTime? LastLoginTime { get; set; }
        public string Remark { get; set; }
        public DateTime CreateTime { get; set; }
        public DateTime UpdateTime { get; set; }

        //一个用户可以有多个角色
        public virtual ICollection<UserRole> UserRoles { get; set; }

        public User()
        {
            UserRoles = new List<UserRole>();
        }
    }
}