<%@ Page Title="" Language="C#" MasterPageFile="~/Site.Master" AutoEventWireup="true" CodeBehind="Login.aspx.cs" Inherits="ERM.ERM.Login" %>
<asp:Content ID="Content1" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">
    <table align ="center">
        <tr>
            <td>Username:</td>
            <td width="15">&nbsp;</td>
            <td>
                <asp:TextBox ID="txtUsername" runat="server"></asp:TextBox>

            </td>
        </tr>
        <tr>
            <td>Password:</td>
            <td width="15">&nbsp;</td>
            <td>
                <asp:TextBox ID="txtPassword" runat="server" TextMode="Password"></asp:TextBox>
            </td>
        </tr>
        <tr>
            <td></td>
            <td></td>
            <td>
                <asp:Button ID="cmdLogin" runat="server" Text="LOGIN" OnClick="cmdLogin_Click"/>
            </td>
        </tr>
    </table>


    
    <p>
        <asp:Label ID="lblHash" runat="server"></asp:Label>
    </p>
    <p>
        <asp:Button ID="cmdHash" runat="server" Text="CLICK ME" OnClick="cmdHash_Click1"/>
    </p>
       
</asp:Content>
