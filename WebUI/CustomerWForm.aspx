<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="CustomerWForm.aspx.cs" Inherits="WebUI.CustomerWForm" %>

<!DOCTYPE html>
<html>
<head runat="server">
    <title>Customer Management</title>
</head>
<body>
    <form id="form1" runat="server">
        <h2>Customer Management</h2>
        ID: <asp:TextBox ID="txtId" runat="server"></asp:TextBox><br />
        Name: <asp:TextBox ID="txtName" runat="server"></asp:TextBox><br />
        Email: <asp:TextBox ID="txtEmail" runat="server"></asp:TextBox><br />
        <asp:Button ID="btnAdd" Text="Add" OnClick="btnAdd_Click" runat="server" />
        <asp:Button ID="btnGet" Text="Get" OnClick="btnGet_Click" runat="server" />
        <asp:Button ID="btnUpdate" Text="Update" OnClick="btnUpdate_Click" runat="server" />
        <asp:Button ID="btnDelete" Text="Delete" OnClick="btnDelete_Click" runat="server" />
        <hr />
        <asp:GridView ID="gvCustomers" runat="server" AutoGenerateColumns="true"></asp:GridView>
    </form>
</body>
</html>