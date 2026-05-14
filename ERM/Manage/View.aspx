<%@ Page Title="" Language="C#" MasterPageFile="~/Site.Master" AutoEventWireup="true" CodeBehind="View.aspx.cs" Inherits="ERM.ERM.Manage.View" %>
<asp:Content ID="Content1" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">

    <h1>View Registration</h1>
    <br />

    
    <!--#NAME & EMAIL# -->

    <div class ="container-fluid">
        <div class=" row">
            <div class="col-6">
                <table>
                    <tr>
                        <td>

                            <asp:Label ID="lblFirstName" runat="server"/>
                            <asp:Label ID="lblLastName" runat="server"/>
                      
                        </td>
                    </tr>
                    
                </table>
            </div>
            <div class="col-6">
                <table>
                   
                    <tr>
                        <td>
                             <asp:Label ID="lblEmail" runat="server"/>
                           
                        </td>
                    </tr>
                    
                </table>
            </div>
        </div>
    </div>
   

    <!--#RATE #-->

    <h2>Symposium Rate</h2>
    <div class="containerx-fluid">
        <div class="row">
            <div class="col-12">
                <asp:Label ID="lblRate" runat="server"/>
            </div>
        </div>
    </div>
    <br />
    <!-- # Lunch-->

    <h2> Lunch Option</h2>
    <br />
    <p> The following option was requested:</p>

    <asp:Label ID="lblLunch" runat="server"/>
    <br />
    <!-- #ACCESSIBILTY#-->
    <h2>Accessibility options</h2>
    <br />
    <p>The following accomodation(s)/service(s) were requested:</p>


    <div class="container-fluid">
        <div class="row">
            <p>Audio Assistance: <asp:Label ID="lblAudio" runat="server"></asp:Label> </p>
            <p>Visual Assistance: <asp:Label ID="lblMobile" runat="server"></asp:Label> </p>
            <p>Mobile Assistance: <asp:Label ID="lblVisual" runat="server"></asp:Label> </p>

        </div>
    </div>
    <br />
    <p>
        <asp:Button ID="btnEdit" runat="server" CssClass="btn btn-dark" Text="EDIT" OnClick="btnEdit_Click" /> &nbsp;&nbsp;
        <asp:Button ID="btnDelete" runat="server" CssClass="btn btn-danger" Text="DELETE" OnClick="btnDelete_Click" />&nbsp;&nbsp;
        <asp:LinkButton ID="btnCancel" runat="server" OnClick="btnCancel_Click">CANCEL</asp:LinkButton>

    </p>

</asp:Content>
