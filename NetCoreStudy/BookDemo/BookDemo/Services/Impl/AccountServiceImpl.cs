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

        public async Task<LoginResultVO> LoginAsync(LoginDTO loginDTO)
        {
            LoginResultVO result = new LoginResultVO();
            string userName = loginDTO.UserName.Trim();
            User? user = await _userRepository.GetByUserNameAsync(userName);
            if (user == null)
            {
                result.Success = false;
                result.Message = "当前用户不存在";
                return result;
            }

            PasswordVerificationResult verifyResult = _passwordHasher.VerifyHashedPassword(
                user,user.PasswordHash,loginDTO.Password);
            if (verifyResult == PasswordVerificationResult.Failed)
            {
                result.Success = false;
                result.Message = "账号或者密码错误";
                return result;
            }

            DateTime now = DateTime.Now;
            user.LastLoginAt = now;
            user.UpdateTime = now;

            result.Success = true;
            result.Message = "登录成功";
            result.UserId = user.Id;
            result.UserName = user.UserName;
            result.NickName = user.Nickname;
            return result;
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
            if (!string.IsNullOrWhiteSpace(registerDTO.Phone))
            {
                user.Phone = registerDTO.Phone;
            }
            if (!string.IsNullOrWhiteSpace(registerDTO.Email))
            {
                user.Email = registerDTO.Email;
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
