using System;
using System.Collections.Generic;
using System.Configuration;
using System.Linq;
using System.Text.RegularExpressions;
using System.Web;
using System.Web.Configuration;

/// <summary>
/// 延伸函式庫
/// </summary>

public enum printerType { NEWSLIST, NEWS, LAWNO, LAW, FLAWDOC01, FLAWDOC02, FLAWDOC02_Search, FLAWDOC03, FLAWHIS02, Su_list02, Su_contents03, FLAWDAT07 };

public static class ExtentionMethod
{
    #region 錯誤頁面
    public static void TransferErrPage(this HttpServerUtility source, string errorcode = "")
    {
        if (errorcode != "")
            source.Transfer("/ErrorMsg.aspx?msg=" + errorcode);
        else
            source.Transfer("/ErrorMsg.aspx");
    }
    #endregion

    #region 連線字串
    //外部版法規連線字串
    public static string DMGTPCvSQLConnectionString()
    {
        //return SafeIO.Decryption(WebConfigurationManager.ConnectionStrings["DMGTPCvSQL"].ConnectionString);
        return WebConfigurationManager.ConnectionStrings["DMGTPCvSQL"].ConnectionString;
    }
    //通報連線字串
    public static string TPCNEWSvSQLConnectionString()
    {
        //return SafeIO.Decryption(WebConfigurationManager.ConnectionStrings["TPCNEWSvSQL"].ConnectionString);
        return WebConfigurationManager.ConnectionStrings["TPCNEWSvSQL"].ConnectionString;
    }
    #endregion

    #region 日期轉換
    /// <summary>
    /// 日期格式化-西元轉民國，依據設定的分隔符號傳回不同格式的回傳民國日期
    /// </summary>
    /// <param name="sourceStr">西元日期 格式：YYYYMMDD</param>
    /// <param name="splitValue">分隔符號：如YYY.MM.DD</param>
    /// <returns>回傳民國日期</returns>
    public static string ToShortCDate(this object source, string splitValue = "")
    {
        string sourceStr = source.ToString().Trim();
        if (sourceStr.Trim().Length == 0) return "";
        if (sourceStr.Trim().Length != 8) sourceStr = sourceStr.PadRight(8, '0');
        try
        {
            return string.Format("{0}{3}{1}{3}{2}", (Convert.ToInt32(sourceStr.Substring(0, 4)) - 1911).ToString().PadLeft(3, '0'), sourceStr.Substring(4, 2), sourceStr.Substring(6, 2), splitValue);
        }
        catch
        {
            return "";
        }
    }
    /// <summary>
    /// 日期格式化-西元 YYYYMMDD to YYY.MM.DD
    /// </summary>
    /// <param name="sourceStr">西元日期 格式：YYYYMMDD</param>
    /// <param name="splitValue">分隔符號：如YYYY.MM.DD</param>
    /// <returns>回傳西元日期</returns>
    public static string ToShortEDate(this object source, string splitValue = "")
    {
        string sourceStr = source.ToString().Trim();
        if (sourceStr.Trim().Length == 0) return "";
        if (sourceStr.Trim().Length != 8) sourceStr = sourceStr.PadRight(8, '0');
        try
        {
            return string.Format("{0}{3}{1}{3}{2}", sourceStr.Substring(0, 4).PadLeft(4, '0'), sourceStr.Substring(4, 2), sourceStr.Substring(6, 2), splitValue);
        }
        catch
        {
            return "";
        }
    }
    /// <summary>
    /// 日期格式化-西元轉民國，回傳格式：民國 YYY 年 MM 月 DD 日
    /// </summary>
    /// <param name="source">西元日期 格式：YYYYMMDD</param>
    /// <returns>回傳民國日期 格式：民國 YYY 年 MM 月 DD 日</returns>
    public static string ToFullCDate(this object source)
    {
        string sourceStr = source.ToString().Trim();
        if (sourceStr.Length != 8)
            return sourceStr;
        else
            return string.Format("民國 {0} 年 {1} 月 {2} 日", Convert.ToInt32(sourceStr.Substring(0, 4)) - 1911, sourceStr.Substring(4, 2), sourceStr.Substring(6, 2));
    }
    /// <summary>
    /// 日期格式化-民國 YYYMMDD to YYY.MM.DD
    /// </summary>
    /// <param name="source">民國日期 格式：YYYMMDD</param>
    /// <param name="splitValue">分隔符號：如YYY.MM.DD</param>
    /// <returns>回傳民國日期</returns>
    public static string ADDateSplit(this object source, string splitValue)
    {
        string sourceStr = source.ToString().Trim();
        if (sourceStr.Length == 0) return "";
        if (sourceStr.Length == 6) sourceStr = sourceStr.PadLeft(7, '0');

        if (sourceStr.Length != 7)
            return "";
        else
            return string.Format("{0}{3}{1}{3}{2}", sourceStr.Substring(0, 3), sourceStr.Substring(3, 2), sourceStr.Substring(5, 2), splitValue);
    }
    /// <summary>
    /// 日期格式化-民國轉西元
    /// </summary>
    /// <param name="sourceStr">民國日期 格式：YYYMMDD</param>
    /// <returns>回傳西元日期 格式：YYYYMMDD</returns>
    public static string ToEDate(this string sourceStr)
    {
        if (sourceStr.Trim().Length == 8) return sourceStr;
        if (sourceStr.Trim().Length != 7) return "";
        try
        {
            return string.Format("{0}{1}{2}", Convert.ToInt32(sourceStr.Substring(0, 3)) + 1911, sourceStr.Substring(3, 2), sourceStr.Substring(5, 2));
        }
        catch
        {
            return "";
        }
    }
    #endregion

    #region 格式轉換
    /// <summary>
    /// 文字格式化-通報資料庫ZCONTENT的COMMENT欄位 to HTML表現
    /// </summary>
    /// <param name="source"></param>
    /// <param name="splitValue"></param>
    /// <returns></returns>
    public static string COMMENTtoHTML(this object source)
    {
        string HTMLText = source.ToString();
        if (!String.IsNullOrEmpty(HTMLText))
        {
            HTMLText = HTMLText.Replace("<", "&lt;");
            HTMLText = HTMLText.Replace(">", "&gt;");
            HTMLText = HTMLText.Replace("  ", "　");
            HTMLText = HTMLText.NewLinetoBR();
        }
        else
        {
            return "";
        }
        return HTMLText;
    }
    /// <summary>
    /// 文字格式化-換行 to HTML的BR
    /// </summary>
    /// <param name="source"></param>
    /// <param name="splitValue"></param>
    /// <returns></returns>
    public static string NewLinetoBR(this object source)
    {
        string HTMLBR = source.ToString();
        if (!String.IsNullOrEmpty(HTMLBR))
        {
            HTMLBR = HTMLBR.Replace(Environment.NewLine, "<br />");
        }
        else
        {
            return "";
        }
        return HTMLBR;
    }
    public static int toNum(this string chineseStr)
    {
        string munStr = "零一二三四五六七八九";
        string daNum = "十百千萬億";
        int num = 0;
        int beishu = 10;
        int ret = 0;
        for (int i = 0; i < chineseStr.Length; i++)
        {

            if (munStr.IndexOf(chineseStr[i]) != -1)
            {
                num = num * 10 + munStr.IndexOf(chineseStr[i]);
            }
            else if (daNum.IndexOf(chineseStr[i]) != -1)
            {

                switch (daNum.IndexOf(chineseStr[i]))
                {

                    case 0: beishu = 10; break;
                    case 1: beishu = 100; break;
                    case 2: beishu = 1000; break;
                    case 3: beishu = 10000; break;
                    case 4: beishu = 100000000; break;
                }
                ret = ret + num * beishu;
                num = 0;
            }
        }
        ret = ret + num;
        if (chineseStr.Substring(0, 1) == "十") ret = ret + 10;
        return ret;
    }
    //將文字放到pre裡面
    public static string ToPRE(this string sourceStr)
    {
        return string.Format("<pre>{0}</pre>", sourceStr);
    }
    public static string GetJudgeData(this object sourceStr)
    {
        string strData = sourceStr.GetXMLData("DATA");
        string ptrn = @"\r\n《.*》";
        int iPos = -1;
        Match match = Regex.Match(strData, ptrn);
        if (match.Success)
            iPos = match.Index;

        if (iPos == -1)
            return strData;
        else
            return strData.Substring(0, iPos);
    }

    #region 取得要旨

    //取得要旨內容
    //例外還是很多
    //衛生福利類 署授食字第 1001404972 號 <FULL><![CDATA[根本沒有斷行就接內文了，其他筆資料會先斷行
    public static string GetXMLData(this object sourceStr, string Field)
    {
        string strDATA = "";
        int iLens = 0, iBPos = 0;
        if (Field.ToUpper() == "DATA")
        {
            iBPos = sourceStr.ToString().IndexOf("<DATA><![CDATA[") + "<DATA><![CDATA[".Length;
            iLens = sourceStr.ToString().IndexOf("\r\n]]></DATA>") - iBPos;
        }
        else
        {
            iBPos = sourceStr.ToString().IndexOf("<FULL><![CDATA[") + "<FULL><![CDATA[".Length;
            iLens = sourceStr.ToString().IndexOf("]]></FULL>") - iBPos;
        }
        if (iLens < 0) iLens = 0;
        strDATA = sourceStr.ToString().Substring(iBPos, iLens);

        return strDATA;

        /*
         <DATA><![CDATA[
民法第四百七十八條規定：消費借貸未定返還期限者，借用人得隨時返還
，貸與人亦得定一個月以上之相當期限催告返還。所謂貸與人得定一個月
以上之相當期限催告返還，非謂貸與人之催告必須定有期限，祇須貸與人
有催告之事實，而催告後已逾一個月以上相當期限者，即認借用人有返還
借用物之義務。
 
]]></DATA><FULL><![CDATA[
]]></FULL>
 
<DATA><![CDATA[
有關被繼承人死亡前所繼承之財產或華僑遺產中經審定之投資額及遺產中
水源特定區土地等，應該扣除一定百分比後課稅，經稽徵機關核課遺產稅
之價值，應屬未扣除部分，納稅義務人申請以該部分抵繳遺產稅時，其抵
繳價值之計算，則應以其核課遺產稅之價值為準
]]></DATA><FULL><![CDATA[全文內容：被繼承人死亡前 6  年至 9  年內繼承之財產、華僑遺產中經審定之投資
          額及遺產中水源特定區土地等，係遺產及贈與稅法第 17 條第 1  項第 7
          款、華僑回國投資其經審定之投資額課徵遺產稅優待辦法第 2  條及水源
          特定區土地減免土地增值稅贈與稅及遺產稅標準第 3  條等規定就該財產
          扣除一定百分比後課稅，稽徵機關核課遺產稅之價值，應屬未扣除部分，
          納稅義務人申請以該部分抵繳遺產稅時，其抵繳價值之計算，依遺產及贈
          與稅法施行細則第 46 條第 1  項規定，以其核課遺產稅之價值為準。至
          於扣除部分，其扣除利益仍歸納稅義務人所有，應無須併同抵繳移轉為國
          有。
]]></FULL>
         */
    }
    #endregion

    #region 拿掉條文要旨
    static Regex sm_rex = new Regex(@"\s*(（|\().*(）|\))\s*\n", RegexOptions.Multiline);
    static string sm_Gist = WebConfigurationManager.AppSettings["Gist"];
    public static string RemoveGist(this string FLDATA, bool isCommand)
    {
        //if (sm_Gist.CompareTo("ON") == 0 || isCommand) return FLDATA;
        //\s*(（|\().*[^刪除](）|\))\s*\n -->刪跟除不是組合起來排除...
        //\s*\(.*\)\s*\n
        //（.*）\s*\n
        Match m = sm_rex.Match(FLDATA);
        if (m.Success && m.Index == 0 && (m.Value.IndexOf("刪除") == -1 && m.Value.IndexOf("刪除") == -1))
            return FLDATA.Remove(m.Index, m.Value.Length);
        else
            return FLDATA;
    }

    #endregion

    //取代SQL Injection
    public static string ToSQL(this object source)
    {
        string[] arySQLIJ = { "'", "--", "’", ";", "＇", "%", "#", "/*", "*/", "=", "<", ">" };
        string strValue = source.ToString();
        for (int x = 0; x < arySQLIJ.Length; x++)
            strValue = strValue.Replace(arySQLIJ[x], "");

        return strValue;
    }
    //將純文字轉HTML
    public static string ToHTML(this object source)
    {
        string sourceStr = source.ToString();
        if (sourceStr.Trim().Length == 0)
            return "";
        else
            return sourceStr.Replace(" ", "&nbsp;").Replace(Environment.NewLine, "<br />").Replace("<br /><br />", "<br />");
    }
    public static string Repeat(this char c, int count)
    {
        return new String(c, count);
    }
    #endregion

    #region 格式判斷
    /// <summary>
    /// 數字格式判斷-字串轉數字，依據字串是否為數字傳回true或false
    /// </summary>
    /// <param input="ABC">字串 傳回：false</param>
    /// <param input="123">數字 傳回：true</param>
    /// <returns>回傳布林數值</returns>
    public static bool IsNumeric(this string input)
    {
        int n;
        return int.TryParse(input, out n);
    }
    #endregion

    #region 關鍵字詞
    //標記關鍵字
    public static string ToHighlight(this object source, string Keyword)
    {
        //利用Sanitizer.GetSafeHtmlFragment編譯過的html class name前面會多 x_
        //所以<span class="highlight">會變成<span class="x_highlight">
        return (new Highlighter(source.ToString(), Keyword, "<span class=\"highlight\">", "</span>")).Highlight();
    }
    //MS SQL 全文檢索邏輯運算符號
    //{ AND | & } | { AND NOT | &! } | { OR | | }
    public static string ConvertFullSearchKeyword(this string input)
    {
        return input.Replace("+", "|").Replace("-", "&!");
    }
    #endregion
}