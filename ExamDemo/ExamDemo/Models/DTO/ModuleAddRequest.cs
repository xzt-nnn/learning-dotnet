using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Web;

namespace ExamDemo.Models.DTO
{
    public class ModuleAddRequest
    {
        [Required(ErrorMessage ="模块名称不能为空")]
        [StringLength(100,ErrorMessage ="模块名称不能超过100个字")]
        public string ModuleName { get; set; }

        [StringLength(500,ErrorMessage ="备注不能超过500个字符")]
        public string Remark { get; set; }
    }
}