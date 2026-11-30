using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace ExamDemo.Models.DTO
{
    public class AssignRolesRequest
    {
        /// <summary>用户主键</summary>
        public long UserId { get; set; }

        /// <summary>角色主键集合，逗号分隔；为空表示清空该用户所有角色</summary>
        public string RoleIds { get; set; }
    }
}