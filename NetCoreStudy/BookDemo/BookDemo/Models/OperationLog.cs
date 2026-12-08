using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace BookDemo.Models
{
    [Table("OperationLogs")]
    public class OperationLog
    {
        public long Id { get; set; }

        // 允许为空：登录/注册请求在过滤器执行时 Cookie 还没签发，取不到用户名
        [MaxLength(50)]
        public string? UserName { get; set; }

        // 存控制器动作名，例如 "Book/Index"、"Account/Register"
        [Required]
        [MaxLength(200)]
        public string RequestPath { get; set; } = string.Empty;

        public DateTime CreatedAt { get; set; }
    }
}