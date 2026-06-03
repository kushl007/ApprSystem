<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="emp_info.aspx.cs" Inherits="WebApplication1.emp_info" %>

<!DOCTYPE html>

<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    <title></title>
</head>
<body>
    <form id="form1" runat="server">
        <div>
            Name : <asp:TextBox ID="txtName" runat="server"></asp:TextBox>
            <br /><br />
            Age : <asp:TextBox ID="txtAge" runat="server"></asp:TextBox>
            <br /><br />
            Emp_Post : <asp:TextBox ID="txtPost" runat="server"></asp:TextBox>
            <br /><br />
            <asp:Button runat="server" ID ="btnSubmit" Text="Submit" OnClick="btnSubmit_Click" />
            <br /><br />
            <asp:Label runat="server" ID="lblMsg"></asp:Label>
        </div>

        <div>
            <asp:GridView ID="grid1" runat="server"></asp:GridView>
        </div>
    </form>
</body>
</html>
