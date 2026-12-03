using System.ComponentModel.DataAnnotations;

namespace BookDemo.Models.DTO
{
    public class RegisterDTO
    {
        [Length(3,20, ErrorMessage = "用户名长度必须在3到20个字符之间")]
        [Required(ErrorMessage = "用户名不能为空")]
        public string UserName { get; set; }=string.Empty;


        [Length(6,20, ErrorMessage = "密码长度必须在6到20个字符之间")]
        [Required(ErrorMessage = "密码不能为空")]
        public string Password { get; set; }=string.Empty;


        [Required(ErrorMessage = "确认密码不能为空")]
        [Compare("Password", ErrorMessage = "两次输入的密码不一致")]
        public string ConfirmPassword { get; set; } = string.Empty;


        [MaxLength(50, ErrorMessage = "昵称长度不能超过50个字符")]
        public string? Nickname { get; set; }=string.Empty;
    }
}
