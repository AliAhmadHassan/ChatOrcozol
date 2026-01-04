<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="default.aspx.cs" Inherits="chatOrcozol._default" %>

<!DOCTYPE html PUBLIC "-//W3C//DTD XHTML 1.0 Transitional//EN" "http://www.w3.org/TR/xhtml1/DTD/xhtml1-transitional.dtd">
<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    <title></title>
    <style type="text/css">
        input[type="text"], input[type="password"]
        {
            background-color: white;
        }
        body
        {
            color: White;
            font-family: Verdana;
            font-size: 14px;
        }
        #tdRegister
        {
            line-height: 25px;
         }
    </style>
</head>
<body style="margin: 0px; background-color: green;">
    <div style="width: 100%; height: 900px; overflow: hidden; background-color: blue;
        opacity: .4;">
    </div>
    <div style="position: fixed; top: 0px; width: 100%;">
        <form id="form1" runat="server">
        <table width="100%" height="640px" cellpadding="0" cellspacing="0" style="margin: 0px;">
            <tr>
                <td style="width: 70%;" colspan="2">
                    <table width="100%" style="vertical-align:middle;text-align:center;">
                        <tr>
                            <td width="60%">
                                <font size="6" color="White">CHAT ORCOZOL</font>
                            </td>
                            <td width="15%">
                                <table>
                                    <tr>
                                        <td>
                                            Login
                                        </td>
                                        <td>
                                            <asp:TextBox ID="txtUser" runat="server"></asp:TextBox>            
                                        </td>
                                    </tr>
                                </table>
                                
                            </td>
                            <td width="15%">
                                <table>
                                    <tr>
                                        <td>
                                            Senha            
                                        </td>
                                        <td>
                                            <asp:TextBox ID="txtPassword" TextMode="Password" runat="server"></asp:TextBox>            
                                        </td>
                                    </tr>
                                </table>
                            </td>
                            <td width="10%">
                                <asp:Button ID="btnLogin" Text="Login" type="submit" runat="server" OnClick="btnLogin_Click"
                                    ForeColor="Black" BorderStyle="Outset"></asp:Button>
                            </td>
                        </tr>
                    </table>
                </td>
            </tr>
            <tr>
                <td style="width: 70%; height: 570px; background-color: White;" valign="middle" align="center">
                    <div style="border: 1px solid white; border-radius: 0px 30px 0px 0px; opacity: .9;">
                        <img src="img/Logo Cobnet.jpg" style="border-radius: 0px 20px 0px 0px;" />
                    </div>
                </td>
                
            </tr>
        </table>
        </form>
    </div>
</body>
</html>
