// 文件路径：/Models/DTO/LoginRequest.cs
using System.ComponentModel.DataAnnotations;

namespace ExamDemo.Models.DTO
{
    /// <summary>登录接口入参</summary>
    public class LoginRequest
    {
        [Required(ErrorMessage = "用户名不能为空")]
        public string UserName { get; set; }

        [Required(ErrorMessage = "密码不能为空")]
        public string Password { get; set; }

        /// <summary>验证码标识，累计失败未达 3 次时可为空</summary>
        public string CaptchaId { get; set; }

        /// <summary>验证码明文，累计失败未达 3 次时可为空</summary>
        public string CaptchaCode { get; set; }
    }
}
