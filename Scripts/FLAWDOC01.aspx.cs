using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.HtmlControls;
using System.Web.UI.WebControls;

public partial class Scripts_FLAWDOC01 : System.Web.UI.Page
{
    //QueryString 參數
    public string rqfcode = "", rqflno = "", rqk1 = "", rqk2 = "", rqk3 = "", rqk4 = "", rqn1 = "", rqn2 = "", rqsdate = "", rqedate = "";
    //法規資料類別
    CLawData oLawData = new CLawData();
    //相關法規資料類別
    CLawRela oLawRela = new CLawRela();

    protected void Page_Load(object sender, EventArgs e)
    {
        #region 當前路徑
        Literal litPath = (Literal)Master.FindControl("litPath");
        if (Session["Path"] == null)
        {
            Session["Path"] = "";
        }
        litPath.Text = string.Format("{0}&nbsp;&gt;&nbsp;<a href='{1}'>查閱內容</a>", SafeIO.ToClear(Session["Path"].ToString()), SafeIO.ToClear(Request.RawUrl));
        #endregion

        #region 取得前頁資料
        if (Request.QueryString["fcode"] != null) rqfcode = SafeIO.ToClear(Request.QueryString["fcode"].ToString()).Trim().ToUpper();
        if (Request.QueryString["flno"] != null) rqflno = SafeIO.ToClear(Request.QueryString["flno"].ToString()).Trim().ToUpper();
        if (Request.QueryString["K1"] != null) rqk1 = SafeIO.ToClear(Request.QueryString["K1"].ToString()).Trim();
        if (Request.QueryString["K2"] != null) rqk2 = SafeIO.ToClear(Request.QueryString["K2"].ToString()).Trim();
        if (Request.QueryString["K3"] != null) rqk3 = SafeIO.ToClear(Request.QueryString["K3"].ToString()).Trim();
        if (Request.QueryString["K4"] != null) rqk4 = SafeIO.ToClear(Request.QueryString["K4"].ToString()).Trim();
        if (Request.QueryString["N1"] != null) rqn1 = SafeIO.ToClear(Request.QueryString["N1"].ToString()).Trim();
        if (Request.QueryString["N2"] != null) rqn2 = SafeIO.ToClear(Request.QueryString["N2"].ToString()).Trim();
        if (Request.QueryString["sdate"] != null) rqsdate = SafeIO.ToClear(Request.QueryString["sdate"].ToString()).Trim();
        if (Request.QueryString["edate"] != null) rqedate = SafeIO.ToClear(Request.QueryString["edate"].ToString()).Trim();
        #endregion

        #region 檢查資料
        if (rqfcode.Length != 8) Server.TransferErrPage();
        if (rqflno.Length == 0) Server.TransferErrPage("請輸入條號範圍！");
        string alert = "";
        if (!Validation.submitForm(rqk1, ref alert)) Server.TransferErrPage(alert);
        if (!Validation.submitForm(rqk2, ref alert)) Server.TransferErrPage(alert);
        if (!Validation.submitForm(rqk3, ref alert)) Server.TransferErrPage(alert);
        if (!Validation.submitForm(rqk4, ref alert)) Server.TransferErrPage(alert);
        if (!Validation.submitForm(rqn1, ref alert)) Server.TransferErrPage(alert);
        if (!Validation.submitForm(rqn2, ref alert)) Server.TransferErrPage(alert);
        if (!Validation.check_date(rqsdate, rqedate)) Server.TransferErrPage("輸入日期期間錯誤！請檢查後重新輸入...");
        #endregion

        if (!IsPostBack)
        {
            printer.PageUrl = Request.Url.Query;
            printer.PrintType = printerType.FLAWDOC01;
            GetDataList();
            GetRelaDataCount();
            GetFile();
        }
    }
    protected void GetDataList()
    {
        //lawheader.tWidth = "110";
        //lawheader.lWidth = "540";
        lawheader.LSID = rqfcode;
        DataTable dt = oLawRela.GetFlnoLawContent(rqfcode, rqflno);
        if (dt.Rows.Count > 0)
        {
            litFLNO.Text = SafeIO.HtmlEncode(SafeIO.HtmlDecode(SafeIO.ToClear(oLawData.GetLawNo(dt.Rows[0]["FLNO"].ToString(), lawheader.isCommand).Replace("&nbsp;&nbsp;", "&nbsp;"))));
            litFLDATA.Text = SafeIO.ToClear(oLawData.GetFilterLawContent(dt.Rows[0]["FLDATA"].ToString())).ToHighlight(rqk1).ToHighlight(rqk2).ToHighlight(rqk3).ToHighlight(rqk4);
            string isFull = oLawData.GetLawContentFull(rqfcode, rqflno);
            if (isFull != "")
            {
                litFplaFull.Text = "<div style='color:red;'>（因條文排版無法完整呈現內容，請詳閱<a href='../Download.ashx?pfid=" + SafeIO.ToClear(isFull) + "'>完整條文</a>檔案）</div>";
            }
        }
        else
        {
            Server.TransferErrPage();
        }
    }
    protected void GetRelaDataCount()
    {
        string[,] aType = oLawRela.GetRelaType;

        int iCntAll = 0;
        int iCnt = 0;

        for (int i = 0; i < aType.Length / 2; i++)
        {
            #region 取得筆數
            DataTable dt = oLawRela.GetLawRelaSQLCount(aType[i, 0], rqfcode, rqflno);
            iCnt = Convert.ToInt32(dt.Rows[0][0].ToString());
            #endregion

            #region 組合實務見解表格
            switch (aType[i, 0])
            {
                case "C":
                    if (iCnt > 0)
                    {
                        hlkC.Enabled = true;
                        hlkC.NavigateUrl += string.Format("?rtype={0}&RCODE2={1}&RNO={2}", aType[i, 0], rqfcode, rqflno);
						hlkC.Attributes["class"]="btn-a";
                    }
                    break;
                case "J1":
                    if (iCnt > 0)
                    {
                        hlkJ1.Enabled = true;
                        hlkJ1.NavigateUrl += string.Format("?rtype={0}&RCODE2={1}&RNO={2}", aType[i, 0], rqfcode, rqflno);
						hlkJ1.Attributes["class"]="btn-a";
                    }
                    break;
                case "J2":
                    if (iCnt > 0)
                    {
                        hlkJ2.Enabled = true;
                        hlkJ2.NavigateUrl += string.Format("?rtype={0}&RCODE2={1}&RNO={2}", aType[i, 0], rqfcode, rqflno);
						hlkJ2.Attributes["class"]="btn-a";
                    }
                    break;
                case "D":
                    if (iCnt > 0)
                    {
                        hlkD.Enabled = true;
                        hlkD.NavigateUrl += string.Format("?rtype={0}&RCODE2={1}&RNO={2}", aType[i, 0], rqfcode, rqflno);
						hlkD.Attributes["class"]="btn-a";
                    }
                    break;
                case "Q":
                    if (iCnt > 0)
                    {
                        hlkQ.Enabled = true;
                        hlkQ.NavigateUrl += string.Format("?rtype={0}&RCODE2={1}&RNO={2}", aType[i, 0], rqfcode, rqflno);
						hlkQ.Attributes["class"]="btn-a";
                    }
                    break;
                case "E":
                    if (iCnt > 0)
                    {
                        hlkE.Enabled = true;
                        hlkE.NavigateUrl += string.Format("?rtype={0}&RCODE2={1}&RNO={2}", aType[i, 0], rqfcode, rqflno);
						hlkE.Attributes["class"]="btn-a";
                    }
                    break;
                case "L":
                    if (iCnt > 0)
                    {
                        hlkL.Enabled = true;
                        hlkL.NavigateUrl += string.Format("?rtype={0}&RCODE1={1}", aType[i, 0], rqfcode + rqflno);
						hlkL.Attributes["class"]="btn-a";
                    }
                    break;
                case "H":
                    if (iCnt > 0)
                    {
                        hlkH.Enabled = true;
                        hlkH.NavigateUrl += string.Format("?rtype={0}&RCODE2={1}&RNO={2}", aType[i, 0], rqfcode, rqflno);
						hlkH.Attributes["class"]="btn-a";
                    }
                    break;
                case "S":
                    if (iCnt > 0)
                    {
                        hlkS.Enabled = true;
                        hlkS.NavigateUrl += string.Format("?rtype={0}&RCODE2={1}&RNO={2}&RSU=S", aType[i, 0], rqfcode, rqflno);
						hlkS.Attributes["class"]="btn-a";
                    }
                    break;
                default:
                    break;
            }
            #endregion

            iCntAll += iCnt;
        }
    }
    protected void GetFile()
    {
        DataTable dt = oLawData.GetFlnoFile(rqfcode, rqflno);
        if (dt.Rows.Count > 0)
        {
            tableFile.Visible = true;
            HtmlTableRow tr = new HtmlTableRow();
            HtmlTableCell td = new HtmlTableCell("th");
            //HtmlGenericControl b = new HtmlGenericControl("b");
            HtmlAnchor a;
            //td.Attributes["width"] = "15%";
            //td.Align = "left";
            //td.VAlign = "top";
            td.InnerText = "相關圖表：";
            //td.Controls.Add(b);
            tr.Controls.Add(td);
            foreach (DataRow item in dt.Rows)
            {
                td = new HtmlTableCell("td");
                a = new HtmlAnchor();
                a.HRef = string.Format("/Download.ashx?pfid={0}", SafeIO.UrlEncode(item["PFID"].ToString().Trim()));
                a.InnerText = SafeIO.HtmlEncode(item["PFNAME"].ToString().Trim()) + SafeIO.HtmlEncode(item["PFEXT"].ToString().Trim());
                td.Controls.Add(a);
                tr.Controls.Add(td);
                tableFile.Controls.Add(tr);
                tr = new HtmlTableRow();
                td = new HtmlTableCell("td");
                //td.Attributes["width"] = "15%";
                //td.Align = "left";
                //td.VAlign = "top";
                tr.Controls.Add(td);
            }
        }
    }

}