// 文件路径：/Repositories/ILinkRepository.cs
using System.Collections.Generic;
using ExamDemo.Models.Entity;

namespace ExamDemo.Repositories
{
    /// <summary>链接数据访问</summary>
    public interface ILinkRepository
    {
        /// <summary>按规范化后的地址取启用链接（大小写不敏感，可能多条）</summary>
        List<Link> GetEnabledLinksByUrl(string normalizedUrl);

        /// <summary>按链接 Id 集合取所属的启用模块 Id</summary>
        List<long> GetModuleIdsByLinkIds(List<long> linkIds);
    }
}
