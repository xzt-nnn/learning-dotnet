using LibraryDemo.Models;

namespace LibraryDemo.Services
{
    public interface IAuthService
    {
        /// <summary>
        /// 校验用户名密码。成功返回用户，失败返回 null。
        /// 不区分"用户不存在"和"密码错误"，避免被枚举账号。
        /// </summary>
        AdminUser Authenticate(string userName, string password);
    }
}