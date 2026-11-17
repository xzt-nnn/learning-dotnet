using System;
using System.Collections.Generic;

namespace UserControlStudy
{
    //所有用户控件后台类，都要继承 `System.Web.UI.UserControl`
    public partial class HelloCard : System.Web.UI.UserControl
    {
        // 对外公开两个属性，给外面的aspx页面传参数
        public string CardTitle { get; set; }
        //public string CardMessage { get; set; }
        public List<string> ItemList { 
            get 
            {
                if (ViewState["ItemList"] == null)
                    return null;
                return ViewState["ItemList"] as List<string>;
            } 
            set 
            {
                ViewState["ItemList"] = value;
            } 
        }

        protected void Page_Load(object sender, EventArgs e)
        {
            // 页面加载的时候，把属性赋值给页面上的Literal控件
            litTitle.Text = CardTitle;
            //litMsg.Text = CardMessage;
            if (ItemList != null)
            {
                rptList.DataSource = ItemList;
                rptList.DataBind();
            }
        }

        protected void btnChange_Click(object sender,EventArgs e)
        {
            litTitle.Text = "标题已经被按钮修改了";
        }
    }
}
