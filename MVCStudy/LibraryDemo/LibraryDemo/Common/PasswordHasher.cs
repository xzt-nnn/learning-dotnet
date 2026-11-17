using System;
using System.Security.Cryptography;

namespace LibraryDemo.Common
{
    /// <summary>
    /// PBKDF2 密码哈希：只存哈希和盐，不存明文
    /// </summary>
    public static class PasswordHasher
    {
        private const int Iterations = 100000;   // 迭代次数，越高越慢越安全
        private const int SaltSize = 16;
        private const int KeySize = 32;

        /// <summary>生成 "迭代次数.盐.哈希" 格式的字符串，用于存库</summary>
        public static string Hash(string password)
        {
            var salt = new byte[SaltSize];
            using (var rng = RandomNumberGenerator.Create())
            {
                rng.GetBytes(salt);
            }

            var key = Derive(password, salt, Iterations);

            return Iterations + "." + Convert.ToBase64String(salt) + "." + Convert.ToBase64String(key);
        }

        /// <summary>校验密码是否匹配已存的哈希</summary>
        public static bool Verify(string password, string stored)
        {
            if (string.IsNullOrEmpty(password) || string.IsNullOrEmpty(stored)) return false;

            var parts = stored.Split('.');
            if (parts.Length != 3) return false;

            int iterations;
            if (!int.TryParse(parts[0], out iterations) || iterations <= 0) return false;

            byte[] salt, expected;
            try
            {
                salt = Convert.FromBase64String(parts[1]);
                expected = Convert.FromBase64String(parts[2]);
            }
            catch (FormatException)
            {
                return false;   // 库里数据损坏，当作校验失败
            }

            var actual = Derive(password, salt, iterations);
            if (actual.Length != expected.Length) return false;

            // 固定时间比较：不因为提前发现不同就 return，避免时序攻击
            int diff = 0;
            for (int i = 0; i < actual.Length; i++)
            {
                diff |= actual[i] ^ expected[i];
            }
            return diff == 0;
        }

        private static byte[] Derive(string password, byte[] salt, int iterations)
        {
            // 项目是 .NET 4.8，可用 SHA256 版本的重载
            using (var pbkdf2 = new Rfc2898DeriveBytes(password, salt, iterations, HashAlgorithmName.SHA256))
            {
                return pbkdf2.GetBytes(KeySize);
            }
        }
    }
}