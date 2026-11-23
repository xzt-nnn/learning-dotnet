// 文件路径：/Infrastructure/PasswordHelper.cs
using BCrypt.Net;
using System.Security.Policy;

namespace ExamDemo.Infrastructure
{
    /// <summary>BCrypt 密码哈希工具</summary>
    public static class PasswordHelper
    {
        //自带随机盐，不用你自己单独生成、存储盐值，生成出来的哈希字符串内部就包含盐 + 版本 + 工作因子
        //值越大，加密运算越慢，暴力破解难度越高
        private const int WorkFactor = 11;

        /// <summary>生成密码哈希（含盐）</summary>
        public static string Hash(string password)
        {
            return BCrypt.Net.BCrypt.HashPassword(password, WorkFactor);
        }

        /// <summary>校验明文密码与哈希是否匹配</summary>
        public static bool Verify(string password, string passwordHash)
        {
            return BCrypt.Net.BCrypt.Verify(password, passwordHash);
        }
    }
}