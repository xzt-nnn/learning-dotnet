using ExamDemo.Models.Common;
using ExamDemo.Models.DTO;
using ExamDemo.Models.Entity;
using ExamDemo.Repositories;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace ExamDemo.Services
{
    public class LinkService : ILinkService
    {
        private readonly ILinkRepository _linkRepository;
        private readonly ILogService _logService;

        private readonly IModuleRepository _moduleRepository;
        private readonly IModuleLinkRepository _moduleLinkRepository;

        public LinkService(ILinkRepository linkRepository, IModuleRepository moduleRepository,
            IModuleLinkRepository moduleLinkRepository, ILogService logService)
        {
            _linkRepository = linkRepository;
            _moduleRepository = moduleRepository;
            _moduleLinkRepository = moduleLinkRepository;
            _logService = logService;
        }

        public Result AddLink(LinkAddRequest request, long operatorId,
            string operatorName, string clientIp, string requestUrl)
        {
            if (request == null)
            {
                return Result.Fail(400, "链接增加请求不能为空");
            }

            if (_linkRepository.ExistsCode(request.LinkCode))
            {
                _logService.Write(operatorId, operatorName,
                    OperationTypeEnum.LinkManage, requestUrl, clientIp,
                    "新增链接的唯一标识已存在：" + request.LinkCode, false);
                return Result.Fail(500, "该唯一标识已存在，请更换后再试");
            }

            try
            {
                Link link = new Link();
                link.LinkCode = request.LinkCode;
                link.LinkName = request.LinkName;
                link.Url = request.Url;
                link.CreateTime = DateTime.Now;
                link.UpdateTime = DateTime.Now;
                _linkRepository.Add(link);
            }
            catch (Exception ex)
            {
                _logService.Write(operatorId, operatorName,
                    OperationTypeEnum.LinkManage, requestUrl, clientIp,
                    "链接添加出现异常：" + request.LinkCode + "，" + ex.Message, false);
                return Result.Fail(500, "链接添加出现异常");
            }

            _logService.Write(operatorId, operatorName,
                OperationTypeEnum.LinkManage, requestUrl, clientIp,
                operatorName + "添加链接：" + request.LinkName + "成功", true);
            return Result.Ok("链接添加成功");
        }
        public PagedResult<Link> GetPage(int pageIndex, int pageSize)
        {
            if (pageIndex < 1) pageIndex = 1;
            if (pageSize < 1) pageSize = 10;
            if (pageSize > 100) pageSize = 100;

            int totalCount;
            IList<Link> items = _linkRepository.Query(pageIndex, pageSize, out totalCount);

            int totalPages = (totalCount + pageSize - 1) / pageSize;
            if (totalPages > 0 && pageIndex > totalPages)
            {
                pageIndex = totalPages;
                items = _linkRepository.Query(pageIndex, pageSize, out totalCount);
            }

            return new PagedResult<Link>
            {
                Items = items,
                TotalCount = totalCount,
                PageIndex = pageIndex,
                PageSize = pageSize
            };
        }

        public Result DeleteLink(long id, long operatorId, string operatorName,
    string clientIp, string requestUrl)
        {
            Link link = _linkRepository.GetById(id);
            if (link == null)
            {
                return Result.Fail(404, "链接不存在或已被删除");
            }

            // 已归属到模块的链接不允许直接删除
            int moduleCount = _linkRepository.CountModuleLinks(id);
            if (moduleCount > 0)
            {
                string reason = "该链接已绑定模块，不能删除";
                _logService.Write(operatorId, operatorName,
                    OperationTypeEnum.LinkManage, requestUrl, clientIp,
                    reason + "（链接：" + link.LinkName + "，绑定模块 " + moduleCount + " 个）", false);
                return Result.Fail(500, reason + "，请先在模块管理中移除该链接");
            }

            try
            {
                _linkRepository.Delete(id);
            }
            catch (Exception ex)
            {
                _logService.Write(operatorId, operatorName,
                    OperationTypeEnum.LinkManage, requestUrl, clientIp,
                    "删除链接失败：" + ex.Message, false);
                return Result.Fail(500, "删除链接出现异常");
            }

            return Result.Ok("删除链接成功");
        }
        public IList<Module> GetModuleOptions()
        {
            return _moduleRepository.GetAll();
        }

        public Result BindLinks(BindLinksRequest request, long operatorId, string operatorName,
            string clientIp, string requestUrl)
        {
            if (request == null || request.ModuleId <= 0)
            {
                return Result.Fail(400, "请选择目标模块");
            }

            IList<long> linkIds = ParseIds(request.LinkIds);
            if (linkIds.Count == 0)
            {
                return Result.Fail(400, "请至少勾选一条链接");
            }

            Module module = _moduleRepository.GetById(request.ModuleId);
            if (module == null)
            {
                return Result.Fail(404, "目标模块不存在或已被删除");
            }

            // 防止勾选后链接被其他人删掉
            IList<long> existingIds = _linkRepository.GetExistingIds(linkIds);
            if (existingIds.Count != linkIds.Count)
            {
                return Result.Fail(400, "部分链接不存在或已被删除，请刷新后重试");
            }

            IList<ModuleLink> toAdd = new List<ModuleLink>();
            int skipped = 0;
            foreach (long linkId in linkIds)
            {
                //之前已绑定
                if (_moduleLinkRepository.Exists(module.Id, linkId))
                {
                    skipped++;
                    continue;
                }

                toAdd.Add(new ModuleLink
                {
                    ModuleId = module.Id,
                    LinkId = linkId,
                    CreateTime = DateTime.Now
                });
            }

            if (toAdd.Count == 0)
            {
                return Result.Ok("所选链接均已绑定到模块「" + module.ModuleName + "」，无需重复绑定");
            }

            try
            {
                _moduleLinkRepository.AddRange(toAdd);
            }
            catch (Exception ex)
            {
                _logService.Write(operatorId, operatorName, OperationTypeEnum.LinkManage,
                    requestUrl, clientIp, "批量绑定链接失败：" + ex.Message, false);
                return Result.Fail(500, "批量绑定链接出现异常");
            }

            string message = "已绑定 " + toAdd.Count + " 条链接到模块「" + module.ModuleName + "」";
            if (skipped > 0)
            {
                message += "，" + skipped + " 条已绑定过，已跳过";
            }

            _logService.Write(operatorId, operatorName, OperationTypeEnum.LinkManage,
                requestUrl, clientIp, message, true);

            return Result.Ok(message);
        }
        public Link GetById(long id)
        {
            return _linkRepository.GetById(id);
        }

        public IList<Module> GetModulesByLink(long linkId)
        {
            return _moduleLinkRepository.GetModulesByLink(linkId);
        }

        public Result UpdateLink(LinkUpdateRequest request, long operatorId, string operatorName,
            string clientIp, string requestUrl)
        {
            if (request == null)
            {
                return Result.Fail(400, "请求参数不能为空");
            }

            string linkName = (request.LinkName ?? string.Empty).Trim();
            string linkCode = (request.LinkCode ?? string.Empty).Trim();
            string url = (request.Url ?? string.Empty).Trim();

            if (linkName.Length == 0)
            {
                return Result.Fail(400, "链接名称不能为空");
            }

            if (linkCode.Length == 0)
            {
                return Result.Fail(400, "唯一标识不能为空");
            }

            if (url.Length == 0)
            {
                return Result.Fail(400, "访问地址不能为空");
            }

            Link link = _linkRepository.GetById(request.Id);
            if (link == null)
            {
                return Result.Fail(404, "链接不存在或已被删除");
            }

            // 编辑时排除自身再判重
            if (_linkRepository.ExistsCode(linkCode, request.Id))
            {
                _logService.Write(operatorId, operatorName,
                    OperationTypeEnum.LinkManage, requestUrl, clientIp,
                    "编辑链接的唯一标识已存在：" + linkCode, false);
                return Result.Fail(500, "该唯一标识已存在，请更换后再试");
            }

            try
            {
                link.LinkName = linkName;
                link.LinkCode = linkCode;
                link.Url = url;
                link.UpdateTime = DateTime.Now;
                _linkRepository.Update(link);
            }
            catch (Exception ex)
            {
                _logService.Write(operatorId, operatorName,
                    OperationTypeEnum.LinkManage, requestUrl, clientIp,
                    "编辑链接失败：" + ex.Message, false);
                return Result.Fail(500, "保存链接出现异常");
            }

            _logService.Write(operatorId, operatorName,
                OperationTypeEnum.LinkManage, requestUrl, clientIp,
                operatorName + "编辑链接：" + linkName + "成功", true);
            return Result.Ok("保存成功");
        }

        public Result UnbindModule(long linkId, long moduleId, long operatorId, string operatorName,
            string clientIp, string requestUrl)
        {
            if (linkId <= 0 || moduleId <= 0)
            {
                return Result.Fail(400, "参数不正确");
            }

            Link link = _linkRepository.GetById(linkId);
            if (link == null)
            {
                return Result.Fail(404, "链接不存在或已被删除");
            }

            bool removed;
            try
            {
                removed = _moduleLinkRepository.Remove(moduleId, linkId);
            }
            catch (Exception ex)
            {
                _logService.Write(operatorId, operatorName,
                    OperationTypeEnum.LinkManage, requestUrl, clientIp,
                    "解除链接模块绑定失败：" + ex.Message, false);
                return Result.Fail(500, "解除绑定出现异常");
            }

            if (!removed)
            {
                return Result.Fail(404, "该链接已不再属于该模块，请刷新后重试");
            }

            _logService.Write(operatorId, operatorName,
                OperationTypeEnum.LinkManage, requestUrl, clientIp,
                operatorName + "解除链接：" + link.LinkName + "与模块的绑定（模块 Id：" + moduleId + "）", true);
            return Result.Ok("解除绑定成功");
        }

        private static IList<long> ParseIds(string raw)        {
            List<long> ids = new List<long>();
            if (string.IsNullOrWhiteSpace(raw))
            {
                return ids;
            }

            foreach (string part in raw.Split(','))
            {
                long id;
                if (long.TryParse(part.Trim(), out id) && id > 0 && !ids.Contains(id))
                {
                    ids.Add(id);
                }
            }

            return ids;
        }
    }
}