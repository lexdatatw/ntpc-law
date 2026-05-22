using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Web;

/// <summary>
/// 中文法規類別
/// </summary>
public class CLaw
{
    string DMGTPCvSQLConnectionString = ExtentionMethod.DMGTPCvSQLConnectionString();

    //法規查詢-法規類別(主管法規+政府機關運作機制常用法規)
    public DataTable GetLawTypeList(string fcode)
    {
        string strSQL = @"SELECT FCODE FROM FTYPE WHERE FCODE LIKE @FCODE AND FGROUP = '1'";

        SqlDataAdapter adp = new SqlDataAdapter(strSQL, DMGTPCvSQLConnectionString);
        adp.SelectCommand.Parameters.Add("@FCODE", SqlDbType.VarChar, 6).Value = fcode + "%";

        DataTable dt = new DataTable();
        adp.Fill(dt);

        return dt;
    }
    //法規查詢-法規類別(fcode = A 主管法規、fcode = B 政府機關運作機制常用法規)
    public DataTable GetLawTypeList(string fcode, int flevel)
    {
        string strSQL = @"SELECT FCODE, FNAME FROM FTYPE WHERE FCODE LIKE @FCODE AND FLEVEL = @FLEVEL AND FGROUP = '1' ORDER BY FCODE";

        SqlDataAdapter adp = new SqlDataAdapter(strSQL, DMGTPCvSQLConnectionString);
        adp.SelectCommand.Parameters.Add("@FCODE", SqlDbType.VarChar, 6).Value = fcode + "%";
        adp.SelectCommand.Parameters.Add("@FLEVEL", SqlDbType.Int).Value = flevel;

        DataTable dt = new DataTable();
        adp.Fill(dt);

        return dt;
    }
    //法規查詢-法規類別(fcode = A 主管法規、fcode = B 政府機關運作機制常用法規)
    public DataTable GetLawTypeList(string fcode, int flevel, bool hasInter)
    {
        string strSQL = @"SELECT FCODE, FNAME FROM FTYPE WHERE FCODE LIKE @FCODE AND FLEVEL = @FLEVEL AND FGROUP = '1'";
        if (hasInter) strSQL += " AND FCODE <> 'B020'";
        strSQL += " ORDER BY FCODE";

        SqlDataAdapter adp = new SqlDataAdapter(strSQL, DMGTPCvSQLConnectionString);
        adp.SelectCommand.Parameters.Add("@FCODE", SqlDbType.VarChar, 6).Value = fcode + "%";
        adp.SelectCommand.Parameters.Add("@FLEVEL", SqlDbType.Int).Value = flevel;

        DataTable dt = new DataTable();
        adp.Fill(dt);

        return dt;
    }
    //法規查詢-法規類別名稱
    public string GetLawTypeName(string fcode)
    {
        string strSQL = @"SELECT FNAME FROM FTYPE WHERE FCODE = @FCODE";

        SqlDataAdapter adp = new SqlDataAdapter(strSQL, DMGTPCvSQLConnectionString);
        adp.SelectCommand.Parameters.Add("@FCODE", SqlDbType.VarChar, 6).Value = fcode;

        DataTable dt = new DataTable();
        adp.Fill(dt);

        return SafeIO.ToClear(dt.Rows[0]["FNAME"].ToString());
    }
    //法規查詢-列表筆數
    public int GetLawCountByCategory(string fcode)
    {
        string strSQL = @"SELECT COUNT(0) AS CNT FROM FLNAME WHERE LPCODE NOT LIKE '04%' AND LNCODE LIKE @LNCODE + '%'";

        SqlConnection Conn = new SqlConnection(DMGTPCvSQLConnectionString);
        SqlCommand Comm = new SqlCommand(strSQL, Conn);
        Comm.Parameters.Add("LNCODE", SqlDbType.Char, 4).Value = fcode;
        Conn.Open();
        int iCount = Convert.ToInt32(Comm.ExecuteScalar());
        Conn.Close();
        return iCount;
    }
    //法規查詢-列表
    public DataTable GetLawListByCategory(string fcode, int CurrentPage, int PageSize)
    {
        string strSQL = @"WITH LAWS AS (
SELECT ROW_NUMBER() OVER (ORDER BY LNABNDN, LNNAME) AS RowNo, LSID, LNNAME, LNABNDN, LNNDATE
FROM FLNAME WHERE LPCODE NOT LIKE '04%' AND LNCODE LIKE @LNCODE + '%'
)SELECT * FROM LAWS WHERE RowNo BETWEEN @STARTROW and @ENDROW;";

        SqlDataAdapter da = new SqlDataAdapter(strSQL, DMGTPCvSQLConnectionString);
        da.SelectCommand.Parameters.Add("@LNCODE", SqlDbType.Char, 4).Value = fcode;
        da.SelectCommand.Parameters.Add("@STARTROW", SqlDbType.Int).Value = (CurrentPage - 1) * PageSize + 1;
        da.SelectCommand.Parameters.Add("@ENDROW", SqlDbType.Int).Value = CurrentPage * PageSize;

        DataTable dt = new DataTable();
        da.Fill(dt);

        return dt;
    }
    //行政規則-列表筆數
    public int GetAdmCountByCategory(string fcode)
    {
        string strSQL = @"SELECT COUNT(0) AS CNT FROM FLNAME WHERE LPCODE LIKE '04%' AND LNCODE LIKE @LNCODE + '%'";

        SqlConnection Conn = new SqlConnection(DMGTPCvSQLConnectionString);
        SqlCommand Comm = new SqlCommand(strSQL, Conn);
        Comm.Parameters.Add("LNCODE", SqlDbType.Char, 4).Value = fcode;
        Conn.Open();
        int iCount = Convert.ToInt32(Comm.ExecuteScalar());
        Conn.Close();
        return iCount;
    }
    //行政規則-列表
    public DataTable GetAdmListByCategory(string fcode, int CurrentPage, int PageSize)
    {
        string strSQL = @"WITH LAWS AS (
SELECT ROW_NUMBER() OVER (ORDER BY LNABNDN, LNNAME) AS RowNo, LSID, LNNAME, LNABNDN, LNNDATE
FROM FLNAME WHERE LPCODE LIKE '04%' AND LNCODE LIKE @LNCODE + '%'
)SELECT * FROM LAWS WHERE RowNo BETWEEN @STARTROW and @ENDROW;";

        SqlDataAdapter da = new SqlDataAdapter(strSQL, DMGTPCvSQLConnectionString);
        da.SelectCommand.Parameters.Add("@LNCODE", SqlDbType.Char, 4).Value = fcode;
        da.SelectCommand.Parameters.Add("@STARTROW", SqlDbType.Int).Value = (CurrentPage - 1) * PageSize + 1;
        da.SelectCommand.Parameters.Add("@ENDROW", SqlDbType.Int).Value = CurrentPage * PageSize;

        DataTable dt = new DataTable();
        da.Fill(dt);

        return dt;
    }
    //法規查詢-送出查詢-列表筆數
    public int GetLawCountBySend(string atype, string btype, string keyword, string sdate, string edate, string now, string lnabndn, string pcode, string mode)
    {
        string strSQL = GetCountString(atype, btype, keyword, sdate, edate, now, lnabndn, pcode, mode);
        SqlConnection Conn = new SqlConnection(DMGTPCvSQLConnectionString);
        SqlCommand Comm = new SqlCommand(strSQL, Conn);
        Comm.Parameters.Add("@KEYWORD", SqlDbType.NVarChar, 128).Value = keyword;
        Comm.Parameters.Add("@SDATE", SqlDbType.Char, 8).Value = sdate;
        Comm.Parameters.Add("@EDATE", SqlDbType.Char, 8).Value = edate;
        string[] LNCODEA = atype.Split(',');
        for (int i = 0; i < LNCODEA.Length; i++)
        {
            Comm.Parameters.AddWithValue("@LNCODEA" + i.ToString(), LNCODEA[i]);
        }
        string[] LNCODEB = btype.Split(',');
        for (int i = 0; i < LNCODEB.Length; i++)
        {
            Comm.Parameters.AddWithValue("@LNCODEB" + i.ToString(), LNCODEB[i]);
        }
        string[] LPCODE = pcode.Split(',');
        for (int i = 0; i < LPCODE.Length; i++)
        {
            Comm.Parameters.AddWithValue("@LPCODE" + i.ToString(), LPCODE[i]);
        }
        Conn.Open();
        int iCount = Convert.ToInt32(Comm.ExecuteScalar());
        Conn.Close();
        return iCount;
    }
    //法規查詢-送出查詢-列表
    public DataTable GetLawListBySend(string atype, string btype, string keyword, string sdate, string edate, string now, string lnabndn, string pcode, string mode, int CurrentPage, int PageSize)
    {
        string strSQL = GetSelectString(atype, btype, keyword, sdate, edate, now, lnabndn, pcode, mode);
        SqlDataAdapter da = new SqlDataAdapter(strSQL, DMGTPCvSQLConnectionString);
        da.SelectCommand.Parameters.Add("@KEYWORD", SqlDbType.NVarChar, 128).Value = keyword;
        da.SelectCommand.Parameters.Add("@SDATE", SqlDbType.Char, 8).Value = sdate;
        da.SelectCommand.Parameters.Add("@EDATE", SqlDbType.Char, 8).Value = edate;
        string[] LNCODEA = atype.Split(',');
        for (int i = 0; i < LNCODEA.Length; i++)
        {
            da.SelectCommand.Parameters.AddWithValue("@LNCODEA" + i.ToString(), LNCODEA[i]);
        }
        string[] LNCODEB = btype.Split(',');
        for (int i = 0; i < LNCODEB.Length; i++)
        {
            da.SelectCommand.Parameters.AddWithValue("@LNCODEB" + i.ToString(), LNCODEB[i]);
        }
        string[] LPCODE = pcode.Split(',');
        for (int i = 0; i < LPCODE.Length; i++)
        {
            da.SelectCommand.Parameters.AddWithValue("@LPCODE" + i.ToString(), LPCODE[i]);
        }
        da.SelectCommand.Parameters.Add("@STARTROW", SqlDbType.Int).Value = (CurrentPage - 1) * PageSize + 1;
        da.SelectCommand.Parameters.Add("@ENDROW", SqlDbType.Int).Value = CurrentPage * PageSize;
        DataTable dt = new DataTable();
        da.Fill(dt);
        return dt;
    }
    private string GetCountString(string atype, string btype, string keyword, string sdate, string edate, string now, string lnabndn, string pcode, string mode)
    {
        string strSQL = "", strTemp = "";

        if (mode == "name")
        {
            strSQL = @"SELECT COUNT(0) FROM FLNAME F WHERE 1=1 ";
            if (keyword.Length > 0) strSQL += " AND CONTAINS(F.LNNAME, @KEYWORD) ";
        }
        if (mode == "content")
        {
            strSQL = @"SELECT COUNT(DISTINCT A.FLCODE) FROM FLNAME F, FLA A WHERE F.LSID = A.FLCODE ";
            if (keyword.Length > 0)
                strSQL += " AND CONTAINS(A.FLDATA, @KEYWORD)";
        }
        strTemp = GetWhereString(atype, btype, sdate, edate, now, lnabndn, pcode);
        if (strTemp.Length > 0) strSQL += strTemp;

        return strSQL;
    }
    private string GetWhereString(string atype, string btype, string sdate, string edate, string now, string lnabndn, string pcode)
    {
        string strSQL = " AND (";

        //法規類別
        if (atype.Length > 0)
        {
            if (atype == "A***")
                strSQL += "LEFT(LNCODE,1) LIKE 'A' ";
            else
            {
                strSQL += "(";
                string[] LNCODElen = atype.Split(',');
                for (int i = 0; i < LNCODElen.Length; i++)
                {
                    if (i == 0)
                        strSQL += "LEFT(LNCODE,4) LIKE @LNCODEA" + i.ToString() + " ";
                    else
                        strSQL += " OR LEFT(LNCODE,4) LIKE @LNCODEA" + i.ToString() + " ";
                }
                strSQL += ")";
            }
        }
        if (btype.Length > 0)
        {
            if (atype.Length > 0) strSQL += " OR ";
            if (btype == "B***")
                strSQL += "LEFT(LNCODE,1) LIKE 'B' ";
            else
            {
                strSQL += "(";
                string[] LNCODElen = btype.Split(',');
                for (int i = 0; i < LNCODElen.Length; i++)
                {
                    if (i == 0)
                        strSQL += "LEFT(LNCODE,4) LIKE @LNCODEB" + i.ToString() + " ";
                    else
                        strSQL += " OR LEFT(LNCODE,4) LIKE @LNCODEB" + i.ToString() + " ";
                }
                strSQL += ")";
            }
        }
        strSQL += ") ";
        //日期
        if (sdate.Length > 0) strSQL += " AND F.LNNDATE >= @SDATE ";
        if (edate.Length > 0) strSQL += " AND F.LNNDATE <= @EDATE ";
        //法規效力
        if (now == "1" && lnabndn == "0") strSQL += " AND (F.LNABNDN = '' OR F.LNABNDN IS NULL) ";
        if (now == "0" && lnabndn == "1") strSQL += " AND (F.LNABNDN <> '' OR F.LNABNDN IS NOT NULL) ";
        //法規位階
        if (pcode.Length > 0)
        {
            strSQL += " AND (";
            string[] PCodelen = pcode.Split(',');
            for (int i = 0; i < PCodelen.Length; i++)
            {
                if (i == 0)
                    strSQL += "LEFT(LPCODE,2) LIKE @LPCODE" + i.ToString() + " ";
                else
                    strSQL += " OR LEFT(LPCODE,2) LIKE @LPCODE" + i.ToString() + " ";
            }
            strSQL += ")";
        }

        return strSQL;
    }
    private string GetSelectString(string atype, string btype, string keyword, string sdate, string edate, string now, string lnabndn, string pcode, string mode)
    {
        string strSQL = "", strTemp = "";
        if (mode == "name")
        {
            //原本排序 ORDER BY LNCODE, LNNDATE DESC, LNNAME
            strSQL = @"WITH LAWS AS (SELECT ROW_NUMBER() OVER (ORDER BY LNNDATE DESC, LNNAME) AS RowNo,
LSID,LNNAME,LNABNDN,LNNDATE FROM FLNAME F WHERE 1=1 ";
            if (keyword.Length > 0) strSQL += " AND CONTAINS(LNNAME, @KEYWORD) ";
        }
        if (mode == "content")
        {
            //原本排序 ORDER BY F.LNCODE, F.LNNDATE DESC, F.LNNAME
            strSQL = @"WITH LAWS AS (SELECT ROW_NUMBER() OVER (ORDER BY F.LNNDATE DESC, F.LNNAME) AS RowNo,
A.CNT,F.LSID,F.LNNAME,F.LNABNDN,F.LNNDATE FROM FLNAME F
INNER JOIN (SELECT FLCODE, COUNT(0) as CNT FROM FLA ";
            if (keyword.Length > 0) strSQL += "WHERE CONTAINS(FLDATA, @KEYWORD) ";
            strSQL += "GROUP BY FLCODE) A ON A.FLCODE=F.LSID WHERE 1=1 ";
        }
        strTemp = GetWhereString(atype, btype, sdate, edate, now, lnabndn, pcode);

        if (strTemp.Length > 0) strSQL += strTemp;
        strSQL += ")SELECT * FROM LAWS WHERE RowNo BETWEEN @STARTROW AND @ENDROW;";
        return strSQL;
    }
}