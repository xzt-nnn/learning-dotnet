using HybridWidgetDemo.Models;
using HybridWidgetDemo.Services;
using System;

namespace HybridWidgetDemo
{
    public partial class WidgetControl : System.Web.UI.UserControl
    {
        // 对外暴露属性，页面传参数进来
        public int WidgetId { get; set; }

        private readonly IUserWidgetService _svc = new UserWidgetService();

        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                WidgetInfoModel model = _svc.GetWidgetData(WidgetId);
                litTitle.Text = model.Title;
                litCount.Text = model.Count.ToString();
                rptItems.DataSource = model.Items;
                rptItems.DataBind();
            }
        }
    }
}
