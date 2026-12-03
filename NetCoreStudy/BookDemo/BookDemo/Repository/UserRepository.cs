using BookDemo.Data;
using BookDemo.Models;
using Microsoft.EntityFrameworkCore;

namespace BookDemo.Repository
{
    public class UserRepository : IUserRepository
    {

        private readonly AppDbContext _db;

        public UserRepository(AppDbContext db)
        {
            _db = db;
        }

        public void Add(User user)
        {
            _db.Users.Add(user);
        }

        public async Task<User?> GetByUserNameAsync(string userName)
        {
            return await _db.Users.FirstOrDefaultAsync(u => u.UserName == userName);
        }

        public async Task<int> SaveChangesAsync()
        {
            return await _db.SaveChangesAsync();
        }
    }
}
