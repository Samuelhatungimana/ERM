<%@ Page Title="" Language="C#" MasterPageFile="~/Site.Master" AutoEventWireup="true" CodeBehind="Registration.aspx.cs" Inherits="ERM.ERM.Registration" %>
<asp:Content ID="Registration" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">
    <asp:Panel ID="ErrorPanel" Visible="false" runat="server">
        <div class="Alert alert-danger" role="alert">
            <b>Error:</b>
            <asp:Label ID="ErrorMessage" runat="server"></asp:Label>
        </div>
    </asp:Panel>
    <h1>Symposium  Registration Page</h1>

    <!--#NAME# -->

    <div class ="container-fluid">
        <div class=" row">
            <div class="col-6">
                <table>
                     <tr>
                        <td>
                            <span class="field-label">First Name</span>
                            <span class="red">*</span>
       
                        </td>
                    </tr>
                    <tr>
                        <td>
                            <asp:TextBox ID="txtFirstName" Width="425" MaxLength="25" runat="server"></asp:TextBox>
                            
                        </td>
                    </tr>
                    
                </table>
            </div>
            <div class="col-6">
                <table>
                    <tr>
                        <td>
                             <span class="field-label">Last Name</span>
                            <span  class="red">*</span>
                        </td>
                    </tr>
                    <tr>
                        <td>
                            <asp:TextBox ID="txtLastName"  Width="425" MaxLength="25" runat="server"></asp:TextBox>
                        </td>
                    </tr>
                    

                </table>
            </div>
        </div>
    </div>
    <!--# Email #-->
    <br />

    <div class ="container-fluid">
    <div class=" row">
        <div class="col-6">
            <table>
                 <tr>
                    <td>
                        <span class="field-label">Email</span>
                        <span class="red">*</span>
   
                    </td>
                </tr>
                <tr>
                    <td>
                        <asp:TextBox ID="txtEmail" TextMode="Email" Width="425" MaxLength="100" runat="server"></asp:TextBox>
                        
                    </td>
                </tr>
                
            </table>
        </div>
        <div class="col-6">
            <table>
                <tr>
                    <td>
                         <span class="field-label">Confirm Email</span>
                        <span  class="red">*</span>
                    </td>
                </tr>
                <tr>
                    <td>
                        <asp:TextBox ID="txtConfirmEmail" TextMode="Email" Width="425" MaxLength="100" runat="server"></asp:TextBox>
                    </td>
                </tr>
                

            </table>
        </div>
    </div>
</div>
    <br />

    <!--#RATE #-->

    <h2>Symposium Rate</h2>
    <div class="containerx-fluid">
        <div class="row">
            <div class="col-12">
                <asp:DropDownList ID="lstRate" Width="425px" runat="server">
                    <asp:ListItem Selected="True" Value="NULL">[select a Rate]</asp:ListItem>
                    <asp:ListItem Value="M">CAS,CIA,SOA Member</asp:ListItem>
                    <asp:ListItem Value="N">Non-Member</asp:ListItem>
                    <asp:ListItem Value="W">Due Waiver Fee</asp:ListItem>
                </asp:DropDownList>
            </div>
        </div>
    </div>
    <br />
    <!-- # Lunch-->

    <h2> Lunch Option</h2>
    <br />
    <p> I request the following options</p>

    <div class="container-fluid">
        <div class="row">
            <div class="col-12">
                <asp:RadioButton ID="optRegular" GroupName="Lunch" Text="&nbsp;Regular" runat="server" />&nbsp;&nbsp;
                <asp:RadioButton ID="optKosher" GroupName="Lunch" Text="&nbsp;Kosher" runat="server" />&nbsp;&nbsp;
                <asp:RadioButton ID="optVegeterian" GroupName="Lunch" Text="&nbsp;Vegeterian" runat="server" />&nbsp;&nbsp;
                <asp:RadioButton ID="optVegan" GroupName="Lunch" Text="&nbsp;Vegan" runat="server" />&nbsp;&nbsp;
                <asp:RadioButton ID="optFruit" GroupName="Lunch" Text="&nbsp;Fruit" runat="server" />&nbsp;&nbsp;
                <asp:RadioButton ID="optGlutenFree" GroupName="Lunch" Text="&nbsp;Gluten Free" runat="server" />&nbsp;&nbsp;
                <asp:RadioButton ID="optLactoseFree" GroupName="Lunch" Text="&nbsp;Lactose Free" runat="server" />
            </div>
        </div>
    </div>
    <br />
    <!-- #ACCESSIBILTY#-->
    <h2>Accessibility options</h2>
    <br />
    <p>I request the following accomodation(s) services:</p>

    <div class="container-fluid">
        <div class="row">
            <div class="col-12">
                <asp:CheckBox ID="chkAudio" Text="&nbsp;Audio Assistance" runat="server" />
                <asp:CheckBox ID="chkVisual" Text="&nbsp;Visual Assistance" runat="server" />
                <asp:CheckBox ID="chkMobile" Text="&nbsp;Mobile Assistance" runat="server" />

            </div>
        </div>
    </div>
    
    <br />
    <p>
        <asp:Button ID="cmdSubmit" CssClass="btn btn-dark" runat="server" Text="SUBMIT" OnClick="cmdSubmit_Click" />
        <asp:LinkButton ID="btnCancel" OnClick="btnCancel_Click" runat="server" Text="&nbsp;&nbsp;CANCEL"></asp:LinkButton>
    </p>





</asp:Content>
