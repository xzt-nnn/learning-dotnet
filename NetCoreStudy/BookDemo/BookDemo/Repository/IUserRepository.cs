using BookDemo.Models;

namespace BookDemo.Repository
{
    public interface IUserRepository
    {
        Task<User?> GetByUserNameAsync(string userName);

        void Add(User user);

        Task<int> SaveChangesAsync();
    }
}
