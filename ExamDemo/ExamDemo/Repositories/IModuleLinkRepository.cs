using ExamDemo.Models.Entity;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace ExamDemo.Repositories
{
    public interface IModuleLinkRepository
    {
        /// <summary>该模块是否已绑定该链接</summary>
        bool Exists(long moduleId, long linkId);

        /// <summary>批量插入关联记录，一次 SaveChanges</summary>
        void AddRange(IEnumerable<ModuleLink> moduleLinks);

        /// <summary>查询该链接已绑定的模块</summary>
        IList<Module> GetModulesByLink(long linkId);

        /// <summary>解除模块与链接的绑定，返回是否删除成功</summary>
        bool Remove(long moduleId, long linkId);
    }
}