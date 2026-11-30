using ExamDemo.Models.Common;
using ExamDemo.Models.DTO;
using ExamDemo.Models.Entity;
using System.Collections.Generic;

namespace ExamDemo.Services
{
    public interface IUserService
    {
        /// <summary>分页获取用户列表</summary>
        PagedResult<User> GetPage(int pageIndex, int pageSize);

        /// <summary>全部角色（分配弹窗候选项）</summary>
        IList<Role> GetAllRoles();

        /// <summary>用户 Id → 已绑定角色 Id 集合</summary>
        IDictionary<long, IList<long>> GetUserRoleMap(IList<long> userIds);

        /// <summary>全量同步用户的角色</summary>
        Result AssignRoles(AssignRolesRequest request, long operatorId, string operatorName,
            string clientIp, string requestUrl);
    }
}