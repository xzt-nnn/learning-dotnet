using ExamDemo.Models.Common;
using ExamDemo.Models.DTO;
using ExamDemo.Models.Entity;
using System.Collections.Generic;

namespace ExamDemo.Services
{
    public interface IModuleService
    {
        Result AddModule(ModuleAddRequest request, long operatorId, string operatorName,
            string clientIp, string requestUrl);

        Result UpdateModule(long id, ModuleAddRequest request, long operatorId, string operatorName,
            string clientIp, string requestUrl);

        Result DeleteModule(long id, long operatorId, string operatorName,
            string clientIp, string requestUrl);

        /// <summary>分页获取模块列表</summary>
        PagedResult<Module> GetPage(int pageIndex, int pageSize);

        /// <summary>按主键查询模块，不存在返回 null</summary>
        Module GetById(long id);

        /// <summary>查询该模块已绑定的角色</summary>
        IList<Role> GetRolesByModule(long moduleId);

        /// <summary>解除模块与某个角色的绑定</summary>
        Result UnbindRole(long moduleId, long roleId, long operatorId, string operatorName,
            string clientIp, string requestUrl);
    }
}
