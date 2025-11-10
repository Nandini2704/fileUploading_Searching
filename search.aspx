<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="Search.aspx.cs" Inherits="DocumentPortal.Search" %>

<!DOCTYPE html>
<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    <title>Document Search</title>
    <style>
        body {
            font-family: Arial;
            background-color: #f2f2f2;
        }
        .container {
            width: 80%;
            margin: 40px auto;
            background: white;
            padding: 20px;
            border-radius: 10px;
            box-shadow: 0 0 8px #ccc;
        }
        .btn {
            padding: 6px 12px;
            border: none;
            cursor: pointer;
            background: #0078D7;
            color: white;
            border-radius: 4px;
        }
        .btn:hover {
            background: #005fa3;
        }
        table {
            border-collapse: collapse;
            width: 100%;
        }
        th, td {
            border: 1px solid #ddd;
            padding: 6px;
        }
        th {
            background-color: #ddd;
        }
        .verify-box {
            margin-top: 20px;
            background: #eee;
            padding: 15px;
            border-radius: 8px;
        }
    </style>
</head>
<body>
    <form id="form1" runat="server">
        <div class="container">
            <h2>Document Search</h2>

            <label>Enter keyword:</label>
            <asp:TextBox ID="txtKeyword" runat="server" />
            <asp:Button ID="BtnSearch" runat="server" Text="Search" CssClass="btn" OnClick="BtnSearch_Click" />
            <br /><br />

            <asp:Label ID="lblMessage" runat="server" ForeColor="Red"></asp:Label>

            <asp:GridView ID="GridView1" runat="server" AutoGenerateColumns="False"
                OnRowCommand="GridView1_RowCommand">
                <Columns>
                    <asp:BoundField DataField="Id" HeaderText="Id" />
                    <asp:BoundField DataField="PBNo" HeaderText="PBNo" />
                    <asp:BoundField DataField="Department" HeaderText="Department" />
                    <asp:BoundField DataField="Designation" HeaderText="Designation" />
                    <asp:BoundField DataField="Name" HeaderText="Name" />
                    <asp:BoundField DataField="Description" HeaderText="Description" />
                    <asp:BoundField DataField="FileName" HeaderText="FileName" />
                    <asp:BoundField DataField="UploadedAt" HeaderText="UploadedAt" DataFormatString="{0:yyyy-MM-dd HH:mm}" />
                    <asp:TemplateField>
                        <ItemTemplate>
                            <asp:Button ID="btnDownload" runat="server" Text="Download"
                                CommandName="Download"
                                CommandArgument='<%# Container.DataItemIndex %>' CssClass="btn" />
                        </ItemTemplate>
                    </asp:TemplateField>
                </Columns>
            </asp:GridView>

            <!-- Verification -->
            <asp:Panel ID="pnlVerify" runat="server" Visible="false" CssClass="verify-box">
                <h4>Verify to Download</h4>
                <label>Enter PBNo:</label>
                <asp:TextBox ID="txtVerifyPBNo" runat="server" /><br /><br />
                <label>Or Enter Designation:</label>
                <asp:TextBox ID="txtVerifyDesignation" runat="server" /><br /><br />
                <asp:Button ID="btnVerify" runat="server" Text="Verify & Download" CssClass="btn" OnClick="btnVerify_Click" />
                <asp:Label ID="lblVerifyMessage" runat="server" ForeColor="Red"></asp:Label>
            </asp:Panel>

            <asp:HiddenField ID="hdnRowIndex" runat="server" />
        </div>
    </form>
</body>
</html>
