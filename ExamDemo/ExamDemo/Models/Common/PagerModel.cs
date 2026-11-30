// 文件路径：/Models/Common/PagerModel.cs
namespace ExamDemo.Models.Common
{
    /// <summary>分页条控件模型，供 /Views/Shared/_AdminPager.ascx 使用</summary>
    public class PagerModel
    {
        /// <summary>当前页码，从 1 开始</summary>
        public int PageIndex { get; set; }

        /// <summary>每页条数</summary>
        public int PageSize { get; set; }

        /// <summary>总页数</summary>
        public int TotalPages { get; set; }

        /// <summary>总记录数</summary>
        public int TotalCount { get; set; }

        /// <summary>列表页的 action 名，如 Index</summary>
        public string Action { get; set; }

        /// <summary>列表页的控制器名，如 Module</summary>
        public string Controller { get; set; }
    }
}
