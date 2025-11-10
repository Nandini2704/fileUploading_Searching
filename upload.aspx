<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="upload.aspx.cs" Inherits="DocumentPortal.upload" %>

<!DOCTYPE html>
<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    <title>Document Upload Portal</title>
    <style>
        /* Overall Page */
        body {
            font-family: 'Segoe UI', Arial, sans-serif;
            background-color: #f0f2f5;
            margin: 0;
            padding: 0;
        }

        /* Centered Container */
        .container {
            background: #ffffff;
            padding: 30px 40px;
            border-radius: 12px;
            width: 450px;
            margin: 60px auto;
            box-shadow: 0 0 15px rgba(0, 0, 0, 0.15);
        }

        h2 {
            text-align: center;
            color: #333333;
            margin-bottom: 25px;
        }

        /* Labels and Inputs */
        label {
            display: block;
            font-weight: 600;
            color: #444;
            margin-top: 15px;
            margin-bottom: 5px;
        }

        input[type="text"],
        textarea,
        input[type="file"] {
            width: 100%;
            padding: 8px 10px;
            border: 1px solid #ccc;
            border-radius: 6px;
            box-sizing: border-box;
            font-size: 14px;
            transition: border-color 0.2s ease-in-out;
        }

        input[type="text"]:focus,
        textarea:focus,
        input[type="file"]:focus {
            outline: none;
            border-color: #0078d7;
        }

        textarea {
            resize: vertical;
        }

        /* Upload Button */
        .btn {
            background-color: #0078d7;
            color: white;
            padding: 10px 15px;
            border: none;
            border-radius: 6px;
            cursor: pointer;
            font-size: 15px;
            margin-top: 20px;
            width: 100%;
            transition: background-color 0.3s ease;
        }

        .btn:hover {
            background-color: #005fa3;
        }

        /* Message Label */
        #lblMessage {
            display: block;
            text-align: center;
            margin-top: 15px;
            font-weight: bold;
        }

        /* Responsive tweak */
        @media (max-width: 600px) {
            .container {
                width: 90%;
                padding: 20px;
            }
        }
    </style>
</head>
<body>
    <form id="form1" runat="server">
        <div class="container">
            <h2>Upload Document</h2>

            <label for="txtPBNo">PB No:</label>
            <asp:TextBox ID="txtPBNo" runat="server" />

            <label for="txtDepartment">Department:</label>
            <asp:TextBox ID="txtDepartment" runat="server" />

            <label for="txtDesignation">Designation:</label>
            <asp:TextBox ID="txtDesignation" runat="server" />

            <label for="txtName">Name:</label>
            <asp:TextBox ID="txtName" runat="server" />

            <label for="txtDescription">Description:</label>
            <asp:TextBox ID="txtDescription" runat="server" TextMode="MultiLine" Rows="3" />

            <label for="FileUpload1">Upload File:</label>
            <asp:FileUpload ID="FileUpload1" runat="server" />

            <asp:Button ID="btnUpload" runat="server" Text="Upload" CssClass="btn" OnClick="btnUpload_Click" />

            <asp:Label ID="lblMessage" runat="server" ForeColor="Red" />
        </div>
    </form>
</body>
</html>
