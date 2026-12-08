using BookDemo.Repository;
using BookDemo.Services.Impl;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Http;
using Moq;

namespace BookDemo.Tests.Services
{
    public class UserServiceTests
    {
        private readonly Mock<IUserRepository> _userRepoMock;
        private readonly UserServiceImpl _service;

        public UserServiceTests()
        {
            _userRepoMock = new Mock<IUserRepository>();
            Mock<IWebHostEnvironment> envMock = new Mock<IWebHostEnvironment>();
            envMock.Setup(e => e.WebRootPath).Returns("D:\\fake-wwwroot");
            _service = new UserServiceImpl(_userRepoMock.Object, envMock.Object);
        }

        [Fact]
        public async Task UploadAvatar_文件为空_返回提示()
        {
            string result = await _service.UploadAvatar(1, null);

            Assert.Equal("请选择要上传的头像文件", result);
        }

        [Fact]
        public async Task UploadAvatar_超过2MB_返回提示()
        {
            Mock<IFormFile> fileMock = new Mock<IFormFile>();
            fileMock.Setup(f => f.Length).Returns(3 * 1024 * 1024);
            fileMock.Setup(f => f.FileName).Returns("avatar.jpg");

            string result = await _service.UploadAvatar(1, fileMock.Object);

            Assert.Equal("头像大小不能超过2MB", result);
        }

        [Fact]
        public async Task UploadAvatar_格式不支持_返回提示()
        {
            Mock<IFormFile> fileMock = new Mock<IFormFile>();
            fileMock.Setup(f => f.Length).Returns(1024);
            fileMock.Setup(f => f.FileName).Returns("avatar.txt");

            string result = await _service.UploadAvatar(1, fileMock.Object);

            Assert.Equal("只支持 jpg、jpeg、png、webp 格式", result);
        }
    }
}
