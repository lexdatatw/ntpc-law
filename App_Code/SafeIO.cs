using System;
using System.Collections.Generic;
using System.Web;
using Microsoft.Security.Application;
using System.Collections.Specialized;
using System.Text.RegularExpressions;
using System.IO;
using System.Security.Cryptography;

/// <summary>
/// SafeIO 的摘要描述
/// </summary>
public class SafeIO
{
    #region 轉字碼
    //存放中文經過GetSafeHtmlFragment後會變亂碼的字
    static Dictionary<string, string> dicWords = new Dictionary<string, string>()
        {
            {"&#43;","+"}, //+會變成字碼，為了全文檢索必須轉回來
            {"&#35388;", "証"},
            {"&#20028;", "丼"},
            {"&#20284;", "似"},
            {"&#20540;", "值"},
            {"&#20796;", "儼"},
            {"&#21052;", "刼"},
            {"&#21308;", "匼"},
            {"&#21564;", "吼"},
            {"&#21820;", "唼"},
            {"&#22076;", "嘼"},
            {"&#22332;", "圼"},
            {"&#22588;", "堼"},
            {"&#23612;", "尼"},
            {"&#26684;", "格"},
            {"&#22844;", "夼"},
            {"&#23100;", "娼"},
            {"&#23356;", "嬼"},
            {"&#23868;", "崼"},
            {"&#24380;", "弼"},
            {"&#24892;", "愼"},
            {"&#25148;", "戼"},
            {"&#25404;", "挼"},
            {"&#25660;", "搼"},
            {"&#25916;", "攼"},
            {"&#26428;", "朼"},
            {"&#26940;", "椼"},
            {"&#27196;", "樼"},
            {"&#27452;", "欼"},
            {"&#27708;", "氼"},
            {"&#28220;", "渼"},
            {"&#28476;", "漼"},
            {"&#28732;", "瀼"},
            {"&#28988;", "焼"},
            {"&#29244;", "爼"},
            {"&#29500;", "猼"},
            {"&#30012;", "甼"},
            {"&#30268;", "瘼"},
            {"&#30524;", "眼"},
            {"&#30780;", "砼"},
            {"&#31292;", "稼"},
            {"&#31804;", "簼"},
            {"&#32060;", "紼"},
            {"&#32316;", "縼"},
            {"&#32572;", "缼"},
            {"&#32828;", "耼"},
            {"&#33084;", "脼"},
            {"&#33340;", "舼"},
            {"&#33596;", "茼"},
            {"&#33852;", "萼"},
            {"&#39740;", "鬼"},
            {"&#39994;", "鰺"},
            {"&#22531;", "堃"},
            {"&amp;", "&"}
        };
    #endregion

    public SafeIO()
    {
        //
        // TODO: 在此加入建構函式的程式碼
        //
    }

    /// <summary>
    /// 移除所有的HTML TAG
    /// </summary>
    /// <param name="input"></param>
    /// <returns></returns>
    public static string ClearHtmlFrag(string input)
    {
        Regex rRemScript = new Regex(@"<script[^>]*>[\s\S]*?</script>",
            RegexOptions.None,
            System.TimeSpan.FromSeconds(1));
        Regex rRemHTML = new Regex(@"<[^>]*>",
            RegexOptions.None,
            System.TimeSpan.FromSeconds(1));

        string output = rRemScript.Replace(input, "");

        return rRemHTML.Replace(output, "");
    }

    /// <summary>
    /// 顯示於畫面上時，針對內容作編碼
    /// </summary>
    /// <param name="input"></param>
    /// <returns></returns>
    public static string HtmlEncode(string input)
    {
        try
        {
            return HttpUtility.HtmlEncode(input);
        }
        catch
        {
            return "";
        }
    }

    /// <summary>
    /// 顯示於畫面上時，針對內容作解碼
    /// </summary>
    /// <param name="input"></param>
    /// <returns></returns>
    public static string HtmlDecode(string input)
    {
        try
        {
            return HttpUtility.HtmlDecode(input);
        }
        catch
        {
            return "";
        }
    }

    /// <summary>
    /// 顯示於畫面上時，針對內容屬性作編碼
    /// </summary>
    /// <param name="input"></param>
    /// <returns></returns>
    public static string HtmlAttributeEncode(string input)
    {
        try
        {
            //if (input == null || input.Trim().Length == 0)
            //    return input;
            //else
            return Encoder.HtmlAttributeEncode(input);
        }
        catch
        {
            return "";
        }
    }

    /// <summary>
    /// 針對輸入到URL的參數作編碼
    /// </summary>
    /// <param name="input"></param>
    /// <returns></returns>
    public static string UrlEncode(string input)
    {
        try
        {
            return Encoder.UrlEncode(input);
        }
        catch
        {
            return "";
        }
    }

    /// <summary>
    /// 針對輸入到URL的參數作解碼
    /// </summary>
    /// <param name="input"></param>
    /// <returns></returns>
    public static string UrlDecode(string input)
    {
        try
        {
            return HttpUtility.UrlDecode(input);
        }
        catch
        {
            return "";
        }
    }

    /// <summary>
    /// 針對輸入到URL路徑的參數作編碼
    /// </summary>
    /// <param name="input"></param>
    /// <returns></returns>
    public static string UrlPathEncode(string input)
    {
        try
        {
            return Encoder.UrlPathEncode(input);
        }
        catch
        {
            return "";
        }
    }

    /// <summary>
    /// 清除HTML及Javascript的標籤
    /// </summary>
    /// <param name="input"></param>
    /// <returns></returns>
    public static string ToClear(string input)
    {
        try
        {
            return ReplaceWords(Sanitizer.GetSafeHtmlFragment(input));
        }
        catch
        {
            return "";
        }
    }


    /// <summary>
    /// 使用textarea輸入資料時，用此函式過瀘 Cross-Site Scripting
    /// </summary>
    public static string ToClearXssV2(string input)
    {
        try
        {
            #region 範例資料
            /* 因為AntiXss.GetSafeHtmlFragment 
             * 1.將 \r\n 替換為 空
             * 2.將 <br> 替換為 <br>\r\n
             * 3.將 <br />\r\n 替換為 <br>\r\n
             * 
             * 以下這樣的資料內容(法規沿革)，若不先Replace「Environment.NewLine」，經過GetSafeHtmlFragment後無法顯示換行
             * 內容裡有NewLine 也有HTML tag 顯示時要保有換行也要有html tag的效果 ex:&nbsp;要空白，所以遇到<br />呈現換行
1.中華民國十七年十二月八日國民政府制定公布
2.中華民國十八年五月九日國民政府修正公布
3.中華民國二十年二月二十一日國民政府修正公布
4.中華民國二十五年七月十四日國民政府修正公布
5.中華民國二十九年三月二十六日國民政府修正公布
6.中華民國三十年十一月二十四日國民政府修正公布
7.中華民國三十二年三月三十一日國民政府修正公布全文&nbsp;34&nbsp;條
8.中華民國七十年二月二日總統（70）台統（一）義字第&nbsp;0834&nbsp;號令修正
&nbsp;&nbsp;公布全文&nbsp;27&nbsp;條條文
9.中華民國八十年五月三十一日總統（80）華總（一）義字第&nbsp;2682&nbsp;號令
&nbsp;&nbsp;修正公布第&nbsp;4、6、18～22&nbsp;條；並增訂第&nbsp;16-1、21-1、25-1&nbsp;條條文
             * input = ToReplace(input);
             * input = ReplaceWords(AntiXss.GetSafeHtmlFragment(input));
             * input = input.Replace("<br>", "");
             * return input;
             * 
             * 使用Sanitizer.GetSafeHtmlFragment 
             * 即使先Replace「Environment.NewLine」，經過GetSafeHtmlFragment後還是無法顯示換行
             * 因為內容就是會含有HTML TAG 所以不替換
             * 
            */
            #endregion

            input = ToReplace(input);
            input = ReplaceWords(Sanitizer.GetSafeHtmlFragment(input));
            input = input.Replace("<br>", "");
            return input;
        }
        catch
        {
            return "";
        }
    }

    public static string newlinemarker = Guid.NewGuid().ToString();

    /// <summary>
    /// 使用textarea輸入資料時，用此函式過瀘 Cross-Site Scripting，避免/r/n等換行被過濾掉
    /// </summary>
    public static string ToClearXssNewLine(string input)
    {
        try
        {
            //Change newlines to marker strings
            string escapedHtml = input.Replace(Environment.NewLine, newlinemarker);
            string sanitized = Sanitizer.GetSafeHtmlFragment(escapedHtml);
            //Text should not contain newlines so if the sanitizer has added any they can be removed
            sanitized = sanitized.Replace(Environment.NewLine, "");
            //Put newline back
            sanitized = sanitized.Replace(newlinemarker, Environment.NewLine);
            return ReplaceWords(sanitized);
        }
        catch
        {
            return "";
        }
    }

    /// <summary>
    /// 檢查Request.QueryString或Request.Form是否含有<,>等特殊字元
    /// </summary>
    public static void ToCheckRequest(NameValueCollection input)
    {
        try
        {
            string[] DangerWord = { "<", ">" };
            for (int i = 0; i < input.Count; i++)
            {
                if (input.Keys[i].IndexOf('_') != 0)
                    for (int j = 0; j < DangerWord.Length; j++)
                    {
                        if (input[i].ToString().IndexOf(DangerWord[j]) > -1)
                            HttpContext.Current.Response.Redirect("/ErrorMsg.aspx");
                    }
            }
        }
        catch
        {

        }
    }

    private static string ReplaceWords(string value)
    {
        foreach (var item in dicWords)
        {
            if (value.Contains(item.Key))
                value = value.Replace(item.Key, item.Value);
        }
        return value;
    }

    private static string ToReplace(string s)
    {
        //無pre
        if (s.IndexOf("<pre>") == -1)
        {
            s = s.Replace(Environment.NewLine, "<br />");
            s = s.Replace("<br />", "<br>");
        }
        else
        {
        }
        return s;
    }
   
    /// <summary>
    /// 過濾URL字元
    /// </summary>
    /// <returns></returns>
    public static string Verify_SQLString(string strInput)
    {
        strInput = strInput.Trim();
        string[] arrayStrSQLInjection = {
                "/'",
                "_method",
                "A(WeBiNsPeCt",
                "%27+oNmOuSeOvEr",
                "%u6",
                "%u932",
                "--",
                "\"",
                "'",
                ";",
                "’",
                "_method",
                "<",
                "&lt;",
                ">",
                "&gt;",
                "javascript",
                "alert",
                "/*",
                "*/",
                "#",
                "&#35", 
                "&#38",
                ";--",
                "@@",
                "%3E",
                "%3C",
                "%27",
                "%3B",
                "alter",
                "create ",
                "cursor ",
                "declare ",
                "delete ",
                "drop ", 
                "exec ",
                "execute ",
                "fetch",
                "kill ", 
                "select ",
                "insert ",
                "having ",
                "sysobjects ",
                "syscolumns ",
                "table ",
                "update ",
                "%uFF07",
                "＇",
                "%26",
                "onmousedown",
                "onmousemove",
                "onmouseover",
                "onmouseout",
                "onmouseup",
                "onclick",
                "onkeydown",
                "onkeypress",
                "onkeyup",
                "onload",
                "onblur",
                "onfocus",
                "onselect",
                "onreset",
                "x/",
            };

        string strUrl = "";
        for (int x = 0; x <= arrayStrSQLInjection.Length - 1; x++)
        {
            if (strInput.Contains(arrayStrSQLInjection[x]))
            {
                strUrl = strInput;
                HttpContext.Current.Response.Redirect("/ErrorMsg.aspx");
                break;
            }
        }
        return strUrl;
    }

    public static string IsLocalUrl(string url)
    {
        bool bCheck = false;
        if (string.IsNullOrEmpty(url))
        {
            return "";
        }
        else
        {
            bCheck = ((url[0] == '/' && (url.Length == 1 ||
                    (url[1] != '/' && url[1] != '\\'))) ||   // "/" or "/foo" but not "//" or "/\"
                    (url.Length > 1 &&
                     url[0] == '~' && url[1] == '/'));   // "~/" or "~/foo"
        }//end if

        if (bCheck)
            return url;
        else
            return "";

    }//end function
}