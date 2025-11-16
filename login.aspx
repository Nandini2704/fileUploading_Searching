<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="login.aspx.cs" Inherits="trail.login" %>

<!DOCTYPE html>
<html>
<head runat="server">
    <title>Login</title>
</head>
<body>
    <form id="form1" runat="server">

        <h2>Enter Designation</h2>

        <asp:TextBox ID="txtDesignation" runat="server" />
        <asp:Button ID="BtnLogin" runat="server" Text="Login" OnClick="BtnLogin_Click" />

        <asp:Label ID="lblMessage" runat="server" ForeColor="Red"></asp:Label>

    </form>
</body>
</html>
