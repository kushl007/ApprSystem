<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="Student.aspx.cs" Inherits="JoinTableWebFrom.Student" %>

<!DOCTYPE html>

<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    <title></title>
</head>
<body>
    <form id="form1" runat="server">
        <div>
            <asp:GridView runat="server" ID="student_de"></asp:GridView>
        </div>
        <br /><br />
        <div>
            <asp:GridView runat="server" ID="course_de"></asp:GridView>
        </div>
    </form>
</body>
</html>
