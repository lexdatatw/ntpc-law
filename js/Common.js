$(document).ready(function () {
    var path = window.location.pathname;
    var pathDirectory = path.split("/");

    //中文版主選單選取狀態變更

    //法規動態
    if (((pathDirectory[1].toLowerCase() == "index.aspx") || path.length == 1) && (QueryString("type") == ""))
        $("#all").addClass("current");
    if (((pathDirectory[1].toLowerCase() == "index.aspx") || path.length == 1) && (QueryString("type") == "o"))
        $("#o").addClass("current");
    if (((pathDirectory[1].toLowerCase() == "index.aspx") || path.length == 1) && (QueryString("type") == "r"))
        $("#r").addClass("current");
    if (((pathDirectory[1].toLowerCase() == "index.aspx") || path.length == 1) && (QueryString("type") == "d"))
        $("#d").addClass("current");
})

//取得 HTTP 查詢字串變數的集合。
function QueryString(name) {
    var AllVars = window.location.search.substring(1);
    var Vars = AllVars.split("&");
    for (i = 0; i < Vars.length; i++) {
        var Var = Vars[i].split("=");
        if (Var[0] == name) return Var[1];
    }
    return "";
}

//解決在IE9以下的環境javascript無法使用trim()函式的問題
if (typeof String.prototype.trim !== 'function') {
    String.prototype.trim = function () {
        return this.replace(/^\s+|\s+$/g, '');
    }
}

//全選項目切換
function CheckAllItems(crlALL, crlItems) {
    $(crlALL).on("click keypress", function () {
        $(crlItems).each(function () {
            $(this).prop("checked", $(crlALL).prop("checked"));
        });
    });
    $(crlItems).on("click keypress", function () {
        var bAll = true;
        $(crlItems).each(function () {
            if (!$(this).prop("checked")) bAll = false;
        });
        $(crlALL).prop("checked", bAll);
    });
    //全選是否要先溝好
    $(crlALL).prop("checked", ($(crlItems).length == $(crlItems + ":checked").length));
}

//輔助說明
function OpenHelp() {
    open("/HELP.htm", "", "toolbar=no,width=600,height=500,directories=no,status=no,scrollbars=yes,resize=no,menubar=no,rel=\"noopener noreferrer\"");
}

function GoogleAnanlytice(category, label) {
    gtag('event', 'click', {
        'event_category': category,
        'event_label': label
    });
}