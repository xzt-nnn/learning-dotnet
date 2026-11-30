using ExamDemo.Models.Common;
using ExamDemo.Models.DTO;
using ExamDemo.Models.Entity;
using ExamDemo.Repositories;
using System;
using System.Collections.Generic;

namespace ExamDemo.Services.impl
{
    public class ModuleService : IModuleService
    {
        private readonly IModuleRepository _moduleRepository;
        private readonly ILogService _logService;

        private readonly IRoleModuleRepository _roleModuleRepository;
        private readonly IRoleRepository _roleRepository;

        public ModuleService(IModuleRepository moduleRepository, ILogService logService,
            IRoleModuleRepository roleModuleRepository, IRoleRepository roleRepository)
        {
            _moduleRepository = moduleRepository;
            _logService = logService;
            _roleModuleRepository = roleModuleRepository;
            _roleRepository = roleRepository;
        }
        public Result AddModule(ModuleAddRequest request, long operatorId, 
            string operatorName, string clientIp, string requestUrl)
        {
            if (request == null)
            {
                return Result.Fail(400, "请求参数不能为空");
            }

            string moduleName = request.ModuleName;
            if (_moduleRepository.ExistsName(moduleName))
            {
                _logService.Write(operatorId, operatorName,
                    OperationTypeEnum.ModuleManage, requestUrl, clientIp, "添加模块的模块名已存在", false);
                return Result.Fail(500, "该模块名已存在，模块名不能重复");
            }
            try
            {
                Module module = new Module();
                module.ModuleName = request.ModuleName;
                module.Remark = request.Remark;
                module.CreateTime = DateTime.Now;
                module.UpdateTime = DateTime.Now;
                _moduleRepository.Add(module);
            }
            catch (Exception ex)
            {
                
            _logService.Write(operatorId, operatorName,
                    OperationTypeEnum.ModuleManage, requestUrl, clientIp, 
                    "添加模块出现异常:"+ex.Message, false);
                return Result.Fail(500, "添加模块出现异常");
            }
            _logService.Write(operatorId, operatorName,
                    OperationTypeEnum.ModuleManage, requestUrl, clientIp, 
                    operatorName + "添加模块：" + moduleName + "成功", true);    
            return Result.Ok("新增模块成功");
        }

        public Result UpdateModule(long id, ModuleAddRequest request, long operatorId,
            string operatorName, string clientIp, string requestUrl)
        {
            if (request == null)
            {
                return Result.Fail(400, "请求参数不能为空");
            }

            Module module = _moduleRepository.GetById(id);
            if (module == null)
            {
                return Result.Fail(404, "模块不存在或已被删除");
            }

            if (_moduleRepository.ExistsName(request.ModuleName, id))
            {
                _logService.Write(operatorId, operatorName,
                    OperationTypeEnum.ModuleManage, requestUrl, clientIp, "修改模块的模块名已存在", false);
                return Result.Fail(500, "该模块名已存在，模块名不能重复");
            }

            try
            {
                module.ModuleName = request.ModuleName;
                module.Remark = request.Remark;
                module.UpdateTime = DateTime.Now;
                _moduleRepository.Update(module);
            }
            catch (Exception ex)
            {
                _logService.Write(operatorId, operatorName,
                    OperationTypeEnum.ModuleManage, requestUrl, clientIp, "修改模块失败：" + ex.Message, false);
                return Result.Fail(500, "修改模块出现异常");
            }
            _logService.Write(operatorId, operatorName,
                    OperationTypeEnum.ModuleManage, requestUrl, clientIp,
                    operatorName + "修改模块：" + request.ModuleName + "成功", true);
            return Result.Ok("修改模块成功");
        }

        public Result DeleteModule(long id, long operatorId, string operatorName,
            string clientIp, string requestUrl)
        {
            Module module = _moduleRepository.GetById(id);
            if (module == null)
            {
                return Result.Fail(404, "模块不存在或已被删除");
            }

            // 已被角色或链接引用的模块不允许删除
            int roleCount = _moduleRepository.CountRoleModules(id);
            int linkCount = _moduleRepository.CountModuleLinks(id);
            if (roleCount > 0 || linkCount > 0)
            {
                string reason;
                if (roleCount > 0 && linkCount > 0)
                {
                    reason = "该模块已被角色和链接绑定，不能删除";
                }
                else if (roleCount > 0)
                {
                    reason = "该模块已被角色绑定，不能删除";
                }
                else
                {
                    reason = "该模块下已绑定链接，不能删除";
                }

                _logService.Write(operatorId, operatorName,
                    OperationTypeEnum.ModuleManage, requestUrl, clientIp,
                    reason + "（角色 " + roleCount + " 个，链接 " + linkCount + " 个）", false);
                return Result.Fail(500, reason + "，请先解除绑定");
            }

            try
            {
                _moduleRepository.Delete(id);
            }
            catch (Exception ex)
            {
                _logService.Write(operatorId, operatorName,
                    OperationTypeEnum.ModuleManage, requestUrl, clientIp, "删除模块失败：" + ex.Message, false);
                return Result.Fail(500, "删除模块出现异常");
            }
            _logService.Write(operatorId, operatorName,
                    OperationTypeEnum.ModuleManage, requestUrl, clientIp,
                    operatorName + "删除模块：" + module.ModuleName + "成功", true);
            return Result.Ok("删除模块成功");
        }

        public PagedResult<Module> GetPage(int pageIndex, int pageSize)
        {
            if (pageIndex < 1) pageIndex = 1;
            if (pageSize < 1) pageSize = 10;
            if (pageSize > 100) pageSize = 100;

            int totalCount;
            IList<Module> items = _moduleRepository.Query(pageIndex, pageSize, out totalCount);

            // 页码越界（如手改 URL、删除后不足一页）时回到最后一页
            int totalPages = (totalCount + pageSize - 1) / pageSize;
            if (totalPages > 0 && pageIndex > totalPages)
            {
                pageIndex = totalPages;
                items = _moduleRepository.Query(pageIndex, pageSize, out totalCount);
            }

            return new PagedResult<Module>
            {
                Items = items,
                TotalCount = totalCount,
                PageIndex = pageIndex,
                PageSize = pageSize
            };
        }

        public Module GetById(long id)
        {
            return _moduleRepository.GetById(id);
        }

        public IList<Role> GetRolesByModule(long moduleId)
        {
            return _roleModuleRepository.GetRolesByModule(moduleId);
        }

        public Result UnbindRole(long moduleId, long roleId, long operatorId, string operatorName,
            string clientIp, string requestUrl)
        {
            if (moduleId <= 0 || roleId <= 0)
            {
                return Result.Fail(400, "参数不正确");
            }

            Module module = _moduleRepository.GetById(moduleId);
            if (module == null)
            {
                return Result.Fail(404, "模块不存在或已被删除");
            }

            Role role = _roleRepository.GetById(roleId);
            if (role == null)
            {
                return Result.Fail(404, "角色不存在");
            }

            // 超级管理员是内置全量权限，不允许解绑
            if (string.Equals(role.RoleCode, RoleCodes.SuperAdmin, StringComparison.OrdinalIgnoreCase))
            {
                _logService.Write(operatorId, operatorName, OperationTypeEnum.ModuleManage,
                    requestUrl, clientIp, "尝试解绑超级管理员与模块的权限，已拒绝", false);
                return Result.Fail(403, "超级管理员权限为系统内置，不能解绑");
            }

            bool removed;
            try
            {
                removed = _roleModuleRepository.Remove(roleId, moduleId);
            }
            catch (Exception ex)
            {
                _logService.Write(operatorId, operatorName, OperationTypeEnum.ModuleManage,
                    requestUrl, clientIp, "解除模块角色绑定失败：" + ex.Message, false);
                return Result.Fail(500, "解除绑定出现异常");
            }

            if (!removed)
            {
                return Result.Fail(404, "该角色已不再绑定该模块，请刷新后重试");
            }

            _logService.Write(operatorId, operatorName, OperationTypeEnum.ModuleManage,
                requestUrl, clientIp,
                operatorName + "解除模块：" + module.ModuleName + "与角色：" + role.RoleName + "的绑定", true);
            return Result.Ok("解除绑定成功");
        }

    }
}
