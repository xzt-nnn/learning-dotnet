// 文件路径：/Services/IAuthService.cs
using ExamDemo.Models.Common;
using ExamDemo.Models.DTO;

namespace ExamDemo.Services
{
    /// <summary>认证业务：验证码、注册（登录/退出在后续步骤补充）</summary>
    public interface IAuthService
    {
        /// <summary>生成图形验证码并写入 Redis</summary>
        Result<CaptchaVO> GetCaptcha();

        /// <summary>用户注册</summary>
        /// <param name="request">注册入参</param>
        /// <param name="clientIp">客户端 IP，用于日志</param>
        /// <param name="requestUrl">请求地址，用于日志</param>
        Result Register(RegisterRequest request, string clientIp, string requestUrl);

        /// <summary>用户登录</summary>
        /// <param name="request">登录入参</param>
        /// <param name="clientIp">客户端 IP，用于失败计数、锁定与日志</param>
        /// <param name="requestUrl">请求地址，用于日志</param>
        Result<LoginVO> Login(LoginRequest request, string clientIp, string requestUrl);

        /// <summary>
        /// 作废指定验证码（一次性使用）。
        /// 参数校验失败等未进入 Register 流程的场景也要调用，避免 Redis 残留。
        /// </summary>
        void RemoveCaptcha(string captchaId);
    }
}