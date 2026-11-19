using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Web;

namespace LibraryDemo.ViewModels
{
    public class DemoItemVm
    {
        [Display(Name ="标题")]
        public string Title { get; set; }

        [Display(Name ="数量")]
        public int Qty { get; set; }
    }
}