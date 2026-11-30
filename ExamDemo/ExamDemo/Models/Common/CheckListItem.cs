// 文件路径：/Models/Common/CheckListItem.cs
namespace ExamDemo.Models.Common
{
    /// <summary>多选列表中的一项</summary>
    public class CheckListItem
    {
        /// <summary>提交值</summary>
        public long Value { get; set; }

        /// <summary>显示文本</summary>
        public string Text { get; set; }

        /// <summary>是否已勾选</summary>
        public bool Checked { get; set; }
    }
}
