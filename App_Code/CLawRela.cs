using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Web;

/// <summary>
/// 相關法規資料類別
/// </summary>
public class CLawRela
{
    string DMGTPCvSQLConnectionString = ExtentionMethod.DMGTPCvSQLConnectionString();

    string[,] aDataType = {{"C","ctype","A,B,C,D","司法解釋"},
    {"J1","jtype","A,B,E","判例" },
    {"J2","jtype","C,D,F,G,H,K,O,P,Q,I,J,R,L","裁判"},
    {"D","dtype","A,B,C","決議"},
    {"Q","qtype","A,B,C,E,F","法律問題"},
    {"E","etype","","行政函釋"},
    {"L","l","","相關法條"},
    {"H","h","","歷史法條"},
    {"S","stype","","法學論著"}};

    protected void GetTypeValue(string DataType, out string[] av)
    {
        av = new string[2];
        for (int i = 0; i < 9; i++)
        {
            if (aDataType[i, 0] == DataType)
            {
                av[0] = aDataType[i, 1];
                av[1] = aDataType[i, 2];
                break;
            }
        }
    }
    public string[,] GetRelaType
    {
        get
        {
            string[,] aType = new string[9, 2];
            for (int i = 0; i < 9; i++)
            {
                aType[i, 0] = aDataType[i, 0];
                aType[i, 1] = aDataType[i, 3];
            }

            return aType;
        }
    }
    public string[] GetDataType(string code)
    {
        string[] strType = new string[2];
        for (int i = 0; i < 9; i++)
        {
            if (code == aDataType[i, 0])
            {
                strType[0] = aDataType[i, 1];
                strType[1] = aDataType[i, 2];
                break;
            }
        }

        return strType;
    }

    //法規查詢-送出查詢-任一法規-所有條文-任一條文內容
    public DataTable GetFlnoLawContent(string lsid, string flno)
    {
        string strSQL = @"SELECT FLNO, FLDATA FROM FLA WHERE FLCODE = @FLCODE AND FLNO = @FLNO";

        SqlDataAdapter adp = new SqlDataAdapter(strSQL, DMGTPCvSQLConnectionString);
        adp.SelectCommand.Parameters.Add("@FLCODE", SqlDbType.VarChar).Value = lsid;
        adp.SelectCommand.Parameters.Add("@FLNO", SqlDbType.VarChar).Value = flno;

        DataTable dt = new DataTable();
        adp.Fill(dt);

        return dt;
    }
    //法規查詢-送出查詢-任一法規-所有條文-任一條文-立法理由
    public DataTable GetLegislationReason(string lsid, string flno, string lawdate)
    {
        string strSQL = @"SELECT LRDATE, LRNO, LRDATA From FLCUROLD T2, FHLREAS T1 WHERE 
                          T1.LRCODE=@FLCODE AND T1.LRDATE=T2.OLDDATE AND T1.LRNO=T2.OLDNO AND T2.FLCODE=@FLCODE AND T2.FLNO=@FLNO AND LTYPE in ('o','h')
                          UNION ALL
                          SELECT @lawDate as LRDATE, LRNO, LRDATA From FLREAS WHERE LRCODE = @FLCODE And LRNO = @FLNO order by T1.LRDATE";
        SqlDataAdapter adp = new SqlDataAdapter(strSQL, DMGTPCvSQLConnectionString);
        adp.SelectCommand.Parameters.Add("@FLCODE", SqlDbType.VarChar).Value = lsid;
        adp.SelectCommand.Parameters.Add("@FLNO", SqlDbType.VarChar).Value = flno;
        adp.SelectCommand.Parameters.Add("@lawDate", SqlDbType.VarChar).Value = lawdate;

        DataTable dt = new DataTable();
        adp.Fill(dt);

        return dt;
    }

    #region FLAWDOC01 CheckBox
    public DataTable GetLawNoRelaSQLCount(string DataType, string lsid, string flno)
    {
        StringBuilder sb = new StringBuilder();
        SqlDataAdapter ada = new SqlDataAdapter("", DMGTPCvSQLConnectionString);
        string strWHERE = "";

        string strTmpTB = "";
        switch (DataType.Trim().ToUpper())
        {
            case "L":
                #region 相關法條
                if (ada == null) ada = new SqlDataAdapter("", DMGTPCvSQLConnectionString);

                strWHERE = "";
                ada.SelectCommand.Parameters.Add("@LSID", SqlDbType.VarChar, 8).Value = lsid;
                ada.SelectCommand.Parameters.Add("@FLNO", SqlDbType.VarChar, 6).Value = flno;
                sb.Append("SELECT COUNT(1) FROM (");
                sb.Append("SELECT tn.LNNDATE AS LDATE ");
                sb.Append("FROM FLA tx, FLNAME tn, FLRELA tr ");
                sb.Append("WHERE tr.RLSID=tx.FLCODE AND tr.RLNO=tx.FLNO AND tr.RLDATE=tn.LNNDATE AND tx.FLCODE=tn.LSID ");
                sb.AppendFormat("AND tr.RLLSID=@LSID AND tr.RLLNO=@FLNO {0}", strWHERE);
                sb.Append(" UNION ALL ");
                sb.Append("SELECT tn.LNNDATE AS LDATE ");
                sb.Append("FROM FHLA tx, FHLNAME tn, FLRELA tr ");
                sb.Append("WHERE tr.RLSID=tx.FLCODE AND tr.RLNO=tx.FLNO AND tr.RLDATE=tx.FLDATE AND tx.FLCODE=tn.LSID AND tx.FLDATE=tn.LNNDATE ");
                sb.AppendFormat("AND tr.RLLSID=@LSID AND tr.RLLNO=@FLNO {0}", strWHERE);
                sb.Append(") a");
                #endregion
                break;
            case "H":
                #region 歷史法條
                ada.SelectCommand.Parameters.Add("@LSID", SqlDbType.VarChar, 8).Value = lsid;
                ada.SelectCommand.Parameters.Add("@FLNO", SqlDbType.VarChar, 6).Value = flno;
                sb.Append("SELECT COUNT(1) ");
                sb.Append("FROM FHLA a,FLCUROLD h WHERE a.FLCODE = h.FLCODE AND a.FLNO = h.OLDNO AND a.FLDATE = h.OLDDATE ");
                sb.Append("AND h.AMEND='Y' AND h.FLCODE=@LSID AND h.FLNO=@FLNO ");
                #endregion
                break;
            case "E":
                #region 行政函釋
                sb.Append("SELECT COUNT(1) FROM FEXECUTE tx ");
                strTmpTB = GetTmpRela(DataType.Trim().ToUpper(), lsid, flno, ref ada);
                sb.Append("INNER JOIN (" + strTmpTB + ") tr ON tr.RECODE=tx.ECODE AND tr.RECASE=tx.ECASE AND tr.RENO=tx.ENO AND tr.REDATE=tx.EDATE ");
                #endregion
                break;
            case "C":
                #region 司法解釋
                sb.Append("SELECT COUNT(1) FROM FCOURT tx ");
                strTmpTB = GetTmpRela(DataType.Trim().ToUpper(), lsid, flno, ref ada);
                sb.Append("INNER JOIN  (" + strTmpTB + ")  tr ON tx.CCODE = tr.RCCODE AND tx.CNO = tr.RCNO ");
                #endregion
                break;
            case "J1":
            case "J2":
                #region 判例裁判
                // typeid = A,B,E 為判例；其餘為裁判
                sb.Append(@"SELECT COUNT(1) FROM FJUDGE tx INNER JOIN FCRT tc ON tx.JCRTID = tc.CRTID ");
                strTmpTB = GetTmpRela(DataType.Trim().ToUpper(), lsid, flno, ref ada);
                sb.Append("INNER JOIN  (" + strTmpTB + ")  tr ON tx.JCODE = tr.RJCODE AND tx.JYEAR = tr.RJYEAR AND tr.RJCASE = tx.JCASE AND tr.RJNO = tx.JNO AND tr.RJNUMBER = tx.JNUMBER ");
                if (DataType == "J1")
                    sb.Append("WHERE tx.JCODE IN ('A','B','E') ");
                else
                    sb.Append("WHERE tx.JCODE IN ('C','D','F','G','H','K','O','P','Q','I','J','R','L') ");

                #endregion
                break;
            case "D":
                #region 決議
                sb.Append("SELECT COUNT(1) FROM FDECISON tx ");
                strTmpTB = GetTmpRela(DataType.Trim().ToUpper(), lsid, flno, ref ada);
                sb.Append("INNER JOIN  (" + strTmpTB + ")  tr ON tr.RDCODE = tx.DCODE AND tr.RDDATE = tx.DDATE AND tr.RDNO = tx.DNO ");
                #endregion
                break;
            case "Q":
                #region 法律問題
                sb.Append("SELECT COUNT(1) FROM FQUESTON tx ");
                strTmpTB = GetTmpRela(DataType.Trim().ToUpper(), lsid, flno, ref ada);
                sb.Append("INNER JOIN  (" + strTmpTB + ")  tr ON tr.RQCODE = tx.QCODE AND tr.RQDATE = tx.QDATE AND tr.RQNO = tx.QNO ");
                #endregion
                break;
            case "S":
                #region 法學論著
                sb.Append("SELECT COUNT(1) FROM FSSAY tx ");
                strTmpTB = GetTmpRela(DataType.Trim().ToUpper(), lsid, flno, ref ada);
                sb.Append("INNER JOIN  (" + strTmpTB + ")  tr ON tx.SCODE = tr.RSCODE AND tr.RSNO = tx.SNO AND tx.SDATE = tr.RSDATE ");
                #endregion
                break;
        }
        ada.SelectCommand.CommandText = sb.ToString();
        DataTable dt = new DataTable();
        ada.Fill(dt);

        return dt;
    }
    protected string GetTmpRela(string datatype, string lsid, string flno, ref SqlDataAdapter ada)
    {
        StringBuilder sb = new StringBuilder();
        switch (datatype)
        {
            case "E":
                #region 行政函釋
                sb.Append("SELECT DISTINCT RECODE,RECASE,RENO,REDATE FROM FERELA tr ");
                #endregion
                break;
            case "C":
                #region 司法解釋
                sb.Append("SELECT DISTINCT RCCODE,RCNO FROM FCRELA tr ");
                #endregion
                break;
            case "T":
                #region 大法官不受理案件
                sb.Append("SELECT DISTINCT RTCASEID FROM FTRELA tr ");
                #endregion
                break;
            case "J1":
                #region 判例裁判
                // typeid = A,B,E j為判例；其餘為裁判
                sb.Append("SELECT DISTINCT RJCODE,RJYEAR,RJCASE,RJNO,RJNUMBER FROM FJRELA1 tr ");
                #endregion
                break;
            case "J2":
                #region 判例裁判
                // typeid = A,B,E j為判例；其餘為裁判
                sb.Append("SELECT DISTINCT RJCODE,RJYEAR,RJCASE,RJNO,RJNUMBER FROM FJRELA2 tr ");
                #endregion
                break;
            case "D":
                #region 決議
                sb.Append("SELECT DISTINCT RDCODE,RDDATE,RDNO FROM FDRELA tr ");
                #endregion
                break;
            case "Q":
                #region 法律問題
                sb.Append("SELECT DISTINCT RQCODE,RQDATE,RQNO FROM FQRELA tr ");
                #endregion
                break;
            case "S":
                #region 法學論著
                sb.Append("SELECT DISTINCT RSCODE,RSNO,RSDATE FROM FSRELA tr ");
                #endregion
                break;
        }
        sb.Append("INNER JOIN FLCUROLD tm ON tr.RLDATE = tm.OLDDATE AND tr.RLNO = tm.OLDNO ");
        sb.Append("WHERE tr.RLSID = @RLSID AND tm.FLCODE = @FLCODE AND tm.FLNO = @FLNO ");

        ada.SelectCommand.Parameters.Add("@RLSID", SqlDbType.VarChar, 8).Value = lsid;
        ada.SelectCommand.Parameters.Add("@FLCODE", SqlDbType.VarChar, 8).Value = lsid;
        ada.SelectCommand.Parameters.Add("@FLNO", SqlDbType.VarChar, 7).Value = flno;

        return sb.ToString();
    }
    #endregion

    #region FLAWDOC02 各個清單
    public DataTable GetResult(string lsid, string flno, string sdate, string edate, string keyword, string type, int cnt, int CurrentPage, int PageSize)
    {
        string strLTDate = "";
        DataTable dt = new DataTable();

        CLawData objLaw = new CLawData();
        SqlConnection Conn = new SqlConnection(DMGTPCvSQLConnectionString);
        Conn.Open();
        CLawData.Law sLaw = objLaw.GetLawHeaderL(lsid, CLawData.HeaderType.DATA, ref Conn);

        #region 初始化
        //法條的最後異動日期
        strLTDate = objLaw.GetLawNoLastDate(lsid, flno, ref Conn);
        //objLawRela = new CLawRela(sLaw.LSID, sLaw.LawName, strLNO, sLaw.AnnDate, strLTDate);
        #endregion

        #region 取得相關實務見解清單
        string strTmpTB = "";
        int iStartRow = (CurrentPage - 1) * PageSize + 1;
        int iEndRow = iStartRow + PageSize - 1;
        System.Text.StringBuilder sb = new System.Text.StringBuilder();
        if (type != "L" && type != "H" && cnt != 1)
        {
            sb.Append(" WITH pager AS( ");
        }

        sb.Append(GetLawNoRelaSQL(lsid, flno, type, sdate, edate, keyword.Replace("＆", "&"), cnt, ref Conn, out strTmpTB));

        if (type != "L" && type != "H" && cnt != 1)
        {
            sb.Append(" ) SELECT * FROM pager WHERE RowNo Between " + iStartRow + " and " + iEndRow);
        }

        SqlDataAdapter daSQL = new SqlDataAdapter("", DMGTPCvSQLConnectionString);
        daSQL.SelectCommand.Parameters.Add("@RLSID", SqlDbType.VarChar, 8).Value = sLaw.LSID;
        daSQL.SelectCommand.Parameters.Add("@FLCODE", SqlDbType.VarChar, 8).Value = sLaw.LSID;
        daSQL.SelectCommand.Parameters.Add("@FLNO", SqlDbType.VarChar, 8).Value = flno;
        if (sdate.Length > 0) daSQL.SelectCommand.Parameters.Add("@SDate", SqlDbType.VarChar, 8).Value = sdate;
        if (edate.Length > 0) daSQL.SelectCommand.Parameters.Add("@EDate", SqlDbType.VarChar, 8).Value = edate;
        if (keyword.Length > 0) daSQL.SelectCommand.Parameters.Add("@Keyword", SqlDbType.VarChar).Value = keyword;
        daSQL.SelectCommand.Parameters.Add("@LawID", SqlDbType.VarChar, 8).Value = lsid;
        daSQL.SelectCommand.Parameters.Add("@No", SqlDbType.VarChar, 6).Value = flno;

        daSQL.SelectCommand.CommandText = sb.ToString();
        daSQL.Fill(dt);
        #region 歷史法條

        if (type == "H" && cnt != 1)
        {
            //加入制定訂日期
            DataColumn dcLaw = new DataColumn("PubDate", Type.GetType("System.String"));
            dcLaw.DefaultValue = sLaw.PubDate;
            dt.Columns.Add(dcLaw);
            //加入是否為行政規則的註記
            //dcLaw = new DataColumn("isCommand", Type.GetType("System.String"));
            //dcLaw.DefaultValue = (sLaw.isCommand) ? "1" : "0";
            //dt.Columns.Add(dcLaw);
            dt.AcceptChanges();

            //取得現行條文
            DataTable dtNoData = objLaw.GetLawNoData(lsid, flno, ref Conn);

            DataRow dr = dt.NewRow();
            dr["FLCODE"] = sLaw.LSID;
            //現行條文的異動日期不一定等於法規的最後異動日期，因為最後一次法規異動時，該法條可能沒異動
            dr["FLDATE"] = (strLTDate != sLaw.AnnDate) ? strLTDate : ((sLaw.AnnDate == null || sLaw.AnnDate.Trim().Length == 0) ? sLaw.PubDate : sLaw.AnnDate);
            dr["FLNO"] = dtNoData.Rows[0]["FLNO"];
            dr["FLNO1"] = dtNoData.Rows[0]["FLNO1"];
            dr["FLDATA"] = dtNoData.Rows[0]["FLDATA"];
            dr["LTYPE"] = (strLTDate == sLaw.AnnDate) ? "1" : "0";
            dr["LNDEFINE"] = (sLaw.isCommand) ? "*" : "0";
            dt.Rows.InsertAt(dr, 0);

        }
        #endregion
        #endregion
        Conn.Close();
        Conn.Dispose();
        return dt;
    }
    public string GetLawNoRelaSQL(string lsid, string flno, string DataType, string SDate, string EDate, string Keyword, int cnt, ref SqlConnection Conn, out string strTmpTB)
    {
        System.Text.StringBuilder sb = new System.Text.StringBuilder();
        SqlDataAdapter ada = new SqlDataAdapter("", Conn);
        string strWHERE = "";
        string[] av;

        strTmpTB = "";
        GetTypeValue(DataType, out av);

        if (cnt == 1) sb.Append(@"SELECT count(0) as CNT FROM ( ");

        switch (DataType.Trim().ToUpper())
        {
            case "L":
                #region 相關法條
                if (ada == null) ada = new SqlDataAdapter("", Conn);

                strWHERE = "";
                ada.SelectCommand.Parameters.Add("@LawID", SqlDbType.VarChar, 8).Value = lsid;
                ada.SelectCommand.Parameters.Add("@No", SqlDbType.VarChar, 6).Value = flno;
                if (Keyword.Trim().Length > 0)
                {
                    strWHERE += " AND CONTAINS(tx.FLDATA,@Keyword) ";
                    ada.SelectCommand.Parameters.Add("Keyword", SqlDbType.VarChar, 128).Value = Keyword;
                }
                if (SDate.Trim().Length > 0)
                {
                    strWHERE += " AND tr.RLDATE>=@SDate ";
                    ada.SelectCommand.Parameters.Add("SDate", SqlDbType.Char, 8).Value = SDate;
                }
                if (EDate.Trim().Length > 0)
                {
                    strWHERE += " AND tr.RLDATE<=@EDate ";
                    ada.SelectCommand.Parameters.Add("EDate", SqlDbType.Char, 8).Value = EDate;
                }

                if (cnt != 1) sb.Append(@"SELECT ROW_NUMBER() OVER (ORDER BY LSID, LDATE DESC, FLNO1) as RowNo, * FROM ( ");
                sb.Append("SELECT tn.LNNDATE as LDATE,LNNAME,tx.FLCODE as LSID,FLNO,FLNO1,tx.FLDATA as FLDATA, 'n' as nh, LNDEFINE ");
                sb.Append("FROM FLA tx, FLNAME tn, FLRELA tr ");
                sb.Append("WHERE tr.RLSID=tx.FLCODE AND tr.RLNO=tx.FLNO AND tr.RLDATE=tn.LNNDATE AND tx.FLCODE=tn.LSID ");
                sb.AppendFormat("AND tr.RLLSID=@LawID AND tr.RLLNO=@No {0}", strWHERE);
                sb.Append(" UNION ALL ");
                sb.Append("SELECT tn.LNNDATE as LDATE,LNNAME,tx.FLCODE as LSID,FLNO,FLNO1,tx.FLDATA as FLDATA, 'h' as nh, LNDEFINE ");
                sb.Append("FROM FHLA tx, FHLNAME tn, FLRELA tr ");
                sb.Append("WHERE tr.RLSID=tx.FLCODE AND tr.RLNO=tx.FLNO AND tr.RLDATE=tx.FLDATE AND tx.FLCODE=tn.LSID AND tx.FLDATE=tn.LNNDATE ");
                sb.AppendFormat("AND tr.RLLSID=@LawID AND tr.RLLNO=@No {0}", strWHERE);

                #endregion
                break;
            case "H":
                #region 歷史法條
                if (cnt != 1) sb.Append(@"SELECT ROW_NUMBER() OVER (ORDER BY FLDATE desc, FLNO1) as RowNo, * FROM ( ");
                sb.Append("SELECT a.FLCODE as FLCODE,FLDATE,a.FLNO as FLNO,FLNO1,OLDDATE,OLDNO,LTYPE,FLDATA,n.LNDEFINE ");
                sb.Append("FROM FHLA a,FLCUROLD h,FHLNAME n WHERE a.FLCODE = h.FLCODE and a.FLNO = h.OLDNO and a.FLDATE = h.OLDDATE and a.FLCODE=n.LSID and a.FLDATE=n.LNNDATE ");
                sb.Append("AND h.AMEND='Y' AND h.FLCODE=@FLCODE AND h.FLNO=@FLNO ");

                if (SDate.Trim().Length > 0) sb.Append(" AND a.FLDATE>= @SDate");
                if (EDate.Trim().Length > 0) sb.Append(" AND a.FLDATE<= @EDate ");
                if (Keyword.Trim().Length > 0) sb.Append(" AND CONTAINS(a.FLDATA,@Keyword) ");

                #endregion
                break;
            case "E":
                #region 行政函釋
                if (cnt != 1) sb.Append(@"SELECT ROW_NUMBER() OVER (ORDER BY EDATE DESC) as RowNo,ECODE,ECASE,ENO,EDATE,ECONTENT,ECATEGORY,EUNUSE FROM ( ");
                sb.Append("SELECT ECODE,ECASE,ENO,EDATE,ECONTENT,ECATEGORY,EUNUSE FROM FEXECUTE tx ");
                strTmpTB = GetTmpRela(lsid, flno, DataType.Trim().ToUpper(), ref Conn, ref ada);
                sb.Append("INNER JOIN (" + strTmpTB + ") tr ON tr.RECODE=tx.ECODE and tr.RECASE=tx.ECASE and tr.RENO=tx.ENO and tr.REDATE=tx.EDATE ");

                sb.Append("WHERE 1 = 1 ");

                if (SDate.Trim().Length > 0) sb.Append(" AND tx.EDATE>= @SDate ");
                if (EDate.Trim().Length > 0) sb.Append(" AND tx.EDATE<= @EDate ");
                if (Keyword.Trim().Length > 0) sb.Append(" AND CONTAINS(tx.ECONTENT,@Keyword) ");

                #endregion
                break;
            case "C":
                #region 司法解釋
                if (cnt != 1) sb.Append(@"SELECT ROW_NUMBER() OVER (ORDER BY CDATE DESC) as RowNo, * FROM ( ");
                //sb.Append("SELECT tx.CCODE,tx.CCASE,tx.CNO,tx.CDATE,tx.CISSUE,tx.CCONTENT FROM FCOURT tx ");
                sb.Append("SELECT tx.CCODE,tx.CCASE,tx.CNO,tx.CDATE,tx.CCONTENT FROM FCOURT tx ");
                strTmpTB = GetTmpRela(lsid, flno, DataType.Trim().ToUpper(), ref Conn, ref ada);
                sb.Append("INNER JOIN  (" + strTmpTB + ")  tr ON tx.CCODE = tr.RCCODE AND tx.CNO = tr.RCNO ");
                sb.Append("WHERE 1 = 1 ");

                if (SDate.Trim().Length > 0) sb.Append(" AND tx.CDATE>= @SDate ");
                if (EDate.Trim().Length > 0) sb.Append(" AND tx.CDATE<= @EDate ");
                if (Keyword.Trim().Length > 0) sb.Append(" AND CONTAINS(tx.CCONTENT,@Keyword) ");

                #endregion
                break;
            case "J1":
            case "J2":
                #region 判例裁判
                // typeid = A,B,E 為判例；其餘為裁判
                if (cnt != 1) sb.Append(@"SELECT ROW_NUMBER() OVER (ORDER BY JDATE DESC) as RowNo, * FROM ( ");
                sb.Append(@"SELECT JCODE,JYEAR,JCASE,JNO,JNUMBER,JDATE,JUNPUBLIC,JTITLE,JCONTENT,CRTNAME FROM FJUDGE tx INNER JOIN FCRT tc ON tx.JCRTID = tc.CRTID ");
                strTmpTB = GetTmpRela(lsid, flno, DataType.Trim().ToUpper(), ref Conn, ref ada);
                sb.Append("INNER JOIN  (" + strTmpTB + ")  tr ON tx.JCODE = tr.RJCODE AND tx.JYEAR = tr.RJYEAR AND tr.RJCASE = tx.JCASE AND tr.RJNO = tx.JNO AND tr.RJNUMBER = tx.JNUMBER ");
                if (DataType == "J1")
                    sb.Append("WHERE tx.JCODE in ('A','B','E') ");
                else
                    sb.Append("WHERE tx.JCODE in ('C','D','F','G','H','K','O','P','Q','I','J','R','L') ");

                if (SDate.Trim().Length > 0) sb.Append("AND tx.JDATE>= @SDate ");
                if (EDate.Trim().Length > 0) sb.Append("AND tx.JDATE<= @EDate ");
                if (Keyword.Trim().Length > 0) sb.Append(" AND (CONTAINS(tx.JTITLE,@Keyword) or CONTAINS(tx.JCONTENT,@Keyword)) ");

                #endregion
                break;
            case "D":
                #region 決議
                if (cnt != 1) sb.Append(@"SELECT ROW_NUMBER() OVER (ORDER BY DDATE DESC) as RowNo, * FROM ( ");
                sb.Append("SELECT DCODE,DDATE,DNO,DMEETING,DCONTENT FROM FDECISON tx ");
                strTmpTB = GetTmpRela(lsid, flno, DataType.Trim().ToUpper(), ref Conn, ref ada);
                sb.Append("INNER JOIN  (" + strTmpTB + ")  tr ON tr.RDCODE = tx.DCODE and tr.RDDATE = tx.DDATE and tr.RDNO = tx.DNO ");
                sb.Append("WHERE 1 = 1 ");

                if (SDate.Trim().Length > 0) sb.Append("AND tx.DDATE>= @SDate ");
                if (EDate.Trim().Length > 0) sb.Append("AND tx.DDATE<= @EDate");
                if (Keyword.Trim().Length > 0) sb.Append("AND CONTAINS(tx.DCONTENT,@Keyword) ");

                #endregion
                break;
            case "Q":
                #region 法律問題
                if (cnt != 1) sb.Append(@"SELECT ROW_NUMBER() OVER (ORDER BY QDATE DESC) as RowNo, * FROM ( ");
                sb.Append("SELECT QCODE,QDATE,QNO,QWORD,QUNIT,QCONTENT FROM FQUESTON tx ");
                strTmpTB = GetTmpRela(lsid, flno, DataType.Trim().ToUpper(), ref Conn, ref ada);
                sb.Append("INNER JOIN  (" + strTmpTB + ")  tr ON tr.RQCODE = tx.QCODE and tr.RQDATE = tx.QDATE and tr.RQNO = tx.QNO ");
                //sb.Append("WHERE (QUNPUBLIC <> '*'or (QUNPUBLIC='*' AND QCODE='E') or (QUNPUBLIC='*' AND QCODE='F')) AND tx.QCODE in ('A','B','C','E','F') ");

                if (SDate.Trim().Length > 0) sb.Append("AND tx.QDATE>= @SDate ");
                if (EDate.Trim().Length > 0) sb.Append("AND tx.QDATE<= @EDate ");
                if (Keyword.Trim().Length > 0) sb.Append("AND CONTAINS(tx.QCONTENT,@Keyword) ");

                #endregion
                break;
            case "S":
                #region 法學論著
                if (cnt != 1) sb.Append(@"SELECT ROW_NUMBER() OVER (ORDER BY SDATE DESC) as RowNo, * FROM ( ");
                sb.Append("SELECT SCODE,SNO,SNAME,SDATE,SCONTENT,SAUTHOR FROM FSSAY tx ");
                strTmpTB = GetTmpRela(lsid, flno, DataType.Trim().ToUpper(), ref Conn, ref ada);
                sb.Append("INNER JOIN  (" + strTmpTB + ")  tr ON tx.SCODE = tr.RSCODE  AND tr.RSNO = tx.SNO AND tr.RSDATE = tx.SDATE ");
                sb.Append("WHERE 1 = 1 ");

                if (SDate.Trim().Length > 0) sb.Append("AND tx.SDATE>= @SDate ");
                if (EDate.Trim().Length > 0) sb.Append("AND tx.SDATE<= @EDate ");
                if (Keyword.Trim().Length > 0)
                {
                    sb.Append("AND (CONTAINS(tx.SNAME,@Keyword) ");
                    sb.Append("OR CONTAINS(tx.SAUTHOR,@Keyword) ");
                    sb.Append("OR CONTAINS(tx.SSOURCE,@Keyword)) ");
                }

                #endregion
                break;
        }

        sb.Append(") as ResultList ");
        return sb.ToString();
    }
    protected string GetTmpRela(string lsid, string flno, string datatype, ref SqlConnection Conn, ref SqlDataAdapter ada)
    {
        System.Text.StringBuilder sb = new System.Text.StringBuilder();
        switch (datatype)
        {
            case "E":
                #region 行政函釋
                sb.Append("SELECT DISTINCT RECODE,RECASE,RENO,REDATE FROM Ferela tr ");
                #endregion
                break;
            case "C":
                #region 司法解釋
                sb.Append("SELECT DISTINCT RCCODE,RCNO FROM FCRELA tr ");
                #endregion
                break;
            case "T":
                #region 大法官不受理案件
                sb.Append("SELECT DISTINCT RTCASEID FROM Ftrela tr ");
                #endregion
                break;
            case "J1":
                #region 判例裁判
                // typeid = A,B,E j為判例；其餘為裁判
                sb.Append("SELECT DISTINCT RJCODE,RJYEAR,RJCASE,RJNO,RJNUMBER FROM Fjrela1 tr ");
                #endregion
                break;
            case "J2":
                #region 判例裁判
                // typeid = A,B,E j為判例；其餘為裁判
                sb.Append("SELECT DISTINCT RJCODE,RJYEAR,RJCASE,RJNO,RJNUMBER FROM Fjrela2 tr ");
                #endregion
                break;
            case "D":
                #region 決議
                sb.Append("SELECT DISTINCT RDCODE,RDDATE,RDNO FROM Fdrela tr ");
                #endregion
                break;
            case "Q":
                #region 法律問題
                sb.Append("SELECT DISTINCT RQCODE,RQDATE,RQNO FROM Fqrela tr ");
                #endregion
                break;
            case "S":
                #region 法學論著
                sb.Append("SELECT DISTINCT RSCODE,RSNO,RSDATE FROM FSRELA tr ");
                #endregion
                break;
        }
        sb.Append("INNER JOIN FLCUROLD tm On tr.RLDATE = tm.OLDDATE And tr.RLNO = tm.OLDNO ");
        sb.Append("WHERE tr.RLSID = @RLSID AND tm.FLCODE = @FLCODE AND tm.FLNO = @FLNO ");

        ada.SelectCommand.Parameters.Add("RLSID", SqlDbType.VarChar, 8).Value = lsid;
        ada.SelectCommand.Parameters.Add("FLCODE", SqlDbType.VarChar, 8).Value = lsid;
        ada.SelectCommand.Parameters.Add("FLNO", SqlDbType.VarChar, 7).Value = flno;

        return sb.ToString();
    }
    #endregion

    #region FLAWDOC02 是否有檔案
    //司法解釋
    public bool HasCFile(string ccode, string cno)
    {
        string strSQL = "SELECT COUNT(0) FROM FPFILE AS F, FPC AS P WHERE CCODE=@CCODE AND CNO =@CNO AND F.PFID=P.PFID";
        bool result = false;
        SqlConnection conn = new SqlConnection(DMGTPCvSQLConnectionString);
        SqlCommand cmd = new SqlCommand(strSQL, conn);
        cmd.Parameters.Add("@CCODE", SqlDbType.VarChar, 1).Value = ccode;
        cmd.Parameters.Add("@CNO", SqlDbType.VarChar, 4).Value = cno;
        conn.Open();
        result = (cmd.ExecuteScalar().ToString().Trim() != "0");
        conn.Close();
        return result;
    }
    //判例裁判
    public bool HasJFile(string jcode, string jyear, string jcase, string jno, string jnumber)
    {
        string strSQL = "SELECT COUNT(0) FROM FPFILE AS F, FPJ AS P WHERE JCODE=@JCODE AND JYEAR=@JYEAR AND JCASE=@JCASE AND JNO=@JNO AND JNUMBER=@JNUMBER AND F.PFID=P.PFID";
        bool result = false;
        SqlConnection conn = new SqlConnection(DMGTPCvSQLConnectionString);
        SqlCommand cmd = new SqlCommand(strSQL, conn);
        cmd.Parameters.Add("@JCODE", SqlDbType.VarChar, 1).Value = jcode;
        cmd.Parameters.Add("@JYEAR", SqlDbType.VarChar, 3).Value = jyear;
        cmd.Parameters.Add("@JCASE", SqlDbType.VarChar, 16).Value = jcase;
        cmd.Parameters.Add("@JNO", SqlDbType.VarChar, 4).Value = jno;
        cmd.Parameters.Add("@JNUMBER", SqlDbType.VarChar, 3).Value = jnumber;
        conn.Open();
        result = (cmd.ExecuteScalar().ToString().Trim() != "0");
        conn.Close();
        return result;
    }
    //決議
    public bool HasDFile(string dcode, string ddate, string dno)
    {
        string strSQL = "SELECT COUNT(0) FROM FPFILE AS F, FPD AS P WHERE DCODE=@DCODE AND DDATE=@DDATE AND DNO=@DNO AND F.PFID=P.PFID";
        bool result = false;
        SqlConnection conn = new SqlConnection(DMGTPCvSQLConnectionString);
        SqlCommand cmd = new SqlCommand(strSQL, conn);
        cmd.Parameters.Add("@DCODE", SqlDbType.VarChar, 1).Value = dcode;
        cmd.Parameters.Add("@DDATE", SqlDbType.VarChar, 8).Value = ddate;
        cmd.Parameters.Add("@DNO", SqlDbType.VarChar, 4).Value = dno;
        conn.Open();
        result = (cmd.ExecuteScalar().ToString().Trim() != "0");
        conn.Close();
        return result;
    }
    //法律問題
    public bool HasQFile(string qcode, string qdate, string qno)
    {
        string strSQL = "SELECT COUNT(0) FROM FPFILE AS F, FPQ AS P WHERE QCODE=@QCODE AND QDATE=@QDATE AND QNO=@QNO AND F.PFID=P.PFID";
        bool result = false;
        SqlConnection conn = new SqlConnection(DMGTPCvSQLConnectionString);
        SqlCommand cmd = new SqlCommand(strSQL, conn);
        cmd.Parameters.Add("@QCODE", SqlDbType.VarChar, 1).Value = qcode;
        cmd.Parameters.Add("@QDATE", SqlDbType.VarChar, 8).Value = qdate;
        cmd.Parameters.Add("@QNO", SqlDbType.VarChar, 4).Value = qno;
        conn.Open();
        result = (cmd.ExecuteScalar().ToString().Trim() != "0");
        conn.Close();
        return result;
    }
    //行政函釋
    public bool HasEFile(string ecode, string ecase, string eno, string edate)
    {
        string strSQL = "SELECT COUNT(0) FROM FPFILE AS F, FPE AS P WHERE ECODE=@ECODE AND ECASE=@ECASE AND ENO=@ENO AND EDATE=@EDATE AND F.PFID=P.PFID";
        bool result = false;
        SqlConnection conn = new SqlConnection(DMGTPCvSQLConnectionString);
        SqlCommand cmd = new SqlCommand(strSQL, conn);
        cmd.Parameters.Add("@ECODE", SqlDbType.VarChar, 6).Value = ecode;
        cmd.Parameters.Add("@ECASE", SqlDbType.VarChar, 30).Value = ecase;
        cmd.Parameters.Add("@ENO", SqlDbType.VarChar, 20).Value = eno;
        cmd.Parameters.Add("@EDATE", SqlDbType.VarChar, 8).Value = edate;
        conn.Open();
        result = (cmd.ExecuteScalar().ToString().Trim() != "0");
        conn.Close();
        return result;
    }
    //法學論著
    public bool HasSFile(string scode, string sdate, string sno)
    {
        string strSQL = "SELECT COUNT(0) FROM FPFILE AS F, FPD AS P WHERE SCODE=@SCODE AND SDATE=@SDATE AND SNO=@SNO AND F.PFID=P.PFID";
        bool result = false;
        SqlConnection conn = new SqlConnection(DMGTPCvSQLConnectionString);
        SqlCommand cmd = new SqlCommand(strSQL, conn);
        cmd.Parameters.Add("@SCODE", SqlDbType.VarChar, 1).Value = scode;
        cmd.Parameters.Add("@SDATE", SqlDbType.VarChar, 8).Value = sdate;
        cmd.Parameters.Add("@SNO", SqlDbType.VarChar, 4).Value = sno;
        conn.Open();
        result = (cmd.ExecuteScalar().ToString().Trim() != "0");
        conn.Close();
        return result;
    }
    #endregion

    #region FLAWDOC01 是否有按鈕
    public DataTable GetLawRelaSQLCount(string DataType, string lsid, string flno)
    {
        StringBuilder sb = new StringBuilder();
        SqlDataAdapter ada = new SqlDataAdapter("", DMGTPCvSQLConnectionString);
        switch (DataType.Trim().ToUpper())
        {
            case "L":
                #region 相關法條
                sb.Append("SELECT COUNT(0) AS COUNT FROM FLRELA WHERE RCODE1=@RCODE1");
                #endregion
                break;
            case "H":
                #region 歷史法條
                sb.Append("SELECT COUNT(0) AS COUNT FROM FLOIDX WHERE LOCODE=@RCODE2 AND LONO=@RNO");
                #endregion
                break;
            case "E":
                #region 行政函釋
                sb.Append("SELECT COUNT(0) AS COUNT FROM FERELA WHERE RCODE2=@RCODE2 AND RCODE1 NOT LIKE 'Z%' AND RNO=@RNO");
                #endregion
                break;
            case "C":
                #region 司法解釋
                sb.Append("SELECT COUNT(0) AS COUNT FROM FCRELA WHERE RCODE2=@RCODE2 AND RNO=@RNO");
                #endregion
                break;
            case "J1":
                #region 判例
                sb.Append("SELECT COUNT(0) AS COUNT FROM FJRELA1 WHERE RCODE2=@RCODE2 AND RNO=@RNO");
                #endregion
                break;
            case "J2":
                #region 裁判
                sb.Append("SELECT COUNT(0) AS COUNT FROM FJRELA2 WHERE RCODE2=@RCODE2 AND RNO=@RNO");
                #endregion
                break;
            case "D":
                #region 決議
                sb.Append("SELECT COUNT(0) AS COUNT FROM FDRELA WHERE RCODE2=@RCODE2 AND RNO=@RNO");
                #endregion
                break;
            case "Q":
                #region 法律問題
                sb.Append("SELECT COUNT(0) AS COUNT FROM FQRELA WHERE RCODE2=@RCODE2 AND RNO=@RNO");
                #endregion
                break;
            case "S":
                #region 訴願決定書
                sb.Append("SELECT COUNT(0) AS COUNT FROM FERELA WHERE RCODE2=@RCODE2 AND RCODE1 LIKE 'Z%' AND RNO=@RNO");
                #endregion
                break;
        }
        ada.SelectCommand.CommandText = sb.ToString();
        ada.SelectCommand.Parameters.Add("@RCODE1", SqlDbType.VarChar).Value = lsid + flno;
        ada.SelectCommand.Parameters.Add("@RCODE2", SqlDbType.VarChar).Value = lsid;
        ada.SelectCommand.Parameters.Add("@RNO", SqlDbType.VarChar).Value = flno;
        DataTable dt = new DataTable();
        ada.Fill(dt);

        return dt;
    }
    #endregion

    #region FLAWDOC02 各個清單(適用舊版ASP語法)
    public DataTable GetLawRelaSQLList(string DataType, string lsid, string flno)
    {
        StringBuilder sb = new StringBuilder();
        SqlDataAdapter ada = new SqlDataAdapter("", DMGTPCvSQLConnectionString);
        switch (DataType.Trim().ToUpper())
        {
            case "L":
                #region 相關法條
                sb.Append("SELECT * FROM FLA AS A ");
                sb.Append("INNER JOIN FLRELA AS L ON A.FLCODE = L.RCODE2 AND A.FLNO = L.RNO ");
                sb.Append("WHERE RCODE1 = @RCODE1 ");
                sb.Append("ORDER BY RCODE1,L.RNO ");
                #endregion
                break;
            case "H":
                #region 歷史法條
                sb.Append("SELECT R.LOTIME, LODATA FROM FLORIG AS R  ");
                sb.Append("INNER JOIN FLOIDX AS I ON R.LOCODE = I.LOCODE AND R.LOTIME = I.LOTIME ");
                sb.Append("WHERE I.LOCODE = @RCODE2 ");
                sb.Append("AND I.LONO = @RNO ");
                sb.Append("ORDER BY R.LOTIME DESC ");
                #endregion
                break;
            case "E":
                #region 行政函釋
                /*
                sb.Append("SELECT ECODE,ECASE,ENO,EDATA ");
                sb.Append("FROM FEXECUTE, (SELECT RCODE1 FROM FERELA WHERE RCODE2=@RCODE2 AND RNO=@RNO AND RCODE1 NOT LIKE 'Z%') AS FERELA ");
                sb.Append("WHERE ECODE=SUBSTRING(RCODE1,1,6) ");
                sb.Append("AND ECASE=SUBSTRING(RCODE1,7,20-(DATALENGTH(RCODE1)-LEN(RCODE1))) ");
                sb.Append("AND ENO=SUBSTRING(RCODE1,27-(DATALENGTH(RCODE1)-LEN(RCODE1)),DATALENGTH(RCODE1)-26) ");
                sb.Append("ORDER BY RCODE1 ");
                 */
                
                sb.Append("SELECT ECODE,ECASE,ENO,EDATA FROM FEXECUTE, ");
                sb.Append("(SELECT RCODE1 FROM FERELA WHERE RCODE2=@RCODE2 AND RNO=@RNO AND SUBSTRING(RCODE1,1,1) <> 'Z') AS FERELA ");
                sb.Append("WHERE ECODE=SUBSTRING(RCODE1,1,6) ");
                sb.Append("AND ECASE=LTRIM(RTRIM(SUBSTRING(RCODE1,7,14))) ");
                sb.Append("AND ENO=LTRIM(RTRIM(SUBSTRING(RCODE1,22,20))) ORDER BY RCODE1 ");
                
                #endregion
                break;
            case "C":
                #region 司法解釋
                sb.Append("SELECT CCODE,CCASE,CNO,CDATA ");
                sb.Append("FROM FCOURT, (SELECT RCODE1 FROM FCRELA WHERE RCODE2=@RCODE2 AND RNO=@RNO) AS FCRELA ");
                sb.Append("WHERE CCODE=SUBSTRING(RCODE1,1,1) ");
                sb.Append("AND CNO=RTRIM(LTRIM(SUBSTRING(RCODE1,2,4))) ");
                sb.Append("ORDER BY RCODE1 ");
                #endregion
                break;
            case "J1":
                #region 判例
                sb.Append("SELECT JCODE,JYEAR,JCASE,JNO,JNUMBER,JDATA ");
                sb.Append("FROM FJUDGE, (SELECT RCODE1 FROM FJRELA1 WHERE RCODE2=@RCODE2 AND RNO=@RNO) AS FJRELA2 ");
                sb.Append("WHERE JCODE=SUBSTRING(RCODE1,1,1) ");
                sb.Append("AND JYEAR=RTRIM(LTRIM(SUBSTRING(RCODE1,2,3))) ");
                sb.Append("AND JCASE=RTRIM(LTRIM(SUBSTRING(RCODE1,5,16-(DATALENGTH(SUBSTRING(RCODE1,5,CHARINDEX(' ',SUBSTRING(RCODE1,5,LEN(RCODE1)-4))-1))-LEN(SUBSTRING(RCODE1,5,CHARINDEX(' ',SUBSTRING(RCODE1,5,LEN(RCODE1)-4))-1)))))) ");
                sb.Append("AND JNO=RTRIM(LTRIM(SUBSTRING(RCODE1,21-(DATALENGTH(SUBSTRING(RCODE1,5,CHARINDEX(' ',SUBSTRING(RCODE1,5,LEN(RCODE1)-4))-1))-LEN(SUBSTRING(RCODE1,5,CHARINDEX(' ',SUBSTRING(RCODE1,5,LEN(RCODE1)-4))-1))),5))) ");
                sb.Append("AND JNUMBER=RTRIM(LTRIM(SUBSTRING(RCODE1,26-(DATALENGTH(SUBSTRING(RCODE1,5,CHARINDEX(' ',SUBSTRING(RCODE1,5,LEN(RCODE1)-4))-1))-LEN(SUBSTRING(RCODE1,5,CHARINDEX(' ',SUBSTRING(RCODE1,5,LEN(RCODE1)-4))-1))),3))) ");
                sb.Append("ORDER BY RCODE1");
                #endregion
                break;
            case "J2":
                #region 裁判
                
                sb.Append("SELECT JCODE,JYEAR,JCASE,JNO,JNUMBER,JDATA ");
                sb.Append("FROM FJUDGE, (SELECT RCODE1 FROM FJRELA2 WHERE RCODE2=@RCODE2 AND RNO=@RNO) AS FJRELA2 ");
                sb.Append("WHERE JCODE=SUBSTRING(RCODE1,1,1) ");
                sb.Append("AND JYEAR=RTRIM(LTRIM(SUBSTRING(RCODE1,2,3))) ");
                sb.Append("AND JCASE=RTRIM(LTRIM(SUBSTRING(RCODE1,5,16-(DATALENGTH(SUBSTRING(RCODE1,5,CHARINDEX(' ',SUBSTRING(RCODE1,5,LEN(RCODE1)-4))-1))-LEN(SUBSTRING(RCODE1,5,CHARINDEX(' ',SUBSTRING(RCODE1,5,LEN(RCODE1)-4))-1)))))) ");
                sb.Append("AND JNO=RTRIM(LTRIM(SUBSTRING(RCODE1,21-(DATALENGTH(SUBSTRING(RCODE1,5,CHARINDEX(' ',SUBSTRING(RCODE1,5,LEN(RCODE1)-4))-1))-LEN(SUBSTRING(RCODE1,5,CHARINDEX(' ',SUBSTRING(RCODE1,5,LEN(RCODE1)-4))-1))),5))) ");
                sb.Append("AND JNUMBER=RTRIM(LTRIM(SUBSTRING(RCODE1,26-(DATALENGTH(SUBSTRING(RCODE1,5,CHARINDEX(' ',SUBSTRING(RCODE1,5,LEN(RCODE1)-4))-1))-LEN(SUBSTRING(RCODE1,5,CHARINDEX(' ',SUBSTRING(RCODE1,5,LEN(RCODE1)-4))-1))),3))) ");
                sb.Append("ORDER BY RCODE1");
                
                /*
                sb.Append("SELECT JCODE,JYEAR,JCASE,JNO,JNUMBER,JDATA FROM FJUDGE, ");
                sb.Append("(SELECT RCODE1 FROM FJRELA2 WHERE RCODE2=@RCODE2 AND RNO=@RNO) AS FJRELA2 ");
                sb.Append("WHERE RTRIM(JCODE)=SUBSTRING(RCODE1,1,1) ");
                sb.Append("AND RTRIM(JYEAR)=RTRIM(SUBSTRING(RCODE1,2,3)) ");
                sb.Append("AND RTRIM(JCASE)=RTRIM(SUBSTRING(RCODE1,5,14)) ");
                sb.Append("AND RTRIM(JNO)=RTRIM(SUBSTRING(RCODE1,20,4)) ");
                sb.Append("AND RTRIM(JNUMBER)=RTRIM(SUBSTRING(RCODE1,24,3)) "); 
                sb.Append("ORDER BY RCODE1");
                */
                #endregion
                break;
            case "D":
                #region 決議
                sb.Append("SELECT DCODE,DDATE,DNO,DMEETING,DDATA ");
                sb.Append("FROM FDECISON, (SELECT RCODE1 FROM FDRELA WHERE RCODE2=@RCODE2 AND RNO=@RNO) AS FDRELA ");
                sb.Append("WHERE DCODE=SUBSTRING(RCODE1,1,1) ");
                sb.Append("AND DDATE=RTRIM(LTRIM(SUBSTRING(RCODE1,2,8))) ");
                sb.Append("AND DNO=RTRIM(LTRIM(SUBSTRING(RCODE1,10,3))) ");
                sb.Append("ORDER BY RCODE1 ");
                #endregion
                break;
            case "Q":
                #region 法律問題
                sb.Append("SELECT QCODE,QDATE,QNO,QWORD,QUNIT,QDATA ");
                sb.Append("FROM FQUESTON, (SELECT RCODE1 FROM FQRELA WHERE RCODE2=@RCODE2 AND RNO=@RNO) AS FQRELA ");
                sb.Append("WHERE QCODE=SUBSTRING(RCODE1,1,1) ");
                sb.Append("AND QDATE=RTRIM(LTRIM(SUBSTRING(RCODE1,2,8))) ");
                sb.Append("AND QNO=RTRIM(LTRIM(SUBSTRING(RCODE1,10,3))) ");
                sb.Append("ORDER BY RCODE1 ");
                #endregion
                break;
            case "S":
                #region 訴願決定書
                sb.Append("SELECT ECODE,ECASE,ENO,EDATE,EANO,EDATA ");
                sb.Append("FROM FEXECUTE, (SELECT RCODE1,RDATE FROM FERELA WHERE RCODE2=@RCODE2 AND RNO=@RNO AND RCODE1 LIKE 'Z%') AS FERELA ");
                sb.Append("WHERE ECODE=SUBSTRING(RCODE1,1,6) ");
                sb.Append("AND ECASE=RTRIM(LTRIM(SUBSTRING(RCODE1,7,20-(DATALENGTH(SUBSTRING(RCODE1,7,CHARINDEX(' ',SUBSTRING(RCODE1,7,LEN(RCODE1)-6))-1))-LEN(SUBSTRING(RCODE1,7,CHARINDEX(' ',SUBSTRING(RCODE1,7,LEN(RCODE1)-6))-1)))))) ");
                sb.Append("AND ENO=RTRIM(LTRIM(SUBSTRING(RCODE1,27-(DATALENGTH(SUBSTRING(RCODE1,7,CHARINDEX(' ',SUBSTRING(RCODE1,7,LEN(RCODE1)-6))-1))-LEN(SUBSTRING(RCODE1,7,CHARINDEX(' ',SUBSTRING(RCODE1,7,LEN(RCODE1)-6))-1))),20))) ");
                sb.Append("AND EDATE=RDATE ");
                sb.Append("ORDER BY RDATE DESC ");
                #endregion
                break;
        }
        ada.SelectCommand.CommandText = sb.ToString();
        ada.SelectCommand.Parameters.Add("@RCODE1", SqlDbType.VarChar).Value = lsid + flno;
        ada.SelectCommand.Parameters.Add("@RCODE2", SqlDbType.VarChar).Value = lsid;
        ada.SelectCommand.Parameters.Add("@RNO", SqlDbType.VarChar).Value = flno;
        DataTable dt = new DataTable();
        ada.Fill(dt);

        return dt;
    }
    public bool HasFPEFile(string ecode, string eno)
    {
        string strSQL = @"SELECT COUNT(0) FROM FPE WHERE ECODE=@ECODE and ENO=@ENO";

        bool result = false;
        SqlConnection conn = new SqlConnection(DMGTPCvSQLConnectionString);
        SqlCommand cmd = new SqlCommand(strSQL, conn);
        cmd.Parameters.Add("@ECODE", SqlDbType.VarChar, 6).Value = ecode;
        cmd.Parameters.Add("@ENO", SqlDbType.Char, 20).Value = eno;
        conn.Open();
        result = (cmd.ExecuteScalar().ToString().Trim() != "0");
        conn.Close();
        return result;
    }
    #endregion

    #region FLAWDOC02_Search 各個清單(適用舊版ASP語法)
    //司法判解-筆數
    public int GetCLawRelaDataCount(string ccode, string K1, string K2, string K3, string K4, string N1, string N2, string StartDate, string EndDate)
    {
        string strSQL = @"SELECT COUNT(0) FROM FCOURT WHERE CCODE=@CCODE";
        #region 司法判解
        if (N1 != "") strSQL += " AND (CCASE LIKE @N1)";
        if (N2 != "") strSQL += " AND (CNO = @N2)";
        if (StartDate != "" && EndDate != "")
        {
            strSQL += " AND (CDATE BETWEEN @SDATE AND @EDATE)";
        }
        else
        {
            if (StartDate != "")
            {
                strSQL += " AND (CDATE BETWEEN @SDATE AND '99991231')";
            }
            if (EndDate != "")
            {
                strSQL += " AND (CDATE < @EDATE)";
            }
        }
        strSQL += " AND (1 = 1";
        if (K1 != "") strSQL += " AND ((CONTAINS(CDATA, @K1)) OR (CONTAINS(CFULL, @K1)))";
        if (K2 != "") strSQL += " AND ((CONTAINS(CDATA, @K2)) OR (CONTAINS(CFULL, @K2)))";
        if (K3 != "") strSQL += " OR ((CONTAINS(CDATA, @K3)) OR (CONTAINS(CFULL, @K3)))";
        if (K4 != "") strSQL += " AND NOT ((CONTAINS(CDATA, @K4)) OR (CONTAINS(CFULL, @K4)))";
        strSQL += " )";
        #endregion

        SqlConnection Conn = new SqlConnection(DMGTPCvSQLConnectionString);
        SqlCommand Comm = new SqlCommand(strSQL, Conn);
        Comm.Parameters.Add("@CCODE", SqlDbType.VarChar, 1).Value = ccode;
        Comm.Parameters.Add("@N1", SqlDbType.NVarChar).Value = "%" + N1 + "%";
        Comm.Parameters.Add("@N2", SqlDbType.NVarChar).Value = N2;
        Comm.Parameters.Add("@K1", SqlDbType.NVarChar).Value = K1;
        Comm.Parameters.Add("@K2", SqlDbType.NVarChar).Value = K2;
        Comm.Parameters.Add("@K3", SqlDbType.NVarChar).Value = K3;
        Comm.Parameters.Add("@K4", SqlDbType.NVarChar).Value = K4;
        Comm.Parameters.Add("@SDATE", SqlDbType.VarChar, 8).Value = StartDate;
        Comm.Parameters.Add("@EDATE", SqlDbType.VarChar, 8).Value = EndDate;
        Conn.Open();
        int iCount = Convert.ToInt32(Comm.ExecuteScalar());
        Conn.Close();
        return iCount;
    }
    //司法判解
    public DataTable GetCLawRelaData(string ccode, string K1, string K2, string K3, string K4, string N1, string N2, string StartDate, string EndDate, int CurrentPage, int PageSize)
    {
        string strSQL = @"WITH NEWS AS (SELECT ROW_NUMBER() OVER (ORDER BY CDATE DESC) AS RowNo,* FROM FCOURT WHERE CCODE=@CCODE";
        SqlDataAdapter ada = new SqlDataAdapter("", DMGTPCvSQLConnectionString);

        #region 司法判解
        if (N1 != "") strSQL += " AND (CCASE LIKE @N1)";
        if (N2 != "") strSQL += " AND (CNO = @N2)";
        if (StartDate != "" && EndDate != "")
        {
            strSQL += " AND (CDATE BETWEEN @SDATE AND @EDATE)";
        }
        else
        {
            if (StartDate != "")
            {
                strSQL += " AND (CDATE BETWEEN @SDATE AND '99991231')";
            }
            if (EndDate != "")
            {
                strSQL += " AND (CDATE < @EDATE)";
            }
        }
        strSQL += " AND (1 = 1";
        if (K1 != "") strSQL += " AND ((CONTAINS(CDATA, @K1)) OR (CONTAINS(CFULL, @K1)))";
        if (K2 != "") strSQL += " AND ((CONTAINS(CDATA, @K2)) OR (CONTAINS(CFULL, @K2)))";
        if (K3 != "") strSQL += " OR ((CONTAINS(CDATA, @K3)) OR (CONTAINS(CFULL, @K3)))";
        if (K4 != "") strSQL += " AND NOT ((CONTAINS(CDATA, @K4)) OR (CONTAINS(CFULL, @K4)))";
        strSQL += " )";
        strSQL += @" )SELECT * FROM NEWS WHERE RowNo BETWEEN @STARTROW and @ENDROW;";
        #endregion

        ada.SelectCommand.CommandText = strSQL;
        ada.SelectCommand.Parameters.Add("@CCODE", SqlDbType.VarChar, 1).Value = ccode;
        ada.SelectCommand.Parameters.Add("@N1", SqlDbType.NVarChar).Value = "%" + N1 + "%";
        ada.SelectCommand.Parameters.Add("@N2", SqlDbType.NVarChar).Value = N2;
        ada.SelectCommand.Parameters.Add("@K1", SqlDbType.NVarChar).Value = K1;
        ada.SelectCommand.Parameters.Add("@K2", SqlDbType.NVarChar).Value = K2;
        ada.SelectCommand.Parameters.Add("@K3", SqlDbType.NVarChar).Value = K3;
        ada.SelectCommand.Parameters.Add("@K4", SqlDbType.NVarChar).Value = K4;
        ada.SelectCommand.Parameters.Add("@SDATE", SqlDbType.VarChar, 8).Value = StartDate;
        ada.SelectCommand.Parameters.Add("@EDATE", SqlDbType.VarChar, 8).Value = EndDate;
        ada.SelectCommand.Parameters.Add("@STARTROW", SqlDbType.Int).Value = (CurrentPage - 1) * PageSize + 1;
        ada.SelectCommand.Parameters.Add("@ENDROW", SqlDbType.Int).Value = CurrentPage * PageSize;
        DataTable dt = new DataTable();
        ada.Fill(dt);

        return dt;
    }
    //判例裁判-筆數
    public int GetJLawRelaDataCount(string jcode, string K1, string K2, string K3, string K4, string N1, string N2, string StartDate, string EndDate)
    {
        string strSQL = @"SELECT COUNT(0) FROM FJUDGE WHERE JCODE=@JCODE";
        #region 判例裁判
        if (N1 != "") strSQL += " AND (JCASE LIKE @N1)";
        if (N2 != "") strSQL += " AND (JNO = @N2)";
        if (StartDate != "" && EndDate != "")
        {
            strSQL += " AND (JDATE BETWEEN @SDATE AND @EDATE)";
        }
        else
        {
            if (StartDate != "")
            {
                strSQL += " AND (JDATE BETWEEN @SDATE AND '99991231')";
            }
            if (EndDate != "")
            {
                strSQL += " AND (JDATE < @EDATE)";
            }
        }
        strSQL += " AND (1 = 1";
        if (K1 != "") strSQL += " AND ((CONTAINS(JDATA, @K1)) OR (CONTAINS(JFULL, @K1)))";
        if (K2 != "") strSQL += " AND ((CONTAINS(JDATA, @K2)) OR (CONTAINS(JFULL, @K2)))";
        if (K3 != "") strSQL += " OR ((CONTAINS(JDATA, @K3)) OR (CONTAINS(JFULL, @K3)))";
        if (K4 != "") strSQL += " AND NOT ((CONTAINS(JDATA, @K4)) OR (CONTAINS(JFULL, @K4)))";
        strSQL += " )";
        #endregion

        SqlConnection Conn = new SqlConnection(DMGTPCvSQLConnectionString);
        SqlCommand Comm = new SqlCommand(strSQL, Conn);
        Comm.Parameters.Add("@JCODE", SqlDbType.VarChar, 1).Value = jcode;
        Comm.Parameters.Add("@N1", SqlDbType.NVarChar).Value = "%" + N1 + "%";
        Comm.Parameters.Add("@N2", SqlDbType.NVarChar).Value = N2;
        Comm.Parameters.Add("@K1", SqlDbType.NVarChar).Value = K1;
        Comm.Parameters.Add("@K2", SqlDbType.NVarChar).Value = K2;
        Comm.Parameters.Add("@K3", SqlDbType.NVarChar).Value = K3;
        Comm.Parameters.Add("@K4", SqlDbType.NVarChar).Value = K4;
        Comm.Parameters.Add("@SDATE", SqlDbType.VarChar, 8).Value = StartDate;
        Comm.Parameters.Add("@EDATE", SqlDbType.VarChar, 8).Value = EndDate;
        Conn.Open();
        int iCount = Convert.ToInt32(Comm.ExecuteScalar());
        Conn.Close();
        return iCount;
    }
    //判例裁判
    public DataTable GetJLawRelaData(string jcode, string K1, string K2, string K3, string K4, string N1, string N2, string StartDate, string EndDate, int CurrentPage, int PageSize)
    {
        string strSQL = @"WITH NEWS AS (SELECT ROW_NUMBER() OVER (ORDER BY JDATE DESC) AS RowNo,* FROM FJUDGE WHERE JCODE=@JCODE";
        SqlDataAdapter ada = new SqlDataAdapter("", DMGTPCvSQLConnectionString);

        #region 判例裁判
        if (N1 != "") strSQL += " AND (JCASE LIKE @N1)";
        if (N2 != "") strSQL += " AND (JNO = @N2)";
        if (StartDate != "" && EndDate != "")
        {
            strSQL += " AND (JDATE BETWEEN @SDATE AND @EDATE)";
        }
        else
        {
            if (StartDate != "")
            {
                strSQL += " AND (JDATE BETWEEN @SDATE AND '99991231')";
            }
            if (EndDate != "")
            {
                strSQL += " AND (JDATE < @EDATE)";
            }
        }
        strSQL += " AND (1 = 1";
        if (K1 != "") strSQL += " AND ((CONTAINS(JDATA, @K1)) OR (CONTAINS(JFULL, @K1)))";
        if (K2 != "") strSQL += " AND ((CONTAINS(JDATA, @K2)) OR (CONTAINS(JFULL, @K2)))";
        if (K3 != "") strSQL += " OR ((CONTAINS(JDATA, @K3)) OR (CONTAINS(JFULL, @K3)))";
        if (K4 != "") strSQL += " AND NOT ((CONTAINS(JDATA, @K4)) OR (CONTAINS(JFULL, @K4)))";
        strSQL += " )";
        strSQL += @" )SELECT * FROM NEWS WHERE RowNo BETWEEN @STARTROW and @ENDROW;";
        #endregion

        ada.SelectCommand.CommandText = strSQL;
        ada.SelectCommand.Parameters.Add("@JCODE", SqlDbType.VarChar, 1).Value = jcode;
        ada.SelectCommand.Parameters.Add("@N1", SqlDbType.NVarChar).Value = "%" + N1 + "%";
        ada.SelectCommand.Parameters.Add("@N2", SqlDbType.NVarChar).Value = N2;
        ada.SelectCommand.Parameters.Add("@K1", SqlDbType.NVarChar).Value = K1;
        ada.SelectCommand.Parameters.Add("@K2", SqlDbType.NVarChar).Value = K2;
        ada.SelectCommand.Parameters.Add("@K3", SqlDbType.NVarChar).Value = K3;
        ada.SelectCommand.Parameters.Add("@K4", SqlDbType.NVarChar).Value = K4;
        ada.SelectCommand.Parameters.Add("@SDATE", SqlDbType.VarChar, 8).Value = StartDate;
        ada.SelectCommand.Parameters.Add("@EDATE", SqlDbType.VarChar, 8).Value = EndDate;
        ada.SelectCommand.Parameters.Add("@STARTROW", SqlDbType.Int).Value = (CurrentPage - 1) * PageSize + 1;
        ada.SelectCommand.Parameters.Add("@ENDROW", SqlDbType.Int).Value = CurrentPage * PageSize;
        DataTable dt = new DataTable();
        ada.Fill(dt);

        return dt;
    }
    //決議-筆數
    public int GetDLawRelaDataCount(string dcode, string K1, string K2, string K3, string K4, string N1, string N2, string StartDate, string EndDate)
    {
        string strSQL = @"SELECT COUNT(0) FROM FDECISON WHERE DCODE=@DCODE";
        #region 決議
        if (N2 != "") strSQL += " AND (DNO = @N2)";
        if (StartDate != "" && EndDate != "")
        {
            strSQL += " AND (DDATE BETWEEN @SDATE AND @EDATE)";
        }
        else
        {
            if (StartDate != "")
            {
                strSQL += " AND (DDATE BETWEEN @SDATE AND '99991231')";
            }
            if (EndDate != "")
            {
                strSQL += " AND (DDATE < @EDATE)";
            }
        }
        strSQL += " AND (1 = 1";
        if (K1 != "") strSQL += " AND ((CONTAINS(DDATA, @K1)) OR (CONTAINS(DFULL, @K1)))";
        if (K2 != "") strSQL += " AND ((CONTAINS(DDATA, @K2)) OR (CONTAINS(DFULL, @K2)))";
        if (K3 != "") strSQL += " OR ((CONTAINS(DDATA, @K3)) OR (CONTAINS(DFULL, @K3)))";
        if (K4 != "") strSQL += " AND NOT ((CONTAINS(DDATA, @K4)) OR (CONTAINS(DFULL, @K4)))";
        strSQL += " )";
        #endregion

        SqlConnection Conn = new SqlConnection(DMGTPCvSQLConnectionString);
        SqlCommand Comm = new SqlCommand(strSQL, Conn);
        Comm.Parameters.Add("@DCODE", SqlDbType.VarChar, 1).Value = dcode;
        Comm.Parameters.Add("@N2", SqlDbType.NVarChar).Value = N2;
        Comm.Parameters.Add("@K1", SqlDbType.NVarChar).Value = K1;
        Comm.Parameters.Add("@K2", SqlDbType.NVarChar).Value = K2;
        Comm.Parameters.Add("@K3", SqlDbType.NVarChar).Value = K3;
        Comm.Parameters.Add("@K4", SqlDbType.NVarChar).Value = K4;
        Comm.Parameters.Add("@SDATE", SqlDbType.VarChar, 8).Value = StartDate;
        Comm.Parameters.Add("@EDATE", SqlDbType.VarChar, 8).Value = EndDate;
        Conn.Open();
        int iCount = Convert.ToInt32(Comm.ExecuteScalar());
        Conn.Close();
        return iCount;
    }
    //決議
    public DataTable GetDLawRelaData(string dcode, string K1, string K2, string K3, string K4, string N1, string N2, string StartDate, string EndDate, int CurrentPage, int PageSize)
    {
        string strSQL = @"WITH NEWS AS (SELECT ROW_NUMBER() OVER (ORDER BY DDATE DESC) AS RowNo,* FROM FDECISON WHERE DCODE=@DCODE";
        SqlDataAdapter ada = new SqlDataAdapter("", DMGTPCvSQLConnectionString);

        #region 決議
        if (N2 != "") strSQL += " AND (DNO = @N2)";
        if (StartDate != "" && EndDate != "")
        {
            strSQL += " AND (DDATE BETWEEN @SDATE AND @EDATE)";
        }
        else
        {
            if (StartDate != "")
            {
                strSQL += " AND (DDATE BETWEEN @SDATE AND '99991231')";
            }
            if (EndDate != "")
            {
                strSQL += " AND (DDATE < @EDATE)";
            }
        }
        strSQL += " AND (1 = 1";
        if (K1 != "") strSQL += " AND ((CONTAINS(DDATA, @K1)) OR (CONTAINS(DFULL, @K1)))";
        if (K2 != "") strSQL += " AND ((CONTAINS(DDATA, @K2)) OR (CONTAINS(DFULL, @K2)))";
        if (K3 != "") strSQL += " OR ((CONTAINS(DDATA, @K3)) OR (CONTAINS(DFULL, @K3)))";
        if (K4 != "") strSQL += " AND NOT ((CONTAINS(DDATA, @K4)) OR (CONTAINS(DFULL, @K4)))";
        strSQL += " )";
        strSQL += @" )SELECT * FROM NEWS WHERE RowNo BETWEEN @STARTROW and @ENDROW;";
        #endregion

        ada.SelectCommand.CommandText = strSQL;
        ada.SelectCommand.Parameters.Add("@DCODE", SqlDbType.VarChar, 1).Value = dcode;
        ada.SelectCommand.Parameters.Add("@N1", SqlDbType.NVarChar).Value = "%" + N1 + "%";
        ada.SelectCommand.Parameters.Add("@N2", SqlDbType.NVarChar).Value = N2;
        ada.SelectCommand.Parameters.Add("@K1", SqlDbType.NVarChar).Value = K1;
        ada.SelectCommand.Parameters.Add("@K2", SqlDbType.NVarChar).Value = K2;
        ada.SelectCommand.Parameters.Add("@K3", SqlDbType.NVarChar).Value = K3;
        ada.SelectCommand.Parameters.Add("@K4", SqlDbType.NVarChar).Value = K4;
        ada.SelectCommand.Parameters.Add("@SDATE", SqlDbType.VarChar, 8).Value = StartDate;
        ada.SelectCommand.Parameters.Add("@EDATE", SqlDbType.VarChar, 8).Value = EndDate;
        ada.SelectCommand.Parameters.Add("@STARTROW", SqlDbType.Int).Value = (CurrentPage - 1) * PageSize + 1;
        ada.SelectCommand.Parameters.Add("@ENDROW", SqlDbType.Int).Value = CurrentPage * PageSize;
        DataTable dt = new DataTable();
        ada.Fill(dt);

        return dt;
    }
    //法律問題-筆數
    public int GetQLawRelaDataCount(string qcode, string K1, string K2, string K3, string K4, string N1, string N2, string StartDate, string EndDate)
    {
        string strSQL = @"SELECT COUNT(0) FROM FQUESTON WHERE QCODE=@QCODE";
        #region 法律問題
        if (N2 != "") strSQL += " AND (QNO = @N2)";
        if (StartDate != "" && EndDate != "")
        {
            strSQL += " AND (QDATE BETWEEN @SDATE AND @EDATE)";
        }
        else
        {
            if (StartDate != "")
            {
                strSQL += " AND (QDATE BETWEEN @SDATE AND '99991231')";
            }
            if (EndDate != "")
            {
                strSQL += " AND (QDATE < @EDATE)";
            }
        }
        strSQL += " AND (1 = 1";
        if (K1 != "") strSQL += " AND ((CONTAINS(QDATA, @K1)) OR (CONTAINS(QFULL, @K1)))";
        if (K2 != "") strSQL += " AND ((CONTAINS(QDATA, @K2)) OR (CONTAINS(QFULL, @K2)))";
        if (K3 != "") strSQL += " OR ((CONTAINS(QDATA, @K3)) OR (CONTAINS(QFULL, @K3)))";
        if (K4 != "") strSQL += " AND NOT ((CONTAINS(QDATA, @K4)) OR (CONTAINS(QFULL, @K4)))";
        strSQL += " )";
        #endregion

        SqlConnection Conn = new SqlConnection(DMGTPCvSQLConnectionString);
        SqlCommand Comm = new SqlCommand(strSQL, Conn);
        Comm.Parameters.Add("@QCODE", SqlDbType.VarChar, 1).Value = qcode;
        Comm.Parameters.Add("@N2", SqlDbType.NVarChar).Value = N2;
        Comm.Parameters.Add("@K1", SqlDbType.NVarChar).Value = K1;
        Comm.Parameters.Add("@K2", SqlDbType.NVarChar).Value = K2;
        Comm.Parameters.Add("@K3", SqlDbType.NVarChar).Value = K3;
        Comm.Parameters.Add("@K4", SqlDbType.NVarChar).Value = K4;
        Comm.Parameters.Add("@SDATE", SqlDbType.VarChar, 8).Value = StartDate;
        Comm.Parameters.Add("@EDATE", SqlDbType.VarChar, 8).Value = EndDate;
        Conn.Open();
        int iCount = Convert.ToInt32(Comm.ExecuteScalar());
        Conn.Close();
        return iCount;
    }
    //法律問題
    public DataTable GetQLawRelaData(string qcode, string K1, string K2, string K3, string K4, string N1, string N2, string StartDate, string EndDate, int CurrentPage, int PageSize)
    {
        string strSQL = @"WITH NEWS AS (SELECT ROW_NUMBER() OVER (ORDER BY QDATE DESC) AS RowNo,* FROM FQUESTON WHERE QCODE=@QCODE";
        SqlDataAdapter ada = new SqlDataAdapter("", DMGTPCvSQLConnectionString);

        #region 法律問題
        if (N2 != "") strSQL += " AND (QNO = @N2)";
        if (StartDate != "" && EndDate != "")
        {
            strSQL += " AND (QDATE BETWEEN @SDATE AND @EDATE)";
        }
        else
        {
            if (StartDate != "")
            {
                strSQL += " AND (QDATE BETWEEN @SDATE AND '99991231')";
            }
            if (EndDate != "")
            {
                strSQL += " AND (QDATE < @EDATE)";
            }
        }
        strSQL += " AND (1 = 1";
        if (K1 != "") strSQL += " AND ((CONTAINS(QDATA, @K1)) OR (CONTAINS(QFULL, @K1)))";
        if (K2 != "") strSQL += " AND ((CONTAINS(QDATA, @K2)) OR (CONTAINS(QFULL, @K2)))";
        if (K3 != "") strSQL += " OR ((CONTAINS(QDATA, @K3)) OR (CONTAINS(QFULL, @K3)))";
        if (K4 != "") strSQL += " AND NOT ((CONTAINS(QDATA, @K4)) OR (CONTAINS(QFULL, @K4)))";
        strSQL += " )";
        strSQL += @" )SELECT * FROM NEWS WHERE RowNo BETWEEN @STARTROW and @ENDROW;";
        #endregion

        ada.SelectCommand.CommandText = strSQL;
        ada.SelectCommand.Parameters.Add("@QCODE", SqlDbType.VarChar, 1).Value = qcode;
        ada.SelectCommand.Parameters.Add("@N1", SqlDbType.NVarChar).Value = "%" + N1 + "%";
        ada.SelectCommand.Parameters.Add("@N2", SqlDbType.NVarChar).Value = N2;
        ada.SelectCommand.Parameters.Add("@K1", SqlDbType.NVarChar).Value = K1;
        ada.SelectCommand.Parameters.Add("@K2", SqlDbType.NVarChar).Value = K2;
        ada.SelectCommand.Parameters.Add("@K3", SqlDbType.NVarChar).Value = K3;
        ada.SelectCommand.Parameters.Add("@K4", SqlDbType.NVarChar).Value = K4;
        ada.SelectCommand.Parameters.Add("@SDATE", SqlDbType.VarChar, 8).Value = StartDate;
        ada.SelectCommand.Parameters.Add("@EDATE", SqlDbType.VarChar, 8).Value = EndDate;
        ada.SelectCommand.Parameters.Add("@STARTROW", SqlDbType.Int).Value = (CurrentPage - 1) * PageSize + 1;
        ada.SelectCommand.Parameters.Add("@ENDROW", SqlDbType.Int).Value = CurrentPage * PageSize;
        DataTable dt = new DataTable();
        ada.Fill(dt);

        return dt;
    }
    //行政函釋-筆數
    public int GetELawRelaDataCount(string ecode, string K1, string K2, string K3, string K4, string N1, string N2, string StartDate, string EndDate)
    {
        string strSQL = @"SELECT COUNT(0) FROM FEXECUTE WHERE ECODE=@ECODE";
        #region 行政函釋
        if (N1 != "") strSQL += " AND (ECASE LIKE @N1)";
        if (N2 != "") strSQL += " AND (ENO = @N2)";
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
        strSQL += " AND (1 = 1";
        if (K1 != "") strSQL += " AND ((CONTAINS(EDATA, @K1)) OR (CONTAINS(EFULL, @K1)))";
        if (K2 != "") strSQL += " AND ((CONTAINS(EDATA, @K2)) OR (CONTAINS(EFULL, @K2)))";
        if (K3 != "") strSQL += " OR ((CONTAINS(EDATA, @K3)) OR (CONTAINS(EFULL, @K3)))";
        if (K4 != "") strSQL += " AND NOT ((CONTAINS(EDATA, @K4)) OR (CONTAINS(EFULL, @K4)))";
        strSQL += " )";
        #endregion

        SqlConnection Conn = new SqlConnection(DMGTPCvSQLConnectionString);
        SqlCommand Comm = new SqlCommand(strSQL, Conn);
        Comm.Parameters.Add("@ECODE", SqlDbType.VarChar, 6).Value = ecode;
        Comm.Parameters.Add("@N1", SqlDbType.NVarChar).Value = "%" + N1 + "%";
        Comm.Parameters.Add("@N2", SqlDbType.NVarChar).Value = N2;
        Comm.Parameters.Add("@K1", SqlDbType.NVarChar).Value = K1;
        Comm.Parameters.Add("@K2", SqlDbType.NVarChar).Value = K2;
        Comm.Parameters.Add("@K3", SqlDbType.NVarChar).Value = K3;
        Comm.Parameters.Add("@K4", SqlDbType.NVarChar).Value = K4;
        Comm.Parameters.Add("@SDATE", SqlDbType.VarChar, 8).Value = StartDate;
        Comm.Parameters.Add("@EDATE", SqlDbType.VarChar, 8).Value = EndDate;
        Conn.Open();
        int iCount = Convert.ToInt32(Comm.ExecuteScalar());
        Conn.Close();
        return iCount;
    }
    //行政函釋
    public DataTable GetELawRelaData(string ecode, string K1, string K2, string K3, string K4, string N1, string N2, string StartDate, string EndDate, int CurrentPage, int PageSize)
    {
        string strSQL = @"WITH NEWS AS (SELECT ROW_NUMBER() OVER (ORDER BY EDATE DESC) AS RowNo,* FROM FEXECUTE WHERE ECODE=@ECODE";
        SqlDataAdapter ada = new SqlDataAdapter("", DMGTPCvSQLConnectionString);

        #region 行政函釋
        if (N1 != "") strSQL += " AND (ECASE LIKE @N1)";
        if (N2 != "") strSQL += " AND (ENO = @N2)";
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
        strSQL += " AND (1 = 1";
        if (K1 != "") strSQL += " AND ((CONTAINS(EDATA, @K1)) OR (CONTAINS(EFULL, @K1)))";
        if (K2 != "") strSQL += " AND ((CONTAINS(EDATA, @K2)) OR (CONTAINS(EFULL, @K2)))";
        if (K3 != "") strSQL += " OR ((CONTAINS(EDATA, @K3)) OR (CONTAINS(EFULL, @K3)))";
        if (K4 != "") strSQL += " AND NOT ((CONTAINS(EDATA, @K4)) OR (CONTAINS(EFULL, @K4)))";
        strSQL += " )";
        strSQL += @" )SELECT * FROM NEWS WHERE RowNo BETWEEN @STARTROW and @ENDROW;";
        #endregion

        ada.SelectCommand.CommandText = strSQL;
        ada.SelectCommand.Parameters.Add("@ECODE", SqlDbType.VarChar, 6).Value = ecode;
        ada.SelectCommand.Parameters.Add("@N1", SqlDbType.NVarChar).Value = "%" + N1 + "%";
        ada.SelectCommand.Parameters.Add("@N2", SqlDbType.NVarChar).Value = N2;
        ada.SelectCommand.Parameters.Add("@K1", SqlDbType.NVarChar).Value = K1;
        ada.SelectCommand.Parameters.Add("@K2", SqlDbType.NVarChar).Value = K2;
        ada.SelectCommand.Parameters.Add("@K3", SqlDbType.NVarChar).Value = K3;
        ada.SelectCommand.Parameters.Add("@K4", SqlDbType.NVarChar).Value = K4;
        ada.SelectCommand.Parameters.Add("@SDATE", SqlDbType.VarChar, 8).Value = StartDate;
        ada.SelectCommand.Parameters.Add("@EDATE", SqlDbType.VarChar, 8).Value = EndDate;
        ada.SelectCommand.Parameters.Add("@STARTROW", SqlDbType.Int).Value = (CurrentPage - 1) * PageSize + 1;
        ada.SelectCommand.Parameters.Add("@ENDROW", SqlDbType.Int).Value = CurrentPage * PageSize;
        DataTable dt = new DataTable();
        ada.Fill(dt);

        return dt;
    }
    #endregion

    #region 訴願決定書
    public DataTable GetAppealData(string eano, string edate)
    {
        StringBuilder sb = new StringBuilder();
        SqlDataAdapter ada = new SqlDataAdapter("", DMGTPCvSQLConnectionString);

        #region 訴願決定書
        sb.Append("SELECT * FROM FEXECUTE WHERE EANO=@EANO AND EDATE=@EDATE ");
        #endregion

        ada.SelectCommand.CommandText = sb.ToString();
        ada.SelectCommand.Parameters.Add("@EANO", SqlDbType.VarChar, 16).Value = eano;
        ada.SelectCommand.Parameters.Add("@EDATE", SqlDbType.VarChar, 8).Value = edate;
        DataTable dt = new DataTable();
        ada.Fill(dt);

        return dt;
    }
    public DataTable GetAppealRelaLaw(string ecode, string ecase, string eno, string edate)
    {
        StringBuilder sb = new StringBuilder();
        SqlDataAdapter ada = new SqlDataAdapter("", DMGTPCvSQLConnectionString);

        #region 訴願決定書
        sb.Append("SELECT RCODE2, RNO FROM FERELA WHERE RCODE1=@RCODE1 AND RDATE=@RDATE ORDER BY RCODE2 ");
        #endregion

        ada.SelectCommand.CommandText = sb.ToString();
        ada.SelectCommand.Parameters.Add("@RCODE1", SqlDbType.VarChar, 46).Value = string.Format("{0}{1}{2}", ecode, ecase.PadRight(20 - (Encoding.Default.GetBytes(ecase).Length - ecase.Length), ' '), eno);
        ada.SelectCommand.Parameters.Add("@RDATE", SqlDbType.VarChar, 8).Value = edate;
        DataTable dt = new DataTable();
        ada.Fill(dt);

        return dt;
    }
    public DataTable GetAppealFPE(string ecode, string eno)
    {
        StringBuilder sb = new StringBuilder();
        SqlDataAdapter ada = new SqlDataAdapter("", DMGTPCvSQLConnectionString);

        #region 訴願決定書
        sb.Append("SELECT * FROM FPFILE AS F INNER JOIN FPE AS E ON F.PFID = E.PFID WHERE E.ECODE=@ECODE and E.ENO=@ENO ");
        #endregion

        ada.SelectCommand.CommandText = sb.ToString();
        ada.SelectCommand.Parameters.Add("@ECODE", SqlDbType.VarChar, 6).Value = ecode;
        ada.SelectCommand.Parameters.Add("@ENO", SqlDbType.Char, 20).Value = eno;
        DataTable dt = new DataTable();
        ada.Fill(dt);

        return dt;
    }
    #endregion

    #region FLAWDOC03 判解函釋
    //司法判解
    public DataTable GetCData(string ccode, string cno)
    {
        StringBuilder sb = new StringBuilder();
        SqlDataAdapter ada = new SqlDataAdapter("", DMGTPCvSQLConnectionString);

        #region 司法判解
        sb.Append("SELECT * FROM FCOURT WHERE CCODE=@CCODE AND CNO=@CNO");
        #endregion

        ada.SelectCommand.CommandText = sb.ToString();
        ada.SelectCommand.Parameters.Add("@CCODE", SqlDbType.VarChar, 1).Value = ccode;
        ada.SelectCommand.Parameters.Add("@CNO", SqlDbType.VarChar, 4).Value = cno;
        DataTable dt = new DataTable();
        ada.Fill(dt);

        return dt;
    }
    public DataTable GetCRelaLaw(string ccode, string cno)
    {
        StringBuilder sb = new StringBuilder();
        SqlDataAdapter ada = new SqlDataAdapter("", DMGTPCvSQLConnectionString);

        #region 司法判解
        sb.Append("SELECT RCODE2, RNO FROM FCRELA WHERE RCODE1=@RCODE1 ORDER BY RCODE2 ");
        #endregion

        ada.SelectCommand.CommandText = sb.ToString();
        ada.SelectCommand.Parameters.Add("@RCODE1", SqlDbType.VarChar, 46).Value = string.Format("{0}{1}", ccode, cno);
        DataTable dt = new DataTable();
        ada.Fill(dt);

        return dt;
    }
    //裁判判例
    public DataTable GetJData(string jcode, string jyear, string jcase, string jno)
    {
        StringBuilder sb = new StringBuilder();
        SqlDataAdapter ada = new SqlDataAdapter("", DMGTPCvSQLConnectionString);

        #region 裁判判例
        sb.Append("SELECT * FROM FJUDGE WHERE JCODE=@JCODE AND JYEAR=@JYEAR AND JCASE=@JCASE AND JNO=@JNO");
        #endregion

        ada.SelectCommand.CommandText = sb.ToString();
        ada.SelectCommand.Parameters.Add("@JCODE", SqlDbType.VarChar, 1).Value = jcode;
        ada.SelectCommand.Parameters.Add("@JYEAR", SqlDbType.VarChar, 3).Value = jyear;
        ada.SelectCommand.Parameters.Add("@JCASE", SqlDbType.VarChar, 16).Value = jcase;
        ada.SelectCommand.Parameters.Add("@JNO", SqlDbType.VarChar, 5).Value = jno;
        DataTable dt = new DataTable();
        ada.Fill(dt);

        return dt;
    }
    public DataTable GetJRelaLaw(string type, string jcode, string jyear, string jcase, string jno, string jnumber)
    {
        StringBuilder sb = new StringBuilder();
        SqlDataAdapter ada = new SqlDataAdapter("", DMGTPCvSQLConnectionString);

        #region 裁判判例
        switch (type)
        {
            case "J1":
                sb.Append("SELECT RCODE2, RNO FROM FJRELA1 WHERE RCODE1=@RCODE1 ORDER BY RCODE2 ");
                break;
            case "J2":
                sb.Append("SELECT RCODE2, RNO FROM FJRELA2 WHERE RCODE1=@RCODE1 ORDER BY RCODE2 ");
                break;
            default:
                break;
        }
        #endregion

        ada.SelectCommand.CommandText = sb.ToString();
        ada.SelectCommand.Parameters.Add("@RCODE1", SqlDbType.VarChar, 46).Value = string.Format("{0}{1}{2}{3}{4}", jcode, jyear.PadRight(3, ' '), jcase.PadRight(16 - (Encoding.Default.GetBytes(jcase).Length - jcase.Length), ' '), jno.PadRight(5, ' '), jnumber.PadRight(3, ' '));
        DataTable dt = new DataTable();
        ada.Fill(dt);

        return dt;
    }
    public DataTable GetJEDITNOTE(string jid)
    {
        StringBuilder sb = new StringBuilder();
        SqlDataAdapter ada = new SqlDataAdapter("", DMGTPCvSQLConnectionString);

        #region 裁判判例
        sb.Append("SELECT EDITNOTE FROM FJ_EDITNOTE WHERE LINKKEY=@LINKKEY");
        #endregion

        ada.SelectCommand.CommandText = sb.ToString();
        ada.SelectCommand.Parameters.Add("@LINKKEY", SqlDbType.VarChar, 32).Value = jid;
        DataTable dt = new DataTable();
        ada.Fill(dt);

        return dt;
    }
    //決議
    public DataTable GetDData(string dcode, string ddate, string dno)
    {
        StringBuilder sb = new StringBuilder();
        SqlDataAdapter ada = new SqlDataAdapter("", DMGTPCvSQLConnectionString);

        #region 決議
        sb.Append("SELECT * FROM FDECISON WHERE DCODE=@DCODE and DDATE=@DDATE and DNO=@DNO");
        #endregion

        ada.SelectCommand.CommandText = sb.ToString();
        ada.SelectCommand.Parameters.Add("@DCODE", SqlDbType.VarChar, 1).Value = dcode;
        ada.SelectCommand.Parameters.Add("@DDATE", SqlDbType.VarChar, 8).Value = ddate;
        ada.SelectCommand.Parameters.Add("@DNO", SqlDbType.VarChar, 3).Value = dno;
        DataTable dt = new DataTable();
        ada.Fill(dt);

        return dt;
    }
    public DataTable GetDRelaLaw(string dcode, string ddate, string dno)
    {
        StringBuilder sb = new StringBuilder();
        SqlDataAdapter ada = new SqlDataAdapter("", DMGTPCvSQLConnectionString);

        #region 決議
        sb.Append("SELECT RCODE2, RNO FROM FDRELA WHERE RCODE1=@RCODE1 ORDER BY RCODE2 ");
        #endregion

        ada.SelectCommand.CommandText = sb.ToString();
        ada.SelectCommand.Parameters.Add("@RCODE1", SqlDbType.VarChar, 12).Value = string.Format("{0}{1}{2}", dcode, ddate, dno);
        DataTable dt = new DataTable();
        ada.Fill(dt);

        return dt;
    }
    public DataTable GetDEDITNOTE(string did)
    {
        StringBuilder sb = new StringBuilder();
        SqlDataAdapter ada = new SqlDataAdapter("", DMGTPCvSQLConnectionString);

        #region 決議
        sb.Append("SELECT EDITNOTE FROM FD_EDITNOTE WHERE LINKKEY=@LINKKEY");
        #endregion

        ada.SelectCommand.CommandText = sb.ToString();
        ada.SelectCommand.Parameters.Add("@LINKKEY", SqlDbType.VarChar, 32).Value = did;
        DataTable dt = new DataTable();
        ada.Fill(dt);

        return dt;
    }
    //法律問題
    public DataTable GetQData(string qcode, string qdate, string qno)
    {
        StringBuilder sb = new StringBuilder();
        SqlDataAdapter ada = new SqlDataAdapter("", DMGTPCvSQLConnectionString);

        #region 法律問題
        sb.Append("SELECT * FROM FQUESTON WHERE QCODE=@QCODE and QDATE=@QDATE and QNO=@QNO");
        #endregion

        ada.SelectCommand.CommandText = sb.ToString();
        ada.SelectCommand.Parameters.Add("@QCODE", SqlDbType.VarChar, 1).Value = qcode;
        ada.SelectCommand.Parameters.Add("@QDATE", SqlDbType.VarChar, 8).Value = qdate;
        ada.SelectCommand.Parameters.Add("@QNO", SqlDbType.VarChar, 3).Value = qno;
        DataTable dt = new DataTable();
        ada.Fill(dt);

        return dt;
    }
    public DataTable GetQRelaLaw(string qcode, string qdate, string qno)
    {
        StringBuilder sb = new StringBuilder();
        SqlDataAdapter ada = new SqlDataAdapter("", DMGTPCvSQLConnectionString);

        #region 法律問題
        sb.Append("SELECT RCODE2, RNO FROM FQRELA WHERE RCODE1=@RCODE1 ORDER BY RCODE2 ");
        #endregion

        ada.SelectCommand.CommandText = sb.ToString();
        ada.SelectCommand.Parameters.Add("@RCODE1", SqlDbType.VarChar, 12).Value = string.Format("{0}{1}{2}", qcode, qdate, qno);
        DataTable dt = new DataTable();
        ada.Fill(dt);

        return dt;
    }
    public DataTable GetQEDITNOTE(string qid)
    {
        StringBuilder sb = new StringBuilder();
        SqlDataAdapter ada = new SqlDataAdapter("", DMGTPCvSQLConnectionString);

        #region 法律問題
        sb.Append("SELECT EDITNOTE FROM FQ_EDITNOTE WHERE LINKKEY=@LINKKEY");
        #endregion

        ada.SelectCommand.CommandText = sb.ToString();
        ada.SelectCommand.Parameters.Add("@LINKKEY", SqlDbType.VarChar, 32).Value = qid;
        DataTable dt = new DataTable();
        ada.Fill(dt);

        return dt;
    }
    //行政函釋
    public DataTable GetEData(string ecode, string ecase, string eno)
    {
        StringBuilder sb = new StringBuilder();
        SqlDataAdapter ada = new SqlDataAdapter("", DMGTPCvSQLConnectionString);

        #region 行政函釋
        sb.Append("SELECT * FROM FEXECUTE WHERE ECODE=@ECODE and ECASE=@ECASE and ENO=@ENO");
        #endregion

        ada.SelectCommand.CommandText = sb.ToString();
        ada.SelectCommand.Parameters.Add("@ECODE", SqlDbType.VarChar, 6).Value = ecode;
        ada.SelectCommand.Parameters.Add("@ECASE", SqlDbType.VarChar, 20).Value = ecase;
        ada.SelectCommand.Parameters.Add("@ENO", SqlDbType.VarChar, 20).Value = eno;
        DataTable dt = new DataTable();
        ada.Fill(dt);

        return dt;
    }
    public DataTable GetEFile(string ecode, string ecase, string eno)
    {
        StringBuilder sb = new StringBuilder();
        SqlDataAdapter ada = new SqlDataAdapter("", DMGTPCvSQLConnectionString);

        #region 行政函釋
        sb.Append(@"SELECT F.PFID, F.PFNAME, F.PFEXT 
                    FROM FPFILE AS F
                    INNER JOIN FPE AS E ON F.PFID = E.PFID
                    WHERE E.ECODE = @ECODE AND E.ECASE = @ECASE AND E.ENO = @ENO");
        #endregion

        ada.SelectCommand.CommandText = sb.ToString();
        ada.SelectCommand.Parameters.Add("@ECODE", SqlDbType.VarChar, 6).Value = ecode;
        ada.SelectCommand.Parameters.Add("@ECASE", SqlDbType.VarChar, 20).Value = ecase;
        ada.SelectCommand.Parameters.Add("@ENO", SqlDbType.VarChar, 20).Value = eno;
        DataTable dt = new DataTable();
        ada.Fill(dt);

        return dt;
    }
    public DataTable GetERelaLaw(string ecode, string ecase, string eno)
    {
        StringBuilder sb = new StringBuilder();
        SqlDataAdapter ada = new SqlDataAdapter("", DMGTPCvSQLConnectionString);

        #region 行政函釋
        //sb.Append("SELECT RCODE2, RNO FROM FERELA WHERE RCODE1=@RCODE1 ORDER BY RNO,RCODE2 ");
        //sb.Append("SELECT RCODE2, RNO FROM FERELA WHERE RCODE1=@RCODE1 ORDER BY RCODE2,RNO ");
        sb.Append("SELECT * FROM FERELA AS E ");
        sb.Append("INNER JOIN FLA AS A ON E.RCODE2 = A.FLCODE AND E.RNO = A.FLNO ");
        sb.Append("WHERE RCODE1 = @RCODE1 ");
        #endregion

        ada.SelectCommand.CommandText = sb.ToString();
        ada.SelectCommand.Parameters.Add("@RCODE1", SqlDbType.VarChar, 46).Value = string.Format("{0}{1}{2}", ecode.PadRight(6, ' '), ecase.PadRight(20 - (Encoding.Default.GetBytes(ecase).Length - ecase.Length), ' '), eno.PadRight(20, ' '));
        DataTable dt = new DataTable();
        ada.Fill(dt);

        return dt;
    }
    public DataTable GetEEDITNOTE(string ecode, string ecase, string eno, string edate)
    {
        StringBuilder sb = new StringBuilder();
        SqlDataAdapter ada = new SqlDataAdapter("", DMGTPCvSQLConnectionString);

        #region 行政函釋
        sb.Append("SELECT EDITNOTE FROM FE_EDITNOTE WHERE ECODE=@ECODE AND ECASE=@ECASE AND ENO=@ENO AND EDATE=@EDATE");
        #endregion

        ada.SelectCommand.CommandText = sb.ToString();
        ada.SelectCommand.Parameters.Add("@ECODE", SqlDbType.VarChar, 6).Value = ecode;
        ada.SelectCommand.Parameters.Add("@ECASE", SqlDbType.VarChar, 20).Value = ecase;
        ada.SelectCommand.Parameters.Add("@ENO", SqlDbType.VarChar, 20).Value = eno;
        ada.SelectCommand.Parameters.Add("@EDATE", SqlDbType.VarChar, 8).Value = edate;
        DataTable dt = new DataTable();
        ada.Fill(dt);

        return dt;
    }
    #endregion

    #region FLAWHIS02 相關法條
    public DataTable GetLawRelaData(string type, string rcode1, string rcode2, string rdate)
    {
        StringBuilder sb = new StringBuilder();
        SqlDataAdapter ada = new SqlDataAdapter("", DMGTPCvSQLConnectionString);
        switch (type)
        {
            case "L":
                #region 相關法條
                sb.Append("SELECT * FROM FLRELA AS L ");
                sb.Append("INNER JOIN FLA AS A ON L.RCODE2 = A.FLCODE AND L.RNO = A.FLNO ");
                sb.Append("WHERE RCODE1 = @RCODE1 ");
                sb.Append("AND RCODE2 LIKE @RCODE2 ");
                 sb.Append("ORDER BY A.FLNO1 ");
                #endregion
                break;
            case "E":
                #region 行政函釋
                sb.Append("SELECT * FROM FERELA AS E ");
                sb.Append("INNER JOIN FLA AS A ON E.RCODE2 = A.FLCODE AND E.RNO = A.FLNO ");
                sb.Append("WHERE RCODE1 = @RCODE1 ");
                sb.Append("AND RCODE2 LIKE @RCODE2 ");
                #endregion
                break;
            case "C":
                #region 司法解釋
                sb.Append("SELECT * FROM FCRELA AS C ");
                sb.Append("INNER JOIN FLA AS A ON C.RCODE2 = A.FLCODE AND C.RNO = A.FLNO ");
                sb.Append("WHERE RCODE1 = @RCODE1 ");
                sb.Append("AND RCODE2 LIKE @RCODE2 ");
                //sb.Append("ORDER BY A.FLNO1 ");
                #endregion
                break;
            case "J1":
                #region 判例
                sb.Append("SELECT * FROM FJRELA1 AS J ");
                sb.Append("INNER JOIN FLA AS A ON J.RCODE2 = A.FLCODE AND J.RNO = A.FLNO ");
                sb.Append("WHERE RCODE1 = @RCODE1 ");
                sb.Append("AND RCODE2 LIKE @RCODE2 ");
                #endregion
                break;
            case "J2":
                #region 裁判
                sb.Append("SELECT * FROM FJRELA2 AS J ");
                sb.Append("INNER JOIN FLA AS A ON J.RCODE2 = A.FLCODE AND J.RNO = A.FLNO ");
                sb.Append("WHERE RCODE1 = @RCODE1 ");
                sb.Append("AND RCODE2 LIKE @RCODE2 ");
                #endregion
                break;
            case "D":
                #region 決議
                sb.Append("SELECT * FROM FDRELA AS D ");
                sb.Append("INNER JOIN FLA AS A ON D.RCODE2 = A.FLCODE AND D.RNO = A.FLNO ");
                sb.Append("WHERE RCODE1 = @RCODE1 ");
                sb.Append("AND RCODE2 LIKE @RCODE2 ");
                #endregion
                break;
            case "Q":
                #region 法律問題
                sb.Append("SELECT * FROM FQRELA AS Q ");
                sb.Append("INNER JOIN FLA AS A ON Q.RCODE2 = A.FLCODE AND Q.RNO = A.FLNO ");
                sb.Append("WHERE RCODE1 = @RCODE1 ");
                sb.Append("AND RCODE2 LIKE @RCODE2 ");
                #endregion
                break;
            case "S":
                #region 訴願決定書
                sb.Append("SELECT * FROM FERELA AS E ");
                sb.Append("INNER JOIN FLA AS A ON E.RCODE2 = A.FLCODE AND E.RNO = A.FLNO ");
                sb.Append("WHERE RCODE1 = @RCODE1 ");
                sb.Append("AND RCODE2 LIKE @RCODE2 ");
                sb.Append("AND RDATE = @RDATE ");
                #endregion
                break;
        }
        ada.SelectCommand.CommandText = sb.ToString();
        ada.SelectCommand.Parameters.Add("@RCODE1", SqlDbType.VarChar).Value = rcode1;
        ada.SelectCommand.Parameters.Add("@RCODE2", SqlDbType.VarChar).Value = rcode2 + "%";
        ada.SelectCommand.Parameters.Add("@RDATE", SqlDbType.VarChar).Value = rdate;
        DataTable dt = new DataTable();
        ada.Fill(dt);

        return dt;
    }
    public DataTable GetLawRelaDataList(string rcode2, string rno)
    {
        StringBuilder sb = new StringBuilder();
        SqlDataAdapter ada = new SqlDataAdapter("", DMGTPCvSQLConnectionString);

        sb.Append("SELECT * FROM FLA ");
        sb.Append("WHERE FLCODE = @FLCODE ");
        sb.Append("AND FLNO = @FLNO ");
        sb.Append("ORDER BY FLNO1 ");

        ada.SelectCommand.CommandText = sb.ToString();
        ada.SelectCommand.Parameters.Add("@FLCODE", SqlDbType.VarChar).Value = rcode2;
        ada.SelectCommand.Parameters.Add("@FLNO", SqlDbType.VarChar).Value = rno;
        DataTable dt = new DataTable();
        ada.Fill(dt);

        return dt;
    }
    #endregion
}