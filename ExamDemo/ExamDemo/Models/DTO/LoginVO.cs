// 文件路径：/Models/DTO/LoginVO.cs
namespace ExamDemo.Models.DTO
{
    /// <summary>登录结果</summary>
    public class LoginVO
    {
        /// <summary>是否需要图形验证码（累计失败 ≥3 次后为 true）</summary>
        public bool NeedCaptcha { get; set; }

        public long UserId { get; set; }

        public string UserName { get; set; }

        /// <summary>登录成功后的跳转地址</summary>
        public string RedirectUrl { get; set; }
    }
}
