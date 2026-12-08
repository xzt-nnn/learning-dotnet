using BookDemo.Models;
using BookDemo.Models.DTO;
using BookDemo.Models.VO;
using BookDemo.Repository;
using BookDemo.Services.Impl;
using Microsoft.AspNetCore.Identity;
using Moq;

namespace BookDemo.Tests.Services
{
    public class AccountServiceTests
    {
        private readonly Mock<IUserRepository> _userRepoMock;
        private readonly Mock<IPasswordHasher<User>> _hasherMock;
        private readonly AccountServiceImpl _service;

        public AccountServiceTests()
        {
            _userRepoMock = new Mock<IUserRepository>();
            _hasherMock = new Mock<IPasswordHasher<User>>();
            _service = new AccountServiceImpl(_userRepoMock.Object, _hasherMock.Object);
        }

        [Fact]
        public async Task LoginAsync_用户不存在_返回失败()
        {
            _userRepoMock.Setup(r => r.GetByUserNameAsync("zhangsan"))
                         .ReturnsAsync((User?)null);

            LoginDTO dto = new LoginDTO();
            dto.UserName = "zhangsan";
            dto.Password = "123456";

            LoginResultVO result = await _service.LoginAsync(dto);

            Assert.False(result.Success);
            Assert.Equal("当前用户不存在", result.Message);
        }

        [Fact]
        public async Task LoginAsync_密码错误_返回失败()
        {
            User user = new User();
            user.Id = 1;
            user.UserName = "zhangsan";
            user.PasswordHash = "hashed";

            _userRepoMock.Setup(r => r.GetByUserNameAsync("zhangsan"))
                         .ReturnsAsync(user);
            _hasherMock.Setup(h => h.VerifyHashedPassword(user, "hashed", "wrong"))
                       .Returns(PasswordVerificationResult.Failed);

            LoginDTO dto = new LoginDTO();
            dto.UserName = "zhangsan";
            dto.Password = "wrong";

            LoginResultVO result = await _service.LoginAsync(dto);

            Assert.False(result.Success);
            Assert.Equal("账号或者密码错误", result.Message);
        }

        [Fact]
        public async Task LoginAsync_登录成功_返回用户信息()
        {
            User user = new User();
            user.Id = 1;
            user.UserName = "zhangsan";
            user.Nickname = "张三";
            user.PasswordHash = "hashed";

            _userRepoMock.Setup(r => r.GetByUserNameAsync("zhangsan"))
                         .ReturnsAsync(user);
            _hasherMock.Setup(h => h.VerifyHashedPassword(user, "hashed", "123456"))
                       .Returns(PasswordVerificationResult.Success);

            LoginDTO dto = new LoginDTO();
            dto.UserName = "zhangsan";
            dto.Password = "123456";

            LoginResultVO result = await _service.LoginAsync(dto);

            Assert.True(result.Success);
            Assert.Equal(1, result.UserId);
            Assert.Equal("张三", result.NickName);
        }

        [Fact]
        public async Task RegisterAsync_用户名已存在_返回失败()
        {
            User existing = new User();
            existing.UserName = "zhangsan";
            _userRepoMock.Setup(r => r.GetByUserNameAsync("zhangsan"))
                         .ReturnsAsync(existing);

            RegisterDTO dto = new RegisterDTO();
            dto.UserName = "zhangsan";
            dto.Password = "123456";
            dto.ConfirmPassword = "123456";

            RegisterResultVO result = await _service.RegisterAsync(dto);

            Assert.False(result.Success);
            Assert.Equal("该用户名已存在", result.Message);
            // 已存在时不应该插入，更不应该保存
            _userRepoMock.Verify(r => r.Add(It.IsAny<User>()), Times.Never);
            _userRepoMock.Verify(r => r.SaveChangesAsync(), Times.Never);
        }

        [Fact]
        public async Task RegisterAsync_昵称为空_默认使用用户名()
        {
            _userRepoMock.Setup(r => r.GetByUserNameAsync("zhangsan"))
                         .ReturnsAsync((User?)null);
            _hasherMock.Setup(h => h.HashPassword(It.IsAny<User>(), "123456"))
                       .Returns("hashed");

            RegisterDTO dto = new RegisterDTO();
            dto.UserName = "zhangsan";
            dto.Password = "123456";
            dto.ConfirmPassword = "123456";
            dto.Nickname = "";

            User? captured = null;
            _userRepoMock.Setup(r => r.Add(It.IsAny<User>()))
                         .Callback<User>(u => captured = u);

            RegisterResultVO result = await _service.RegisterAsync(dto);

            Assert.True(result.Success);
            Assert.NotNull(captured);
            Assert.Equal("zhangsan", captured!.Nickname);
        }
    }
}
