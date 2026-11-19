using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Web;

namespace LibraryDemo.ViewModels
{
    public class DemoBindVm
    {
        [Required(ErrorMessage ="请输入名称")]
        [Display(Name ="名称")]
        public string Name { get; set; }

        [Range(1,100,ErrorMessage ="年龄必须咋1到120之间")]
        [Display(Name ="年龄")]
        public int Age { get; set; }

        public List<DemoItemVm> Items { get; set; } 
    }
}