using BookDemo.Models;
using BookDemo.Models.DTO;
using BookDemo.Models.VO;
using BookDemo.Repository;
using Mapster;

namespace BookDemo.Services.Impl
{
    public class UserServiceImpl : IUserService
    {

        private readonly IUserRepository _userRepository;
        private readonly IWebHostEnvironment _webHostEnvironment;

        public UserServiceImpl(IUserRepository userRepository, IWebHostEnvironment webHostEnvironment)
        {
            _userRepository = userRepository;
            _webHostEnvironment = webHostEnvironment;
        }

        public async Task EditUser(int userId,UserEditDTO userEditDTO)
        {
            User user =await _userRepository.GetUserById(userId);
            //user = userEditDTO.Adapt<User>(); 会生成新的对象，覆盖掉原来的
            user.Nickname = userEditDTO.Nickname;
            user.Phone = userEditDTO.Phone;
            user.Email = userEditDTO.Email;
            user.UpdateTime = DateTime.Now;
            await _userRepository.SaveChangesAsync();
        }

        public async Task<UserDetailVO> getUserDetail(int id)
        {
            User? user = await _userRepository.GetUserById(id);
            if (user == null)
            {
                return new UserDetailVO();
            }
            UserDetailVO result = user.Adapt<UserDetailVO>();
            return result;
        }

        public async Task<string> UploadAvatar(int userId, IFormFile? avatarFile)
        {
            if (avatarFile == null || avatarFile.Length == 0)
            {
                return "请选择要上传的头像文件";
            }

            if (avatarFile.Length > 2 * 1024 * 1024)
            {
                return "头像大小不能超过2MB";
            }

            //获取文件格式，转小写
            string extension = Path.GetExtension(avatarFile.FileName).ToLowerInvariant();
            if (extension != ".jpg" && extension != ".jpeg" && extension != ".png" && extension != ".webp")
            {
                return "只支持 jpg、jpeg、png、webp 格式";
            }

            if (!avatarFile.ContentType.StartsWith("image/", StringComparison.OrdinalIgnoreCase))
            {
                return "文件类型不正确";
            }

            User user = await _userRepository.GetUserById(userId);
            if (user == null)
            {
                return "用户不存在";
            }
            // 拼接出头像保存文件夹的物理路径：wwwroot/uploads/avatars
            string avatarsDirectory = Path.Combine(_webHostEnvironment.WebRootPath, "uploads", "avatars");
            // 如果文件夹不存在，就创建它；已经存在也不会报错
            Directory.CreateDirectory(avatarsDirectory);

            // 生成新文件名：用户id + _ + 无横杠Guid + 后缀（.jpg/.png）
            string fileName = userId.ToString() + "_" + Guid.NewGuid().ToString("N") + extension;
            // 完整物理路径：wwwroot/uploads/avatars/xxx.png
            string fullPath = Path.Combine(avatarsDirectory, fileName);

            // 创建文件流，把上传的文件内容写入本地磁盘
            using (FileStream stream = new FileStream(fullPath, FileMode.Create))
            {
                await avatarFile.CopyToAsync(stream);
            }

            string? oldAvatarPath = user.AvatarPath;

            user.AvatarPath = "/uploads/avatars/" + fileName;
            user.UpdateTime = DateTime.Now;
            await _userRepository.SaveChangesAsync();

            // 如果用户之前有头像，就尝试删除旧头像文件
            if (!string.IsNullOrWhiteSpace(oldAvatarPath))
            {
                string oldFullPath = Path.Combine(avatarsDirectory, Path.GetFileName(oldAvatarPath));
                if (File.Exists(oldFullPath))
                {
                    File.Delete(oldFullPath);
                }
            }

            return "头像上传成功";
        }
    }
}
