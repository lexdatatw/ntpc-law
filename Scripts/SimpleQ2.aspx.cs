using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

public partial class Scripts_SimpleQ2 : System.Web.UI.Page
{
    //QueryString 參數
    public string rqc1 = "", rqc2 = "", rqc3 = "", rqk1 = "", rqk2 = "", rqk3 = "", rqk4 = "", rqn1 = "", rqn2 = "", rqsdate = "", rqedate = "";
    //QueryString 連結參數
    public string querystring = "";
    //法規條文筆數
    public int countLegA = 0, countLegB = 0, countLegC = 0, countLegD = 0;
    //法規資料表
    public DataTable dtLegA, dtLegB, dtLegC, dtLegD;
    //司法判解筆數
    public int countJudC = 0, countJudJ = 0, countJudQ = 0, countJudD = 0;
    //司法判解資料表
    public DataTable dtJudC, dtJudJ, dtJudQ, dtJudD;
    //行政函釋筆數
    public int countE = 0;
    //行政函釋資料表
    public DataTable dtE;
    //法規資料類別
    CLawData oLawData = new CLawData();

    protected void Page_Load(object sender, EventArgs e)
    {
        #region 取得前頁資料
        if (Request.QueryString["C1"] != null) rqc1 = SafeIO.ToClear(Request.QueryString["C1"].ToString()).Trim().ToLower();
        if (Request.QueryString["C2"] != null) rqc2 = SafeIO.ToClear(Request.QueryString["C2"].ToString()).Trim().ToLower();
        if (Request.QueryString["C3"] != null) rqc3 = SafeIO.ToClear(Request.QueryString["C3"].ToString()).Trim().ToLower();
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
        if ((rqc1 != "" && rqc1 != "l") || (rqc2 != "" && rqc2 != "j") || (rqc3 != "" && rqc3 != "e")) Server.TransferErrPage("請勾選正確的檢索項目！");
        if (rqc1 == "" && rqc2 == "" && rqc3 == "") Server.TransferErrPage("請勾選您所要檢索的檢索項目！");
        string alert = "";
        if (!Validation.submitForm(rqk1, ref alert)) Server.TransferErrPage(alert);
        if (!Validation.submitForm(rqk2, ref alert)) Server.TransferErrPage(alert);
        if (!Validation.submitForm(rqk3, ref alert)) Server.TransferErrPage(alert);
        if (!Validation.submitForm(rqk4, ref alert)) Server.TransferErrPage(alert);
        if (!Validation.submitForm(rqn1, ref alert)) Server.TransferErrPage(alert);
        if (!Validation.submitForm(rqn2, ref alert)) Server.TransferErrPage(alert);
        if (!Validation.check_date(rqsdate, rqedate)) Server.TransferErrPage("輸入日期期間錯誤！請檢查後重新輸入...");
        #endregion

        #region 當前路徑
        Session["Path"] = string.Format("<a href='{0}'>綜合查詢</a>&nbsp;&gt;&nbsp;<a href='{1}'>綜合查詢結果</a>", "/ncom.aspx", Request.RawUrl);
        #endregion

        if (!IsPostBack)
        {
            QueryString();
            GetLegislationList();
            GetJudicialList();
            GetAdministrativenList();
        }
    }
    //查詢字串
    protected void QueryString()
    {
        if (rqk1 != "") querystring += string.Format("&K1={0}", SafeIO.UrlEncode(rqk1));
        if (rqk2 != "") querystring += string.Format("&K2={0}", SafeIO.UrlEncode(rqk2));
        if (rqk3 != "") querystring += string.Format("&K3={0}", SafeIO.UrlEncode(rqk3));
        if (rqk4 != "") querystring += string.Format("&K4={0}", SafeIO.UrlEncode(rqk4));
        if (rqn1 != "") querystring += string.Format("&N1={0}", SafeIO.UrlEncode(rqn1));
        if (rqn2 != "") querystring += string.Format("&N2={0}", SafeIO.UrlEncode(rqn2));
        if (rqsdate != "") querystring += string.Format("&sdate={0}", SafeIO.UrlEncode(rqsdate));
        if (rqedate != "") querystring += string.Format("&edate={0}", SafeIO.UrlEncode(rqedate));
    }
    //法規
    protected void GetLegislationList()
    {
        if (rqc1 == "l") mytableL.Visible = true;
        dtLegA = oLawData.GetComplexList(rqk1, rqk2, rqk3, rqk4, rqn1, rqn2, rqsdate, rqedate, rqc1, "A");
        if (dtLegA.Rows.Count > 0)
        {
            foreach (DataRow item in dtLegA.Rows)
            {
                countLegA += int.Parse(item["COUNT"].ToString());
            }
            rptLegislationA.DataSource = dtLegA;
            rptLegislationA.DataBind();
        }
        dtLegB = oLawData.GetComplexList(rqk1, rqk2, rqk3, rqk4, rqn1, rqn2, rqsdate, rqedate, rqc1, "B");
        if (dtLegB.Rows.Count > 0)
        {
            foreach (DataRow item in dtLegB.Rows)
            {
                countLegB += int.Parse(item["COUNT"].ToString());
            }
            rptLegislationB.DataSource = dtLegB;
            rptLegislationB.DataBind();
        }
        dtLegC = oLawData.GetComplexList(rqk1, rqk2, rqk3, rqk4, rqn1, rqn2, rqsdate, rqedate, rqc1, "C");
        if (dtLegC.Rows.Count > 0)
        {
            foreach (DataRow item in dtLegC.Rows)
            {
                countLegC += int.Parse(item["COUNT"].ToString());
            }
            rptLegislationC.DataSource = dtLegC;
            rptLegislationC.DataBind();
        }
        dtLegD = oLawData.GetComplexList(rqk1, rqk2, rqk3, rqk4, rqn1, rqn2, rqsdate, rqedate, rqc1, "D");
        if (dtLegD.Rows.Count > 0)
        {
            foreach (DataRow item in dtLegD.Rows)
            {
                countLegD += int.Parse(item["COUNT"].ToString());
            }
            rptLegislationD.DataSource = dtLegD;
            rptLegislationD.DataBind();
        }
        if (dtLegA.Rows.Count + dtLegB.Rows.Count + dtLegC.Rows.Count + dtLegD.Rows.Count == 0) NoLegislationData.Visible = true;
    }
    //司法判解
    protected void GetJudicialList()
    {
        if (rqc2 == "j") mytableJ.Visible = true;
        dtJudC = oLawData.GetComplexList(rqk1, rqk2, rqk3, rqk4, rqn1, rqn2, rqsdate, rqedate, "c");
        if (dtJudC.Rows.Count > 0)
        {
            foreach (DataRow item in dtJudC.Rows)
            {
                countJudC += int.Parse(item["COUNT"].ToString());
            }
            rptJudicialC.DataSource = dtJudC;
            rptJudicialC.DataBind();
        }
        dtJudJ = oLawData.GetComplexList(rqk1, rqk2, rqk3, rqk4, rqn1, rqn2, rqsdate, rqedate, "j");
        if (dtJudJ.Rows.Count > 0)
        {
            foreach (DataRow item in dtJudJ.Rows)
            {
                countJudJ += int.Parse(item["COUNT"].ToString());
            }
            rptJudicialJ.DataSource = dtJudJ;
            rptJudicialJ.DataBind();
        }
        dtJudD = oLawData.GetComplexList(rqk1, rqk2, rqk3, rqk4, rqn1, rqn2, rqsdate, rqedate, "d");
        if (dtJudD.Rows.Count > 0)
        {
            foreach (DataRow item in dtJudD.Rows)
            {
                countJudD += int.Parse(item["COUNT"].ToString());
            }
            rptJudicialD.DataSource = dtJudD;
            rptJudicialD.DataBind();
        }
        dtJudQ = oLawData.GetComplexList(rqk1, rqk2, rqk3, rqk4, rqn1, rqn2, rqsdate, rqedate, "q");
        if (dtJudQ.Rows.Count > 0)
        {
            foreach (DataRow item in dtJudQ.Rows)
            {
                countJudQ += int.Parse(item["COUNT"].ToString());
            }
            rptJudicialQ.DataSource = dtJudQ;
            rptJudicialQ.DataBind();
        }
        int classTotal = dtJudC.Rows.Count + dtJudJ.Rows.Count + dtJudD.Rows.Count + dtJudQ.Rows.Count;
        if (classTotal > 0)
        {
            litTitle.Text = string.Format("司法判解<span>（類別：{0}</span><span>筆數：{1}）</span>", classTotal, countJudC + countJudJ + countJudD + countJudQ);
        }
        else
        {
            litTitle.Text = string.Format("司法判解");
        }
        if (classTotal == 0) NoJudicialData.Visible = true;
    }
    //行政函釋
    protected void GetAdministrativenList()
    {
        if (rqc3 == "e") mytableA.Visible = true;
        dtE = oLawData.GetComplexList(rqk1, rqk2, rqk3, rqk4, rqn1, rqn2, rqsdate, rqedate, "e");
        if (dtE.Rows.Count > 0)
        {
            foreach (DataRow item in dtE.Rows)
            {
                countE += int.Parse(item["COUNT"].ToString());
            }
            rptAdministrativenE.DataSource = dtE;
            rptAdministrativenE.DataBind();
        }
        int classTotal = dtE.Rows.Count;
        if (classTotal > 0)
        {
            litTitleE.Text = string.Format("行政函釋<span>（類別：{0}</span><span>筆數：{1}）</span>", classTotal, countE);
        }
        else
        {
            litTitleE.Text = string.Format("行政函釋");
        }
        if (classTotal == 0) NoAdministrativenData.Visible = true;
    }
    /// <summary>
    /// 原臺北縣法規
    /// </summary>
    /// <param name="sender"></param>
    /// <param name="e"></param>
    protected void rptLegislationA_ItemDataBound(object sender, RepeaterItemEventArgs e)
    {
        if (e.Item.ItemType == ListItemType.Header)
        {
            Literal litTitle = (Literal)e.Item.FindControl("litTitle");

            litTitle.Text = string.Format("原臺北縣法規<span>（法規：{0}</span><span>條文：{1}）</span>", dtLegA.Rows.Count, SafeIO.HtmlEncode(countLegA.ToString()));
        }
        if (e.Item.ItemType == ListItemType.AlternatingItem || e.Item.ItemType == ListItemType.Item)
        {
            Literal litCount = (Literal)e.Item.FindControl("litCount");
            HyperLink hlkQuery1A = (HyperLink)e.Item.FindControl("hlkQuery1A");

            litCount.Text = SafeIO.HtmlEncode(DataBinder.Eval(e.Item.DataItem, "COUNT").ToString());
            hlkQuery1A.NavigateUrl += string.Format("{0}{1}", SafeIO.UrlEncode(DataBinder.Eval(e.Item.DataItem, "FLCODE").ToString()), querystring);
            string fei = "", rno;
            //判斷最後廢止日期
            if (!string.IsNullOrWhiteSpace(DataBinder.Eval(e.Item.DataItem, "REPEALDATE").ToString()))
            {
                if (DataBinder.Eval(e.Item.DataItem, "REPEALDATE").ToString().CompareTo(DateTime.Now.ToString("yyyyMMdd")) <= 0) fei = "<img src=\"/images/fei.gif\" border=\"0\" align=\"absmiddle\" alt=\"廢\">";
            }
            //判斷是否廢止
            else if (DataBinder.Eval(e.Item.DataItem, "LNABNDN").ToString().Trim() == "*")
            {
                fei = "<img src=\"/images/fei.gif\" border=\"0\" align=\"absmiddle\" alt=\"廢\">";
            }
            if (DataBinder.Eval(e.Item.DataItem, "RNO").ToString() != "")
            {
                rno = string.Format(" ─ {0}", DataBinder.Eval(e.Item.DataItem, "RNO").ToString());
            }
            else
            {
                rno = "";
            }
            if (DataBinder.Eval(e.Item.DataItem, "TYPENO").ToString() != "")
            {
                hlkQuery1A.Text = string.Format("{0}{1}　【{2}{3} ─ {4}{5}】", SafeIO.ToClear(fei), SafeIO.HtmlEncode(DataBinder.Eval(e.Item.DataItem, "LNNAME").ToString()), SafeIO.HtmlEncode(DataBinder.Eval(e.Item.DataItem, "TYPENO").ToString()), SafeIO.HtmlEncode(DataBinder.Eval(e.Item.DataItem, "TNUM").ToString()), SafeIO.HtmlEncode(DataBinder.Eval(e.Item.DataItem, "UNUM").ToString()), SafeIO.HtmlEncode(rno));
            }
            else
            {
                hlkQuery1A.Text = string.Format("{0}{1}", SafeIO.ToClear(fei), SafeIO.HtmlEncode(DataBinder.Eval(e.Item.DataItem, "LNNAME").ToString()));
            }
        }
    }
    /// <summary>
    /// 地方政府常用法規
    /// </summary>
    /// <param name="sender"></param>
    /// <param name="e"></param>
    protected void rptLegislationB_ItemDataBound(object sender, RepeaterItemEventArgs e)
    {
        if (e.Item.ItemType == ListItemType.Header)
        {
            Literal litTitle = (Literal)e.Item.FindControl("litTitle");

            litTitle.Text = string.Format("地方政府常用法規<span>（法規：{0}</span><span>條文：{1}）</span>", dtLegB.Rows.Count, SafeIO.HtmlEncode(countLegB.ToString()));
        }
        if (e.Item.ItemType == ListItemType.AlternatingItem || e.Item.ItemType == ListItemType.Item)
        {
            Literal litCount = (Literal)e.Item.FindControl("litCount");
            HyperLink hlkQuery1A = (HyperLink)e.Item.FindControl("hlkQuery1A");

            litCount.Text = SafeIO.HtmlEncode(DataBinder.Eval(e.Item.DataItem, "COUNT").ToString());
            hlkQuery1A.NavigateUrl += string.Format("{0}{1}", SafeIO.UrlEncode(DataBinder.Eval(e.Item.DataItem, "FLCODE").ToString()), querystring);
            string fei = "", rno;
            if (!string.IsNullOrWhiteSpace(DataBinder.Eval(e.Item.DataItem, "REPEALDATE").ToString()))
            {
                if (DataBinder.Eval(e.Item.DataItem, "REPEALDATE").ToString().CompareTo(DateTime.Now.ToString("yyyyMMdd")) <= 0) fei = "<img src=\"/images/fei.gif\" border=\"0\" align=\"absmiddle\" alt=\"廢\">";
            }
            else if (DataBinder.Eval(e.Item.DataItem, "LNABNDN").ToString().Trim() == "*")
            {
                fei = "<img src=\"/images/fei.gif\" border=\"0\" align=\"absmiddle\" alt=\"廢\">";
            }
            if (DataBinder.Eval(e.Item.DataItem, "RNO").ToString() != "")
            {
                rno = string.Format(" ─ {0}", DataBinder.Eval(e.Item.DataItem, "RNO").ToString());
            }
            else
            {
                rno = "";
            }
            if (DataBinder.Eval(e.Item.DataItem, "TYPENO").ToString() != "")
            {
                hlkQuery1A.Text = string.Format("{0}{1}　【{2}{3} ─ {4}{5}】", SafeIO.ToClear(fei), SafeIO.HtmlEncode(DataBinder.Eval(e.Item.DataItem, "LNNAME").ToString()), SafeIO.HtmlEncode(DataBinder.Eval(e.Item.DataItem, "TYPENO").ToString()), SafeIO.HtmlEncode(DataBinder.Eval(e.Item.DataItem, "TNUM").ToString()), SafeIO.HtmlEncode(DataBinder.Eval(e.Item.DataItem, "UNUM").ToString()), SafeIO.HtmlEncode(rno));
            }
            else
            {
                hlkQuery1A.Text = string.Format("{0}{1}", SafeIO.ToClear(fei), SafeIO.HtmlEncode(DataBinder.Eval(e.Item.DataItem, "LNNAME").ToString()));
            }
        }
    }
    /// <summary>
    /// 新北市政府新訂法規
    /// </summary>
    /// <param name="sender"></param>
    /// <param name="e"></param>
    protected void rptLegislationC_ItemDataBound(object sender, RepeaterItemEventArgs e)
    {
        if (e.Item.ItemType == ListItemType.Header)
        {
            Literal litTitle = (Literal)e.Item.FindControl("litTitle");

            litTitle.Text = string.Format("新北市政府新訂法規<span>（法規：{0}</span><span>條文：{1}）</span>", dtLegC.Rows.Count, SafeIO.HtmlEncode(countLegC.ToString()));
        }
        if (e.Item.ItemType == ListItemType.AlternatingItem || e.Item.ItemType == ListItemType.Item)
        {
            Literal litCount = (Literal)e.Item.FindControl("litCount");
            HyperLink hlkQuery1A = (HyperLink)e.Item.FindControl("hlkQuery1A");

            litCount.Text = SafeIO.HtmlEncode(DataBinder.Eval(e.Item.DataItem, "COUNT").ToString());
            hlkQuery1A.NavigateUrl += string.Format("{0}{1}", SafeIO.UrlEncode(DataBinder.Eval(e.Item.DataItem, "FLCODE").ToString()), querystring);
            string fei = "", rno;
            if (!string.IsNullOrWhiteSpace(DataBinder.Eval(e.Item.DataItem, "REPEALDATE").ToString()))
            {
                if (DataBinder.Eval(e.Item.DataItem, "REPEALDATE").ToString().CompareTo(DateTime.Now.ToString("yyyyMMdd")) <= 0) fei = "<img src=\"/images/fei.gif\" border=\"0\" align=\"absmiddle\" alt=\"廢\">";
            }
            else if (DataBinder.Eval(e.Item.DataItem, "LNABNDN").ToString().Trim() == "*")
            {
                fei = "<img src=\"/images/fei.gif\" border=\"0\" align=\"absmiddle\" alt=\"廢\">";
            }
            if (DataBinder.Eval(e.Item.DataItem, "RNO").ToString() != "")
            {
                rno = string.Format(" ─ {0}", DataBinder.Eval(e.Item.DataItem, "RNO").ToString());
            }
            else
            {
                rno = "";
            }
            if (DataBinder.Eval(e.Item.DataItem, "TYPENO").ToString() != "")
            {
                hlkQuery1A.Text = string.Format("{0}{1}　【{2}{3} ─ {4}{5}】", SafeIO.ToClear(fei), SafeIO.HtmlEncode(DataBinder.Eval(e.Item.DataItem, "LNNAME").ToString()), SafeIO.HtmlEncode(DataBinder.Eval(e.Item.DataItem, "TYPENO").ToString()), SafeIO.HtmlEncode(DataBinder.Eval(e.Item.DataItem, "TNUM").ToString()), SafeIO.HtmlEncode(DataBinder.Eval(e.Item.DataItem, "UNUM").ToString()), SafeIO.HtmlEncode(rno));
            }
            else
            {
                hlkQuery1A.Text = string.Format("{0}{1}", SafeIO.ToClear(fei), SafeIO.HtmlEncode(DataBinder.Eval(e.Item.DataItem, "LNNAME").ToString()));
            }
        }
    }
    /// <summary>
    /// 原鄉鎮市繼續適用法規
    /// </summary>
    /// <param name="sender"></param>
    /// <param name="e"></param>
    protected void rptLegislationD_ItemDataBound(object sender, RepeaterItemEventArgs e)
    {
        if (e.Item.ItemType == ListItemType.Header)
        {
            Literal litTitle = (Literal)e.Item.FindControl("litTitle");

            litTitle.Text = string.Format("原鄉鎮市繼續適用法規<span>（法規：{0}</span><span>條文：{1}）</span>", dtLegD.Rows.Count, SafeIO.HtmlEncode(countLegD.ToString()));
        }
        if (e.Item.ItemType == ListItemType.AlternatingItem || e.Item.ItemType == ListItemType.Item)
        {
            Literal litCount = (Literal)e.Item.FindControl("litCount");
            HyperLink hlkQuery1A = (HyperLink)e.Item.FindControl("hlkQuery1A");

            litCount.Text = SafeIO.HtmlEncode(DataBinder.Eval(e.Item.DataItem, "COUNT").ToString());
            hlkQuery1A.NavigateUrl += string.Format("{0}{1}", SafeIO.UrlEncode(DataBinder.Eval(e.Item.DataItem, "FLCODE").ToString()), querystring);
            string fei = "", rno;
            if (!string.IsNullOrWhiteSpace(DataBinder.Eval(e.Item.DataItem, "REPEALDATE").ToString()))
            {
                if (DataBinder.Eval(e.Item.DataItem, "REPEALDATE").ToString().CompareTo(DateTime.Now.ToString("yyyyMMdd")) <= 0) fei = "<img src=\"/images/fei.gif\" border=\"0\" align=\"absmiddle\" alt=\"廢\">";
            }
            else if (DataBinder.Eval(e.Item.DataItem, "LNABNDN").ToString().Trim() == "*")
            {
                fei = "<img src=\"/images/fei.gif\" border=\"0\" align=\"absmiddle\" alt=\"廢\">";
            }
            if (DataBinder.Eval(e.Item.DataItem, "RNO").ToString() != "")
            {
                rno = string.Format(" ─ {0}", DataBinder.Eval(e.Item.DataItem, "RNO").ToString());
            }
            else
            {
                rno = "";
            }
            if (DataBinder.Eval(e.Item.DataItem, "TYPENO").ToString() != "")
            {
                hlkQuery1A.Text = string.Format("{0}{1}　【{2}{3} ─ {4}{5}】", SafeIO.ToClear(fei), SafeIO.HtmlEncode(DataBinder.Eval(e.Item.DataItem, "LNNAME").ToString()), SafeIO.HtmlEncode(DataBinder.Eval(e.Item.DataItem, "TYPENO").ToString()), SafeIO.HtmlEncode(DataBinder.Eval(e.Item.DataItem, "TNUM").ToString()), SafeIO.HtmlEncode(DataBinder.Eval(e.Item.DataItem, "UNUM").ToString()), SafeIO.HtmlEncode(rno));
            }
            else
            {
                hlkQuery1A.Text = string.Format("{0}{1}", SafeIO.ToClear(fei), SafeIO.HtmlEncode(DataBinder.Eval(e.Item.DataItem, "LNNAME").ToString()));
            }
        }
    }
    protected void rptJudicialC_ItemDataBound(object sender, RepeaterItemEventArgs e)
    {
        if (e.Item.ItemType == ListItemType.AlternatingItem || e.Item.ItemType == ListItemType.Item)
        {
            Literal litCount = (Literal)e.Item.FindControl("litCount");
            HyperLink hlkQuery1A = (HyperLink)e.Item.FindControl("hlkQuery1A");

            litCount.Text = SafeIO.HtmlEncode(DataBinder.Eval(e.Item.DataItem, "COUNT").ToString());
            hlkQuery1A.NavigateUrl += string.Format("&ccode={0}{1}", SafeIO.UrlEncode(DataBinder.Eval(e.Item.DataItem, "CCODE").ToString()), querystring);
            hlkQuery1A.Text = oLawData.GetTypeName("c", "2" + DataBinder.Eval(e.Item.DataItem, "CCODE"));
        }
    }
    protected void rptJudicialJ_ItemDataBound(object sender, RepeaterItemEventArgs e)
    {
        if (e.Item.ItemType == ListItemType.AlternatingItem || e.Item.ItemType == ListItemType.Item)
        {
            Literal litCount = (Literal)e.Item.FindControl("litCount");
            HyperLink hlkQuery1A = (HyperLink)e.Item.FindControl("hlkQuery1A");

            litCount.Text = SafeIO.HtmlEncode(DataBinder.Eval(e.Item.DataItem, "COUNT").ToString());
            hlkQuery1A.NavigateUrl += string.Format("&jcode={0}{1}", SafeIO.UrlEncode(DataBinder.Eval(e.Item.DataItem, "JCODE").ToString()), querystring);
            hlkQuery1A.Text = oLawData.GetTypeName("c", "4" + DataBinder.Eval(e.Item.DataItem, "JCODE"));
        }
    }
    protected void rptJudicialD_ItemDataBound(object sender, RepeaterItemEventArgs e)
    {
        if (e.Item.ItemType == ListItemType.AlternatingItem || e.Item.ItemType == ListItemType.Item)
        {
            Literal litCount = (Literal)e.Item.FindControl("litCount");
            HyperLink hlkQuery1A = (HyperLink)e.Item.FindControl("hlkQuery1A");

            litCount.Text = SafeIO.HtmlEncode(DataBinder.Eval(e.Item.DataItem, "COUNT").ToString());
            hlkQuery1A.NavigateUrl += string.Format("&dcode={0}{1}", SafeIO.UrlEncode(DataBinder.Eval(e.Item.DataItem, "DCODE").ToString()), querystring);
            hlkQuery1A.Text = oLawData.GetTypeName("c", "5" + DataBinder.Eval(e.Item.DataItem, "DCODE"));
        }
    }
    protected void rptJudicialQ_ItemDataBound(object sender, RepeaterItemEventArgs e)
    {
        if (e.Item.ItemType == ListItemType.AlternatingItem || e.Item.ItemType == ListItemType.Item)
        {
            Literal litCount = (Literal)e.Item.FindControl("litCount");
            HyperLink hlkQuery1A = (HyperLink)e.Item.FindControl("hlkQuery1A");

            litCount.Text = SafeIO.HtmlEncode(DataBinder.Eval(e.Item.DataItem, "COUNT").ToString());
            hlkQuery1A.NavigateUrl += string.Format("&qcode={0}{1}", SafeIO.UrlEncode(DataBinder.Eval(e.Item.DataItem, "QCODE").ToString()), querystring);
            hlkQuery1A.Text = oLawData.GetTypeName("c", "6" + DataBinder.Eval(e.Item.DataItem, "QCODE"));
        }
    }
    protected void rptAdministrativenE_ItemDataBound(object sender, RepeaterItemEventArgs e)
    {
        if (e.Item.ItemType == ListItemType.AlternatingItem || e.Item.ItemType == ListItemType.Item)
        {
            Literal litCount = (Literal)e.Item.FindControl("litCount");
            HyperLink hlkQuery1A = (HyperLink)e.Item.FindControl("hlkQuery1A");

            litCount.Text = SafeIO.HtmlEncode(DataBinder.Eval(e.Item.DataItem, "COUNT").ToString());
            hlkQuery1A.NavigateUrl += string.Format("&ecode={0}{1}", SafeIO.UrlEncode(DataBinder.Eval(e.Item.DataItem, "ECODE").ToString()), querystring);
            hlkQuery1A.Text = oLawData.GetTypeName("e", DataBinder.Eval(e.Item.DataItem, "ECODE").ToString());
        }
    }
}