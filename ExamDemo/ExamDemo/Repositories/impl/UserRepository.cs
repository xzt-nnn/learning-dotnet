// 文件路径：/Repositories/Impl/UserRepository.cs
using System.Data.Entity;
using System.Linq;
using ExamDemo.Models.Entity;

namespace ExamDemo.Repositories.Impl
{
    /// <summary>用户数据访问实现</summary>
    public class UserRepository : IUserRepository
    {
        private readonly PermissionDbContext _dbContext;

        public UserRepository(PermissionDbContext dbContext)
        {
            _dbContext = dbContext;
        }

        public bool ExistsUserName(string userName)
        {
            return _dbContext.Users.Any(u => u.UserName == userName);
        }

        public User GetByUserName(string userName)
        {
            return _dbContext.Users
                .Include(u => u.UserRoles)
                .FirstOrDefault(u => u.UserName == userName);
        }

        public void Add(User user)
        {
            _dbContext.Users.Add(user);
            // 用户与 UserRole 在同一次 SaveChanges 内提交，保证原子性
            _dbContext.SaveChanges();
        }

        public void UpdateLastLoginTime(long userId, System.DateTime lastLoginTime)
        {
            var user = _dbContext.Users.Find(userId);
            if (user == null)
            {
                return;
            }

            user.LastLoginTime = lastLoginTime;
            user.UpdateTime = System.DateTime.Now;
            _dbContext.SaveChanges();
        }
    }
}