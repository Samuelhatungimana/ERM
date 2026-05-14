<%@ Page Title="" Language="C#" MasterPageFile="~/Site.Master" AutoEventWireup="true" CodeBehind="Dashboard.aspx.cs" Inherits="ERM.ERM.Dashboard" %>
<asp:Content ID="Content1" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">


    <h1>My Dashboard</h1>
    <br />
    <asp:GridView ID="RegistrationGrid" width="100%" Auto="false" AllowPaging="true" PageSize="3" GridLines="Both" cellSpacing="3" cellPaddingl="3" DataKeyNames="RegistrationID" runat="server">
        <Columns>
            <asp:HyperLinkField DataNavigateUrlFields="RegistrationID" DataNavigateUrlFormatString="View.aspx?id={0}" DataTextField="Name" HeaderText=""/>

        </Columns>
    </asp:GridView>

    <p align="center">
    <asp:Label ID="lblNoRecords" runat="server" Text="No records to show in this page" Visible="false"></asp:Label>
    
</p>


</asp:Content>
