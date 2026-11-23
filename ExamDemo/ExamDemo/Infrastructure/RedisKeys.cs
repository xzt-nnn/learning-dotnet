// 文件路径：/Infrastructure/RedisKeys.cs
namespace ExamDemo.Infrastructure
{
    /// <summary>
    /// Redis Key 统一定义，格式与文档 4.1 保持一致。
    /// 所有缓存 Key 统一通过本类生成，禁止在业务代码中硬编码字符串。
    /// 注意：用户登录态由 FormsAuthentication Cookie 管理，不存 Redis。
    /// </summary>
    public static class RedisKeys
    {
        /// <summary>图形验证码前缀，完整 Key：captcha:{captchaId}，value 为 4 位明文</summary>
        public const string CaptchaPrefix = "captcha:";

        /// <summary>登录失败计数前缀，完整 Key：login:fail:{userName}:{clientIp}，value 为次数</summary>
        public const string LoginFailPrefix = "login:fail:";

        /// <summary>账号 IP 锁定前缀，完整 Key：login:lock:{userName}:{clientIp}，存在即锁定</summary>
        public const string LoginLockPrefix = "login:lock:";

        /// <summary>图形验证码 Key</summary>
        public static string Captcha(string captchaId)
        {
            return CaptchaPrefix + captchaId;
        }

        /// <summary>登录失败计数 Key（账号 + IP 维度）</summary>
        public static string LoginFail(string userName, string clientIp)
        {
            return LoginFailPrefix + userName + ":" + clientIp;
        }

        /// <summary>账号 IP 锁定 Key（账号 + IP 维度）</summary>
        public static string LoginLock(string userName, string clientIp)
        {
            return LoginLockPrefix + userName + ":" + clientIp;
        }
    }
}
