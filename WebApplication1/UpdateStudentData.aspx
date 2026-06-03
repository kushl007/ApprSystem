<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="UpdateStudentData.aspx.cs" Inherits="WebApplication1.UpdateStudentData" %>

<!DOCTYPE html>

<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    <title></title>
</head>
<body>
    <form id="form1" runat="server">
        <div>
            Emp_ID:<asp:TextBox ID="txtEmp_ID" runat="server"></asp:TextBox><asp:Button runat="server" ID ="btnShow" Text="Show" OnClick="btnShow_Click" style="height: 29px"/>
        </div>
        <br /><br />
        <div>
            Name : <asp:TextBox ID="txtName" runat="server"></asp:TextBox>
            <br /><br />
            Age : <asp:TextBox ID="txtAge" runat="server"></asp:TextBox>
            <br /><br />
            Emp_Post : <asp:TextBox ID="txtPost" runat="server"></asp:TextBox>
            <br /><br />
            <asp:Button runat="server" ID ="btnUpdate" Text="Update" OnClick="btnUpdate_Click" />
            <br /><br />
            <asp:Button runat="server" ID="btnDelete" Text="Delete" OnClick="btnDelete_Click" />
            <br /><br />
            <asp:Label runat="server" ID="lblMsg"></asp:Label>
        </div>
    </form>
</body>
</html>
