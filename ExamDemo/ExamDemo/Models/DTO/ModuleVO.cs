// 文件路径：/Models/DTO/ModuleVO.cs
using System.Collections.Generic;

namespace ExamDemo.Models.DTO
{
    /// <summary>模块树节点，供首页菜单等展示使用</summary>
    public class ModuleVO
    {
        public long Id { get; set; }
        public string ModuleName { get; set; }
        public string ModuleCode { get; set; }
        public long? ParentId { get; set; }
        public int Sort { get; set; }
        public List<ModuleVO> Children { get; set; }

        public ModuleVO()
        {
            Children = new List<ModuleVO>();
        }
    }
}
