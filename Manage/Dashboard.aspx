<%@ Page Title="" Language="C#" MasterPageFile="~/Site.Master" AutoEventWireup="true" CodeBehind="Dashboard.aspx.cs" Inherits="ERM.Manage.Dashboard" %>
<asp:Content ID="MyContent" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">

    <h1>Manage Dashboard</h1>
    <br />
    <asp:GridView  ID="RegistrationGrid" width="100%" Auto="false" AllowPaging="true" PageSize="3" GridLines="Both" cellSpacing="3" cellPaddingl="3" DataKeyNames="RegistrationID" runat="server" OnPageIndexChanging="RegistrationGrid_PageIndexChanging">
        <Columns>
            <asp:HyperLinkField DataNavigateUrlFields ="RegistrationId" DataNavigateUrlFormatString="view.aspx?id={0}" DataTextField="Name"
        </Columns>
    </asp:GridView>
    <p align="center">
        <asp:Label ID="lblNoRecords" runat="server" Text="No records to show in this page" Visible="false"></asp:Label>
        
    </p>
  

</asp:Content>
