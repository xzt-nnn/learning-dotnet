using ExamDemo.Models.Entity;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ExamDemo.Repositories
{
    public interface IRoleModuleRepository
    {
        /// <summary>查询角色已分配的模块 Id</summary>
        IList<long> GetModuleIdsByRole(long roleId);

        /// <summary>全量同步角色的模块权限：先删后插，一次提交</summary>
        void Replace(long roleId, IList<long> moduleIds);

        /// <summary>查询该模块已绑定的角色</summary>
        IList<Role> GetRolesByModule(long moduleId);

        /// <summary>解除角色与模块的绑定，返回是否删除成功</summary>
        bool Remove(long roleId, long moduleId);
    }
}
