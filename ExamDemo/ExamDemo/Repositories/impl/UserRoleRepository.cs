using ExamDemo.Models.Entity;
using System;
using System.Collections.Generic;
using System.Linq;

namespace ExamDemo.Repositories
{
    public class UserRoleRepository : IUserRoleRepository
    {
        private readonly PermissionDbContext _dbContext;

        public UserRoleRepository(PermissionDbContext dbContext)
        {
            _dbContext = dbContext;
        }

        public IList<long> GetRoleIdsByUser(long userId)
        {
            return _dbContext.UserRoles
                .Where(ur => ur.UserId == userId)
                .Select(ur => ur.RoleId)
                .ToList();
        }

        public void Replace(long userId, IList<long> roleIds)
        {
            List<UserRole> old = _dbContext.UserRoles
                .Where(ur => ur.UserId == userId)
                .ToList();
            _dbContext.UserRoles.RemoveRange(old);

            foreach (long roleId in roleIds)
            {
                _dbContext.UserRoles.Add(new UserRole
                {
                    UserId = userId,
                    RoleId = roleId,
                    CreateTime = DateTime.Now
                });
            }

            _dbContext.SaveChanges();
        }
    }
}