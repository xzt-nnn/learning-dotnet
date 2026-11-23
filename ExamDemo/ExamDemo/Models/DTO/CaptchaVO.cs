// 文件路径：/Models/DTO/CaptchaVO.cs
namespace ExamDemo.Models.DTO
{
    /// <summary>验证码出参</summary>
    public class CaptchaVO
    {
        /// <summary>验证码唯一标识（GUID）</summary>
        public string CaptchaId { get; set; }

        /// <summary>PNG 图片 Base64，不含 data:image/png;base64, 前缀</summary>
        public string ImageBase64 { get; set; }
    }
}