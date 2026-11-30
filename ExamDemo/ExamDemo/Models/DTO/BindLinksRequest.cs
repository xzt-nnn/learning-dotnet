using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace ExamDemo.Models.DTO
{
    public class BindLinksRequest
    {
        public long ModuleId { get; set; }

        /// <summary>链接主键集合，逗号分隔（如 "1,2,3"）</summary>
        public string LinkIds { get; set; }
    }
}