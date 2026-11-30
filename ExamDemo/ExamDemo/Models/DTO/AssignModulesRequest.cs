using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace ExamDemo.Models.DTO
{
    //给角色分配模块的请求
    public class AssignModulesRequest
    {
        /// <summary>角色主键</summary>
        public long RoleId { get; set; }

        /// <summary>模块主键集合，逗号分隔；为空表示清空该角色的模块权限</summary>
        public string ModuleIds { get; set; }
    }
}