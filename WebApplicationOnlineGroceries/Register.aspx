<%@ Page Title="" Language="C#" MasterPageFile="~/Site1.Master" AutoEventWireup="true" CodeBehind="Register.aspx.cs" Inherits="WebApplicationOnlineGroceries.Register" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
</asp:Content>

<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">

    <h3>User Registration</h3>

    <table>
        <tr>
            <td>Username:</td>
            <td>
                <asp:TextBox ID="txtUsername" runat="server" />
                <asp:RequiredFieldValidator runat="server"
                    ControlToValidate="txtUsername"
                    ErrorMessage="* Required"
                    ForeColor="Red" />
            </td>
        </tr>

        <tr>
            <td>Password:</td>
            <td>
                <asp:TextBox ID="txtPassword" runat="server" TextMode="Password" />
                <asp:RegularExpressionValidator ID="revPassword" runat="server"
                    ControlToValidate="txtPassword"
                    ValidationExpression="^(?=.*[A-Z])(?=.*[a-z])(?=.*\d)(?=.*[@$!%*?&])[A-Za-z\d@$!%*?&]{8,16}$"
                    ErrorMessage="* Password must be 8–16 characters with uppercase, lowercase, number and special character." ForeColor="Red"/>
            </td>
        </tr>

        <tr>
            <td>Confirm Password:</td>
            <td>
                <asp:TextBox ID="txtConfirm" runat="server" TextMode="Password" />
                <asp:CompareValidator runat="server"
                    ControlToValidate="txtConfirm"
                    ControlToCompare="txtPassword"
                    ErrorMessage="Passwords do not match"
                    ForeColor="Red" />
            </td>
        </tr>

        <tr>
            <td colspan="2">
                <asp:Button ID="btnRegister" runat="server"
                    Text="Register" OnClick="btnRegister_Click"/>
            </td>
        </tr>
    </table>

    <br />
    <asp:Label ID="lblMessage" runat="server" ForeColor="Green" />

</asp:Content>
