<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="devedor.aspx.cs" Inherits="chatOrcozol.devedor" %>

<!DOCTYPE html PUBLIC "-//W3C//DTD XHTML 1.0 Transitional//EN" "http://www.w3.org/TR/xhtml1/DTD/xhtml1-transitional.dtd">

<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    <title></title>
</head>
<body>
    <form id="form1" runat="server">
    <div>
        <table>
            <tr>
                <td>
                    Nome:
                </td>
                <td>
                    <asp:TextBox runat="server" ID="txtNome"></asp:TextBox>
                </td>
            </tr>
            <tr>
                <td>
                    E-mail:
                </td>
                <td>
                    <asp:TextBox runat="server" ID="txtEmail"></asp:TextBox>
                </td>
            </tr>
            <tr>
                <td>
                    CPF:
                </td>
                <td>
                    <asp:TextBox runat="server" ID="txtCpf"></asp:TextBox>
                </td>
            </tr>
            <tr>
                <td colspan="2">
                    <asp:Button runat="server" ID="btnAcessar" Text="Acessar" OnClick="btnLogin_Click"/>
                </td>
            </tr>
        </table>
    </div>
    <div>
    </div>
    </form>
</body>
</html>
