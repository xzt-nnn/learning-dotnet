using System.ComponentModel.DataAnnotations;

namespace LibraryDemo.ViewModels
{
    public class LoginVm
    {
        [Required(ErrorMessage = "请输入用户名")]
        [Display(Name = "用户名")]
        public string UserName { get; set; }

        [Required(ErrorMessage = "请输入密码")]
        [DataType(DataType.Password)]
        [Display(Name = "密码")]
        public string Password { get; set; }

        [Display(Name = "记住我")]
        public bool RememberMe { get; set; }

        // 登录成功后跳回的地址，由查询字符串带过来
        public string ReturnUrl { get; set; }
    }
}