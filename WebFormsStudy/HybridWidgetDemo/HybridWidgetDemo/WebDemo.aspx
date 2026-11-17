<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="WebDemo.aspx.cs" Inherits="HybridWidgetDemo.WebDemo" %>
<%@ Register Src="~/WidgetControl.ascx" TagPrefix="uc" TagName="Widget" %>
<!--上面那行代码是注册用户控件 
    Register：固定指令，专门用来注册ascx用户控件
    Src="~/WidgetControl.ascx: 控件文件的路径
    TagPrefix="uc"：标签前缀，谁便起名
    TagName="Widget"：控件的名字，自己定义
    -->

<!DOCTYPE html>
<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    <title>WebForms页面调用控件接口</title>
</head>
<body>
    <form id="form1" runat="server">
        <div>
            <h3>WebForms页面</h3>
            <!-- 引入用户控件，传参数 -->
            <!--就在这个位置，把 ascx 控件渲染出来**。-->
            <uc:Widget runat="server" WidgetId="1001" />
            <!--
                1.uc:Widget:对应上面的注册：前缀uc+名字Widget
                2.runat="server":服务器控件:
                表示现在服务器上先执行这个控件的后台C#代码(WidgetControl.ascx.cs),执行玩，生成HTML在发给浏览器
                如果每家runat="server"，它就只是一段普通文本，后台代码不会跑，数据拿不到
                3.WidgetId="1001"：给控件传参数
                -->
        </div>
    </form>
</body>
</html>
