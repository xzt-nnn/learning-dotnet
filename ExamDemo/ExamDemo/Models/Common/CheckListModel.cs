// 文件路径：/Models/Common/CheckListModel.cs
using System.Collections.Generic;

namespace ExamDemo.Models.Common
{
    /// <summary>多选列表控件模型，供 /Views/Shared/_CheckList.ascx 使用</summary>
    public class CheckListModel
    {
        /// <summary>候选项</summary>
        public IList<CheckListItem> Items { get; set; }

        /// <summary>应用到 checkbox 的 class，供页面脚本收集勾选值</summary>
        public string CssClass { get; set; }

        /// <summary>checkbox 的 id 前缀，保证同页多个列表不冲突</summary>
        public string IdPrefix { get; set; }

        /// <summary>无数据时的提示文案</summary>
        public string EmptyText { get; set; }
    }
}
