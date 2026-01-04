
window.onload = function () {
    try {

        RemoveHrefAttribute();
        setInterval("GetChildMessagesCliente()", 2000);
    } catch (ex) {
    }
};
var currentChatCount = 0;
function RemoveHrefAttribute() {

    var a = document.getElementsByTagName("a");
    for (var i = 0; i < a.length; i++) {
        if (a[i].className != "inline") {
            try {
                if (a[i].getAttribute("href").toLowerCase().indexOf("logout") == -1) {
                    a[i].removeAttribute("href");
                }
            }
            catch (ex) {
            }
        }
    }
}


function postChildData(obj) {

    try {
        $.ajax({
            type: "POST",
            url: "OnlineUserHandler.asmx/PostClienteChat", // Default.page is your page and GetData is Your public Method inside code behind file which will return some response.
            data: "{'value': '" + obj.value + "','to':'" + obj.id.toString().replace("txtPost", "") + "'" + "}",
            contentType: "application/json; charset=utf-8",
            datatype: "JSON",
            success: ContentPost
        });
    } catch (ex) {
    }
}

function ContentPost(response) {
    var div = document.getElementById("cliente");
    var input = document.getElementById("txtPost");
    if (response.d.UserStatus > 0) {
        div.innerHTML = div.innerHTML + response.d.UserName + ": " + input.value + "<hr/>";
        //div.innerHTML += userName + ": " + input.value;
        //div.innerHTML += "<hr>";
        input.value = "";
        return false;
    } else {
        alert("Aguarde um dos operadores!");
    }

}

var UserID = 0;
function isEnterKeyPress(e, userId, userName) {
    try {
        var unicode = e.charCode ? e.charCode : e.keyCode;
        if (unicode == 13) {
            UserID = userId;
            var div = document.getElementById("cliente");
            var input = document.getElementById("txtPost");
            if (input.value.length > 0) {
                if (postChildData(input) > 0) {
                    div.innerHTML = div.innerHTML + userName + ": " + input.value + "<hr/>";
                    //div.innerHTML += userName + ": " + input.value;
                    //div.innerHTML += "<hr>";
                    input.value = "";
                    return false;
                }
                else
                    return false;
            }
            else
                return false;
        }
    } catch (ex) {
    }
}

//function isEnterKeyPress(e, userId, userName) {
//    try {
//        var unicode = e.charCode ? e.charCode : e.keyCode;
//        if (unicode == 13) {
//            UserID = userId;
//            var div = document.getElementById("cliente");
//            var input = document.getElementById("txtPost");
//            if (input.value.length > 0) {
//                postChildData(input);
//                div.innerHTML = div.innerHTML + userName + ": " + input.value + "<hr/>";
//                //div.innerHTML += userName + ": " + input.value;
//                //div.innerHTML += "<hr>";
//                input.value = "";
//                return false;
//            }
//        }
//    } catch (ex) {
//    }
//}


function GetChildMessagesCliente() {
    try {
        $.ajax({
            type: "POST",
            url: "OnlineUserHandler.asmx/GetChildMessagesCliente", // Default.page is your page and GetData is Your public Method inside code behind file which will return some response.
            contentType: "application/json; charset=utf-8",
            datatype: "JSON",
            success: ChangeContent
        });
    } catch (ex) {
    }
}


var dtAgora = new Date();
var agoraMin = dtAgora.getMinutes();
var ultMsg = 0;
function ChangeContent(response) {
    try {

        var div = document.getElementById("cliente");
        var hasInnerText =
        (document.getElementsByTagName("body")[0].innerText != undefined) ? true : false;

        if (!hasInnerText) {
            for (var i = 0; i < response.d.length; i++) {
                div.innerHTML = div.innerHTML + response.d[i].FromName + "-> " + response.d[i].Message + "<hr>";
                div.scrollTop = div.scrollHeight;
            }
        }
        else {
            for (var i = 0; i < response.d.length; i++) {
                if (response.d[i].FromName == "Sistema") {
                    if (agoraMin > ultMsg) {
                        ultMsg = response.d[i].From;
                        
                        div.innerHTML = div.innerHTML + response.d[i].FromName + "-> " + response.d[i].Message + "<hr>";
                        div.scrollTop = div.scrollHeight;
                    }
                }
                else {
                    div.innerHTML = div.innerHTML + response.d[i].FromName + "-> " + response.d[i].Message + "<hr>";
                    div.scrollTop = div.scrollHeight;
                }
                dtAgora = new Date();
                agoraMin = dtAgora.getMinutes();
            }
        }

    } catch (ex) {
    }
}



function createCookie(name, value, days) {
    if (days) {
        var date = new Date();
        date.setTime(date.getTime() + (days * 24 * 60 * 60 * 1000));
        var expires = "; expires=" + date.toGMTString();
    }
    else var expires = "";
    document.cookie = name + "=" + value + expires + "; path=/";
}

function readCookie(name) {
    var nameEQ = name + "=";
    var ca = document.cookie.split(';');
    for (var i = 0; i < ca.length; i++) {
        var c = ca[i];
        while (c.charAt(0) == ' ') c = c.substring(1, c.length);
        if (c.indexOf(nameEQ) == 0) return c.substring(nameEQ.length, c.length);
    }
    return null;
}

function eraseCookie(name) {
    createCookie(name, "", -1);
}



var mainHeaderContent = "";
function RemoveChildIFrame() {
    $.getScript('Script/PopUp.js');
    var myIFrame = document.getElementById("iframeChild");
    var bodyContent = myIFrame.contentWindow.document.getElementById("divContent").innerHTML;
    var headerContent = myIFrame.contentWindow.document.head.innerHTML;
    document.getElementById("divNoIframe").innerHTML = bodyContent;
    $("head").append(headerContent);
    $("#divIframe").html("");

    firePageEvents();
}

function firePageEvents() {
    url1 = url1.toLowerCase();
    if (url1 == "home.aspx") {
        FetchPost();
    }
}
function searchFLClick(url) {
    setIUrl(url);
    $("body").click();
}

var parentID1 = "";
function createFileUploader(ParentID) {
    parentID1 = ParentID;
    var newIframe = $('<iframe />', {
        name: 'iframeUpload',
        id: 'iframeUpload',
        src: "hidden/fileupload.aspx"
    });
    $(newIframe).attr("frameborder", "0");
    $(newIframe).width("100%");
    $(newIframe).height("100%");
    $(newIframe).css({ "overflow": "hidden", "height": "60px", "width": "600px" });
    $("#" + ParentID).html("");
    $("#" + ParentID).append(newIframe);
}

function removeFileUpload() {
    $("#" + parentID1).html("");
    $("#" + parentID1).append("<span class='GlobalFontW'>file uploaded successfully</span>");
}
function loadFirstPage() {
    if (window.location.href.indexOf("#") == -1) {
        window.location.hash = "#Home";
        setIUrl("Home.aspx");
    }
    else {
        var url = window.location.href.split("#")[1];
        url = url.replace("%%", ".");
        url = url.replace("QQ", "?");
        url = url.replace("EE", "=");
        setIUrl(url);
    }
}
var url1 = "";
function setIUrl(url) {
    ModifyURL(url);
    url1 = url.toLowerCase();

    var iframe = false;
    if (url1.indexOf("profile.aspx") != -1) {
        iframe = true;
    }
    url2 = window.location.hash;
    url1 = url;
    var newIframe = $('<iframe />', {
        name: 'iframeChild',
        id: 'iframeChild',
        src: url
    });
    newIframe.attr("frameborder", "0");
    newIframe.width("100%");
    newIframe.height("100%");
    newIframe.css({ "overflow": "hidden", "height": "700px", "width": "100%", "margin-top": "20px", "margin-left": "40px" });
    $("#divIframe").html("");
    if (iframe == false) {
        newIframe.attr("onload", "RemoveChildIFrame()");
        $("#divIframe").append(newIframe);
    }
    else {
        $("#divNoIframe").html("");
        $("#divNoIframe").append(newIframe);
        $.getScript('Script/PopUp.js');
    }
    return false;
}
function ModifyURL(url) {
    url = url.replace(".", "%%");
    url = url.replace("?", "QQ");
    url = url.replace("=", "EE");
    window.location.hash = ("#" + url);
}


function _parseQueryString(queryString) {
    var pairs = queryString.split('&');
    var params = {};
    for (var i = 0; i < pairs.length; ++i) {
        pairs[i] = pairs[i].trim();
        if (pairs[i] == '') continue;

        var parts = pairs[i].split('=');
        if (parts.length == 0) continue;
        var name = parts.shift();
        var value = '';
        while (parts.length) {
            value += parts.shift();
        }
        params[name] = value;
    }
    return params;
}

function _buildQueryString(params) {
    var queryString = "";
    for (var i in params) {
        if (queryString.length > 0) queryString += "&";
        queryString += (i + '=' + params[i]);
    }
    return queryString;
}

