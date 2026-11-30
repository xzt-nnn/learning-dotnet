using ExamDemo.Models.Common;
using ExamDemo.Models.DTO;
using ExamDemo.Models.Entity;
using ExamDemo.Repositories;
using System;
using System.Collections.Generic;
using System.Linq;

namespace ExamDemo.Services
{
    public class RoleService : IRoleService
    {
        private readonly IRoleRepository _roleRepository;
        private readonly IRoleModuleRepository _roleModuleRepository;
        private readonly IModuleRepository _moduleRepository;
        private readonly ILogService _logService;

        public RoleService(IRoleRepository roleRepository, IRoleModuleRepository roleModuleRepository,
            IModuleRepository moduleRepository, ILogService logService)
        {
            _roleRepository = roleRepository;
            _roleModuleRepository = roleModuleRepository;
            _moduleRepository = moduleRepository;
            _logService = logService;
        }

        public IList<Role> GetRoles()
        {
            return _roleRepository.GetAll();
        }

        public IList<Module> GetAllModules()
        {
            return _moduleRepository.GetAll();
        }

        public IDictionary<long, IList<long>> GetRoleModuleMap()
        {
            Dictionary<long, IList<long>> map = new Dictionary<long, IList<long>>();
            foreach (Role role in _roleRepository.GetAll())
            {
                map[role.Id] = _roleModuleRepository.GetModuleIdsByRole(role.Id);
            }

            return map;
        }

        public Result AssignModules(AssignModulesRequest request, long operatorId, string operatorName,
            string clientIp, string requestUrl)
        {
            if (request == null || request.RoleId <= 0)
            {
                return Result.Fail(400, "请选择角色");
            }

            Role role = _roleRepository.GetById(request.RoleId);
            if (role == null)
            {
                return Result.Fail(404, "角色不存在");
            }

            // 超级管理员全量权限是系统内置的，不允许修改
            if (string.Equals(role.RoleCode, RoleCodes.SuperAdmin, StringComparison.OrdinalIgnoreCase))
            {
                _logService.Write(operatorId, operatorName, OperationTypeEnum.RoleAssign,
                    requestUrl, clientIp, "尝试修改超级管理员权限，已拒绝", false);
                return Result.Fail(403, "超级管理员拥有全量权限，不允许修改");
            }

            IList<long> moduleIds = ParseIds(request.ModuleIds);

            // 校验勾选的模块都还存在，防止提交后模块被删
            if (moduleIds.Count > 0)
            {
                List<long> allModuleIds = _moduleRepository.GetAll().Select(m => m.Id).ToList();
                if (moduleIds.Any(id => !allModuleIds.Contains(id)))
                {
                    return Result.Fail(400, "部分模块不存在或已被删除，请刷新后重试");
                }
            }

            try
            {
                _roleModuleRepository.Replace(role.Id, moduleIds);
            }
            catch (Exception ex)
            {
                _logService.Write(operatorId, operatorName, OperationTypeEnum.RoleAssign,
                    requestUrl, clientIp, "为角色分配模块失败：" + ex.Message, false);
                return Result.Fail(500, "保存角色权限出现异常");
            }

            string message = "角色「" + role.RoleName + "」当前共有 " + moduleIds.Count + " 个模块权限";
            _logService.Write(operatorId, operatorName, OperationTypeEnum.RoleAssign,
                requestUrl, clientIp, message, true);

            return Result.Ok("保存成功，" + message);
        }

        private static IList<long> ParseIds(string raw)
        {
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