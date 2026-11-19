<%@ Page Title="Home Page" Language="C#" MasterPageFile="~/Site.Master" AutoEventWireup="true" CodeBehind="Default.aspx.cs" Inherits="WebFormsUploadDemo._Default" %>
<%@ Register Src="~/UploadImageControl.ascx" TagPrefix="uc" TagName="UploadImg" %>

<asp:Content ID="BodyContent" ContentPlaceHolderID="MainContent" runat="server">
    <!--ContentPlaceHolderID="MainContent":表明模板页-->
    <uc:UploadImg runat="server" ID="uploadCtl" />
    <h1>你好，我是子页填写模板页的h1标题</h1>
    <asp:TextBox ID="txtContent" runat="server"></asp:TextBox>
    <asp:TextBox ID="txtRemark" runat="server" TextMode="MultiLine" Rows="4"></asp:TextBox>
    <asp:TextBox ID="txtPwd" runat="server" TextMode="Password"></asp:TextBox>
    <asp:Label ID="lblMsg" runat="server" Text="提示信息"></asp:Label>
    <br />
    <asp:Button ID="btnSubmit" runat="server" Text="提交报修" OnClick="btnSubmit_Click"/>
    <br />
    <asp:LinkButton ID="lnkDel" runat="server" OnClick="lnkDel_Click">删除</asp:LinkButton>
    <br />
    <!--单选组-->
    <asp:RadioButtonList ID="rblLevel" runat="server">
        <asp:ListItem Value="普通">普通</asp:ListItem>
        <asp:ListItem Value="紧急">紧急</asp:ListItem>
    </asp:RadioButtonList>
    <!--多选组-->
    <asp:CheckBoxList ID="cblTag" runat="server">
        <asp:ListItem Value="水电">水电</asp:ListItem>
        <asp:ListItem Value="门窗">门窗</asp:ListItem>
    </asp:CheckBoxList>
    <br />
    <%--单个复选框--%>
    <asp:CheckBox ID="chkUrgent" runat="server" Text="是否加急" />
    <%--超链接--%>
    <asp:HyperLink ID="hlList" runat="server" Text="回到列表" NavigateUrl="~/RepairList.aspx"></asp:HyperLink>
    <%--图片--%>
    <asp:Image ID="imgShow" runat="server" ImageUrl="D:\UploadImages\6668d41f-b71d-4097-8946-593b12f9962e.png" AlternateText="图片"/>
    <%--文件上传--%>
    <asp:FileUpload ID="fuFile" runat="server"/>
</asp:Content>
