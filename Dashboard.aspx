<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="Dashboard.aspx.cs" Inherits="DocumentPortal.Dashboard" %>

<!DOCTYPE html>
<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    <title>Dashboard - File Search</title>
    <style>
        body { font-family: Arial; margin: 30px; }
        .search-box { margin-bottom: 20px; }
        .btn { padding: 6px 12px; background: #007bff; color: white; border: none; cursor: pointer; }
        .btn:hover { background: #0056b3; }
        .msg { color: red; margin-top: 10px; }
    </style>
</head>
<body>
    <form id="form1" runat="server">
        <div class="search-box">
            <asp:TextBox ID="txtSearch" runat="server" Width="250px" Placeholder="Search by Description"></asp:TextBox>
            <asp:Button ID="btnSearch" runat="server" Text="Search" CssClass="btn" OnClick="btnSearch_Click" />
            <asp:Label ID="lblMessage" runat="server" CssClass="msg"></asp:Label>
        </div>

        <asp:GridView ID="GridViewFiles" runat="server" AutoGenerateColumns="False" BorderWidth="1"
            CellPadding="5" GridLines="Both">
            <Columns>
                
                <asp:BoundField DataField="FileName" HeaderText="File Name" />
                <asp:BoundField DataField="Description" HeaderText="Description" />
                <asp:HyperLinkField DataNavigateUrlFields="FilePath" HeaderText="Download"
                    Text="Download" />
            </Columns>
        </asp:GridView>
    </form>
</body>
</html>
