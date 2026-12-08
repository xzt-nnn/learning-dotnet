using BookDemo.Models;

namespace BookDemo.Repository
{
    public interface IUserRepository
    {
        Task<User> GetUserById(int id);


        Task<User?> GetByUserNameAsync(string userName);

        void Add(User user);

        void Edit(User user);

        Task<int> SaveChangesAsync();
    }
}
