<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="Index.aspx.cs" Inherits="chatOrcozol.Index"
    ViewStateMode="Disabled" EnableEventValidation="false" %>

<%@ Register TagName="Chat" TagPrefix="uc" Src="~/UserControls/chatControl.ascx" %>
<!DOCTYPE html PUBLIC "-//W3C//DTD XHTML 1.0 Transitional//EN" "http://www.w3.org/TR/xhtml1/DTD/xhtml1-transitional.dtd">
<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server" id="mainHeader">
    <title>CHAT ORCOZOL</title>
    <script src="Script/jquery-1.7.1.min.js" type="text/javascript"></script>
    <script src="Script/Home/MultiChat.js" type="text/javascript"></script>
    <script src="Script/Home/friends.js" type="text/javascript"></script>
    <style type="text/css">
        #toDiv a
        {
            color: White;
        }
        .disabled
        {
            opacity: 0.4;
            filter: alpha(opacity=40);
        }
        .enabled
        {
            opacity: 1.0;
            filter: alpha(opacity=40);
        }
        body
        {
            background-repeat: no-repeat;
            background-attachment: fixed;
        }
        .rotate
        {
            transform: rotate(-90deg);
            -ms-transform: rotate(-90deg); /* IE 9 */
            -webkit-transform: rotate(-90deg); /* Safari and Chrome */
            -o-transform: rotate(-90deg); /* Opera */
            -moz-transform: rotate(-90deg);
        }
        div#divAddTask:hover
        {
            left: 0px;
        }
        .background
        {
            /* IE9 SVG, needs conditional override of 'filter' to 'none' */
            background: url(data:image/svg+xml;base64,PD94bWwgdmVyc2lvbj0iMS4wIiA/Pgo8c3ZnIHhtbG5zPSJodHRwOi8vd3d3LnczLm9yZy8yMDAwL3N2ZyIgd2lkdGg9IjEwMCUiIGhlaWdodD0iMTAwJSIgdmlld0JveD0iMCAwIDEgMSIgcHJlc2VydmVBc3BlY3RSYXRpbz0ibm9uZSI+CiAgPGxpbmVhckdyYWRpZW50IGlkPSJncmFkLXVjZ2ctZ2VuZXJhdGVkIiBncmFkaWVudFVuaXRzPSJ1c2VyU3BhY2VPblVzZSIgeDE9IjAlIiB5MT0iMCUiIHgyPSIwJSIgeTI9IjEwMCUiPgogICAgPHN0b3Agb2Zmc2V0PSIwJSIgc3RvcC1jb2xvcj0iIzdlY2ZlOCIgc3RvcC1vcGFjaXR5PSIwIi8+CiAgICA8c3RvcCBvZmZzZXQ9IjkwJSIgc3RvcC1jb2xvcj0iIzI1NzhhMCIgc3RvcC1vcGFjaXR5PSIxIi8+CiAgICA8c3RvcCBvZmZzZXQ9Ijk3JSIgc3RvcC1jb2xvcj0iIzFlNzE5YSIgc3RvcC1vcGFjaXR5PSIxIi8+CiAgPC9saW5lYXJHcmFkaWVudD4KICA8cmVjdCB4PSIwIiB5PSIwIiB3aWR0aD0iMSIgaGVpZ2h0PSIxIiBmaWxsPSJ1cmwoI2dyYWQtdWNnZy1nZW5lcmF0ZWQpIiAvPgo8L3N2Zz4=);
            background: -moz-linear-gradient(top,  rgba(126,207,232,0) 0%, rgba(37,120,160,1) 90%, rgba(30,113,154,1) 97%); /* FF3.6+ */
            background: -webkit-gradient(linear, left top, left bottom, color-stop(0%,rgba(126,207,232,0)), color-stop(90%,rgba(37,120,160,1)), color-stop(97%,rgba(30,113,154,1))); /* Chrome,Safari4+ */
            background: -webkit-linear-gradient(top,  rgba(126,207,232,0) 0%,rgba(37,120,160,1) 90%,rgba(30,113,154,1) 97%); /* Chrome10+,Safari5.1+ */
            background: -o-linear-gradient(top,  rgba(126,207,232,0) 0%,rgba(37,120,160,1) 90%,rgba(30,113,154,1) 97%); /* Opera 11.10+ */
            background: -ms-linear-gradient(top,  rgba(126,207,232,0) 0%,rgba(37,120,160,1) 90%,rgba(30,113,154,1) 97%); /* IE10+ */
            background: linear-gradient(to bottom,  rgba(126,207,232,0) 0%,rgba(37,120,160,1) 90%,rgba(30,113,154,1) 97%); /* W3C */
            filter: progid:DXImageTransform.Microsoft.gradient( startColorstr='#007ecfe8', endColorstr='#1e719a',GradientType=0 ); /* IE6-8 */
        }
    </style>
    <script language="javascript" type="text/javascript">
  //<![CDATA[
        function HandleClose() {
            PageMethods.AbandonSession();

        }
   //]]>
    </script>




    <script type="text/javascript">
        var possuiFrame = 0;
        
            function begin() {
         
                //var src = "http://sql/Logados/Acionamento/Atendimento/PesquisaCliente.aspx";
                $("#frameCobnet").removeAttr("src");
                $("#frameCobnet").attr("style", "display:none");
                //$("#frameCobnet").hide();

                $('#ifrNovo').removeAttr("style", "display:none");
                $('#ifrNovo').attr("style", "width:100%;height:700px;");


                var ifr = $('<iframe />', {
                    id: 'novo',
                    src: 'http://192.168.20.162/Logados/Acionamento/Atendimento/PesquisaCliente.aspx',
                    //src: 'http://localhost:65061/WSiteCobNet/Logados/Acionamento/Atendimento/PesquisaCliente.aspx',
                    //style: 'display:block;width:100%;height:700px;visibility: hidden; position: absolute; z-index: 2;',
                    style: 'display:block;width:100%;height:700px;z-index: 2;',
                    load: function () {
                        $(this).show();
                        //alert('iframe loaded !');
                    }

                });
                

                $('#ifrNovo').contents().find('html').html(ifr);

                
            }
        
    </script>
    <script type="text/javascript" LANGUAGE="javascript">
        function window_onload() {
            ifrNovo.document.body.contentEditable = "True";
            //This line works in Internet Explorer 5.5,

            // but not in Internet Explorer 5.
            ifrNovo.document.designMode = "On";
            //This line works in Internet Explorer 5, 

            // but not in Internet Explorer 5.5.
            ifrNovo.focus();
        }
    </script>
    <%--<script type="text/javascript">
        $(document).ready(function () {
            $('#ifrNovo').attr("style", "display:none");
            //iframe.document.designMode = "On"
            //iframe.document.body.contentEditable = "True"


        });
    </script>--%>
</head>
<%--<body style="margin: 0px; overflow-x: hidden;" class="background" onunload="HandleClose()" onload="return window_onload()" >--%>
<body style="margin: 0px; overflow-x: hidden;" class="background" onunload="HandleClose()" >
    <form method="post" runat="server">
    <asp:HiddenField runat="server" ID="hidNome" />
    <asp:ScriptManager ID="ScriptManager1" runat="server" EnablePartialRendering="true"
        EnablePageMethods="true" />
    <div id="divheaderContent" style="display: none;">
    </div>

    <table cellpadding="0" cellspacing="0" width="100%">
        <tr>
            <td style="box-shadow: 0 0 10px gray;">
                <div style="float: left; width: 20%; font-size: 20px; font-family: Verdana; text-align: center;
                    vertical-align: middle; color: White; background-color: DarkGreen; cursor: pointer;"
                    onclick="setIUrl('Home.aspx');">
                    CHAT ORCOZOL
                </div>
                <div style="float: right; text-align: right; vertical-align: top; width: 80%; color: White;
                    background-color: #006699;" id="toDiv">
                    <table width="100%">
                        <tr>
                            <td style="width: 50%;">
                                <input type="button" value="COBNET PESQUISA CLIENTE" name="cobInicio" id="cobInicio" onclick="begin()" />
                            </td>
                            <td align="left">
                            </td>
                            <td>
                                <asp:Label runat="server" ID="lblUser"></asp:Label>
                            </td>
                            <td>
                            </td>
                            <td>
                            </td>
                            <td>
                            </td>
                            <td>
                                <asp:LinkButton ID="lnkLogout" runat="server" OnClick="lnkLogout_Click" Text="Logout"></asp:LinkButton>
                            </td>
                        </tr>
                    </table>
                </div>
            </td>
        </tr>
        <tr>
            <td>
                <iframe id="frameCobnet" style="width: 100%; height: 700px;" runat="server"></iframe>
                <iframe id="ifrNovo" style="width:100%;height:700px;" >
                </iframe>
            </td>
        </tr>
    </table>
    <uc:Chat ID="ucChat" runat="server"></uc:Chat>
    </form>
</body>
</html>
