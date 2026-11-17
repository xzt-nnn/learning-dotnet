using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace UserControlStudy
{
    public partial class Default : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                // 给第一个控件准备水果列表
                List<string> fruitList = new List<string>()
                {
                    "苹果",
                    "香蕉",
                    "橙子"
                };
                card1.ItemList = fruitList;

                // 给第二个控件准备蔬菜列表
                List<string> vegList = new List<string>()
                {
                    "白菜",
                    "萝卜",
                    "土豆"
                };
                card2.ItemList = vegList;
            }
        }
    }
}