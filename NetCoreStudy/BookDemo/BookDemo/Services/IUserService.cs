using BookDemo.Models.DTO;
using BookDemo.Models.VO;

namespace BookDemo.Services
{
    public interface IUserService
    {
        Task<UserDetailVO> getUserDetail(int id);

        Task EditUser(int userId,UserEditDTO userEditDTO);

        Task<string> UploadAvatar(int userId, IFormFile? avatarFile);
    }
}
