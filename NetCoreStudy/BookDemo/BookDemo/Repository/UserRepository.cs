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

        public void Edit(User user)
        {
            if (user != null)
            {
                _db.Users.Update(user);
            }
        }

        public async Task<User?> GetByUserNameAsync(string userName)
        {
            return await _db.Users.FirstOrDefaultAsync(u => u.UserName == userName);
        }

        public async Task<User?> GetUserById(int id)
        {
            return await _db.Users.FirstOrDefaultAsync(u => u.Id == id);
        }

        public async Task<int> SaveChangesAsync()
        {
            return await _db.SaveChangesAsync();
        }

    }
}
