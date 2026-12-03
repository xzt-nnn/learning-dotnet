using System.ComponentModel.DataAnnotations;

namespace SecondCoreDemo.Models
{
    // 登录接口的入参对象，替代零散的 userName / password / returnUrl 参数
    public class LoginRequest
    {
        [Required(ErrorMessage = "请输入用户名")]
        [Display(Name = "用户名")]
        public string UserName { get; set; } = string.Empty;

        [Required(ErrorMessage = "请输入密码")]
        [DataType(DataType.Password)]
        [Display(Name = "密码")]
        public string Password { get; set; } = string.Empty;

        // 登录前的原始访问地址，登录成功后跳回
        public string? ReturnUrl { get; set; }
    }
}
