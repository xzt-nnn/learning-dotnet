using ExamDemo.Models.Common;
using ExamDemo.Models.DTO;
using ExamDemo.Models.Entity;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ExamDemo.Services
{
    public interface ILinkService
    {
        Result AddLink(LinkAddRequest request, long operatorId, string operatorName,
            string clientIp, string requestUrl);

        /// <summary>分页获取链接列表</summary>
        PagedResult<Link> GetPage(int pageIndex=1, int pageSize=10);

        Result DeleteLink(long id, long operatorId, string operatorName,
                string clientIp, string requestUrl);

        /// <summary>可绑定的模块列表</summary>
        IList<Module> GetModuleOptions();

        /// <summary>把多条链接批量绑定到指定模块</summary>
        Result BindLinks(BindLinksRequest request, long operatorId, string operatorName,
            string clientIp, string requestUrl);

        /// <summary>按主键查询链接，不存在返回 null</summary>
        Link GetById(long id);

        /// <summary>查询该链接已绑定的模块</summary>
        IList<Module> GetModulesByLink(long linkId);

        /// <summary>保存链接基本信息</summary>
        Result UpdateLink(LinkUpdateRequest request, long operatorId, string operatorName,
            string clientIp, string requestUrl);

        /// <summary>解除链接与某个模块的绑定</summary>
        Result UnbindModule(long linkId, long moduleId, long operatorId, string operatorName,
            string clientIp, string requestUrl);

    }
}
