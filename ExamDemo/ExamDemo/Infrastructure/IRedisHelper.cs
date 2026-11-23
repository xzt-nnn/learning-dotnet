// 文件路径：/Infrastructure/IRedisHelper.cs
using System;

namespace ExamDemo.Infrastructure
{
    /// <summary>Redis 缓存服务抽象</summary>
    public interface IRedisHelper
    {
        /// <summary>写入字符串并设置过期时间</summary>
        void Set(string key, string value, TimeSpan expiry);

        /// <summary>读取字符串，不存在返回 null</summary>
        string Get(string key);

        /// <summary>删除键，返回是否删除成功</summary>
        bool Delete(string key);

        /// <summary>自增并刷新过期时间（用于登录失败计数）</summary>
        long Increment(string key, TimeSpan expiry);
    }
}