// 文件路径：/Services/Impl/UserPermissionService.cs
using System;
using System.Collections.Generic;
using System.Linq;
using ExamDemo.Models.Common;
using ExamDemo.Models.DTO;
using ExamDemo.Repositories;

namespace ExamDemo.Services.Impl
{
    /// <summary>用户权限查询服务实现，每次调用实时查库，保证权限变更后立即生效</summary>
    public class UserPermissionService : IUserPermissionService
    {
        private readonly IRoleRepository _roleRepository;
        private readonly IModuleRepository _moduleRepository;
        private readonly ILinkRepository _linkRepository;

        public UserPermissionService(IRoleRepository roleRepository,
            IModuleRepository moduleRepository,
            ILinkRepository linkRepository)
        {
            _roleRepository = roleRepository;
            _moduleRepository = moduleRepository;
            _linkRepository = linkRepository;
        }

        public bool IsSuperAdmin(long userId)
        {
            var roleCodes = _roleRepository.GetRoleCodesByUserId(userId);
            return roleCodes.Any(c => string.Equals(c, RoleCodes.SuperAdmin, StringComparison.OrdinalIgnoreCase));
        }

        public HashSet<long> GetUserModuleIds(long userId)
        {
            if (IsSuperAdmin(userId))
            {
                //超级管理员拥有所有模块的权限
                return new HashSet<long>(_moduleRepository
                    .GetEnabledModules().Select(m => m.Id));
            }

            //角色列表，一个用户可以有多个角色
            var roleIds = _roleRepository.GetRoleIdsByUserId(userId);
            if (roleIds.Count == 0)
            {
                return new HashSet<long>();
            }

            //根据角色列表，取查出所有属于该角色的模块，
            //这些模块就是该角色所有的权限，也就是该用户所有的权限
            return new HashSet<long>(_moduleRepository
                .GetEnabledModuleIdsByRoleIds(roleIds));
        }

        public bool HasUrlPermission(long userId, string url)
        {
            //将url标准化，也就是将格式统一起来
            var normalizedUrl = NormalizeUrl(url);
            if (normalizedUrl == null)
            {
                return false;
            }

            // 未登记的资源默认拒绝，超管也不例外
            var links = _linkRepository.GetEnabledLinksByUrl(normalizedUrl);
            if (links.Count == 0)
            {
                return false;
            }

            // 超管默认拥有全部模块权限，链接已登记即放行
            if (IsSuperAdmin(userId))
            {
                return true;
            }

            var linkModuleIds = _linkRepository.GetModuleIdsByLinkIds(links.Select(l => l.Id).ToList());
            if (linkModuleIds.Count == 0)
            {
                // 链接未绑定任何模块，除超管外一律拒绝
                return false;
            }

            // 链接所属模块中任一命中用户模块即通过
            var userModuleIds = GetUserModuleIds(userId);
            return linkModuleIds.Any(id => userModuleIds.Contains(id));
        }

        //把要展示的模块筛选出来，排好顺序，给后面构建菜单树准备数据
        public List<ModuleVO> GetUserModuleTree(long userId)
        {
            var moduleIds = GetUserModuleIds(userId);
            if (moduleIds.Count == 0)
            {
                return new List<ModuleVO>();
            }

            var allModules = _moduleRepository.GetAllModules();
            //存到内存中，避免重复查数据库 key：模块对象
            var moduleDict = allModules.ToDictionary(m => m.Id);

            // 授权模块 + 其祖先节点（祖先仅作为分组展示）
            var visibleIds = new HashSet<long>();
            foreach (var moduleId in moduleIds)
            {
                if (!moduleDict.ContainsKey(moduleId))
                {
                    continue;
                }

                visibleIds.Add(moduleId);
                var parentId = moduleDict[moduleId].ParentId;
                //查子模块的最顶级模块，分层展示
                while (parentId.HasValue && moduleDict.ContainsKey(parentId.Value) && visibleIds.Add(parentId.Value))
                {
                    parentId = moduleDict[parentId.Value].ParentId;
                }
            }

            var nodes = allModules
                .Where(m => visibleIds.Contains(m.Id))
                .OrderBy(m => m.Sort)
                .ThenBy(m => m.Id)
                .ToList();

            var voDict = nodes.ToDictionary(m => m.Id, m => new ModuleVO
            {
                Id = m.Id,
                ModuleName = m.ModuleName,
                ModuleCode = m.ModuleCode,
                ParentId = m.ParentId,
                Sort = m.Sort
            });

            var roots = new List<ModuleVO>();
            foreach (var module in nodes)
            {
                var vo = voDict[module.Id];
                if (module.ParentId.HasValue && voDict.ContainsKey(module.ParentId.Value))
                {
                    //表示该模块有父模块，将该模块添加到父模块的子模块中
                    voDict[module.ParentId.Value].Children.Add(vo);
                }
                else
                {
                    //如果没有父模块，添加到顶级模块列表中
                    roots.Add(vo);
                }
            }

            return roots;
        }

        /// <summary>
        /// URL 规范化：去 query/hash、补前导斜杠、去末尾斜杠、统一小写；根路径映射为 /Home/Index。
        /// 只做精确匹配，不做前缀或补全匹配。
        /// </summary>
        public static string NormalizeUrl(string url)
        {
            if (string.IsNullOrWhiteSpace(url))
            {
                return null;
            }

            var path = url.Trim();

            //除去url的参数部分
            var queryIndex = path.IndexOf('?');
            if (queryIndex >= 0)
            {
                path = path.Substring(0, queryIndex);
            }

            //只保留路径，/Home/Index?id=2=>/Home/Index
            var hashIndex = path.IndexOf('#');
            if (hashIndex >= 0)
            {
                path = path.Substring(0, hashIndex);
            }

            path = path.Trim();
            if (path.Length == 0)
            {
                return null;
            }

            //保证url已"/"开头
            if (!path.StartsWith("/"))
            {
                path = "/" + path;
            }

            //将末尾的/去掉，
            path = path.TrimEnd('/');
            if (path.Length == 0)
            {
                return "/home/index";
            }

            return path.ToLowerInvariant();
        }
    }
}
