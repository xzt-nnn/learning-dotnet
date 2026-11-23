// 文件路径：/Models/Entity/Link.cs
using System;

namespace ExamDemo.Models.Entity
{
    /// <summary>系统链接实体，对应 Links 表，是实际的访问资源</summary>
    public class Link
    {
        public long Id { get; set; }
        public string LinkName { get; set; }
        public string LinkCode { get; set; }
        /// <summary>访问地址，如 /Home/Index、/Pages/Home.aspx</summary>
        public string Url { get; set; }
        public bool IsEnabled { get; set; }
        public string Remark { get; set; }
        public DateTime CreateTime { get; set; }
        public DateTime UpdateTime { get; set; }
    }
}
