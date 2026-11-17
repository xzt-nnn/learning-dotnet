<%@ Page Title="Home Page" Language="C#" MasterPageFile="~/Site.Master" AutoEventWireup="true" CodeBehind="Default.aspx.cs" Inherits="WebFormsUploadDemo._Default" %>
<%@ Register Src="~/UploadImageControl.ascx" TagPrefix="uc" TagName="UploadImg" %>

<asp:Content ID="BodyContent" ContentPlaceHolderID="MainContent" runat="server">
    <uc:UploadImg runat="server" ID="uploadCtl" />
</asp:Content>
