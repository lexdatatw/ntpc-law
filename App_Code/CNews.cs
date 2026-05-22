using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Web;

/// <summary>
/// 中文通報類別
/// </summary>
public class CNews
{
    string TPCNEWSvSQLConnectionString = ExtentionMethod.TPCNEWSvSQLConnectionString();

    //法規動態-列表筆數-全部
    public int GetNewsCount(string ClassType)
    {
        string strSQL = @"SELECT COUNT(0) AS CNT FROM ZCONTENT WHERE POSTDATE >= @POSTDATE";
        if (ClassType == "")
        {
            strSQL += " AND CLASS <> 's'";
        }
        else if (ClassType == "o")
        {
            strSQL += " AND (CLASS = @CLASSTYPE OR CLASS = 'a' OR CLASS = 'w')";
        }
        else
        {
            strSQL += " AND CLASS = @CLASSTYPE";
        }

        SqlConnection Conn = new SqlConnection(TPCNEWSvSQLConnectionString);
        SqlCommand Comm = new SqlCommand(strSQL, Conn);
        Comm.Parameters.Add("@CLASSTYPE", SqlDbType.Char, 1).Value = ClassType;
        //Comm.Parameters.Add("@POSTDATE", SqlDbType.Char, 7).Value = DateTime.Today.AddYears(-3).ToString("yyyyMMdd").ToShortCDate();
        Comm.Parameters.Add("@POSTDATE", SqlDbType.Char, 7).Value = (Convert.ToInt32((DateTime.Now.AddMonths(-3).Year).ToString()) - 1911) + DateTime.Now.AddMonths(-3).Month.ToString().PadLeft(2, '0') + DateTime.Now.Day.ToString().PadLeft(2, '0');
        Conn.Open();
        int iCount = Convert.ToInt32(Comm.ExecuteScalar());
        Conn.Close();
        return iCount;
    }
    //法規動態-列表資料-全部(分頁)
    public DataTable GetNewsList(string ClassType, int CurrentPage, int PageSize)
    {
        string strSQL = @"WITH NEWS AS (SELECT ROW_NUMBER() OVER (ORDER BY C.POSTDATE DESC, C.CLASS DESC) AS RowNo,C.MSGID,CLASS,POSTDATE,ABSTRACT,RDATE,CHECKERR,PLACE,ENDDATE ,F.MSGID AS FID 
                          FROM ZCONTENT AS C 
                          LEFT JOIN (SELECT DISTINCT MSGID FROM ZFILES ) AS F ON C.MSGID = F.MSGID
                          WHERE POSTDATE >= @POSTDATE";
        if (ClassType == "")
        {
            strSQL += " AND CLASS <> 's'";
        }
        else if (ClassType == "o")
        {
            strSQL += " AND (CLASS = @CLASSTYPE OR CLASS = 'a' OR CLASS = 'w')";
        }
        else
        {
            strSQL += " AND CLASS = @CLASSTYPE";
        }
        strSQL += @" )SELECT * FROM NEWS WHERE RowNo BETWEEN @STARTROW and @ENDROW;";

        SqlDataAdapter da = new SqlDataAdapter(strSQL, TPCNEWSvSQLConnectionString);
        da.SelectCommand.Parameters.Add("@CLASSTYPE", SqlDbType.Char, 1).Value = ClassType;
        //da.SelectCommand.Parameters.Add("@POSTDATE", SqlDbType.Char, 7).Value = DateTime.Today.AddYears(-3).ToString("yyyyMMdd").ToShortCDate();
        da.SelectCommand.Parameters.Add("@POSTDATE", SqlDbType.Char, 7).Value = (Convert.ToInt32((DateTime.Now.AddMonths(-3).Year).ToString()) - 1911) + DateTime.Now.AddMonths(-3).Month.ToString().PadLeft(2, '0') + DateTime.Now.Day.ToString().PadLeft(2, '0');
        da.SelectCommand.Parameters.Add("@STARTROW", SqlDbType.Int).Value = (CurrentPage - 1) * PageSize + 1;
        da.SelectCommand.Parameters.Add("@ENDROW", SqlDbType.Int).Value = CurrentPage * PageSize;

        DataTable dt = new DataTable();
        da.Fill(dt);

        return dt;
    }
    //法規動態-列表資料-全部(無分頁)
    public DataTable GetNewsList(string ClassType)
    {
        string strSQL = @"SELECT C.MSGID,CLASS,POSTDATE,ABSTRACT,RDATE,CHECKERR,PLACE,ENDDATE ,F.MSGID AS FID 
                          FROM ZCONTENT AS C 
                          LEFT JOIN (SELECT DISTINCT MSGID FROM ZFILES ) AS F ON C.MSGID = F.MSGID
                          WHERE POSTDATE >= @POSTDATE";
        if (ClassType == "")
        {
            strSQL += " AND CLASS <> 's'";
        }
        else if (ClassType == "o")
        {
            strSQL += " AND (CLASS = @CLASSTYPE OR CLASS = 'a' OR CLASS = 'w')";
        }
        else
        {
            strSQL += " AND CLASS = @CLASSTYPE";
        }
        strSQL += " ORDER BY C.POSTDATE DESC, C.CLASS DESC";

        SqlDataAdapter da = new SqlDataAdapter(strSQL, TPCNEWSvSQLConnectionString);
        da.SelectCommand.Parameters.Add("@CLASSTYPE", SqlDbType.Char, 1).Value = ClassType;
        //da.SelectCommand.Parameters.Add("@POSTDATE", SqlDbType.Char, 7).Value = DateTime.Today.AddYears(-3).ToString("yyyyMMdd").ToShortCDate();
        da.SelectCommand.Parameters.Add("@POSTDATE", SqlDbType.Char, 7).Value = (Convert.ToInt32((DateTime.Now.AddMonths(-3).Year).ToString()) - 1911) + DateTime.Now.AddMonths(-3).Month.ToString().PadLeft(2, '0') + DateTime.Now.Day.ToString().PadLeft(2, '0');
        DataTable dt = new DataTable();
        da.Fill(dt);

        return dt;
    }
    //法規動態-列表資料-全部(無分頁)
    public DataTable GetNewsBAKList(string SDATE, string EDATE)
    {
        string strSQL = @"SELECT * 
                          FROM (SELECT MSGID, CLASS, POSTDATE, ABSTRACT, CHECKERR, PLACE, RDATE, ENDDATE, ZDIVISION.NAME, ISNULL(ZLEVEL.LEVELNAME, '') AS LEVELNAME, OU 
                          FROM ZCONTENT LEFT JOIN ZDIVISION ON ZCONTENT.OU = ZDIVISION.ID
                          LEFT JOIN ZLEVEL ON ZCONTENT.LEVELID = ZLEVEL.LID
                          WHERE RDATE >= @SDATE AND RDATE <= @EDATE
                          UNION ALL
                          SELECT MSGID, CLASS, POSTDATE, ABSTRACT, CHECKERR, PLACE, RDATE, ENDDATE, ZDIVISION.NAME, ISNULL(ZLEVEL.LEVELNAME, '') AS LEVELNAME, OU
                          FROM ZCONTENTBAK LEFT JOIN ZDIVISION ON ZCONTENTBAK.OU = ZDIVISION.ID
                          LEFT JOIN ZLEVEL ON ZCONTENTBAK.LEVELID = ZLEVEL.LID
                          WHERE RDATE >= @SDATE AND RDATE <= @EDATE) AS A
                          ORDER BY POSTDATE DESC, OU";

        SqlDataAdapter da = new SqlDataAdapter(strSQL, TPCNEWSvSQLConnectionString);
        da.SelectCommand.Parameters.Add("@SDATE", SqlDbType.Char, 7).Value = SDATE;
        da.SelectCommand.Parameters.Add("@EDATE", SqlDbType.Char, 7).Value = EDATE;

        DataTable dt = new DataTable();
        da.Fill(dt);

        return dt;
    }
    //法規草案-列表筆數
    public int GetDraftsCount(string ClassType)
    {
        string strSQL = @"SELECT COUNT(0) AS CNT FROM ZCONTENT WHERE 1 = 1 ";
        strSQL += "and CLASS=@CLASSTYPE ";
        strSQL += "and ENDDATE >= @ENDDATE AND POSTDATE <= @ENDDATE ";

        SqlConnection Conn = new SqlConnection(TPCNEWSvSQLConnectionString);
        SqlCommand Comm = new SqlCommand(strSQL, Conn);
        Comm.Parameters.Add("@CLASSTYPE", SqlDbType.Char, 1).Value = ClassType;
        Comm.Parameters.Add("@ENDDATE", SqlDbType.Char, 7).Value = DateTime.Today.ToString("yyyyMMdd").ToShortCDate();
        Conn.Open();
        int iCount = Convert.ToInt32(Comm.ExecuteScalar());
        Conn.Close();
        return iCount;
    }
    //法規草案-列表
    public DataTable GetDraftsList(string ClassType, int CurrentPage, int PageSize)
    {
        string strSQL = @"WITH NEWS AS (
SELECT ROW_NUMBER() OVER (ORDER BY POSTDATE DESC) AS RowNo, CLASS,C.MSGID,POSTDATE,CHECKERR,ENDDATE,ABSTRACT,F.MSGID AS FID 
FROM ZCONTENT AS C
LEFT JOIN (SELECT DISTINCT MSGID FROM ZFILES ) AS F ON C.MSGID = F.MSGID WHERE 1 = 1 ";
        strSQL += "and CLASS=@CLASSTYPE ";
        strSQL += "AND ENDDATE >= @ENDDATE AND POSTDATE <= @ENDDATE ";
        strSQL += @" )SELECT * FROM NEWS WHERE RowNo BETWEEN @STARTROW and @ENDROW;";

        SqlDataAdapter da = new SqlDataAdapter(strSQL, TPCNEWSvSQLConnectionString);
        da.SelectCommand.Parameters.Add("@CLASSTYPE", SqlDbType.Char, 1).Value = ClassType;
        da.SelectCommand.Parameters.Add("@ENDDATE", SqlDbType.Char, 7).Value = DateTime.Today.ToString("yyyyMMdd").ToShortCDate();
        da.SelectCommand.Parameters.Add("@STARTROW", SqlDbType.Int).Value = (CurrentPage - 1) * PageSize + 1;
        da.SelectCommand.Parameters.Add("@ENDROW", SqlDbType.Int).Value = CurrentPage * PageSize;

        DataTable dt = new DataTable();
        da.Fill(dt);

        return dt;
    }
    //法規動態-內容
    public DataTable GetNewsContent(int MSGID)
    {
        string strSQL = "SELECT * FROM ZCONTENT WHERE MSGID=@MSGID";

        SqlDataAdapter da = new SqlDataAdapter(strSQL, TPCNEWSvSQLConnectionString);
        da.SelectCommand.Parameters.Add("@MSGID", SqlDbType.Int).Value = MSGID;

        DataTable dt = new DataTable();
        da.Fill(dt);

        return dt;
    }
    /// <summary>
    /// 法規動態-內容-相關圖表
    /// </summary>
    public DataTable GetNewsContentFile(int MSGID)
    {
        string strSQL = "SELECT FILEID,FILENAME FROM ZFILES WHERE MSGID=@MSGID";

        SqlDataAdapter da = new SqlDataAdapter(strSQL, TPCNEWSvSQLConnectionString);
        da.SelectCommand.Parameters.Add("@MSGID", SqlDbType.Int).Value = MSGID;

        DataTable dt = new DataTable();
        da.Fill(dt);

        return dt;
    }
    //最新動態-檔案下載
    public DLCFile GetFileContext(string msgid, string fileid)
    {
        string strSQL = "SELECT [FILE] AS FC, FILENAME AS FN FROM ZFILES WHERE MSGID = @MSGID AND FILEID = @FILEID ";

        SqlConnection Conn = new SqlConnection(TPCNEWSvSQLConnectionString);
        SqlCommand Comm = new SqlCommand(strSQL, Conn);
        Comm.Parameters.Add("@MSGID", SqlDbType.Int).Value = msgid;
        Comm.Parameters.Add("@FILEID", SqlDbType.Int).Value = fileid;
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
    //最新動態-類別
    public string getClass(string sClass, string sLClass = "")
    {
        string mClass = "";
        switch (sClass.Trim())
        {
            case "o":
                mClass = "自治條例";
                break;
            case "a":
                mClass = "自治規則";
                break;
            case "w":
                mClass = "委辦規則";
                break;
            case "r":
                mClass = "行政規則";
                break;
            case "d":
                mClass = "行政函釋";
                break;
            case "s":
                mClass = "法規草案";
                break;
        }
        return mClass;
    }
}
public class DLCFile
{
    public string FileName { get; set; }
    public byte[] FileContent { get; set; }
}