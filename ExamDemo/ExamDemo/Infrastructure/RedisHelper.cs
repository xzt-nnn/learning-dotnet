// 文件路径：/Infrastructure/RedisHelper.cs
using System;
using System.Configuration;
using StackExchange.Redis;

namespace ExamDemo.Infrastructure
{
    /// <summary>基于 StackExchange.Redis 的缓存实现，全局单例复用连接</summary>
    public class RedisHelper : IRedisHelper
    {
        private static readonly Lazy<ConnectionMultiplexer> LazyConnection =
            new Lazy<ConnectionMultiplexer>(CreateConnection);

        //private static ConnectionMultiplexer CreateConnection()
        //{
        //    var connectionString = ConfigurationManager.AppSettings["RedisConnection"];
        //    var options = ConfigurationOptions.Parse(connectionString);
        //    // Redis 未启动时不立刻抛异常，由具体操作抛出，便于给出统一提示
        //    options.AbortOnConnectFail = false;
        //    return ConnectionMultiplexer.Connect(options);
        //}

        private static ConnectionMultiplexer CreateConnection()
        {
            // 读取 connectionStrings 节点下 RedisConn
            var connectionString = ConfigurationManager.ConnectionStrings["RedisConn"].ConnectionString;
            var options = ConfigurationOptions.Parse(connectionString);
            options.AbortOnConnectFail = false;
            return ConnectionMultiplexer.Connect(options);
        }

        private static IDatabase Database
        {
            get { return LazyConnection.Value.GetDatabase(); }
        }

        public void Set(string key, string value, TimeSpan expiry)
        {
            Database.StringSet(key, value, expiry);
        }

        public string Get(string key)
        {
            var value = Database.StringGet(key);
            return value.HasValue ? value.ToString() : null;
        }

        public bool Delete(string key)
        {
            return Database.KeyDelete(key);
        }

        public long Increment(string key, TimeSpan expiry)
        {
            // INCR 是原子操作，同时刷新 TTL 形成 15 分钟滑动窗口
            var value = Database.StringIncrement(key);
            Database.KeyExpire(key, expiry);
            return value;
        }
    }
}