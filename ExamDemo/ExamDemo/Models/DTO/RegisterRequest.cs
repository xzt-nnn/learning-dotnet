// 文件路径：/Models/DTO/RegisterRequest.cs
using System.ComponentModel.DataAnnotations;

namespace ExamDemo.Models.DTO
{
    /// <summary>注册接口入参</summary>
    public class RegisterRequest
    {
        [Required(ErrorMessage = "用户名不能为空")]
        [StringLength(20, MinimumLength = 3, ErrorMessage = "用户名长度必须为 3-20 位")]
        public string UserName { get; set; }

        [Required(ErrorMessage = "密码不能为空")]
        [RegularExpression(@"^[A-Za-z0-9_]{6,20}$", ErrorMessage = "密码必须为 6-20 位字母、数字或下划线")]
        public string Password { get; set; }

        [Required(ErrorMessage = "确认密码不能为空")]
        [Compare("Password", ErrorMessage = "两次输入的密码不一致")]
        public string ConfirmPassword { get; set; }

        [Required(ErrorMessage = "验证码标识不能为空")]
        public string CaptchaId { get; set; }

        [Required(ErrorMessage = "验证码不能为空")]
        public string CaptchaCode { get; set; }
    }
}