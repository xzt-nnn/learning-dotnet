using ExamDemo.Models.Entity;
using System.Collections.Generic;

namespace ExamDemo.Repositories
{
    public interface ILinkRepository
    {
        /// <summary>唯一标识是否已存在；excludeId 用于编辑时排除自身</summary>
        bool ExistsCode(string linkCode, long excludeId = 0);

        void Add(Link link);

        /// <summary>分页查询链接，totalCount 返回总数</summary>
        IList<Link> Query(int pageIndex, int pageSize, out int totalCount);

        /// <summary>按主键查询链接，不存在返回 null</summary>
        Link GetById(long id);

        /// <summary>按主键删除，返回是否删除成功</summary>
        bool Delete(long id);

        /// <summary>统计该链接被多少个模块绑定</summary>
        int CountModuleLinks(long linkId);

        IList<long> GetExistingIds(IList<long> linkIds);

        /// <summary>保存已跟踪实体的修改</summary>
        void Update(Link link);
    }
}