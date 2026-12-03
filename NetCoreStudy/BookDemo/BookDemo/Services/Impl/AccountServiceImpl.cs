using BookDemo.Models;
using BookDemo.Models.DTO;
using BookDemo.Models.VO;
using BookDemo.Repository;
using Microsoft.AspNetCore.Identity;
using Microsoft.IdentityModel.Tokens;

namespace BookDemo.Services.Impl
{
    public class AccountServiceImpl : IAccountService
    {
        private readonly IUserRepository _userRepository;
        private readonly IPasswordHasher<User> _passwordHasher;
        public AccountServiceImpl(IUserRepository userRepository, IPasswordHasher<User> passwordHasher)
        {
            _userRepository = userRepository;
            _passwordHasher = passwordHasher;
        }

        public async Task<RegisterResultVO> RegisterAsync(RegisterDTO registerDTO)
        {
            RegisterResultVO result = new RegisterResultVO();
            string userName = registerDTO.UserName.Trim();

            User? existingUser = await _userRepository.GetByUserNameAsync(userName);
            if (existingUser != null)
            {
                result.Success = false;
                result.Message = "该用户名已存在";
                return result;
            }

            DateTime now = DateTime.Now;

            User user = new User();
            user.UserName = userName;
            user.PasswordHash = _passwordHasher.HashPassword(user, registerDTO.Password);
            if (!string.IsNullOrWhiteSpace(registerDTO.Nickname))
            {
                user.Nickname = registerDTO.Nickname.Trim();

            }
            else
            {
                user.Nickname = userName;
            }
            user.CreatedAt = now;
            user.UpdateTime = now;

            _userRepository.Add(user);
            await _userRepository.SaveChangesAsync();

            result.Success = true;
            result.Message = "注册成功";
            result.UserId = user.Id;
            return result;
        }
    }
}
