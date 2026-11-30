using ExamDemo.Models.Common;
using ExamDemo.Models.DTO;
using ExamDemo.Models.Entity;
using ExamDemo.Repositories;
using System;
using System.Collections.Generic;
using System.Linq;

namespace ExamDemo.Services
{
    public class UserService : IUserService
    {
        private readonly IUserRepository _userRepository;
        private readonly IUserRoleRepository _userRoleRepository;
        private readonly IRoleRepository _roleRepository;
        private readonly ILogService _logService;

        public UserService(IUserRepository userRepository, IUserRoleRepository userRoleRepository,
            IRoleRepository roleRepository, ILogService logService)
        {
            _userRepository = userRepository;
            _userRoleRepository = userRoleRepository;
            _roleRepository = roleRepository;
            _logService = logService;
        }

        public PagedResult<User> GetPage(int pageIndex, int pageSize)
        {
            if (pageIndex < 1) pageIndex = 1;
            if (pageSize < 1) pageSize = 10;
            if (pageSize > 100) pageSize = 100;

            int totalCount;
            IList<User> items = _userRepository.Query(pageIndex, pageSize, out totalCount);

            int totalPages = (totalCount + pageSize - 1) / pageSize;
            if (totalPages > 0 && pageIndex > totalPages)
            {
                pageIndex = totalPages;
                items = _userRepository.Query(pageIndex, pageSize, out totalCount);
            }

            return new PagedResult<User>
            {
                Items = items,
                TotalCount = totalCount,
                PageIndex = pageIndex,
                PageSize = pageSize
            };
        }

        public IList<Role> GetAllRoles()
        {
            return _roleRepository.GetAll();
        }

        public IDictionary<long, IList<long>> GetUserRoleMap(IList<long> userIds)
        {
            Dictionary<long, IList<long>> map = new Dictionary<long, IList<long>>();
            foreach (long userId in userIds)
            {
                map[userId] = _userRoleRepository.GetRoleIdsByUser(userId);
            }

            return map;
        }

        public Result AssignRoles(AssignRolesRequest request, long operatorId, string operatorName,
            string clientIp, string requestUrl)
        {
            if (request == null || request.UserId <= 0)
            {
                return Result.Fail(400, "请选择用户");
            }

            User user = _userRepository.GetById(request.UserId);
            if (user == null)
            {
                return Result.Fail(404, "用户不存在");
            }

            IList<long> roleIds = ParseIds(request.RoleIds);

            // 校验勾选的角色都还存在
            if (roleIds.Count > 0)
            {
                List<long> allRoleIds = _roleRepository.GetAll().Select(r => r.Id).ToList();
                if (roleIds.Any(id => !allRoleIds.Contains(id)))
                {
                    return Result.Fail(400, "部分角色不存在，请刷新后重试");
                }
            }

            try
            {
                _userRoleRepository.Replace(user.Id, roleIds);
            }
            catch (Exception ex)
            {
                _logService.Write(operatorId, operatorName, OperationTypeEnum.UserRoleAssign,
                    requestUrl, clientIp, "为用户分配角色失败：" + ex.Message, false);
                return Result.Fail(500, "保存用户角色出现异常");
            }

            string message = "用户「" + user.UserName + "」当前共有 " + roleIds.Count + " 个角色";
            _logService.Write(operatorId, operatorName, OperationTypeEnum.UserRoleAssign,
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