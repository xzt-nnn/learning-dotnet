<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="Default.aspx.cs" Inherits="UserControlStudy.Default" %>
<%@ Register Src="~/HelloCard.ascx" TagPrefix="uc" TagName="HelloCard" %>

<!DOCTYPE html>
<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    <title>学习用户控件</title>
</head>
<body>
    <form id="form1" runat="server">
        <div>
            <h3>下面嵌入用户控件</h3>
            <uc:HelloCard runat="server" CardTitle="第一张卡片" />

            <br />
            <uc:HelloCard runat="server" CardTitle="第二张卡片" />
            <uc:HelloCard ID="card1" runat="server" CardTitle="水果清单" />
            <br />
            <uc:HelloCard ID="card2" runat="server" CardTitle="蔬菜清单" />
        </div>
    </form>
</body>
</html>
