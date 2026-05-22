using System;
using System.Collections.Generic;
using System.Linq;
using System.Text.RegularExpressions;
using System.Web;

/// <summary>
/// Validation 的摘要描述
/// </summary>
public class Validation
{
    #region Keyword驗證
    public static string hasSpecialCode(string s)
    {
        int c;
        char[] sA = s.ToCharArray();
        for (int i = 0; i < s.Length; i++)
        {
            c = ((int)sA[i]);
            if (!(
              ((c >= 48) && (c <= 57)) ||
              ((c >= 65) && (c <= 90)) ||
              ((c >= 97) && (c <= 122)) ||
              (c == 32) || (c == 33) ||
              (c == 38) || (c == 40) ||
              (c == 41) || (c == 43) ||
              (c == 45) || (c == 124) || (c > 255)
              ))
            {
                return sA[i].ToString();
            }
        }
        return "";
    }
    public static bool hasNormalChar(string s)
    {
        int c;
        bool b = false;
        char[] sA = s.ToCharArray();
        for (int i = 0; i < s.Length; i++)
        {
            c = ((int)sA[i]);
            if (((c >= 48) && (c <= 57)) ||
               ((c >= 65) && (c <= 90)) ||
               ((c >= 97) && (c <= 121)) ||
               (c > 127)
               )
            {
                b = true;
            }
        }
        return b;
    }

    static string operatorV = "+&-";
    //判斷是否為運算元
    public static bool isOperator(string s)
    {
        if (operatorV.IndexOf(s) != -1)
        {
            return true;
        }
        return false;
    }
    //綜合判斷
    public static bool validKeys(string keys)
    {
        if ((operandInBeginAndEnd(keys)) ||
            (twoOperandTogether(keys)) ||
            (invalidBrackets(keys)))
	// ||
        //  (hasInvalidChar(keys)))
        {
            return false;
        }
        else
        {
            return true;
        }
    }
    //運算元在字串前或後
    public static bool operandInBeginAndEnd(string keys)
    {
        string s, e;
        s = keys.Substring(0, 1);
        e = keys.Substring(keys.Length - 1, 1);
        if ((operatorV.IndexOf(s) != -1) ||
            (operatorV.IndexOf(e) != -1))
        {
            return true;
        }
        return false;
    }
    //兩個運算元併在一起
    public static bool twoOperandTogether(string keys)
    {
        int flag;
        bool bResult;
        flag = 0;
        bResult = false;
        char[] keysA = keys.ToCharArray();
        for (int i = 0; i < keys.Length; i++)
        {
            if (isOperator(keysA[i].ToString()))
            {
                if (flag == 0)
                {
                    flag = 1;
                }
                else
                {
                    bResult = true;
                }
            }
            else
            {
                flag = 0;
            }
        }
        return bResult;
    }
    //括號判斷
    public static bool invalidBrackets(string keys)
    {
        int bResult;
        int rbrk, lbrk;
        char[] keysA = keys.ToCharArray();
        rbrk = 0;
        lbrk = 0;

        bResult = 0;
        for (int i = 0; i < keys.Length; i++)
        {
            if (keysA[i].ToString() == "(")
            {                      //左括號                           
                if (i != 0)
                {                                 //在中間的左括號                   
                    if ((keysA[i - 1].ToString() != "(") &&
                       (!isOperator(keysA[i - 1].ToString())))
                    {       //左邊不是左括號或運算符就回傳錯誤 
                        bResult = 1;
                        break;
                    }
                }

                if (i == keys.Length - 1)
                {                     //左括號在字串結尾                 
                    bResult = 2;
                    break;
                }

                if (isOperator(keysA[i + 1].ToString()))
                {           //左括號的右邊直接接運算符          
                    bResult = 3;
                    break;
                }
                lbrk++;
            }

            if (keysA[i].ToString() == ")")
            {                      //右括號                           
                if (i != keys.Length - 1)
                {                       //在中間的右括號                   
                    if ((keysA[i + 1].ToString() != ")") &&
                       (!isOperator(keysA[i + 1].ToString())))
                    {       //右邊不是右括號或運算符就回傳錯誤 
                        bResult = 4;
                        break;
                    }
                }

                if (i == 0)
                {                                 //右括號在字串起頭                 
                    bResult = 5;
                    break;
                }

                if (isOperator(keysA[i - 1].ToString()))
                {           //右括號的左邊直接接運算符          
                    bResult = 6;
                    break;
                }
                rbrk++;
            }
        }
        if ((bResult == 0) && (lbrk != rbrk))
        {
            bResult = 7;
        }

        return (bResult != 0);
    }
    //除了中文、英文數字及()+-&外，是否有不可輸入的字元
    public static bool hasInvalidChar(string keys)
    {
        string ptrn = @"[^\u4e00-\u9fff0-9a-zA-Z\(\)&\+\-（）]";
        Regex regex = new Regex(ptrn);
        return regex.IsMatch(keys);
    }

    public static bool submitForm(string keys, ref string alert)
    {
        string s = keys;
        if (s != "" && !validKeys(s))
        {
            alert = "檢索字詞格式錯誤！請檢查後重新輸入！";
            if (HttpContext.Current.Request.Url.PathAndQuery.ToLower().IndexOf("eng") > -1)
                alert = "The keywords are incorrect, please reinput!";
            return false;
        }
        if (s.Trim() != "")
        {
            if (hasSpecialCode(s) != "")
            {
                alert = "檢索字詞不能含有特殊字元：" + hasSpecialCode(s) + "\n請重設查詢條件...";
                if (HttpContext.Current.Request.Url.PathAndQuery.ToLower().IndexOf("eng") > -1)
                    alert = "Please don't input special characters：'" + hasSpecialCode(s) + "'";
                return false;
            }
            else if (!hasNormalChar(s))
            {
                alert = "沒有輸入合法的檢索字詞，請重設查詢條件...";
                if (HttpContext.Current.Request.Url.PathAndQuery.ToLower().IndexOf("eng") > -1)
                    alert = "The keywords are incorrect, please reinput!";
                return false;
            }
            else
            {
                alert = "";
                return true;
            }
        }
        else
        {
            alert = "";
            return true;
        }
    }
    #endregion

    #region Sdate、Edate驗證
    public static bool check_date(string sd, string ed)
    {
        int sdi;
        int edi;
        if (sd == "") sd = "00000000";
        if (ed == "") ed = "80881231";
        if (int.TryParse(ed, out edi))
        {
            if (edi > 80881231)
            {
                ed = "80881231";
            }
        }
        else
        {
            return false;
        }
        if ((sd != "") || (ed != ""))
        {
            if (!int.TryParse(sd, out sdi) || !int.TryParse(ed, out edi))
                return false;
            if ((sd != "") || (ed != ""))
            {
                sd = transDate(sd, 0);
                ed = transDate(ed, 1);
            }
            if (sd.Length != 8 || ed.Length != 8)
                return false;
            if (int.Parse(sd) > int.Parse(ed))
            {
                return false;
            }
        }
        return true;
    }
    public static string transDate(string dstr, int se)
    {
        string dt = "";
        if (se == 0)
        {
            if (dstr == "")
            {
                dt = "19110000";
            }
            else
            {
                dt = (int.Parse(dstr) + 19110000).ToString();
            }
        }
        if (se == 1)
        {
            if (dstr == "")
            {
                dt = "99991231";
            }
            else
            {
                dt = (int.Parse(dstr) + 19110000).ToString();
            }
        }
        return dt;
    }
    #endregion
}