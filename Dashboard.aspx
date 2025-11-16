<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="Dashboard.aspx.cs" Inherits="trail.Dashboard" %>

<!DOCTYPE html>
<html>
<head runat="server">
    <title>Dashboard</title>
</head>
<body>
    <form id="form1" runat="server">

        <h2>Your Documents</h2>

        <asp:Repeater ID="rptFiles" runat="server" OnItemCommand="rptFiles_ItemCommand">
            <ItemTemplate>
                <div style="border:1px solid gray; padding:10px; margin-bottom:10px;">
                    <strong>Description:</strong> <%# Eval("Description") %> <br />
                    <strong>File:</strong> <%# Eval("FileName") %>

                    <asp:LinkButton 
                        ID="btnDownload"
                        runat="server"
                        Text="Download"
                        CommandName="Download"
                        CommandArgument='<%# Eval("FileName") %>'
                        Style="margin-left:20px;" />
                </div>
            </ItemTemplate>
        </asp:Repeater>

        <br /><br />

        <a href="Upload.aspx">Upload New File</a>

    </form>
</body>
</html>
