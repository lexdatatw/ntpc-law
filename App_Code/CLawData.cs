using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Web;

/// <summary>
/// 中文法規資料類別
/// </summary>
public class CLawData
{
    string DMGTPCvSQLConnectionString = ExtentionMethod.DMGTPCvSQLConnectionString();

    #region 法規基本資料
    /// <summary>
    /// 綜合查詢-綜合查詢結果-查閱內容-查詢結果
    /// </summary>
    public DataTable GetLawHeader(string no)
    {
        string strSQL = @"SELECT LNODATE, LNNDATE, LNSDATE, LNNAME, LNABNDN, REPEALDATE, LPCODE, LNDEFINE, LNSOURCE FROM FLNAME WHERE LNCODE = @LNCODE";

        SqlDataAdapter adp = new SqlDataAdapter(strSQL, DMGTPCvSQLConnectionString);
        adp.SelectCommand.Parameters.Add("@LNCODE", SqlDbType.VarChar, 8).Value = no;

        DataTable dt = new DataTable();
        adp.Fill(dt);

        return dt;
    }
    //法規查詢-送出查詢-任一法規-所有條文-無編章節
    public DataTable GetLawContent(string lsid)
    {
        string strSQL = @"SELECT FLCODE, FLNO, FLNO1, FLDATA FROM FLA WHERE FLCODE = @LSID ORDER BY FLNO1";

        SqlDataAdapter da = new SqlDataAdapter(strSQL, DMGTPCvSQLConnectionString);
        da.SelectCommand.Parameters.Add("@LSID", SqlDbType.VarChar, 8).Value = lsid;

        DataTable dt = new DataTable();
        da.Fill(dt);

        return dt;
    }
    /// <summary>
    /// 法規查詢-查詢"現行"法規是否有因條文排版無法完整呈現內容而需要使用下載檔案方式
    /// </summary>
    /// <param name="lsid"></param>
    /// <param name="lno"></param>
    /// <returns></returns>
    public string GetLawContentFull(string lsid, string lno)
    {
        string result = "";
        string strQry = "SELECT PFID,FLCODE,FLNO,FLFORM FROM FPLA WHERE FLFORM = '*' AND FLCODE = @FLCODE AND FLNO = @FLNO ";
        SqlDataAdapter da = new SqlDataAdapter(strQry, DMGTPCvSQLConnectionString);
        da.SelectCommand.Parameters.Add("@FLCODE", SqlDbType.VarChar, 8).Value = lsid;
        da.SelectCommand.Parameters.Add("@FLNO", SqlDbType.VarChar, 6).Value = lno;
        DataTable dt = new DataTable();
        da.Fill(dt);
        if (dt.Rows.Count > 0)
        {
            result = SafeIO.ToClear(dt.Rows[0]["PFID"].ToString());
        }
        return result;
    }
    /// <summary>
    /// 法規查詢-查詢"歷史"法規是否有因條文排版無法完整呈現內容而需要使用下載檔案方式
    /// </summary>
    /// <param name="lsid"></param>
    /// <param name="lno"></param>
    /// <returns></returns>
    public string GetHisLawContentFull(string lsid, string lno, string lnndate)
    {
        string result = "";
        string strQry = "SELECT PFID,FLCODE,FLNO,FLFORM FROM FPLAO WHERE FLFORM = '*' AND POTIME = @POTIME AND FLCODE = @FLCODE AND FLNO = @FLNO ";
        SqlDataAdapter da = new SqlDataAdapter(strQry, DMGTPCvSQLConnectionString);
        da.SelectCommand.Parameters.Add("@FLCODE", SqlDbType.VarChar, 8).Value = lsid;
        da.SelectCommand.Parameters.Add("@FLNO", SqlDbType.VarChar, 6).Value = lno;
        da.SelectCommand.Parameters.Add("@POTIME", SqlDbType.VarChar, 8).Value = lnndate;
        DataTable dt = new DataTable();
        da.Fill(dt);
        if (dt.Rows.Count > 0)
        {
            result = SafeIO.ToClear(dt.Rows[0]["PFID"].ToString());
        }
        return result;
    }
    //法規查詢-送出查詢-任一法規-所有條文-有編章節
    public DataTable GetLawContentSelectChapterResult(string lsid)
    {
        string strSQL = @"SELECT LCNO, LCNO1, LCHARCODE, LCDATA FROM FLCHAR WHERE LCCODE = @LSID ORDER BY LCNO1, LCHARCODE";

        SqlDataAdapter da = new SqlDataAdapter(strSQL, DMGTPCvSQLConnectionString);
        da.SelectCommand.Parameters.Add("@LSID", SqlDbType.VarChar, 8).Value = lsid;

        DataTable dt = new DataTable();
        da.Fill(dt);

        return dt;
    }
    //法規查詢-送出查詢-任一法規-編章節
    public DataTable GetLawContentSelectChapter(string lsid)
    {
        string strSQL = "SELECT LCNO, LCNO1, LCHARCODE, LCDATA FROM FLCHAR WHERE LCCODE = @LSID ORDER BY LCNO1, LCHARCODE";

        SqlDataAdapter da = new SqlDataAdapter(strSQL, DMGTPCvSQLConnectionString);
        da.SelectCommand.Parameters.Add("@LSID", SqlDbType.VarChar, 8).Value = lsid;

        DataTable dt = new DataTable();
        da.Fill(dt);

        return dt;
    }
    //法規查詢-送出查詢-任一法規-條號查詢
    public DataTable GetLawContentSelectArticleNoSearch(string LSID, string lno)
    {
        SqlDataAdapter da = new SqlDataAdapter("", DMGTPCvSQLConnectionString);
        SqlDataAdapter da01 = new SqlDataAdapter("", DMGTPCvSQLConnectionString);
        da.SelectCommand.Parameters.Add("@LSID", SqlDbType.VarChar, 8);
        da.SelectCommand.Parameters.Add("@LNO", SqlDbType.VarChar, 6);
        da.SelectCommand.Parameters.Add("@STARTLNO", SqlDbType.VarChar, 7);
        da.SelectCommand.Parameters.Add("@ENDLNO", SqlDbType.VarChar, 7);
        DataTable dt = new DataTable();
        DataTable dtforeach = new DataTable();
        string sql = "";
        string sql_01 = "";
        string startlno = "";
        string startlno_01 = "";
        string endlno = "";
        string lnosearch = "";
        string[] LawNoArray = lno.Split(',');
        foreach (var item in LawNoArray)
        {
            if (item.IndexOf('-') == -1)
            {
                if (item.IndexOf('.') > -1)
                {
                    lnosearch = item.Replace('.', '-').Trim();
                }
                else
                {
                    lnosearch = item.Trim();
                }
                sql = "SELECT FLNO, FLNO1, FLDATA FROM FLA WHERE FLCODE = @LSID AND FLNO = @LNO ORDER BY FLNO1";
            }
            if (item.IndexOf('-') > -1)
            {
                startlno = item.Substring(0, item.IndexOf('-'));

                if (startlno == "")
                {
                    startlno = "   0";
                }
                endlno = item.Substring(item.IndexOf('-') + 1, item.Length - item.IndexOf('-') - 1);
                if (endlno == "")
                {
                    endlno = "9999";
                }
                if (startlno.IndexOf('.') > -1)
                {
                    //startlno.Replace('.', '-');
                    startlno_01 = startlno.Replace('.', '-');
                    startlno_01 = startlno_01.Substring(0, startlno_01.Length - 2);
                    sql_01 = "SELECT FLNO, FLNO1 FROM FLA WHERE FLCODE = @LSID01 AND FLNO = @startlno01";
                    da01.SelectCommand.Parameters.Clear();
                    da01.SelectCommand.CommandText = sql_01;
                    da01.SelectCommand.Parameters.Add("@LSID01", SqlDbType.VarChar, 8).Value = LSID;
                    da01.SelectCommand.Parameters.Add("@startlno01", SqlDbType.VarChar, 7).Value = startlno_01.Trim();
                    DataTable dtforeach01 = new DataTable();
                    da01.Fill(dtforeach01);
                    startlno_01 = (dtforeach01.Rows[0]["FLNO1"].ToString());
                    startlno = startlno_01;
                }
                if (endlno.IndexOf('.') > -1)
                {
                    endlno.Replace('.', '-');
                    sql_01 = "SELECT FLNO, FLNO1 FROM FLA WHERE FLCODE = @LSID01 AND FLNO = @startlno01";
                    da01.SelectCommand.Parameters.Clear();
                    da01.SelectCommand.CommandText = sql_01;
                    da01.SelectCommand.Parameters.Add("@LSID01", SqlDbType.VarChar, 8).Value = LSID;
                    da01.SelectCommand.Parameters.Add("@startlno01", SqlDbType.VarChar, 7).Value = startlno_01.Trim();
                    DataTable dtforeach01 = new DataTable();
                    da01.Fill(dtforeach01);
                    endlno = (dtforeach01.Rows[0]["FLNO1"].ToString());
                }
                sql = "SELECT FLNO, FLNO1, FLDATA FROM FLA WHERE FLCODE = @LSID AND FLNO1 >= @STARTLNO AND FLNO1 <= @ENDLNO ORDER BY FLNO1";
            }
            da.SelectCommand.CommandText = sql;
            //da.SelectCommand.Parameters.Clear();
            da.SelectCommand.Parameters["@LSID"].Value = LSID;
            da.SelectCommand.Parameters["@LNO"].Value = lnosearch;
            da.SelectCommand.Parameters["@startlno"].Value = startlno.PadLeft(4);
            da.SelectCommand.Parameters["@endlno"].Value = endlno.PadLeft(4);
            da.Fill(dtforeach);
            dt.Merge(dtforeach);
            dtforeach = new DataTable();
        }
        DataView dv = dt.DefaultView;
        DataTable dtDistinct = new DataTable();
        dtDistinct = dv.ToTable(true, new string[] { "FLNO", "FLNO1", "FLDATA" });
        return dtDistinct;
    }
    //法規查詢-送出查詢-任一法規-法源依據
    public DataTable GetLawContentSelectFlaccord(string lsid)
    {
        string strSQL = @"SELECT ROW_NUMBER() OVER (ORDER BY N.LNNAME) AS RowNo, N.LSID, N.LNNAME, N.LNNDATE, N.LNABNDN FROM FLNAME AS N INNER JOIN FLACCORD AS A ON N.LSID = A.RELACODE WHERE A.FLCODE = @LSID";

        SqlDataAdapter da = new SqlDataAdapter(strSQL, DMGTPCvSQLConnectionString);
        da.SelectCommand.Parameters.Add("@LSID", SqlDbType.VarChar, 8).Value = lsid;

        DataTable dt = new DataTable();
        da.Fill(dt);

        return dt;
    }
    //法規查詢-送出查詢-任一法規-附屬法規
    public DataTable GetLawContentSelectFlslave(string lsid)
    {
        string strSQL = @"SELECT ROW_NUMBER() OVER (ORDER BY N.LNNAME) AS RowNo, N.LSID, N.LNNAME, N.LNNDATE, N.LNABNDN FROM FLNAME AS N INNER JOIN FLSLAVE AS S ON N.LSID = S.RELACODE WHERE S.FLCODE = @LSID";

        SqlDataAdapter da = new SqlDataAdapter(strSQL, DMGTPCvSQLConnectionString);
        da.SelectCommand.Parameters.Add("@LSID", SqlDbType.VarChar, 8).Value = lsid;

        DataTable dt = new DataTable();
        da.Fill(dt);

        return dt;
    }
    //法規查詢-送出查詢-任一法規-修正條文
    public DataTable GetLawContentSelectFlamend(string lsid)
    {
        string strSQL = @"SELECT FLNO, FLDATA, FLNO1 FROM FLA WHERE FLCODE = @LSID AND FLNO IN (SELECT FLNO FROM FLAMEND WHERE FLCODE = @LSID) ORDER BY FLNO1";

        SqlDataAdapter da = new SqlDataAdapter(strSQL, DMGTPCvSQLConnectionString);
        da.SelectCommand.Parameters.Add("@LSID", SqlDbType.VarChar, 8).Value = lsid;

        DataTable dt = new DataTable();
        da.Fill(dt);

        return dt;
    }
    //法規查詢-送出查詢(By Content)-任一法規
    public DataTable GetLawContentBySearch(string lsid, string K1, string K2, string K3, string K4)
    {
        string strSQL = "SELECT FLCODE, FLNO, FLNO1, FLDATA FROM FLA WHERE FLCODE = @LSID";

        string sK1 = string.IsNullOrEmpty(K1) ? "" : string.Format("\"{0}\"", K1);
        string sK2 = string.IsNullOrEmpty(K2) ? "" : string.Format("\"{0}\"", K2);
        string sK3 = string.IsNullOrEmpty(K3) ? "" : string.Format("\"{0}\"", K3);
        string sK4 = string.IsNullOrEmpty(K4) ? "" : string.Format("\"{0}\"", K4);

        List<string> conditions = new List<string>();

        if (!string.IsNullOrEmpty(K1))
            conditions.Add("(CONTAINS(FLDATA, @K1) OR CONVERT(NVARCHAR(MAX), FLDATA) LIKE @K101)");

        if (!string.IsNullOrEmpty(K2))
            conditions.Add("(CONTAINS(FLDATA, @K2) OR CONVERT(NVARCHAR(MAX), FLDATA) LIKE @K201)");

        string combinedConditions = "";
        if (conditions.Count > 0)
        {
            combinedConditions = string.Join(" AND ", conditions.ToArray());
        }

        if (!string.IsNullOrEmpty(K3))
        {
            string k3Sql = "(CONTAINS(FLDATA, @K3) OR CONVERT(NVARCHAR(MAX), FLDATA) LIKE @K301)";
            combinedConditions = (combinedConditions == "") ? k3Sql : string.Format("({0} OR {1})", combinedConditions, k3Sql);
        }

        if (!string.IsNullOrEmpty(K4))
        {
            string k4Sql = "NOT (CONTAINS(FLDATA, @K4) OR CONVERT(NVARCHAR(MAX), FLDATA) LIKE @K401)";
            combinedConditions = (combinedConditions == "") ? k4Sql : string.Format("{0} AND {1}", combinedConditions, k4Sql);
        }

        if (!string.IsNullOrEmpty(combinedConditions))
        {
            strSQL += " AND (" + combinedConditions + ")";
        }

        strSQL += " ORDER BY FLNO1";

        SqlDataAdapter da = new SqlDataAdapter(strSQL, DMGTPCvSQLConnectionString);

        da.SelectCommand.Parameters.Add("@LSID", SqlDbType.VarChar, 8).Value = lsid;

        da.SelectCommand.Parameters.Add("@K1", SqlDbType.NVarChar).Value = sK1;
        da.SelectCommand.Parameters.Add("@K101", SqlDbType.NVarChar).Value = "%" + K1 + "%";

        da.SelectCommand.Parameters.Add("@K2", SqlDbType.NVarChar).Value = sK2;
        da.SelectCommand.Parameters.Add("@K201", SqlDbType.NVarChar).Value = "%" + K2 + "%";

        da.SelectCommand.Parameters.Add("@K3", SqlDbType.NVarChar).Value = sK3;
        da.SelectCommand.Parameters.Add("@K301", SqlDbType.NVarChar).Value = "%" + K3 + "%";

        da.SelectCommand.Parameters.Add("@K4", SqlDbType.NVarChar).Value = sK4;
        da.SelectCommand.Parameters.Add("@K401", SqlDbType.NVarChar).Value = "%" + K4 + "%";
        try
        {
            DataTable dt = new DataTable();
            da.Fill(dt);

            return dt;
        }
        catch (Exception ex)
        {
            throw new Exception("查詢法規資料時發生資料庫錯誤。", ex);
        }

    }
    //法規查詢-友善列印-無編章節
    public DataTable GetLawContentByPrintFLAWDAT0202(string lsid, string K1, string K2, string K3, string K4, string flno)
    {

        if (flno != "")
        {
            SqlDataAdapter da = new SqlDataAdapter("", DMGTPCvSQLConnectionString);
            da.SelectCommand.Parameters.Add("@LSID", SqlDbType.VarChar, 8);
            da.SelectCommand.Parameters.Add("@LNO", SqlDbType.VarChar, 6);
            da.SelectCommand.Parameters.Add("@STARTLNO", SqlDbType.VarChar, 7);
            da.SelectCommand.Parameters.Add("@ENDLNO", SqlDbType.VarChar, 7);
            DataTable dt = new DataTable();
            DataTable dtforeach = new DataTable();
            string sql = "";
            string startlno = "";
            string endlno = "";
            string lnosearch = "";
            string[] LawNoArray = flno.Split(',');
            foreach (var item in LawNoArray)
            {
                if (item.IndexOf('-') == -1)
                {
                    if (item.IndexOf('.') > -1)
                    {
                        lnosearch = item.Replace('.', '-').Trim();
                    }
                    else
                    {
                        lnosearch = item.Trim();
                    }
                    sql = "SELECT FLNO, FLNO1, FLDATA FROM FLA WHERE FLCODE = @LSID AND FLNO = @LNO ORDER BY FLNO1";
                }
                if (item.IndexOf('-') > -1)
                {
                    startlno = item.Substring(0, item.IndexOf('-'));
                    if (startlno == "")
                    {
                        startlno = "   0";
                    }
                    endlno = item.Substring(item.IndexOf('-') + 1, item.Length - item.IndexOf('-') - 1);
                    if (endlno == "")
                    {
                        endlno = "9999";
                    }
                    if (startlno.IndexOf('.') > -1)
                    {
                        startlno.Replace('.', '-');
                    }
                    if (endlno.IndexOf('.') > -1)
                    {
                        endlno.Replace('.', '-');
                    }
                    sql = "SELECT FLNO, FLNO1, FLDATA FROM FLA WHERE FLCODE = @LSID AND FLNO1 >= @STARTLNO AND FLNO1 <= @ENDLNO ORDER BY FLNO1";
                }
                da.SelectCommand.CommandText = sql;
                da.SelectCommand.Parameters["@LSID"].Value = lsid;
                da.SelectCommand.Parameters["@LNO"].Value = lnosearch;
                da.SelectCommand.Parameters["@startlno"].Value = startlno.PadLeft(4);
                da.SelectCommand.Parameters["@endlno"].Value = endlno.PadLeft(4);
                da.Fill(dtforeach);
                dt.Merge(dtforeach);
                dtforeach = new DataTable();
            }
            return dt;
        }
        else
        {
            string strSQL = @"SELECT FLCODE,FLNO,FLNO1,FLDATA FROM FLA WHERE FLCODE=@LSID";

            SqlDataAdapter da = new SqlDataAdapter("", DMGTPCvSQLConnectionString);
            da.SelectCommand.Parameters.Add("@LSID", SqlDbType.VarChar, 8).Value = lsid;
            if (K1 != "" || K2 != "" || K3 != "" || K4 != "") strSQL += " AND (";
            if (K1 != "" && strSQL.Substring(strSQL.Length - 1, 1) != "(")
                strSQL += " AND CONTAINS(FLDATA, @K1)";
            else if (K1 != "" && strSQL.Substring(strSQL.Length - 1, 1) == "(")
                strSQL += "CONTAINS(FLDATA, @K1)";
            if (K2 != "" && strSQL.Substring(strSQL.Length - 1, 1) != "(")
                strSQL += " AND CONTAINS(FLDATA, @K2)";
            else if (K2 != "" && strSQL.Substring(strSQL.Length - 1, 1) == "(")
                strSQL += "CONTAINS(FLDATA, @K2)";
            if (K3 != "" && strSQL.Substring(strSQL.Length - 1, 1) != "(")
                strSQL += " OR CONTAINS(FLDATA, @K3)";
            else if (K3 != "" && strSQL.Substring(strSQL.Length - 1, 1) == "(")
                strSQL += "CONTAINS(FLDATA, @K3)";
            if (K4 != "" && strSQL.Substring(strSQL.Length - 1, 1) != "(")
                strSQL += " AND NOT CONTAINS(FLDATA, @K4)";
            else if (K4 != "" && strSQL.Substring(strSQL.Length - 1, 1) == "(")
                strSQL += "CONTAINS(FLDATA, @K4)";
            if (K1 != "" || K2 != "" || K3 != "" || K4 != "") strSQL += " )";

            strSQL += " ORDER BY FLNO1";

            da.SelectCommand.CommandText = strSQL;
            da.SelectCommand.Parameters.Add("@K1", SqlDbType.NVarChar).Value = K1;
            da.SelectCommand.Parameters.Add("@K2", SqlDbType.NVarChar).Value = K2;
            da.SelectCommand.Parameters.Add("@K3", SqlDbType.NVarChar).Value = K3;
            da.SelectCommand.Parameters.Add("@K4", SqlDbType.NVarChar).Value = K4;
            DataTable dt = new DataTable();
            da.Fill(dt);

            return dt;
        }
    }

    public DataTable GetLawContentByPrintFLAWDAT0202_20240417(string lsid, string K1, string K2, string K3, string K4, string flno)
    {
        if (flno.Trim().Length > 0)
        {
            SqlDataAdapter da = new SqlDataAdapter("", DMGTPCvSQLConnectionString);
            SqlDataAdapter da01 = new SqlDataAdapter("", DMGTPCvSQLConnectionString);
            da.SelectCommand.Parameters.Add("@LSID", SqlDbType.VarChar, 8);
            da.SelectCommand.Parameters.Add("@LNO", SqlDbType.VarChar, 6);
            da.SelectCommand.Parameters.Add("@STARTLNO", SqlDbType.VarChar, 7);
            da.SelectCommand.Parameters.Add("@ENDLNO", SqlDbType.VarChar, 7);
            DataTable dt = new DataTable();
            DataTable dtforeach = new DataTable();
            string sql = "";
            string sql_01 = "";
            string startlno = "";
            string startlno_01 = "";
            string endlno = "";
            string lnosearch = "";
            string[] LawNoArray = flno.Split(',');
            foreach (var item in LawNoArray)
            {
                if (item.IndexOf('-') == -1)
                {
                    if (item.IndexOf('.') > -1)
                    {
                        lnosearch = item.Replace('.', '-').Trim();
                    }
                    else
                    {
                        lnosearch = item.Trim();
                    }
                    sql = "SELECT FLNO, FLNO1, FLDATA FROM FLA WHERE FLCODE = @LSID AND FLNO = @LNO ORDER BY FLNO1";
                }
                if (item.IndexOf('-') > -1)
                {
                    startlno = item.Substring(0, item.IndexOf('-'));

                    if (startlno == "")
                    {
                        startlno = "   0";
                    }
                    endlno = item.Substring(item.IndexOf('-') + 1, item.Length - item.IndexOf('-') - 1);
                    if (endlno == "")
                    {
                        endlno = "9999";
                    }
                    if (startlno.IndexOf('.') > -1)
                    {
                        //startlno.Replace('.', '-');
                        startlno_01 = startlno.Replace('.', '-');
                        startlno_01 = startlno_01.Substring(0, startlno_01.Length - 2);
                        sql_01 = "SELECT FLNO, FLNO1 FROM FLA WHERE FLCODE = @LSID01 AND FLNO = @startlno01";
                        da01.SelectCommand.Parameters.Clear();
                        da01.SelectCommand.CommandText = sql_01;
                        da01.SelectCommand.Parameters.Add("@LSID01", SqlDbType.VarChar, 8).Value = lsid;
                        da01.SelectCommand.Parameters.Add("@startlno01", SqlDbType.VarChar, 7).Value = startlno_01.Trim();
                        DataTable dtforeach01 = new DataTable();
                        da01.Fill(dtforeach01);
                        startlno_01 = (dtforeach01.Rows[0]["FLNO1"].ToString());
                        startlno = startlno_01;
                    }
                    if (endlno.IndexOf('.') > -1)
                    {
                        endlno.Replace('.', '-');
                        sql_01 = "SELECT FLNO, FLNO1 FROM FLA WHERE FLCODE = @LSID01 AND FLNO = @startlno01";
                        da01.SelectCommand.Parameters.Clear();
                        da01.SelectCommand.CommandText = sql_01;
                        da01.SelectCommand.Parameters.Add("@LSID01", SqlDbType.VarChar, 8).Value = lsid;
                        da01.SelectCommand.Parameters.Add("@startlno01", SqlDbType.VarChar, 7).Value = startlno_01.Trim();
                        DataTable dtforeach01 = new DataTable();
                        da01.Fill(dtforeach01);
                        endlno = (dtforeach01.Rows[0]["FLNO1"].ToString());
                    }
                    sql = "SELECT FLNO, FLNO1, FLDATA FROM FLA WHERE FLCODE = @LSID AND FLNO1 >= @STARTLNO AND FLNO1 <= @ENDLNO ORDER BY FLNO1";
                }
                da.SelectCommand.CommandText = sql;
                //da.SelectCommand.Parameters.Clear();
                da.SelectCommand.Parameters["@LSID"].Value = lsid;
                da.SelectCommand.Parameters["@LNO"].Value = lnosearch;
                da.SelectCommand.Parameters["@startlno"].Value = startlno.PadLeft(4);
                da.SelectCommand.Parameters["@endlno"].Value = endlno.PadLeft(4);
                da.Fill(dtforeach);
                dt.Merge(dtforeach);
                dtforeach = new DataTable();
            }
            DataView dv = dt.DefaultView;
            DataTable dtDistinct = new DataTable();
            dtDistinct = dv.ToTable(true, new string[] { "FLNO", "FLNO1", "FLDATA" });
            return dtDistinct;
        }
        else//全部
        {
            string strSQL = @"SELECT FLCODE,FLNO,FLNO1,FLDATA FROM FLA WHERE FLCODE=@LSID";

            SqlDataAdapter da = new SqlDataAdapter("", DMGTPCvSQLConnectionString);
            da.SelectCommand.Parameters.Add("@LSID", SqlDbType.VarChar, 8).Value = lsid;
            if (K1 != "" || K2 != "" || K3 != "" || K4 != "") strSQL += " AND (";
            if (K1 != "" && strSQL.Substring(strSQL.Length - 1, 1) != "(")
                strSQL += " AND CONTAINS(FLDATA, @K1)";
            else if (K1 != "" && strSQL.Substring(strSQL.Length - 1, 1) == "(")
                strSQL += "CONTAINS(FLDATA, @K1)";
            if (K2 != "" && strSQL.Substring(strSQL.Length - 1, 1) != "(")
                strSQL += " AND CONTAINS(FLDATA, @K2)";
            else if (K2 != "" && strSQL.Substring(strSQL.Length - 1, 1) == "(")
                strSQL += "CONTAINS(FLDATA, @K2)";
            if (K3 != "" && strSQL.Substring(strSQL.Length - 1, 1) != "(")
                strSQL += " OR CONTAINS(FLDATA, @K3)";
            else if (K3 != "" && strSQL.Substring(strSQL.Length - 1, 1) == "(")
                strSQL += "CONTAINS(FLDATA, @K3)";
            if (K4 != "" && strSQL.Substring(strSQL.Length - 1, 1) != "(")
                strSQL += " AND NOT CONTAINS(FLDATA, @K4)";
            else if (K4 != "" && strSQL.Substring(strSQL.Length - 1, 1) == "(")
                strSQL += "CONTAINS(FLDATA, @K4)";
            if (K1 != "" || K2 != "" || K3 != "" || K4 != "") strSQL += " )";

            strSQL += " ORDER BY FLNO1";

            da.SelectCommand.CommandText = strSQL;
            da.SelectCommand.Parameters.Add("@K1", SqlDbType.NVarChar).Value = K1;
            da.SelectCommand.Parameters.Add("@K2", SqlDbType.NVarChar).Value = K2;
            da.SelectCommand.Parameters.Add("@K3", SqlDbType.NVarChar).Value = K3;
            da.SelectCommand.Parameters.Add("@K4", SqlDbType.NVarChar).Value = K4;
            DataTable dt = new DataTable();
            da.Fill(dt);

            return dt;
        }//end if

    }
    /// <summary>
    /// 綜合查詢-綜合查詢結果-查閱內容-查詢結果-相關圖表
    /// </summary>
    public DataTable GetAllFile(string lsid)
    {
        /*
        string strSQL = @"SELECT * FROM (SELECT F.PFID, F.PFNAME, F.PFEXT, '0' AS FLNO 
FROM FPFILE AS F INNER JOIN FPLN AS L ON F.PFID = L.PFID
WHERE L.LNCODE = @LSID 
UNION
SELECT F.PFID, F.PFNAME, F.PFEXT ,FLNO=(SELECT TOP 1 RTRIM(LTRIM(FLNO)) FROM FPLA AS F WHERE F.PFID=L.PFID FOR XML PATH(''))
FROM FPFILE AS F INNER JOIN FPLA AS L ON F.PFID = L.PFID
WHERE L.FLCODE = @LSID AND ISNULL(L.FLFORM, '') <> '*') AS FF ORDER BY FF.FLNO";
        */
        string strSQL = "";

        /*
        strSQL += "SELECT * FROM (";
            strSQL += "(";
            strSQL += "SELECT L.SORT,F.PFID, F.PFNAME, F.PFEXT, '0' AS FLNO, ''AS FLNO1 ";
            strSQL += "FROM FPFILE AS F INNER JOIN FPLN AS L ON F.PFID = L.PFID ";
            strSQL += "WHERE L.LNCODE = @LSID";
            strSQL += ")";
        strSQL += " UNION ";
            strSQL += "(";
            strSQL += "SELECT L.SORT,F.PFID, F.PFNAME, F.PFEXT ,FLNO=(SELECT TOP 1 RTRIM(LTRIM(FLNO)) FROM FPLA AS F WHERE F.PFID=L.PFID FOR XML PATH('')),LL.FLNO1 ";
            strSQL += "FROM FPFILE AS F INNER JOIN FPLA AS L ON F.PFID = L.PFID ";
            strSQL += "inner join FLA as LL on L.FLCODE = LL.FLCODE and L.FLNO = LL.FLNO ";
            strSQL += "WHERE L.FLCODE = @LSID AND ISNULL(L.FLFORM, '') <> '*'";
            strSQL += ")";
        strSQL += ") as TA ";
        strSQL += "ORDER BY FLNO1,SORT;";
        */

        strSQL += "WITH cte AS ";
        strSQL += "(";
        strSQL += "SELECT *, ROW_NUMBER() OVER (PARTITION BY PFID ORDER BY FLNO) AS rn FROM (";
        strSQL += "(";
        strSQL += "SELECT L.SORT,F.PFID, F.PFNAME, F.PFEXT, '0' AS FLNO, ''AS FLNO1 FROM FPFILE AS F INNER JOIN FPLN AS L ON F.PFID = L.PFID WHERE L.LNCODE = @LSID";
        strSQL += ")";
        strSQL += " UNION ";
        strSQL += "(";
        strSQL += "SELECT L.SORT,F.PFID, F.PFNAME, F.PFEXT ,LL.FLNO ,LL.FLNO1 ";
        strSQL += "FROM FPFILE AS F ";
        strSQL += "INNER JOIN FPLA AS L ";
        strSQL += "ON F.PFID = L.PFID ";
        strSQL += "inner join FLA as LL ";
        strSQL += "on L.FLCODE = LL.FLCODE and L.FLNO = LL.FLNO ";
        strSQL += "WHERE L.FLCODE = @LSID AND ISNULL(L.FLFORM, '') <> '*'";
        strSQL += ")";
        strSQL += ") as TA ";
        strSQL += ") ";
        strSQL += "SELECT * ";
        strSQL += "FROM cte ";
        strSQL += "WHERE rn = 1 order by FLNO1,SORT";


        SqlDataAdapter da = new SqlDataAdapter(strSQL, DMGTPCvSQLConnectionString);
        da.SelectCommand.Parameters.Add("@LSID", SqlDbType.VarChar, 8).Value = lsid;

        DataTable dt = new DataTable();
        da.Fill(dt);

        return dt;
    }
    //法規查詢-檔案下載
    public DLCFile GetFileContext(string pfid)
    {
        string strSQL = @"SELECT PFILE as FC, PFNAME + PFEXT as FN FROM FPFILE WHERE PFID=@PFID";
        if (strSQL.Length == 0) return null;

        SqlConnection Conn = new SqlConnection(DMGTPCvSQLConnectionString);
        SqlCommand Comm = new SqlCommand(strSQL, Conn);
        Comm.Parameters.Add("@PFID", SqlDbType.VarChar, 10).Value = pfid;
        Conn.Open();
        SqlDataReader dr = Comm.ExecuteReader();
        DLCFile dFile = null;
        if (dr.Read())
        {
            dFile = new DLCFile();
            dFile.FileContent = (byte[])dr["FC"];
            dFile.FileName = dr["FN"].ToString().Trim();
        }
        dr.Close();
        Conn.Close();

        return dFile;
    }
    /// <summary>
    /// 法規體系
    /// </summary>
    public DataTable GetSystemList(string no)
    {

        string strSQL = @"SELECT A.LNCODE,A.LNNAME,A.LNABNDN, LNNDATE,B.TYPENO,B.TNUM,B.UNUM,B.RNO,A.REPEALDATE,
                          C.LNCODE AS FPLNID,D.FLCODE AS FPLAID 
                          FROM FLNAME AS A INNER JOIN FLREC AS B ON A.LNCODE=B.CODE1 
                          LEFT JOIN (SELECT DISTINCT LNCODE FROM FPLN ) AS C ON A.LNCODE = C.LNCODE 
                          LEFT JOIN (SELECT DISTINCT FLCODE FROM FPLA ) AS D ON A.LNCODE = D.FLCODE 
                          WHERE A.LNCODE LIKE @LNCODE
                          ORDER BY isnull(A.LNABNDN,''),B.TYPE,A.LPCODE,A.LNNDATE DESC, A.LNNAME DESC"; //,B.TYPE,A.LPCODE,

        SqlDataAdapter adp = new SqlDataAdapter(strSQL, DMGTPCvSQLConnectionString);
        adp.SelectCommand.Parameters.Add("@LNCODE", SqlDbType.VarChar, 8).Value = no + "%";

        DataTable dt = new DataTable();
        adp.Fill(dt);

        return dt;
    }
    /// <summary>
    /// 法規位階
    /// </summary>
    public DataTable GetRankList(string name)
    {

        string strSQL = @"SELECT A.LNNAME as LNNAME, CASE WHEN LNABNDN IS NULL AND REPEALDATE <> '' AND REPEALDATE < CONVERT(VARCHAR, GETDATE(), 112) THEN '*' ELSE LNABNDN END AS LNABNDN, 
                          LNNDATE, A.LNCODE, B.TYPENO as TYPENO, TNUM, UNUM, RNO, REPEALDATE,
                          CASE WHEN REPEALDATE IS NOT NULL AND REPEALDATE < CONVERT(VARCHAR, GETDATE(), 112) OR LNABNDN ='*' THEN '*' ELSE NULL END AS FEI ,
                          C.LNCODE AS FPLNID,D.FLCODE AS FPLAID 
                          FROM FLNAME AS A INNER JOIN FLREC AS B ON B.CODE1=A.LNCODE
                          LEFT JOIN (SELECT DISTINCT LNCODE FROM FPLN ) AS C ON A.LNCODE = C.LNCODE
                          LEFT JOIN (SELECT DISTINCT FLCODE FROM FPLA ) AS D ON A.LNCODE = D.FLCODE
                          WHERE B.TYPE = @TYPE
                          ORDER BY LNABNDN, FEI , LNNDATE DESC,B.TYPENO, TNUM, UNUM";

        SqlDataAdapter adp = new SqlDataAdapter(strSQL, DMGTPCvSQLConnectionString);
        adp.SelectCommand.Parameters.Add("@TYPE", SqlDbType.VarChar, 20).Value = name;

        DataTable dt = new DataTable();
        adp.Fill(dt);

        return dt;
    }
    /// <summary>
    /// 法規名稱
    /// </summary>
    public DataTable GetNameList(string fn)
    {
        string containsSearch = string.Format("\"{0}\"", fn);

        string strSQL = @"SELECT 
    CASE 
        WHEN A.LGCODE LIKE '02%' THEN 1 
        ELSE 2 
    END AS OrgType,
    A.LNCODE,
    A.LNNAME,
    A.LNABNDN,
    A.LNNDATE,
    B.TYPENO,
    B.TNUM,
    B.UNUM,
    B.RNO,
    CASE 
        WHEN  A.LNABNDN = '*' THEN '*' 
        ELSE NULL 
    END AS FEI,
    C.LNCODE AS FPLNID,
    D.FLCODE AS FPLAID
FROM FLNAME AS A
INNER JOIN FLREC AS B ON A.LNCODE = B.CODE1
LEFT JOIN (SELECT DISTINCT LNCODE FROM FPLN) AS C ON A.LNCODE = C.LNCODE
LEFT JOIN (SELECT DISTINCT FLCODE FROM FPLA) AS D ON A.LNCODE = D.FLCODE
WHERE 
    (CONTAINS(A.LNNAME, @LNNAME) OR A.LNNAME LIKE @LNNAME_LIKE)
ORDER BY 
    OrgType ASC,     
    FEI ASC,         
    A.LNNDATE DESC,  
    B.TYPENO,
    B.TNUM,
    B.UNUM,
    A.LNNAME;";

        using (SqlDataAdapter adp = new SqlDataAdapter(strSQL, DMGTPCvSQLConnectionString))
        {
            adp.SelectCommand.Parameters.Add("@LNNAME", SqlDbType.NVarChar, 500).Value = containsSearch;
            adp.SelectCommand.Parameters.Add("@LNNAME_LIKE", SqlDbType.NVarChar, 500).Value = "%" + fn + "%";

            DataTable dt = new DataTable();
            adp.Fill(dt);

            return dt;
        }
    }

    /// <summary>
    /// 綜合查詢
    /// </summary>
    public DataTable GetComplexList(string K1, string K2, string K3, string K4, string N1, string N2, string StartDate, string EndDate, string SKind)
    {
        DataTable dt = new DataTable();
        string strSQL = "";

        if (SKind == "l")
        {
            strSQL = @"SELECT 
                        CASE WHEN flname.LGCODE LIKE '02%' THEN 1 ELSE 2 END AS OrgType,
                        LEFT(fla.flcode, 1) AS C,
                        fla.flcode,
                        COUNT(*) AS COUNT,
                        flname.lnname,
                        flname.lnabndn,
                        flname.lnndate,
                        flrec.typeno,
                        flrec.tnum,
                        flrec.unum,
                        flrec.rno,
                        flname.repealdate,
                        CASE WHEN flname.repealdate IS NOT NULL OR flname.lnabndn = '*' THEN '*' ELSE NULL END AS FEI
                    FROM fla
                    LEFT JOIN flname ON fla.flcode = flname.lncode
                    LEFT JOIN flrec ON flname.lncode = flrec.code1
                    WHERE 1 = 1";

            //WHERE
            if (K1 != "" || K2 != "" || K3 != "" || K4 != "")
            {
                strSQL += " AND (";
                string kLogic = "";
                if (K1 != "") kLogic += "(CONTAINS(FLDATA, @K1) OR FLDATA LIKE @K101)";
                if (K2 != "") kLogic += (kLogic != "" ? " AND " : "") + "(CONTAINS(FLDATA, @K2) OR FLDATA LIKE @K201)";
                if (K3 != "") kLogic += (kLogic != "" ? " OR " : "") + "(CONTAINS(FLDATA, @K3) OR FLDATA LIKE @K301)";
                if (K4 != "") kLogic = (kLogic != "" ? "(" + kLogic + ")" : "") + " AND NOT (CONTAINS(FLDATA, @K4) OR FLDATA LIKE @K401)";
                strSQL += kLogic + ")";
            }

            if (StartDate != "") strSQL += " AND LNNDATE >= @SDATE";
            if (EndDate != "") strSQL += " AND LNNDATE <= @EDATE";

            strSQL += @" GROUP BY 
                        flname.LGCODE, fla.flcode, flname.lnname, flname.lnabndn, 
                        flname.lnndate, flrec.typeno, flrec.tnum, flrec.unum, 
                        flrec.rno, flname.repealdate
                    ORDER BY 
                        OrgType ASC, FEI ASC, flname.lnndate DESC, flrec.typeno, flrec.tnum";

            SqlDataAdapter adp = new SqlDataAdapter(strSQL, DMGTPCvSQLConnectionString);
            AddCommonParameters(adp, K1, K2, K3, K4, StartDate, EndDate);
            adp.Fill(dt);
        }

        //司法解釋 (SKind = "c") / 判例裁判 (SKind = "j") / 決議 (SKind = "d") / 法律問題 (SKind = "q")
        else if ("cjdq".Contains(SKind))
        {
            string table = "", prefix = "";
            if (SKind == "c") { table = "FCOURT"; prefix = "C"; }
            else if (SKind == "j") { table = "FJUDGE"; prefix = "J"; }
            else if (SKind == "d") { table = "FDECISON"; prefix = "D"; }
            else if (SKind == "q") { table = "FQUESTON"; prefix = "Q"; }

            strSQL = string.Format("SELECT {0}CODE, COUNT(*) AS COUNT FROM {1} WHERE {0}CODE IS NOT NULL", prefix, table);

            if (N1 != "" && SKind != "d" && SKind != "q") strSQL += string.Format(" AND ({0}CASE LIKE @N1)", prefix);
            if (N2 != "") strSQL += string.Format(" AND ({0}NO = @N2)", prefix);

            if (StartDate != "") strSQL += string.Format(" AND ({0}DATE >= @SDATE)", prefix);
            if (EndDate != "") strSQL += string.Format(" AND ({0}DATE <= @EDATE)", prefix);

            strSQL += " AND (1=1";
            if (K1 != "") strSQL += string.Format(" AND (CONTAINS({0}DATA, @K1) OR CONTAINS({0}FULL, @K1))", prefix);
            if (K2 != "") strSQL += string.Format(" AND (CONTAINS({0}DATA, @K2) OR CONTAINS({0}FULL, @K2))", prefix);
            if (K3 != "") strSQL += string.Format(" OR (CONTAINS({0}DATA, @K3) OR CONTAINS({0}FULL, @K3))", prefix);
            if (K4 != "") strSQL += string.Format(" AND NOT (CONTAINS({0}DATA, @K4) OR CONTAINS({0}FULL, @K4))", prefix);
            strSQL += ")";

            strSQL += string.Format(" GROUP BY {0}CODE", prefix);

            SqlDataAdapter adp = new SqlDataAdapter(strSQL, DMGTPCvSQLConnectionString);
            if (N1 != "") adp.SelectCommand.Parameters.Add("@N1", SqlDbType.NVarChar).Value = "%" + N1 + "%";
            if (N2 != "") adp.SelectCommand.Parameters.Add("@N2", SqlDbType.NVarChar).Value = N2;
            AddCommonParameters(adp, K1, K2, K3, K4, StartDate, EndDate);
            adp.Fill(dt);
        }

        // 行政函釋 (SKind = "e")
        else if (SKind == "e")
        {
            strSQL = @"SELECT ECODE, COUNT(*) AS COUNT FROM FEXECUTE WHERE ECODE IS NOT NULL";
            if (N1 != "") strSQL += " AND (ECASE LIKE @N1)";
            if (N2 != "") strSQL += " AND (ENO = @N2)";
            if (StartDate != "") strSQL += " AND (EDATE >= @SDATE)";
            if (EndDate != "") strSQL += " AND (EDATE <= @EDATE)";

            strSQL += " AND (1=1";
            if (K1 != "") strSQL += " AND (CONTAINS(EDATA, @K1) OR CONTAINS(EFULL, @K1))";
            if (K2 != "") strSQL += " AND (CONTAINS(EDATA, @K2) OR CONTAINS(EFULL, @K2))";
            if (K3 != "") strSQL += " OR (CONTAINS(EDATA, @K3) OR CONTAINS(EFULL, @K3))";
            if (K4 != "") strSQL += " AND NOT (CONTAINS(EDATA, @K4) OR CONTAINS(EFULL, @K4))";
            strSQL += ")";

            strSQL += " AND ECODE NOT LIKE 'Z%' GROUP BY ECODE";

            SqlDataAdapter adp = new SqlDataAdapter(strSQL, DMGTPCvSQLConnectionString);
            adp.SelectCommand.Parameters.Add("@N1", SqlDbType.NVarChar).Value = "%" + N1 + "%";
            adp.SelectCommand.Parameters.Add("@N2", SqlDbType.NVarChar).Value = N2;
            AddCommonParameters(adp, K1, K2, K3, K4, StartDate, EndDate);
            adp.Fill(dt);
        }

        return dt;
    }

    // 抽取公用參數設定
    private void AddCommonParameters(SqlDataAdapter adp, string K1, string K2, string K3, string K4, string SD, string ED)
    {
        string sK1 = string.IsNullOrEmpty(K1) ? "" : string.Format("\"{0}\"", K1);
        string sK2 = string.IsNullOrEmpty(K2) ? "" : string.Format("\"{0}\"", K2);
        string sK3 = string.IsNullOrEmpty(K3) ? "" : string.Format("\"{0}\"", K3);
        string sK4 = string.IsNullOrEmpty(K4) ? "" : string.Format("\"{0}\"", K4);

        adp.SelectCommand.Parameters.Add("@K1", SqlDbType.NVarChar).Value = sK1;
        adp.SelectCommand.Parameters.Add("@K101", SqlDbType.NVarChar).Value = "%" + K1 + "%";
        adp.SelectCommand.Parameters.Add("@K2", SqlDbType.NVarChar).Value = sK2;
        adp.SelectCommand.Parameters.Add("@K201", SqlDbType.NVarChar).Value = "%" + K2 + "%";
        adp.SelectCommand.Parameters.Add("@K3", SqlDbType.NVarChar).Value = sK3;
        adp.SelectCommand.Parameters.Add("@K301", SqlDbType.NVarChar).Value = "%" + K3 + "%";
        adp.SelectCommand.Parameters.Add("@K4", SqlDbType.NVarChar).Value = sK4;
        adp.SelectCommand.Parameters.Add("@K401", SqlDbType.NVarChar).Value = "%" + K4 + "%";
        adp.SelectCommand.Parameters.Add("@SDATE", SqlDbType.VarChar, 8).Value = SD;
        adp.SelectCommand.Parameters.Add("@EDATE", SqlDbType.VarChar, 8).Value = ED;
    }
    /// <summary>
    /// 綜合查詢-法規
    /// </summary>
    public DataTable GetComplexList(string K1, string K2, string K3, string K4, string N1, string N2, string StartDate, string EndDate, string SKind, string SLeg)
    {
        DataTable dt = new DataTable();
        if (SKind == "l")
        {
            // 1. 處理全文檢索關鍵字：為每個關鍵字加上雙引號 (解決 K8/括號 語法錯誤)
            string sK1 = string.IsNullOrEmpty(K1) ? "" : string.Format("\"{0}\"", K1);
            string sK2 = string.IsNullOrEmpty(K2) ? "" : string.Format("\"{0}\"", K2);
            string sK3 = string.IsNullOrEmpty(K3) ? "" : string.Format("\"{0}\"", K3);
            string sK4 = string.IsNullOrEmpty(K4) ? "" : string.Format("\"{0}\"", K4);

            string strSQL = @"
        SELECT 
            CASE WHEN flname.LGCODE LIKE '02%' THEN 1 ELSE 2 END AS OrgType,
            LEFT(fla.flcode, 1) AS C,
            fla.flcode,
            COUNT(*) AS COUNT,
            flname.lnname,
            flname.lnabndn,
            flname.lnndate,
            flrec.typeno,
            flrec.tnum,
            flrec.unum,
            flrec.rno,
            flname.repealdate,
            CASE 
                WHEN flname.LNABNDN = '*' THEN '*' 
                ELSE NULL 
            END AS FEI
        FROM fla
        LEFT JOIN flname ON fla.flcode = flname.lncode
        LEFT JOIN flrec ON flname.lncode = flrec.code1
        WHERE 1 = 1 ";

            // 2. 拼接 SQL 條件
            if (K1 != "" || K2 != "" || K3 != "" || K4 != "") strSQL += " AND (";

            if (K1 != "")
                strSQL += " (CONTAINS(FLDATA, @K1) OR (FLDATA LIKE @K101))";

            if (K2 != "")
                strSQL += (K1 != "" ? " AND " : "") + " (CONTAINS(FLDATA, @K2) OR (FLDATA LIKE @K201))";

            if (K3 != "")
                strSQL += (K1 != "" || K2 != "" ? " OR " : "") + " (CONTAINS(FLDATA, @K3) OR (FLDATA LIKE @K301))";

            if (K4 != "")
                strSQL += (K1 != "" || K2 != "" || K3 != "" ? " AND NOT " : " NOT ") + " (CONTAINS(FLDATA, @K4) OR (FLDATA LIKE @K401))";

            if (K1 != "" || K2 != "" || K3 != "" || K4 != "") strSQL += " )";

            // 日期條件
            if (StartDate != "" && EndDate != "")
                strSQL += " AND (LNNDATE BETWEEN @SDATE AND @EDATE)";
            else if (StartDate != "")
                strSQL += " AND (LNNDATE >= @SDATE)";
            else if (EndDate != "")
                strSQL += " AND (LNNDATE <= @EDATE)";

            if (SLeg != "")
                strSQL += " AND SUBSTRING(fla.flcode, 1, 1) = @FLCODE";

            strSQL += @" 
        GROUP BY 
            flname.LGCODE, fla.flcode, flname.lnname, flname.lnabndn, 
            flname.lnndate, flrec.typeno, flrec.tnum, flrec.unum, 
            flrec.rno, flname.repealdate
        ORDER BY 
            FEI ASC,              
            flname.lnndate DESC, 
            flrec.typeno, 
            flrec.tnum";

            SqlDataAdapter adp = new SqlDataAdapter(strSQL, DMGTPCvSQLConnectionString);

            // 3. 賦值參數：關鍵在於使用處理過的 sK1, sK2...
            // CONTAINS 使用 sKx (含雙引號)，LIKE 使用原本的 Kx (不含雙引號)
            adp.SelectCommand.Parameters.Add("@K1", SqlDbType.NVarChar).Value = sK1;
            adp.SelectCommand.Parameters.Add("@K101", SqlDbType.NVarChar).Value = "%" + K1 + "%";

            adp.SelectCommand.Parameters.Add("@K2", SqlDbType.NVarChar).Value = sK2;
            adp.SelectCommand.Parameters.Add("@K201", SqlDbType.NVarChar).Value = "%" + K2 + "%";

            adp.SelectCommand.Parameters.Add("@K3", SqlDbType.NVarChar).Value = sK3;
            adp.SelectCommand.Parameters.Add("@K301", SqlDbType.NVarChar).Value = "%" + K3 + "%";

            adp.SelectCommand.Parameters.Add("@K4", SqlDbType.NVarChar).Value = sK4;
            adp.SelectCommand.Parameters.Add("@K401", SqlDbType.NVarChar).Value = "%" + K4 + "%";

            adp.SelectCommand.Parameters.Add("@SDATE", SqlDbType.VarChar, 8).Value = StartDate;
            adp.SelectCommand.Parameters.Add("@EDATE", SqlDbType.VarChar, 8).Value = EndDate;
            adp.SelectCommand.Parameters.Add("@FLCODE", SqlDbType.NVarChar).Value = SLeg;

            adp.Fill(dt);
        }
        return dt;
    }
    /// <summary>
    /// 綜合查詢-綜合查詢結果-查閱內容-查詢結果-歷史法規
    /// </summary>
    public DataTable GetFLORIGList(string no)
    {
        string strSQL = @"SELECT LOTIME,LODATA FROM FLORIG WHERE LOCODE=@LCCODE ORDER BY LOTIME DESC";

        SqlDataAdapter adp = new SqlDataAdapter(strSQL, DMGTPCvSQLConnectionString);
        adp.SelectCommand.Parameters.Add("@LCCODE", SqlDbType.VarChar).Value = no;

        DataTable dt = new DataTable();
        adp.Fill(dt);

        return dt;
    }
    /// <summary>
    /// 綜合查詢-綜合查詢結果-查閱內容-查詢結果-歷史法規-分第幾條
    /// </summary>
    public DataTable GetFLOIDXList(string no, string flno)
    {
        string strSQL = @"SELECT LOCODE,LOTIME FROM FLOIDX WHERE LOCODE=@LOCODE AND LONO=@LONO ORDER BY LOTIME DESC";

        SqlDataAdapter adp = new SqlDataAdapter(strSQL, DMGTPCvSQLConnectionString);
        adp.SelectCommand.Parameters.Add("@LOCODE", SqlDbType.VarChar).Value = no;
        adp.SelectCommand.Parameters.Add("@LONO", SqlDbType.VarChar).Value = flno;

        DataTable dt = new DataTable();
        adp.Fill(dt);

        return dt;
    }
    /// <summary>
    /// 法規異動
    /// </summary>
    public DataTable GetAlertList(string type, string StartDate, string EndDate)
    {
        string strSQL = @"select A.* ,
                          C.LNCODE AS FPLNID,D.FLCODE AS FPLAID 
                          from (select Flname.LNCODE AS LNCODE,LNNAME,LNODATE,LNNDATE,Flrec.TYPE AS TYPE,TYPENO,TNUM,UNUM,RNO,Flname.LNABNDN AS LNABNDN,Flname.REPEALDATE as REPEALDATE,
                          case when REPEALDATE is not null or lnabndn ='*' then '*' else null end as FEI
                          from Flname,Flrec where Flrec.CODE1=Flname.LNCODE and Flrec.TYPE in(@TYPE)
                          and Flname.LNNDATE>=@SDATE and  Flname.LNNDATE<=@EDATE
                          UNION ALL
                          select Flname.LNCODE AS LNCODE,LNNAME,LNODATE,LNNDATE,Flrec.TYPE AS TYPE,TYPENO,TNUM,UNUM,RNO,Flname.LNABNDN AS LNABNDN,Flname.REPEALDATE as REPEALDATE,
                          case when REPEALDATE is not null or lnabndn ='*' then '*' else null end as FEI
                          from Flname,Flrec where Flrec.CODE1=Flname.LNCODE and Flrec.TYPE in(@TYPE)
                          and Flname.LNODATE>=@SDATE and  Flname.LNODATE<=@EDATE and Flname.LNNDATE is NULL) AS A
                          LEFT JOIN (SELECT DISTINCT LNCODE FROM FPLN ) AS C ON A.LNCODE = C.LNCODE
                          LEFT JOIN (SELECT DISTINCT FLCODE FROM FPLA ) AS D ON A.LNCODE = D.FLCODE
                          where TYPE=@TYPE order by FEI ,TYPENO,TNUM,UNUM,LNNDATE,LNODATE ";

        SqlDataAdapter adp = new SqlDataAdapter(strSQL, DMGTPCvSQLConnectionString);
        adp.SelectCommand.Parameters.Add("@TYPE", SqlDbType.VarChar, 20).Value = type;
        adp.SelectCommand.Parameters.Add("@SDATE", SqlDbType.VarChar, 8).Value = StartDate;
        adp.SelectCommand.Parameters.Add("@EDATE", SqlDbType.VarChar, 8).Value = EndDate;

        DataTable dt = new DataTable();
        adp.Fill(dt);

        return dt;
    }
    /// <summary>
    /// 訴願決定書(筆數)
    /// </summary>
    public int GetAppealCount(string K1, string K2, string K3, string K4, string N1, string N2, string EANO, string StartDate, string EndDate)
    {
        string strSQL = @"SELECT COUNT(0) FROM FEXECUTE WHERE ECODE='Z00000' AND ( 1 = 1";
        if (K1 != "") strSQL += " AND  (CONTAINS(EFULL,@K1))";
        if (K2 != "") strSQL += " AND  (CONTAINS(EFULL,@K2))";
        if (K3 != "") strSQL += " OR  (CONTAINS(EFULL,@K3))";
        if (K4 != "") strSQL += " AND NOT  (CONTAINS(EFULL,@K4))";
        strSQL += " )";
        if (N1 != "") strSQL += " AND (ECASE LIKE @N1)";
        if (N2 != "") strSQL += " AND (ENO LIKE @N2)";
        if (StartDate != "" && EndDate != "")
        {
            strSQL += " AND (EDATE BETWEEN @SDATE AND @EDATE)";
        }
        else
        {
            if (StartDate != "")
            {
                strSQL += " AND (EDATE BETWEEN @SDATE AND '99991231')";
            }
            if (EndDate != "")
            {
                strSQL += " AND (EDATE < @EDATE)";
            }
        }
        if (EANO != "") strSQL += " AND EANO = @EANO";

        SqlConnection Conn = new SqlConnection(DMGTPCvSQLConnectionString);
        SqlCommand Comm = new SqlCommand(strSQL, Conn);
        Comm.Parameters.Add("@N1", SqlDbType.NVarChar).Value = "%" + N1 + "%";
        Comm.Parameters.Add("@N2", SqlDbType.NVarChar).Value = "%" + N2 + "%";
        Comm.Parameters.Add("@K1", SqlDbType.NVarChar).Value = string.IsNullOrEmpty(K1) ? "" : string.Format("\"{0}\"", K1);
        Comm.Parameters.Add("@K2", SqlDbType.NVarChar).Value = string.IsNullOrEmpty(K2) ? "" : string.Format("\"{0}\"", K2);
        Comm.Parameters.Add("@K3", SqlDbType.NVarChar).Value = string.IsNullOrEmpty(K3) ? "" : string.Format("\"{0}\"", K3);
        Comm.Parameters.Add("@K4", SqlDbType.NVarChar).Value = string.IsNullOrEmpty(K4) ? "" : string.Format("\"{0}\"", K4);
        Comm.Parameters.Add("@EANO", SqlDbType.NVarChar).Value = EANO;
        Comm.Parameters.Add("@SDATE", SqlDbType.VarChar, 8).Value = StartDate;
        Comm.Parameters.Add("@EDATE", SqlDbType.VarChar, 8).Value = EndDate;
        Conn.Open();
        int iCount = Convert.ToInt32(Comm.ExecuteScalar());
        Conn.Close();
        return iCount;
    }
    /// <summary>
    /// 訴願決定書(分頁)
    /// </summary>
    public DataTable GetAppealList(string K1, string K2, string K3, string K4, string N1, string N2, string EANO, string StartDate, string EndDate, int CurrentPage, int PageSize)
    {
        string strSQL = @"WITH Appeal AS (SELECT ROW_NUMBER() OVER (ORDER BY EDATE DESC ,EANO DESC) AS RowNo,ECODE,ECASE,ENO,EDATA,EDATE,EANO FROM FEXECUTE WHERE ECODE='Z00000' AND ( 1 = 1";
        if (K1 != "") strSQL += " AND  (CONTAINS(EFULL,@K1))";
        if (K2 != "") strSQL += " AND  (CONTAINS(EFULL,@K2))";
        if (K3 != "") strSQL += " OR  (CONTAINS(EFULL,@K3))";
        if (K4 != "") strSQL += " AND NOT  (CONTAINS(EFULL,@K4))";
        strSQL += " )";
        if (N1 != "") strSQL += " AND (ECASE LIKE @N1)";
        if (N2 != "") strSQL += " AND (ENO LIKE @N2)";
        if (StartDate != "" && EndDate != "")
        {
            strSQL += " AND (EDATE BETWEEN @SDATE AND @EDATE)";
        }
        else
        {
            if (StartDate != "")
            {
                strSQL += " AND (EDATE BETWEEN @SDATE AND '99991231')";
            }
            if (EndDate != "")
            {
                strSQL += " AND (EDATE < @EDATE)";
            }
        }
        if (EANO != "") strSQL += " AND EANO = @EANO";
        strSQL += " )SELECT * FROM Appeal WHERE RowNo BETWEEN @STARTROW and @ENDROW;";

        SqlDataAdapter adp = new SqlDataAdapter(strSQL, DMGTPCvSQLConnectionString);
        adp.SelectCommand.Parameters.Add("@N1", SqlDbType.NVarChar).Value = "%" + N1 + "%";
        adp.SelectCommand.Parameters.Add("@N2", SqlDbType.NVarChar).Value = "%" + N2 + "%";
        adp.SelectCommand.Parameters.Add("@K1", SqlDbType.NVarChar).Value = K1;
        adp.SelectCommand.Parameters.Add("@K2", SqlDbType.NVarChar).Value = K2;
        adp.SelectCommand.Parameters.Add("@K3", SqlDbType.NVarChar).Value = K3;
        adp.SelectCommand.Parameters.Add("@K4", SqlDbType.NVarChar).Value = K4;
        adp.SelectCommand.Parameters.Add("@EANO", SqlDbType.NVarChar).Value = EANO;
        adp.SelectCommand.Parameters.Add("@SDATE", SqlDbType.VarChar, 8).Value = StartDate;
        adp.SelectCommand.Parameters.Add("@EDATE", SqlDbType.VarChar, 8).Value = EndDate;
        adp.SelectCommand.Parameters.Add("@STARTROW", SqlDbType.Int).Value = (CurrentPage - 1) * PageSize + 1;
        adp.SelectCommand.Parameters.Add("@ENDROW", SqlDbType.Int).Value = CurrentPage * PageSize;

        DataTable dt = new DataTable();
        adp.Fill(dt);

        return dt;
    }
    #endregion

    #region 歷史法規基本資料
    //法規查詢-送出查詢-任一法規-法規沿革-所有條文-表頭資訊
    public DataTable GetHistoryLawHeader(string LSID, string LNNDATE)
    {
        SqlDataAdapter adp = new SqlDataAdapter("", DMGTPCvSQLConnectionString);
        adp.SelectCommand.CommandText = @"SELECT LNNAME, LNABNDN, LNODATE, LNNDATE, LNDEFINE FROM FHLNAME WHERE LSID = @LSID AND LNNDATE = @LNNDATE";
        adp.SelectCommand.Parameters.Add("@LSID", SqlDbType.VarChar).Value = LSID;
        adp.SelectCommand.Parameters.Add("@LNNDATE", SqlDbType.VarChar).Value = LNNDATE;
        DataTable dt = new DataTable();
        adp.Fill(dt);
        return dt;
    }
    //法規查詢-送出查詢-任一法規-法規沿革-所有條文-表頭資訊檔案
    public DataTable GetHistoryLawFile(string lsid)
    {
        string strSQL = @"SELECT F.PFID, F.PFNAME, F.PFEXT 
FROM FPFILE AS F INNER JOIN FPLN AS L ON F.PFID = L.PFID
WHERE L.LNCODE = @LSID";

        SqlDataAdapter da = new SqlDataAdapter(strSQL, DMGTPCvSQLConnectionString);
        da.SelectCommand.Parameters.Add("@LSID", SqlDbType.VarChar, 8).Value = lsid;

        DataTable dt = new DataTable();
        da.Fill(dt);

        return dt;
    }
    //'--------------------------------------------------------------------
    //'	GetLawDate 取得現行法規制訂時間
    //'	參數：
    //'		LawCode: 法規代碼
    //'		conn: 資料庫連結
    //'	回傳值: String 制訂日期
    //'--------------------------------------------------------------------
    public string GetLawDate(string LSID)
    {
        SqlDataAdapter adp = new SqlDataAdapter("", DMGTPCvSQLConnectionString);
        adp.SelectCommand.CommandText = @"SELECT LNNDATE FROM FLNAME WHERE LSID=@LSID";
        adp.SelectCommand.Parameters.Add("@LSID", SqlDbType.VarChar).Value = LSID;
        DataTable dt = new DataTable();
        adp.Fill(dt);
        string dtLNNDATE = "";
        if (dt.Rows.Count > 0)
        {
            dtLNNDATE = SafeIO.ToClear(dt.Rows[0]["LNNDATE"].ToString());
        }
        else
        {
            dtLNNDATE = "";
        }
        return dtLNNDATE;
    }
    //法規查詢-送出查詢-法規沿革-所有條文-任一法規-列表-無編章節
    public DataTable GetHistoryLawList(string lsid, string ldate, string modify)
    {
        string strSQL = "";
        if (modify == "1")
        {
            strSQL = @"SELECT F.FLCODE, F.FLNO, F.FLNO1, F.FLDATA 
FROM FHLA AS F INNER JOIN FHLAMEND AS L ON F.FLCODE = L.FLCODE AND F.FLDATE = L.FLDATE AND F.FLNO = L.FLNO
WHERE F.FLCODE = @LSID AND F.FLDATE = @LDATE
ORDER BY FLNO1";
        }
        else
        {
            strSQL = @"SELECT * 
FROM FHLA
WHERE FLCODE = @LSID AND FLDATE = @LDATE
ORDER BY FLNO1";
        }

        SqlDataAdapter da = new SqlDataAdapter(strSQL, DMGTPCvSQLConnectionString);
        da.SelectCommand.Parameters.Add("@LSID", SqlDbType.VarChar, 8).Value = lsid;
        da.SelectCommand.Parameters.Add("@LDATE", SqlDbType.VarChar, 8).Value = ldate;

        DataTable dt = new DataTable();
        da.Fill(dt);

        return dt;
    }
    //法規查詢-送出查詢-任一法規-法規沿革-所有條文-列表-檔案
    public DataTable GetFlnoFile(string lsid, string flno)
    {
        string strSQL = @"SELECT F.PFID, F.PFNAME, F.PFEXT 
FROM FPFILE AS F INNER JOIN FPLA AS L ON F.PFID = L.PFID
WHERE L.FLCODE = @LSID AND L.FLNO = @FLNO AND ISNULL(L.FLFORM, '') <> '*' order by sort";

        SqlDataAdapter da = new SqlDataAdapter(strSQL, DMGTPCvSQLConnectionString);
        da.SelectCommand.Parameters.Add("@LSID", SqlDbType.VarChar, 8).Value = lsid;
        da.SelectCommand.Parameters.Add("@FLNO", SqlDbType.VarChar, 6).Value = flno;

        DataTable dt = new DataTable();
        da.Fill(dt);

        return dt;
    }
    //法規查詢-送出查詢-任一法規-法規沿革-所有條文-列表-有編章節
    public DataTable GetHistoryLawContent(string lsid, string ldate)
    {
        string strSQL = @"SELECT FLCODE, FLNO, FLNO1, FLDATA FROM FHLA WHERE FLCODE = @LSID AND FLDATE = @LDATE ORDER BY FLNO1";

        SqlDataAdapter da = new SqlDataAdapter(strSQL, DMGTPCvSQLConnectionString);
        da.SelectCommand.Parameters.Add("@LSID", SqlDbType.VarChar, 8).Value = lsid;
        da.SelectCommand.Parameters.Add("@LDATE", SqlDbType.VarChar, 8).Value = ldate;

        DataTable dt = new DataTable();
        da.Fill(dt);

        return dt;
    }
    //法規查詢-送出查詢-任一法規-法規沿革-所有條文-列表-有編章節
    public DataTable GetHistoryLawContentSelectChapterResult(string lsid, string ldate)
    {
        string strSQL = @"SELECT LCNOE, LCNO1, LCHARCODE, LCDATA, LCNOS FROM FHLCHAR WHERE LCCODE = @LSID AND LCDATE = @LDATE ORDER BY LCNO1, LCHARCODE";

        SqlDataAdapter da = new SqlDataAdapter(strSQL, DMGTPCvSQLConnectionString);
        da.SelectCommand.Parameters.Add("@LSID", SqlDbType.VarChar, 8).Value = lsid;
        da.SelectCommand.Parameters.Add("@LDATE", SqlDbType.VarChar, 8).Value = ldate;

        DataTable dt = new DataTable();
        da.Fill(dt);

        return dt;
    }
    #endregion

    #region 立法總說明 查閱 (FLAWDESC.aspx)
    public DataTable GetDESC(string LSID)
    {
        SqlDataAdapter adp = new SqlDataAdapter("", DMGTPCvSQLConnectionString);
        adp.SelectCommand.CommandText = @"SELECT LNDESC, LNNDATE FROM FLNAME WHERE LSID = @LSID";
        adp.SelectCommand.Parameters.Add("@LSID", SqlDbType.VarChar).Value = LSID;
        DataTable dt = new DataTable();
        adp.Fill(dt);
        return dt;
    }

    public DataTable GetDESCNotEqual(string LSID, string LNNDATE)
    {
        SqlDataAdapter adp = new SqlDataAdapter("", DMGTPCvSQLConnectionString);
        adp.SelectCommand.CommandText = @"SELECT LNDESC, LNNDATE FROM FHLNAME WHERE LSID = @LSID and LNNDATE = @LNNDATE";
        adp.SelectCommand.Parameters.Add("@LSID", SqlDbType.VarChar).Value = LSID;
        adp.SelectCommand.Parameters.Add("@LNNDATE", SqlDbType.VarChar).Value = LNNDATE;
        DataTable dt = new DataTable();
        adp.Fill(dt);
        return dt;
    }
    #endregion

    #region 判斷
    //法規查詢-送出查詢-任一法規-是否有編章節
    public bool HasChapter(string FLCODE)
    {
        string strSQL = "SELECT COUNT(0) FROM FLCHAR WHERE LCCODE=@LCCODE";
        bool result = false;
        SqlConnection conn = new SqlConnection(DMGTPCvSQLConnectionString);
        SqlCommand cmd = new SqlCommand(strSQL, conn);
        cmd.Parameters.Add("@LCCODE", SqlDbType.VarChar).Value = FLCODE;
        conn.Open();
        result = (cmd.ExecuteScalar().ToString().Trim() != "0");
        conn.Close();
        return result;
    }
    //法規查詢-送出查詢-任一法規-是否有法源依據
    public bool HasFlaccord(string FLCODE)
    {
        string strSQL = "SELECT COUNT(0) FROM FLACCORD WHERE FLCODE=@FLCODE";
        bool result = false;
        SqlConnection conn = new SqlConnection(DMGTPCvSQLConnectionString);
        SqlCommand cmd = new SqlCommand(strSQL, conn);
        cmd.Parameters.Add("@FLCODE", SqlDbType.VarChar).Value = FLCODE;
        conn.Open();
        result = (cmd.ExecuteScalar().ToString().Trim() != "0");
        conn.Close();
        return result;
    }
    //法規查詢-送出查詢-任一法規-是否有附屬法規
    public bool HasFlslave(string FLCODE)
    {
        string strSQL = "SELECT COUNT(0) FROM FLSLAVE WHERE FLCODE=@FLCODE";
        bool result = false;
        SqlConnection conn = new SqlConnection(DMGTPCvSQLConnectionString);
        SqlCommand cmd = new SqlCommand(strSQL, conn);
        cmd.Parameters.Add("@FLCODE", SqlDbType.VarChar).Value = FLCODE;
        conn.Open();
        result = (cmd.ExecuteScalar().ToString().Trim() != "0");
        conn.Close();
        return result;
    }
    //法規查詢-送出查詢-任一法規-是否有修正條文
    public bool HasFlamend(string FLCODE)
    {
        string strSQL = "SELECT COUNT(0) FROM FLAMEND WHERE FLCODE=@FLCODE";
        bool result = false;
        SqlConnection conn = new SqlConnection(DMGTPCvSQLConnectionString);
        SqlCommand cmd = new SqlCommand(strSQL, conn);
        cmd.Parameters.Add("@FLCODE", SqlDbType.VarChar).Value = FLCODE;
        conn.Open();
        result = (cmd.ExecuteScalar().ToString().Trim() != "0");
        conn.Close();
        return result;
    }
    //法規查詢-送出查詢-任一法規-是否有英文法規
    public bool HasEnglish(string lsid)
    {
        string strSQL = "SELECT COUNT(0) FROM ELNAME WHERE LSID=@LSID";
        bool result = false;
        SqlConnection conn = new SqlConnection(DMGTPCvSQLConnectionString);
        SqlCommand cmd = new SqlCommand(strSQL, conn);
        cmd.Parameters.Add("@LSID", SqlDbType.VarChar).Value = lsid;
        conn.Open();
        result = (cmd.ExecuteScalar().ToString().Trim() != "0");
        conn.Close();
        return result;
    }
    //法規查詢-是否有檔案
    public bool HasAllFile(string lsid)
    {
        string strSQL = @"SELECT COUNT(0) FROM
(SELECT 0 AS CNT 
FROM FPFILE AS F INNER JOIN FPLN AS L ON F.PFID = L.PFID
WHERE L.LNCODE = @LSID
UNION
SELECT 0 AS CNT 
FROM FPFILE AS F INNER JOIN FPLA AS L ON F.PFID = L.PFID
WHERE L.FLCODE = @LSID AND ISNULL(L.FLFORM, '') <> '*') AS CNT";

        bool result = false;
        SqlConnection conn = new SqlConnection(DMGTPCvSQLConnectionString);
        SqlCommand cmd = new SqlCommand(strSQL, conn);
        cmd.Parameters.Add("@LSID", SqlDbType.VarChar).Value = lsid;
        conn.Open();
        result = (cmd.ExecuteScalar().ToString().Trim() != "0");
        conn.Close();
        return result;
    }
    //法規查詢-送出查詢-任一法規-檔案數量
    public int HasAllFileCount(string lsid)
    {
        string strSQL = @"SELECT COUNT(0) FROM
(SELECT 0 AS CNT
FROM FPFILE AS F INNER JOIN FPLN AS L ON F.PFID = L.PFID
WHERE L.LNCODE = @LSID
UNION
SELECT 0 AS CNT 
FROM FPFILE AS F INNER JOIN FPLA AS L ON F.PFID = L.PFID
WHERE L.FLCODE = @LSID AND ISNULL(L.FLFORM, '') <> '*') AS CNT";

        int result;
        SqlConnection conn = new SqlConnection(DMGTPCvSQLConnectionString);
        SqlCommand cmd = new SqlCommand(strSQL, conn);
        cmd.Parameters.Add("@LSID", SqlDbType.VarChar).Value = lsid;
        conn.Open();
        result = int.Parse(cmd.ExecuteScalar().ToString().Trim());
        conn.Close();
        return result;
    }
    //法規查詢-送出查詢-任一法規-所有法條-單一法條-是否有檔案
    public bool HasFlnoFile(string lsid, string flno)
    {
        string strSQL = @"SELECT COUNT(0) 
FROM FPFILE AS F INNER JOIN FPLA AS L ON F.PFID = L.PFID
WHERE L.FLCODE = @LSID AND L.FLNO = @FLNO";

        bool result = false;
        SqlConnection conn = new SqlConnection(DMGTPCvSQLConnectionString);
        SqlCommand cmd = new SqlCommand(strSQL, conn);
        cmd.Parameters.Add("@LSID", SqlDbType.VarChar, 8).Value = lsid;
        cmd.Parameters.Add("@FLNO", SqlDbType.VarChar, 6).Value = flno;
        conn.Open();
        result = (cmd.ExecuteScalar().ToString().Trim() != "0");
        conn.Close();
        return result;
    }
    /// <summary>
    /// 綜合查詢-綜合查詢結果-查閱內容-查詢結果-是否有歷史法規
    /// </summary>
    public bool HasFLORIG(string no)
    {
        string strSQL = "SELECT COUNT(0) FROM FLORIG WHERE LOCODE=@LCCODE";
        bool result = false;
        SqlConnection conn = new SqlConnection(DMGTPCvSQLConnectionString);
        SqlCommand cmd = new SqlCommand(strSQL, conn);
        cmd.Parameters.Add("@LCCODE", SqlDbType.VarChar).Value = no;
        conn.Open();
        result = (cmd.ExecuteScalar().ToString().Trim() != "0");
        conn.Close();
        return result;
    }
    /// <summary>
    /// 綜合查詢-綜合查詢結果-取得司法判解名稱
    /// </summary>
    public string GetTypeName(string type, string code)
    {
        string lcode = "";
        if (type == "l")
        {
            type = "1";
            if (type != "u")
            {
                lcode = code + "***";
            }
            else
            {
                lcode = code;
            }
        }
        if (type == "e")
        {
            type = "3";
            lcode = code;
        }
        if (type == "c")
        {
            type = code.Substring(0, 1);
            lcode = code.Substring(1, 1);
        }
        if (type == "s")
        {
            type = code.Substring(0, 1);
            lcode = code.Substring(1, 1);
        }
        string strSQL = "SELECT FNAME FROM FTYPE WHERE FTYPE = @FTYPE AND FCODE = @FCODE";
        SqlConnection conn = new SqlConnection(DMGTPCvSQLConnectionString);
        SqlCommand cmd = new SqlCommand(strSQL, conn);
        cmd.Parameters.Add("@FTYPE", SqlDbType.VarChar, 1).Value = type;
        cmd.Parameters.Add("@FCODE", SqlDbType.VarChar, 6).Value = lcode;
        conn.Open();
        string result = cmd.ExecuteScalar().ToString().Trim();
        conn.Close();
        return result;
    }
    #endregion

    #region 格式
    //法規查詢-送出查詢-任一法規-所以條文-編號
    public string GetLawNo(string FLNO, bool isCommand, string type = "")
    {
        string ChiFLNO = "";
        ChiFLNO = FLNO.Replace(" ", "&nbsp;");
        if (!isCommand)
        {
            switch (type)
            {
                case "dat0201":
                    ChiFLNO = "第" + ChiFLNO + " 條";
                    break;
                case "print":
                    ChiFLNO = "第&nbsp;&nbsp;" + ChiFLNO.Replace("&nbsp;", "") + "&nbsp;&nbsp;條&nbsp;&nbsp;";
                    break;
                case "doc02":
                    ChiFLNO = "第&nbsp;" + ChiFLNO + "&nbsp;條";
                    break;
                default:
                    ChiFLNO = "第&nbsp;&nbsp;" + ChiFLNO + "&nbsp;&nbsp;條";
                    break;
            }
        }
        return ChiFLNO;
    }
    //法規查詢-送出查詢-任一法規-所以條文-條文內容
    public string GetFilterLawContent(string lawContent, string keyword = "")
    {
        string Result = "";

        int findClosePos = 0;
        int FirstCRPos = lawContent.IndexOf("\n");
        string FirstLine = lawContent.Substring(0, FirstCRPos + 1);
        int SecondCRPos = lawContent.Substring(FirstCRPos + 1, lawContent.Length - (FirstCRPos + 1)).IndexOf("\n");
        string SecondLine = lawContent.Substring(FirstCRPos + 1, SecondCRPos + 1);
        int thirdCRPos = lawContent.Substring(SecondCRPos + 1, lawContent.Length - (SecondCRPos + 1)).IndexOf("\n");
        string thirdLine = lawContent.Substring(SecondCRPos + 1, thirdCRPos + 1);

        if (FirstLine.IndexOf(")") > -1 || FirstLine.IndexOf("）") > -1) { findClosePos = FirstCRPos + 1; }
        else if (SecondLine.IndexOf(")") > -1 || SecondLine.IndexOf("）") > -1) { findClosePos = FirstCRPos + SecondCRPos + 1; }
        else if (thirdLine.IndexOf(")") > -1 || thirdLine.IndexOf("）") > -1) { findClosePos = FirstCRPos + SecondCRPos + thirdCRPos + 1; }

        if ((lawContent.Substring(0, 1) == "(" || lawContent.Substring(0, 1) == "（") && FirstLine.IndexOf("刪除") == -1)
        {
            Result = SafeIO.ToClear("<pre>" + lawContent.Substring(findClosePos, lawContent.Length - (findClosePos)) + "</pre>").ToHighlight(keyword);
            //Result = (lawContent.Substring(findClosePos, lawContent.Length - (findClosePos))).ToHighlight(keyword);
        }
        else
        {
            Result = SafeIO.ToClear("<pre>" + lawContent + "</pre>").ToHighlight(keyword);
            //Result = (lawContent).ToHighlight(keyword);
        }

        return Result;
    }
    #endregion

    #region 法規沿革
    public DataTable GetLawHisList(string lsid)
    {
        SqlConnection Conn = new SqlConnection(DMGTPCvSQLConnectionString);
        Conn.Open();
        Law sLaw = GetLawHeaderL(SafeIO.ToClear(lsid), HeaderType.SOURCE, ref Conn);
        Conn.Close();
        Conn.Dispose();

        #region 異動日期
        string strSQL = @"SELECT LNNDATE,LSER,PFID, 'h' as nh, 0 as cnt FROM FHLNAME WHERE LSID = @LSID 
        UNION SELECT LNNDATE,LSER,PFID, 'n' as nh, 0 as cnt FROM FLNAME WHERE LSID = @LSID";

        SqlDataAdapter da = new SqlDataAdapter(strSQL, DMGTPCvSQLConnectionString);
        da.SelectCommand.Parameters.Add("@LSID", SqlDbType.VarChar, 8).Value = lsid;
        DataTable dt = new DataTable();
        da.Fill(dt);
        #endregion

        #region 異動條文
        da.SelectCommand.CommandText = @"SELECT count(FLNO) As cnt, FLDATE, FLSER FROM FHLAMEND WHERE FLCODE = @LSID GROUP BY FLDATE, FLSER 
        UNION SELECT count(FLNO) As cnt, '' as FLDATE, '' as FLSER FROM FLAMEND WHERE FLCODE = @LSID GROUP BY FLCODE ";

        DataTable dtCnt = new DataTable();
        da.Fill(dtCnt);

        dt.DefaultView.Sort = "LNNDATE";
        DataRow[] aryDr = null;
        foreach (DataRow dr in dt.Rows)
        {
            if (dr["nh"].ToString().Trim() == "h")
                aryDr = dtCnt.Select("FLDATE='" + dr["LNNDATE"].ToString() + "' and FLSER = '" + dr["LSER"].ToString() + "'");
            else
                aryDr = dtCnt.Select("FLDATE='' and FLSER = ''");

            if (aryDr.Length > 0) dr["cnt"] = Convert.ToInt32(aryDr[0]["cnt"].ToString());
        }
        dt.AcceptChanges();
        #endregion

        #region 法規沿革
        //公司收錄歷史法規跟沿革沒有一致，也就是說，可能會收錄0年0月0日的歷史法規，但是第一次沿革是空的
        //也有可能有沿革，但是沒收歷史法規
        DataTable dtLNSOURCE = new DataTable();
        dtLNSOURCE.Columns.Add(new DataColumn("hlkFLAWDAT02", typeof(string)));
        dtLNSOURCE.Columns.Add(new DataColumn("hlkFLAWDAT10", typeof(string)));
        dtLNSOURCE.Columns.Add(new DataColumn("hlkFLAWDESC", typeof(string)));
        dtLNSOURCE.Columns.Add(new DataColumn("hlkFILE", typeof(string)));
        dtLNSOURCE.Columns.Add(new DataColumn("litLNSOURCE", typeof(string)));
        DataRow drLNSOURCE;
        try
        {
            #region 立法總說明
            DataTable dtDesc = GetLawDesc(sLaw.Lndesc);
            #endregion

            DataRow[] aDrD = null;
            string strDescDate = "";
            string[,] aS = sLaw.Source;

            for (int i = 0; i < aS.Length / 2; i++)
            {
                //法規未曾異動且無沿革時，沿革下方的功能還是要有作用
                if ((sLaw.AnnDate == "" || sLaw.PubDate == "19110000") && aS[i, 0] == "" && i == 0)
                {
                    aS[i, 0] = sLaw.PubDate;
                }

                aryDr = dt.Select("LNNDATE='" + aS[i, 0] + "'");   //異動日期
                aDrD = dtDesc.Select("LNNDATE='" + aS[i, 0] + "'");//立法總說明
                strDescDate = (aDrD.Length > 0) ? aDrD[0]["LNNDATE"].ToString() : "";
                //if (aS.Length > 2 || (aS[i, 0] != "" && aS[i, 0] != "19110000"))
                drLNSOURCE = dtLNSOURCE.NewRow();
                if (aS.Length > 2 || aS[i, 0] != "")
                {
                    if (aryDr.Length > 0)
                        dtLNSOURCE.Rows.Add(AddHistoryRow(i,
                            (Convert.ToInt32(aryDr[0]["cnt"].ToString()) > 0),
                            true,
                            aryDr[0]["PFID"].ToString(),
                            aryDr[0]["LNNDATE"].ToString(),
                            aS[i, 1],
                            strDescDate,
                            "",
                            sLaw,
                            drLNSOURCE));
                    else
                        dtLNSOURCE.Rows.Add(AddHistoryRow(i, false, false, "", "", aS[i, 1], strDescDate, "", sLaw, drLNSOURCE));
                }
            }
            dtDesc.Dispose();
        }
        catch
        {
            drLNSOURCE = dtLNSOURCE.NewRow();
            drLNSOURCE["hlkFLAWDAT02"] = "";
            drLNSOURCE["hlkFLAWDAT10"] = "";
            drLNSOURCE["hlkFLAWDESC"] = "";
            drLNSOURCE["hlkFILE"] = "";
            drLNSOURCE["litLNSOURCE"] = sLaw.Source[0, 1];
            dtLNSOURCE.Rows.Add(drLNSOURCE);
        }
        return dtLNSOURCE;
        #endregion
    }

    protected DataRow AddHistoryRow(int index, bool ShowMod, bool ShowAll, string FileId, string LnnDate, string source, string DescDate, string LISNDate, Law sLaw, DataRow dr)
    {
        bool isCurLaw = (LnnDate == sLaw.AnnDate || sLaw.AnnDate.Length == 0);

        #region 法規沿革

        //排序：「所有條文」、「異動條文」、「立法總說明」、「條文對照表」
        #region 所有條文
        //所有條文，若是現行版本則導到現行所有條文頁面
        if (ShowAll)
        {
            dr["hlkFLAWDAT02"] = string.Format("{0}?lsid={1}&ldate={2}",
                (!isCurLaw) ? (HasChapter(sLaw.LSID)) ? "FLAWDAT08.aspx" : "FLAWDAT0801.aspx" : ((HasChapter(sLaw.LSID)) ? "FLAWDAT0201.aspx" : "FLAWDAT0202.aspx"),
                SafeIO.UrlEncode(sLaw.LSID),
                SafeIO.UrlEncode(LnnDate));
        }
        else if (sLaw.LPCODE == "01" || sLaw.LPCODE == "02" || sLaw.LPCODE == "03" || sLaw.LPCODE == "07")
        {
            dr["hlkFLAWDAT02"] = "disable";
        }
        #endregion

        #region 異動條文
        //異動條文，若是現行版本則導到最新異動條文頁面
        if (ShowMod)
        {
            dr["hlkFLAWDAT10"] = string.Format("{2}.aspx?lsid={0}&ldate={1}&modify=1",
                SafeIO.UrlEncode(sLaw.LSID),
                SafeIO.UrlEncode(LnnDate),
                (!isCurLaw) ? "FLAWDAT0801" : "FLAWDAT10");
        }
        else if (sLaw.LPCODE == "01" || sLaw.LPCODE == "02" || sLaw.LPCODE == "03" || sLaw.LPCODE == "07")
        {
            dr["hlkFLAWDAT10"] = "disable";
        }

        #endregion

        #region 立法總說明
        if (DescDate.Trim().Length > 0)
        {
            dr["hlkFLAWDESC"] = string.Format("OpenWindows('FLAWDESC.aspx?lsid={0}&ldate={1}','立法總說明');return false;", sLaw.LSID, DescDate);
        }
        else if (sLaw.LPCODE == "01" || sLaw.LPCODE == "02" || sLaw.LPCODE == "03" || sLaw.LPCODE == "07")
        {
            dr["hlkFLAWDESC"] = "disable";
        }
        #endregion

        #region 條文對照表
        if (isCurLaw || true)
        {
            if (FileId.Trim().Length > 0)
            {
                dr["hlkFILE"] = string.Format("/Download.ashx?pfid={0}",
                    SafeIO.UrlEncode(FileId), LnnDate);
            }
            else if (sLaw.LPCODE == "01" || sLaw.LPCODE == "02" || sLaw.LPCODE == "03" || sLaw.LPCODE == "07")
            {
                dr["hlkFILE"] = "disable";
            }
        }
        #endregion

        dr["litLNSOURCE"] = source;

        return dr;
        #endregion
    }
    /// <summary>將法規沿革依每次異動時間分斷</summary>
    /// <param name="source">法規沿革</param>
    /// <returns>分段後的Array:{異動日期，沿革內容}</returns>
    public string[,] GetLawSource(string source)
    {
        string[,] arySource = null;

        string pattern = @"^\d{1,}\.(.*(民國([零一二三四五六七八九十百千萬]+)年([一二三四五六七八九十百千萬]+)月([一二三四五六七八九十百千萬]+)日))?";
        System.Text.RegularExpressions.Regex rex = new System.Text.RegularExpressions.Regex(pattern, System.Text.RegularExpressions.RegexOptions.Multiline);
        if (rex.IsMatch(source))
        {
            System.Text.RegularExpressions.MatchCollection ms = rex.Matches(source);

            arySource = new string[ms.Count, 2];
            int i = 0;
            foreach (System.Text.RegularExpressions.Match m in ms)
            {
                string yr = m.Groups[3].Value;
                string mn = m.Groups[4].Value;
                string dt = m.Groups[5].Value;

                //把找到的日期的年月日讀出來
                if (yr.Length > 0 && mn.Length > 0 && dt.Length > 0)
                    arySource[i, 0] = (yr.toNum() + 1911).ToString() + mn.toNum().ToString().PadLeft(2, '0') + dt.toNum().ToString().PadLeft(2, '0');
                else
                    arySource[i, 0] = "";

                //把每一段沿革讀出來
                int pos = m.Index;
                int nextPos = m.NextMatch().Index;

                if (nextPos > 0)
                    arySource[i, 1] = source.Substring(m.Index, nextPos - m.Index);
                else
                    arySource[i, 1] = source.Substring(m.Index, source.Length - m.Index);

                i++;
            }
        }
        else
        {
            arySource = new string[1, 2];
            arySource[0, 0] = "";
            arySource[0, 1] = source;
        }
        return arySource;
    }
    /// <summary>將立法總說明依每次異動日期分斷</summary>
    /// <param name="Lndesc">全部的立法總說明</param>
    /// <returns></returns>
    public DataTable GetLawDesc(string Lndesc)
    {
        DataTable dt = new DataTable();
        dt.Columns.Add("LNNDATE");
        dt.Columns.Add("LNDESC");
        DataRow dr = null;

        //string pattern = @"^\《[^\d]*([\d\s]{1,}?\.[\d\s]{1,}?\.[\d\s]{1,}?){1}[^\d]*?》";
        //System.Text.RegularExpressions.Regex rex = new System.Text.RegularExpressions.Regex(pattern, System.Text.RegularExpressions.RegexOptions.Multiline);
        string pattern = @"^《.*?([\d\r\n\s]{1,}\.[\d\r\n\s]{1,}\.[\d\r\n\s]{1,}).*?》";
        System.Text.RegularExpressions.Regex rex = new System.Text.RegularExpressions.Regex(pattern, System.Text.RegularExpressions.RegexOptions.Multiline | System.Text.RegularExpressions.RegexOptions.Singleline);
        if (rex.IsMatch(Lndesc))
        {
            System.Text.RegularExpressions.MatchCollection ms = rex.Matches(Lndesc);

            int i = 0;
            foreach (System.Text.RegularExpressions.Match m in ms)
            {
                dr = dt.NewRow();
                string date = m.Groups[1].Value;

                //把找到的日期的年月日讀出來
                if (date.Length > 0)
                {
                    date = System.Text.RegularExpressions.Regex.Replace(date, @"\s", "");
                    string[] adate = date.Split('.');
                    dr["LNNDATE"] = (Convert.ToInt32(adate[0]) + 1911).ToString() + Convert.ToInt32(adate[1]).ToString().PadLeft(2, '0') + Convert.ToInt32(adate[2]).ToString().PadLeft(2, '0');
                }
                else
                    dr["LNNDATE"] = "";

                //把每一段立法說明讀出來
                int pos = m.Index;
                int nextPos = m.NextMatch().Index;

                if (nextPos > 0)
                    dr["LNDESC"] = Lndesc.Substring(m.Index, nextPos - m.Index);
                else
                    dr["LNDESC"] = Lndesc.Substring(m.Index, Lndesc.Length - m.Index);
                dt.Rows.Add(dr);
                i++;
            }
        }

        return dt;
    }
    /// <summary>判斷是否已廢止</summary>
    /// <param name="Lnabndn">廢止註記</param>
    /// <param name="RepealDate">最後廢止生效日</param>
    /// <returns>true/false</returns>
    public bool IsLnabndn(string Lnabndn, string RepealDate)
    {
        bool IsLnabndn = false;
        string strToday = DateTime.Today.ToString("yyyyMMdd");

        if (Lnabndn == "*" || (RepealDate.Trim().Length > 0 && RepealDate.CompareTo(strToday) <= 0))
            IsLnabndn = true;

        return IsLnabndn;
    }
    #region 法規沿革所需
    public enum HeaderType { BASIC, DATA, SOURCE }
    public struct Law
    {
        public string LSID;     //法規代碼
        public string LPCODE;   //法規位階
        public string LawName;  //法規名稱
        public string PubName;  //公發布日期的標題
        public string PubDate;  //公發布日期
        public string AnnDate;  //修正 or 廢止日期
        public string ForeWord; //前言
        public bool isFei;      //廢止狀態
        public bool HadEnglish; //是否有英譯法規
        public string ValidDate;//生效日期
        public string ValidMemo;//生效狀態
        public string Lndesc;   //歷次修正總說明
        public bool isCommand;  //是否為行政規定
        public string[,] Source;//法規沿革
        public bool isPublic;   //是否為公開資料
    }
    /// <summary>取得法規基本資料</summary>
    /// <param name="LSID">法規代碼</param>
    /// <param name="Conn">[ref]資料庫連結</param>
    /// <returns></returns>
    public Law GetLawHeaderL(string LSID, HeaderType type, ref SqlConnection Conn)
    {
        Law sLaw = new Law();

        #region 初始化

        sLaw.LSID = "";
        sLaw.LPCODE = "";
        sLaw.LawName = "";
        sLaw.PubName = "";
        sLaw.PubDate = "";
        sLaw.AnnDate = "";
        sLaw.ForeWord = "";
        sLaw.isFei = false;
        sLaw.HadEnglish = false;
        sLaw.ValidDate = "";
        sLaw.ValidMemo = "";
        sLaw.Lndesc = "";
        sLaw.isCommand = false;
        sLaw.Source = null;
        sLaw.isPublic = true;
        #endregion

        #region 法規基本資料--long varchar 另外讀
        string strSQL = @"SELECT LNNAME,LNNDATE,LPCODE,LNODATE,LNABNDN,REPEALDATE,VALIDDATE, LNDEFINE, LUNPUBLIC,
VALIDMEMO,LNDESC,LNSOURCE FROM FLNAME WHERE LSID=@LSID ";
        SqlCommand Comm = new SqlCommand(strSQL, Conn);
        Comm.Parameters.Add("@LSID", SqlDbType.VarChar, 8).Value = LSID.Trim().ToUpper();
        SqlDataReader dr = Comm.ExecuteReader();
        if (dr.Read())
        {
            sLaw.LSID = LSID;
            sLaw.LawName = dr["LNNAME"].ToString().Trim();
            sLaw.isPublic = (dr["LUNPUBLIC"].ToString().Trim().Length == 0 || dr["LUNPUBLIC"].ToString().Trim() == "1");
            sLaw.LPCODE = dr["LPCODE"].ToString().Trim().Substring(0, 2);
            if (dr["LPCODE"].ToString().Trim().Substring(0, 2) == "02" || dr["LPCODE"].ToString().Trim() == "0701" || dr["LPCODE"].ToString().Trim() == "0101")
                sLaw.PubName = "公布";
            else
                sLaw.PubName = "發布";

            sLaw.PubDate = dr["LNODATE"].ToString().Trim();
            sLaw.isFei = IsLnabndn(dr["LNABNDN"].ToString(), dr["REPEALDATE"].ToString());

            if (dr["LNNDATE"].ToString() != dr["LNODATE"].ToString())
                sLaw.AnnDate = dr["LNNDATE"].ToString().Trim();

            if (sLaw.isFei)
            {
                if (dr["REPEALDATE"].ToString().Length > 0 && dr["REPEALDATE"].ToString().CompareTo(DateTime.Today.ToString("yyyyMMdd")) < 0)
                    sLaw.AnnDate = dr["REPEALDATE"].ToString().Trim();
            }

            if (dr["VALIDDATE"].ToString().Trim().Length > 0)
            {
                if (dr["VALIDDATE"].ToString().CompareTo(DateTime.Today.ToString("yyyyMMdd")) > 0)
                {
                    ////sLaw.ValidMemo = dr["VALIDMEMO"].ToString().Trim();
                    if (dr["VALIDDATE"].ToString().Trim() == "99991231")
                        sLaw.ValidDate = "未定";
                    else
                        sLaw.ValidDate = dr["VALIDDATE"].ToString().Trim();
                }
            }

            sLaw.isCommand = (dr["LNDEFINE"].ToString().Trim() == "*");

            if (sLaw.ValidDate.Length > 0)
                sLaw.ValidMemo = dr["VALIDMEMO"].ToString().Trim();

            sLaw.Lndesc = dr["LNDESC"].ToString().Trim();

            if (type == HeaderType.SOURCE)
                sLaw.Source = GetLawSource(dr["LNSOURCE"].ToString());
        }

        dr.Close();
        #endregion

        sLaw.HadEnglish = HasEnglish(LSID);

        return sLaw;
    }
    #endregion
    #endregion

    #region 取得ldate
    public string GetLdate(string lsid)
    {
        Law sLaw = new Law();
        SqlConnection Conn = new SqlConnection(DMGTPCvSQLConnectionString);
        Conn.Open();
        sLaw = GetLawHeaderL(lsid, HeaderType.DATA, ref Conn);
        Conn.Close();
        string Qrystrldate = (sLaw.AnnDate.Length == 0) ? sLaw.PubDate : sLaw.AnnDate;
        return Qrystrldate;
    }
    #endregion

    #region 取得資料庫有收錄的法條的最後異動日期
    public string GetLawNoLastDate(string LSID, string LNO, ref SqlConnection Conn)
    {
        SqlCommand cmd = new SqlCommand("SELECT MAX(OLDDATE) as LNTIME FROM FLCUROLD WHERE AMEND='Y' AND FLCODE = @LawID AND FLNO = @No", Conn);
        cmd.Parameters.Add("LawID", SqlDbType.VarChar, 8).Value = LSID;
        cmd.Parameters.Add("No", SqlDbType.VarChar, 6).Value = LNO;
        string strLTDate = Convert.ToString(cmd.ExecuteScalar());

        // FLCUROLD沒有資料，表示條文沒易動過條號或是沒收錄或者遺漏收錄在FLNEWOLD裡（民國92年才開始收錄FLNEWOLD）
        //例如：遺產及贈與稅法施行細則  第 6 條 以及 都市計畫樁測定及管理辦法 第 1 條
        if (strLTDate.Trim().Length == 0)
        {
            cmd.CommandText = "SELECT LNNDATE as LNTIME FROM FLAMEND A, FLNAME B WHERE LSID = FLCODE AND FLCODE = @LawID AND FLNO = @No";
            strLTDate = Convert.ToString(cmd.ExecuteScalar());
        }
        if (strLTDate.Trim().Length == 0)
        {
            cmd.CommandText = "SELECT MAX(FLDATE) as LNTIME FROM FHLAMEND WHERE FLCODE=@LawID AND FLNO = @No";
            strLTDate = Convert.ToString(cmd.ExecuteScalar());
        }
        //若FHLAMEND沒資料，表示該法條是最後一次異動時新增的
        //2012.05.09 有部分法規最原始的版本公司未收錄，故需改為取得最早收錄的版本
        if (strLTDate.Trim().Length == 0)
        {
            //cmd.CommandText = "SELECT LNODATE FROM Flname WHERE LSID=?";
            cmd.CommandText = "SELECT MIN(LNNDATE) FROM FHlname WHERE LSID=@LawID";
            cmd.Parameters.RemoveAt(1);
            strLTDate = Convert.ToString(cmd.ExecuteScalar());
        }
        return strLTDate;
    }
    #endregion

    #region 法條
    public DataTable GetLawNoData(string LSID, string LNO, ref SqlConnection Conn)
    {
        string strSQL = "SELECT * ";
        strSQL += " FROM FLA a WHERE a.FLCODE=@FLCODE and a.FLNO=@FLNO";
        SqlDataAdapter Ada = new SqlDataAdapter(strSQL, Conn);
        Ada.SelectCommand.Parameters.Add("@FLCODE", SqlDbType.NVarChar, 8).Value = LSID.Trim().ToUpper();
        Ada.SelectCommand.Parameters.Add("@FLNO", SqlDbType.NVarChar, 8).Value = LNO.Trim().ToUpper();
        Ada.SelectCommand.CommandText = strSQL;
        DataTable dtNo = new DataTable();
        Ada.Fill(dtNo);
        return dtNo;
    }
    #endregion

    #region FLAWDOC04.aspx 所需
    public DataTable GetLawHisNoData(string LSID, string LDATE, string LNO, ref SqlConnection Conn)
    {
        string strSQL = @"SELECT LNNAME,FLNO,FLNO1,LNNDATE,LNDEFINE,FLDATA FROM Fhla a
        INNER JOIN FHLNAME n ON n.LSID = a.FLCODE AND n.LNNDATE = a.FLDATE AND n.LSER = a.FLSER 
        WHERE FLCODE=@FLCODE and FLDATE=@FLDATE and FLNO =@FLNO";

        SqlDataAdapter Ada = new SqlDataAdapter(strSQL, Conn);
        Ada.SelectCommand.Parameters.Add("FLCODE", SqlDbType.VarChar, 8).Value = LSID.Trim().ToUpper();
        Ada.SelectCommand.Parameters.Add("FLDATE", SqlDbType.VarChar, 8).Value = LDATE.Trim();
        Ada.SelectCommand.Parameters.Add("FLNO", SqlDbType.VarChar, 6).Value = LNO.Trim();
        Ada.SelectCommand.CommandText = strSQL;
        DataTable dtNo = new DataTable();
        Ada.Fill(dtNo);
        return dtNo;
    }
    /// <summary>歷史法條附件</summary>
    /// <param name="LSID">法規代碼</param>
    /// <param name="LDATE">異動日期</param>
    /// <param name="LNO">條文</param>
    /// <param name="Conn">[ref]資料庫連結</param>
    /// <returns>歷史法條附件清單</returns>
    public DataTable GetLawNoHisFile(string LSID, string LDATE, string LNO, ref SqlConnection Conn)
    {
        string strSQL = @"select POTIME, FLNO, FPFILE.PFID AS PFID,FPFILE.PFNAME AS PFNAME,
FPFILE.PFEXT AS PFEXT from FPFILE join FPLAO on FPLAO.PFID=FPFILE.PFID 
WHERE FLCODE=@FLCODE and POTIME=@POTIME AND FLNO =@FLNO";

        SqlDataAdapter da = new SqlDataAdapter(strSQL, Conn);
        da.SelectCommand.Parameters.Add("FLCODE", SqlDbType.VarChar, 8).Value = LSID;
        da.SelectCommand.Parameters.Add("POTIME", SqlDbType.VarChar, 8).Value = LDATE;
        da.SelectCommand.Parameters.Add("FLNO", SqlDbType.VarChar, 8).Value = LNO;
        DataTable dt = new DataTable();
        da.Fill(dt);

        return dt;
    }
    //從歷史法條取得現行條文
    public DataTable GetLawNoFromHis(string LSID, string LDATE, string LNO, ref SqlConnection Conn)
    {
        string strSQL = @"SELECT A.FLNO as FLNO,FLNO1,FLDATA FROM FLA A INNER JOIN FLCUROLD O 
        ON A.FLCODE = O.FLCODE AND A.FLNO = O.FLNO WHERE A.FLCODE=@FLCODE AND O.FLCODE=@FLCODE AND OLDDate =@OLDDate AND OLDNO =@OLDNO ORDER BY FLNO1";
        SqlDataAdapter Ada = new SqlDataAdapter(strSQL, Conn);
        Ada.SelectCommand.Parameters.Add("FLCODE", SqlDbType.Char, 8).Value = LSID;
        Ada.SelectCommand.Parameters.Add("OLDDate", SqlDbType.Char, 8).Value = LDATE;
        Ada.SelectCommand.Parameters.Add("OLDNO", SqlDbType.VarChar, 7).Value = LNO;
        DataTable dtNo = new DataTable();
        Ada.Fill(dtNo);
        return dtNo;
    }
    #endregion
}