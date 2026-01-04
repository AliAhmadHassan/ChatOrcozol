<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="chatCliente.aspx.cs" Inherits="chatOrcozol.chatCliente" %>

<!DOCTYPE html PUBLIC "-//W3C//DTD XHTML 1.0 Transitional//EN" "http://www.w3.org/TR/xhtml1/DTD/xhtml1-transitional.dtd">
<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    <title></title>
    <script src="script/jquery-1.7.1.min.js" type="text/javascript"></script>
    <script type="text/javascript" src="script/home/OneChat.js"></script>
    <script language="javascript" type="text/javascript">
  //<![CDATA[
        function HandleClose() {
            //alert("Killing the session on the server!!");
            PageMethods.AbandonSession();
        }
   //]]>
    </script>
</head>
<body onunload="HandleClose()">
    <form id="form1" runat="server" defaultfocus="txtPost">
    <table width="100%">
        <tr>
            <td>
                <asp:HiddenField runat="server" ID="hid" />
                <asp:HiddenField runat="server" ID="hidNm" />
                <asp:HiddenField runat="server" ID="hidSala" />
                Olá, &nbsp;
                <asp:Label runat="server" ID="lblNome"></asp:Label>
            </td>
            <td>
                <asp:Button runat="server" ID="btnSair" Text="Sair" OnClick="sairClick" Style="float: right;" />
            </td>
        </tr>
    </table>
    <asp:ScriptManager ID="ScriptManager1" runat="server" EnablePartialRendering="true"
        EnablePageMethods="true" />
    <fieldset>
        <div id="cliente" style="height: 400px; overflow-y: scroll">
            <%--<table id="tblCliente">
                <literal id="literal"></literal>
            </table>--%>
        </div>
    </fieldset>
    <input type="text" style='bottom: 0px; width: 100%; height: 20px;' onkeypress='return isEnterKeyPress(event, hid.value, hidNm.value);'
        id="txtPost" />

    <%--/*INSTRUÇÕES*/--%>
    <table>
        <tr>
            <td>
                
            </td>
        </tr>
    </table>
    <asp:UpdatePanel runat="server" ID="updtMng">
        <ContentTemplate>
            <asp:Timer ID="Timer1" Interval="7000" OnTick="Timer1_OnTick" runat="server" />
        </ContentTemplate>
        <Triggers>
            <asp:AsyncPostBackTrigger ControlID="Timer1" />
        </Triggers>
    </asp:UpdatePanel>
    
    </form>
</body>
</html>
