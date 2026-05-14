<%@ Page Title="" Language="C#" MasterPageFile="~/Site.Master" AutoEventWireup="true" CodeBehind="Delete.aspx.cs" Inherits="ERM.ERM.Manage.Delete" %>
<asp:Content ID="Content1" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">

    <h1>Delete Registration</h1>
    <br />

    <asp:Panel ID="ErrorPannel"  Visible="false"  runat="server">
        <div class="alert alert-danger" role ="alert">
            <b>Error: </b> 
            <asp:Label ID="ErrorMessage" runat="server"></asp:Label>

        </div>


    </asp:Panel>

    <p>If you are <b>ABSOLUTELY POSITIVE</b> that you want to <b>DELETE</b> this registration from the data base confirm your action below</p>

    <p>
        <asp:CheckBox ID="chkConfirm" Text="&nbsp; Yes I am sure I want to remove this record" runat="server" />

    </p>
    <p>
        <asp:Button ID="btnDelete" CssClass="btn btn-danger" runat="server" Text="DELETE" OnClick="btnDelete_Click" /> &nbsp;&nbsp; <asp:LinkButton ID="btnCancel" runat="server" OnClick="btnCancel_Click">CANCEL</asp:LinkButton>
    </p>

</asp:Content>
