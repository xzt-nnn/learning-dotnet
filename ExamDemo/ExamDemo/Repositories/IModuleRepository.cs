using ExamDemo.Models.Entity;
using System.Collections.Generic;

namespace ExamDemo.Repositories
{
    public interface IModuleRepository
    {
        /// <summary>判断模块名是否已存在；excludeId 用于编辑时排除自身</summary>
        bool ExistsName(string moduleName, long excludeId = 0);

        void Add(Module module);

        /// <summary>按主键查询，不存在返回 null</summary>
        Module GetById(long id);

        void Update(Module module);

        /// <summary>按主键删除，返回是否删除成功</summary>
        bool Delete(long id);

        /// <summary>统计该模块被多少条角色关联记录引用</summary>
        int CountRoleModules(long moduleId);

        /// <summary>统计该模块下绑定了多少个链接</summary>
        int CountModuleLinks(long moduleId);

        /// <summary>分页查询模块，totalCount 返回符合条件的总数</summary>
        IList<Module> Query(int pageIndex, int pageSize, out int totalCount);

        IList<Module> GetAll();
    }
}
