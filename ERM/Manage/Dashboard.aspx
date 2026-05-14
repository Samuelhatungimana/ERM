<%@ Page Title="" Language="C#" MasterPageFile="~/Site.Master" AutoEventWireup="true" CodeBehind="Dashboard.aspx.cs" Inherits="ERM.ERM.Manage.Dashboard" %>
<asp:Content ID="MyContent" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">

    <h1>Manage Dashboard</h1>
    <br />

    <asp:GridView ID="RegistrationGrid" CssClass="table table-striped table-sm" Width ="100%" AutoGenerateColumns="false" AllowPaging="true" PageSize="3" GridLines="Both" CellSpacing="3" CellPadding="3" DataKeyNames="RegistrationID" runat="server" OnPageIndexChanging="RegistrationGrid_PageIndexChanging">
        <Columns>
            <asp:HyperLinkField DataNavigateUrlFields="RegistrationID"
                DataNavigateUrlFormatString="View.aspx?id={0}" DataTextField="Name" 
                HeaderText="Registration Name" ItemStyle-Width="85%" />
            <asp:BoundField DataField="DateTimeCreated" HeaderText="Registration Date" ItemStyle-Width="15%" ItemStyle-HorizontalAlign="Center" />
            
        </Columns>
        
    </asp:GridView>
    <p align="center">
        <asp:Label ID="lblNoRecords" runat="server" Text="No results to show in this view" Visible="false"></asp:Label>
        
    </p>

   
</asp:Content>
