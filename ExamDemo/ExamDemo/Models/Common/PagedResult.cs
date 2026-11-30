// 文件路径：/Models/Common/PagedResult.cs
using System.Collections.Generic;

namespace ExamDemo.Models.Common
{
    /// <summary>分页查询结果</summary>
    public class PagedResult<T>
    {
        public PagedResult()
        {
            Items = new List<T>();
        }

        /// <summary>当前页数据</summary>
        public IList<T> Items { get; set; }

        /// <summary>符合条件的总记录数</summary>
        public int TotalCount { get; set; }

        /// <summary>当前页码，从 1 开始</summary>
        public int PageIndex { get; set; }

        /// <summary>每页条数</summary>
        public int PageSize { get; set; }

        /// <summary>总页数</summary>
        public int TotalPages
        {
            get
            {
                if (PageSize <= 0)
                {
                    return 0;
                }

                return (TotalCount + PageSize - 1) / PageSize;
            }
        }
    }
}
