using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.HtmlControls;
using System.Web.UI.WebControls;

public partial class Scripts_FLAWDOC02_Search : System.Web.UI.Page
{
    //QueryString 參數
    public string rqrtype = "", rqccode = "", rqjcode = "", rqdcode = "", rqqcode = "", rqecode = "", rqk1 = "", rqk2 = "", rqk3 = "", rqk4 = "", rqn1 = "", rqn2 = "", rqsdate = "", rqedate = "", rqpage = "1";
    //目前所在頁數
    int iCurrentPage = 1;
    //每頁筆數
    int iPageSize = 20;
    //總筆數
    int iRecordCount = 0;
    //Repeater暫存lsid
    string strTmpLsid = "";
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
        if (Request.QueryString["rtype"] != null) rqrtype = SafeIO.ToClear(Request.QueryString["rtype"].ToString()).Trim().ToUpper();
        if (Request.QueryString["ccode"] != null) rqccode = SafeIO.ToClear(Request.QueryString["ccode"].ToString()).Trim().ToUpper();
        if (Request.QueryString["jcode"] != null) rqjcode = SafeIO.ToClear(Request.QueryString["jcode"].ToString()).Trim().ToUpper();
        if (Request.QueryString["dcode"] != null) rqdcode = SafeIO.ToClear(Request.QueryString["dcode"].ToString()).Trim().ToUpper();
        if (Request.QueryString["qcode"] != null) rqqcode = SafeIO.ToClear(Request.QueryString["qcode"].ToString()).Trim().ToUpper();
        if (Request.QueryString["ecode"] != null) rqecode = SafeIO.ToClear(Request.QueryString["ecode"].ToString()).Trim().ToUpper();
        if (Request.QueryString["K1"] != null) rqk1 = SafeIO.ToClear(Request.QueryString["K1"].ToString()).Trim();
        if (Request.QueryString["K2"] != null) rqk2 = SafeIO.ToClear(Request.QueryString["K2"].ToString()).Trim();
        if (Request.QueryString["K3"] != null) rqk3 = SafeIO.ToClear(Request.QueryString["K3"].ToString()).Trim();
        if (Request.QueryString["K4"] != null) rqk4 = SafeIO.ToClear(Request.QueryString["K4"].ToString()).Trim();
        if (Request.QueryString["N1"] != null) rqn1 = SafeIO.ToClear(Request.QueryString["N1"].ToString()).Trim();
        if (Request.QueryString["N2"] != null) rqn2 = SafeIO.ToClear(Request.QueryString["N2"].ToString()).Trim();
        if (Request.QueryString["sdate"] != null) rqsdate = SafeIO.ToClear(Request.QueryString["sdate"].ToString()).Trim();
        if (Request.QueryString["edate"] != null) rqedate = SafeIO.ToClear(Request.QueryString["edate"].ToString()).Trim();
        if (Request.QueryString["page"] != null) rqpage = SafeIO.ToClear(Request.QueryString["page"].ToString()).Trim();
        #endregion

        #region 檢查資料
        if (rqrtype != "C" && rqrtype != "J" && rqrtype != "D" && rqrtype != "Q" && rqrtype != "E" && rqrtype != "L" && rqrtype != "H" && rqrtype != "S") Server.TransferErrPage();
        if (rqccode.Length > 1) Server.TransferErrPage();
        if (rqjcode.Length > 1) Server.TransferErrPage();
        if (rqdcode.Length > 1) Server.TransferErrPage();
        if (rqqcode.Length > 1) Server.TransferErrPage();
        if (rqecode.Length > 6) Server.TransferErrPage();
        string alert = "";
        if (!Validation.submitForm(rqk1, ref alert)) Server.TransferErrPage(alert);
        if (!Validation.submitForm(rqk2, ref alert)) Server.TransferErrPage(alert);
        if (!Validation.submitForm(rqk3, ref alert)) Server.TransferErrPage(alert);
        if (!Validation.submitForm(rqk4, ref alert)) Server.TransferErrPage(alert);
        if (!Validation.submitForm(rqn1, ref alert)) Server.TransferErrPage(alert);
        if (!Validation.submitForm(rqn2, ref alert)) Server.TransferErrPage(alert);
        if (!Validation.check_date(rqsdate, rqedate)) Server.TransferErrPage("輸入日期期間錯誤！請檢查後重新輸入...");
        if (!int.TryParse(rqpage, out iCurrentPage)) Server.TransferErrPage("輸入資料有誤，請重新輸入！");
        #endregion

        if (!IsPostBack)
        {
            printer.PageUrl = Request.Url.Query;
            printer.PrintType = printerType.FLAWDOC02_Search;
            GetDataList();
        }
    }
    protected void GetDataList()
    {
        switch (rqrtype)
        {
            case "C":
                iRecordCount = oLawRela.GetCLawRelaDataCount(rqccode, rqk1, rqk2, rqk3, rqk4, rqn1, rqn2, rqsdate, rqedate);
                if (iRecordCount > 0)
                {
                    DataTable dtC = oLawRela.GetCLawRelaData(rqccode, rqk1, rqk2, rqk3, rqk4, rqn1, rqn2, rqsdate, rqedate, iCurrentPage, iPageSize);
                    rptC.DataSource = dtC;
                    rptC.DataBind();
                }
                break;
            case "J":
                iRecordCount = oLawRela.GetJLawRelaDataCount(rqjcode, rqk1, rqk2, rqk3, rqk4, rqn1, rqn2, rqsdate, rqedate);
                if (iRecordCount > 0)
                {
                    DataTable dtJ = oLawRela.GetJLawRelaData(rqjcode, rqk1, rqk2, rqk3, rqk4, rqn1, rqn2, rqsdate, rqedate, iCurrentPage, iPageSize);
                    rptJ.DataSource = dtJ;
                    rptJ.DataBind();
                }
                break;
            case "D":
                iRecordCount = oLawRela.GetDLawRelaDataCount(rqdcode, rqk1, rqk2, rqk3, rqk4, rqn1, rqn2, rqsdate, rqedate);
                if (iRecordCount > 0)
                {
                    DataTable dtD = oLawRela.GetDLawRelaData(rqdcode, rqk1, rqk2, rqk3, rqk4, rqn1, rqn2, rqsdate, rqedate, iCurrentPage, iPageSize);
                    rptD.DataSource = dtD;
                    rptD.DataBind();
                }
                break;
            case "Q":
                iRecordCount = oLawRela.GetQLawRelaDataCount(rqqcode, rqk1, rqk2, rqk3, rqk4, rqn1, rqn2, rqsdate, rqedate);
                if (iRecordCount > 0)
                {
                    DataTable dtQ = oLawRela.GetQLawRelaData(rqqcode, rqk1, rqk2, rqk3, rqk4, rqn1, rqn2, rqsdate, rqedate, iCurrentPage, iPageSize);
                    rptQ.DataSource = dtQ;
                    rptQ.DataBind();
                }
                break;
            case "E":
                iRecordCount = oLawRela.GetELawRelaDataCount(rqecode, rqk1, rqk2, rqk3, rqk4, rqn1, rqn2, rqsdate, rqedate);
                if (iRecordCount > 0)
                {
                    DataTable dtE = oLawRela.GetELawRelaData(rqecode, rqk1, rqk2, rqk3, rqk4, rqn1, rqn2, rqsdate, rqedate, iCurrentPage, iPageSize);
                    rptE.DataSource = dtE;
                    rptE.DataBind();
                }
                break;
        }
    }
    protected void BoundPager(ref controls_pagerFLAWDOC02_SearchTop Pager)
    {
        if (Pager == null) return;
        Pager.BindPager(iPageSize, iRecordCount, iCurrentPage);
    }
    protected void BoundPagerButtom(ref controls_pagerFLAWDOC02_SearchButtom Pager)
    {
        if (Pager == null) return;
        Pager.BindPager(iPageSize, iRecordCount, iCurrentPage);
    }
    protected void rptC_ItemDataBound(object sender, RepeaterItemEventArgs e)
    {
        if (e.Item.ItemType == ListItemType.Header)
        {
            controls_pagerFLAWDOC02_SearchTop pagerFLAWDOC02_SearchTop = (controls_pagerFLAWDOC02_SearchTop)e.Item.FindControl("pagerFLAWDOC02_SearchTop");
            BoundPager(ref pagerFLAWDOC02_SearchTop);
        }
        if (e.Item.ItemType == ListItemType.AlternatingItem || e.Item.ItemType == ListItemType.Item)
        {
            Literal litRowNo = (Literal)e.Item.FindControl("litRowNo");
            HyperLink hlkTitle = (HyperLink)e.Item.FindControl("hlkTitle");
            HtmlTableRow trCDATA = (HtmlTableRow)e.Item.FindControl("trCDATA");
            Literal litCDATA = (Literal)e.Item.FindControl("litCDATA");

            litRowNo.Text = SafeIO.HtmlEncode(DataBinder.Eval(e.Item.DataItem, "RowNo").ToString());
            if (DataBinder.Eval(e.Item.DataItem, "CUNUSE").ToString().Trim() == "*") hlkTitle.Text = "<img src=\"/images/Fei.gif\" align=\"absmiddle\" border=\"0\" alt=\"廢\">";
            hlkTitle.Text += string.Format("{0}字第 {1} 號", SafeIO.HtmlEncode(DataBinder.Eval(e.Item.DataItem, "CCASE").ToString()), SafeIO.HtmlEncode(DataBinder.Eval(e.Item.DataItem, "CNO").ToString()));
            hlkTitle.NavigateUrl = string.Format("FLAWDOC03.aspx?rtype={0}&ccode={1}&cno={2}", SafeIO.UrlEncode(rqrtype), SafeIO.UrlEncode(DataBinder.Eval(e.Item.DataItem, "CCODE").ToString().Trim()), SafeIO.UrlEncode(DataBinder.Eval(e.Item.DataItem, "CNO").ToString().Trim()));
            if (string.IsNullOrWhiteSpace(DataBinder.Eval(e.Item.DataItem, "CDATA").ToString().Trim())) trCDATA.Visible = false;
            litCDATA.Text = SafeIO.HtmlEncode(DataBinder.Eval(e.Item.DataItem, "CDATA").ToString()).ToPRE();
        }
        if (e.Item.ItemType == ListItemType.Footer)
        {
            controls_pagerFLAWDOC02_SearchButtom pagerFLAWDOC02_SearchButtom = (controls_pagerFLAWDOC02_SearchButtom)e.Item.FindControl("pagerFLAWDOC02_SearchButtom");
            BoundPagerButtom(ref pagerFLAWDOC02_SearchButtom);
        }
    }
    protected void rptJ_ItemDataBound(object sender, RepeaterItemEventArgs e)
    {
        if (e.Item.ItemType == ListItemType.Header)
        {
            controls_pagerFLAWDOC02_SearchTop pagerFLAWDOC02_SearchTop = (controls_pagerFLAWDOC02_SearchTop)e.Item.FindControl("pagerFLAWDOC02_SearchTop");
            BoundPager(ref pagerFLAWDOC02_SearchTop);
        }
        if (e.Item.ItemType == ListItemType.AlternatingItem || e.Item.ItemType == ListItemType.Item)
        {
            Literal litRowNo = (Literal)e.Item.FindControl("litRowNo");
            HyperLink hlkTitle = (HyperLink)e.Item.FindControl("hlkTitle");
            HtmlTableRow trJDATA = (HtmlTableRow)e.Item.FindControl("trJDATA");
            Literal litJDATA = (Literal)e.Item.FindControl("litJDATA");

            litRowNo.Text = SafeIO.HtmlEncode(DataBinder.Eval(e.Item.DataItem, "RowNo").ToString());
            if (DataBinder.Eval(e.Item.DataItem, "JUNUSE").ToString().Trim() == "*") hlkTitle.Text = "<img src=\"/images/Fei.gif\" align=\"absmiddle\" border=\"0\" alt=\"廢\">";
            hlkTitle.Text += string.Format("{0}年{1}字第 {2} 號", SafeIO.HtmlEncode(DataBinder.Eval(e.Item.DataItem, "JYEAR").ToString().Trim()), SafeIO.HtmlEncode(DataBinder.Eval(e.Item.DataItem, "JCASE").ToString().Trim()), SafeIO.HtmlEncode(DataBinder.Eval(e.Item.DataItem, "JNO").ToString().Trim()));
            if (DataBinder.Eval(e.Item.DataItem, "JCODE").ToString().Trim() == "A" || DataBinder.Eval(e.Item.DataItem, "JCODE").ToString().Trim() == "B" || DataBinder.Eval(e.Item.DataItem, "JCODE").ToString().Trim() == "E")
            {
                hlkTitle.NavigateUrl = string.Format("FLAWDOC03.aspx?rtype={0}&jcode={1}&jyear={2}&jcase={3}&jno={4}&jnumber={5}", SafeIO.UrlEncode(rqrtype + "1"), SafeIO.UrlEncode(DataBinder.Eval(e.Item.DataItem, "JCODE").ToString().Trim()), SafeIO.UrlEncode(DataBinder.Eval(e.Item.DataItem, "JYEAR").ToString().Trim()), SafeIO.UrlEncode(DataBinder.Eval(e.Item.DataItem, "JCASE").ToString().Trim()), SafeIO.UrlEncode(DataBinder.Eval(e.Item.DataItem, "JNO").ToString().Trim()), SafeIO.UrlEncode(DataBinder.Eval(e.Item.DataItem, "JNUMBER").ToString().Trim()));
            }
            else
            {
                hlkTitle.NavigateUrl = string.Format("FLAWDOC03.aspx?rtype={0}&jcode={1}&jyear={2}&jcase={3}&jno={4}&jnumber={5}", SafeIO.UrlEncode(rqrtype + "2"), SafeIO.UrlEncode(DataBinder.Eval(e.Item.DataItem, "JCODE").ToString().Trim()), SafeIO.UrlEncode(DataBinder.Eval(e.Item.DataItem, "JYEAR").ToString().Trim()), SafeIO.UrlEncode(DataBinder.Eval(e.Item.DataItem, "JCASE").ToString().Trim()), SafeIO.UrlEncode(DataBinder.Eval(e.Item.DataItem, "JNO").ToString().Trim()), SafeIO.UrlEncode(DataBinder.Eval(e.Item.DataItem, "JNUMBER").ToString().Trim()));
            }
            if (string.IsNullOrWhiteSpace(DataBinder.Eval(e.Item.DataItem, "JDATA").ToString().Trim())) trJDATA.Visible = false;
            litJDATA.Text = SafeIO.HtmlEncode(DataBinder.Eval(e.Item.DataItem, "JDATA").ToString()).ToPRE();
        }
        if (e.Item.ItemType == ListItemType.Footer)
        {
            controls_pagerFLAWDOC02_SearchButtom pagerFLAWDOC02_SearchButtom = (controls_pagerFLAWDOC02_SearchButtom)e.Item.FindControl("pagerFLAWDOC02_SearchButtom");
            BoundPagerButtom(ref pagerFLAWDOC02_SearchButtom);
        }
    }
    protected void rptD_ItemDataBound(object sender, RepeaterItemEventArgs e)
    {
        if (e.Item.ItemType == ListItemType.Header)
        {
            controls_pagerFLAWDOC02_SearchTop pagerFLAWDOC02_SearchTop = (controls_pagerFLAWDOC02_SearchTop)e.Item.FindControl("pagerFLAWDOC02_SearchTop");
            BoundPager(ref pagerFLAWDOC02_SearchTop);
        }
        if (e.Item.ItemType == ListItemType.AlternatingItem || e.Item.ItemType == ListItemType.Item)
        {
            Literal litRowNo = (Literal)e.Item.FindControl("litRowNo");
            HyperLink hlkTitle = (HyperLink)e.Item.FindControl("hlkTitle");
            HtmlTableRow trDDATA = (HtmlTableRow)e.Item.FindControl("trDDATA");
            Literal litDDATA = (Literal)e.Item.FindControl("litDDATA");

            litRowNo.Text = SafeIO.HtmlEncode(DataBinder.Eval(e.Item.DataItem, "RowNo").ToString());
            if (DataBinder.Eval(e.Item.DataItem, "DUNUSE").ToString().Trim() == "*") hlkTitle.Text = "<img src=\"/images/Fei.gif\" align=\"absmiddle\" border=\"0\" alt=\"廢\">";
            hlkTitle.Text += string.Format("{0}", SafeIO.HtmlEncode(DataBinder.Eval(e.Item.DataItem, "DMEETING").ToString()));
            hlkTitle.NavigateUrl = string.Format("FLAWDOC03.aspx?rtype={0}&dcode={1}&ddate={2}&dno={3}", SafeIO.UrlEncode(rqrtype), SafeIO.UrlEncode(DataBinder.Eval(e.Item.DataItem, "DCODE").ToString().Trim()), SafeIO.UrlEncode(DataBinder.Eval(e.Item.DataItem, "DDATE").ToString().Trim()), SafeIO.UrlEncode(DataBinder.Eval(e.Item.DataItem, "DNO").ToString().Trim()));
            if (string.IsNullOrWhiteSpace(DataBinder.Eval(e.Item.DataItem, "DDATA").ToString().Trim())) trDDATA.Visible = false;
            litDDATA.Text = SafeIO.HtmlEncode(DataBinder.Eval(e.Item.DataItem, "DDATA").ToString()).ToPRE();
        }
        if (e.Item.ItemType == ListItemType.Footer)
        {
            controls_pagerFLAWDOC02_SearchButtom pagerFLAWDOC02_SearchButtom = (controls_pagerFLAWDOC02_SearchButtom)e.Item.FindControl("pagerFLAWDOC02_SearchButtom");
            BoundPagerButtom(ref pagerFLAWDOC02_SearchButtom);
        }
    }
    protected void rptQ_ItemDataBound(object sender, RepeaterItemEventArgs e)
    {
        if (e.Item.ItemType == ListItemType.Header)
        {
            controls_pagerFLAWDOC02_SearchTop pagerFLAWDOC02_SearchTop = (controls_pagerFLAWDOC02_SearchTop)e.Item.FindControl("pagerFLAWDOC02_SearchTop");
            BoundPager(ref pagerFLAWDOC02_SearchTop);
        }
        if (e.Item.ItemType == ListItemType.AlternatingItem || e.Item.ItemType == ListItemType.Item)
        {
            Literal litRowNo = (Literal)e.Item.FindControl("litRowNo");
            HyperLink hlkTitle = (HyperLink)e.Item.FindControl("hlkTitle");
            HtmlTableRow trQDATA = (HtmlTableRow)e.Item.FindControl("trQDATA");
            Literal litQDATA = (Literal)e.Item.FindControl("litQDATA");

            litRowNo.Text = SafeIO.HtmlEncode(DataBinder.Eval(e.Item.DataItem, "RowNo").ToString());
            string strQWORD = DataBinder.Eval(e.Item.DataItem, "QWORD").ToString().Trim();

            if (DataBinder.Eval(e.Item.DataItem, "QUNUSE").ToString().Trim() == "*") hlkTitle.Text = "<img src=\"/images/Fei.gif\" align=\"absmiddle\" border=\"0\" alt=\"廢\">";
            if (strQWORD.Length > 0)
                hlkTitle.Text += SafeIO.HtmlEncode(strQWORD);
            else
                hlkTitle.Text += SafeIO.HtmlEncode(DataBinder.Eval(e.Item.DataItem, "QDATE").ToString().ToFullCDate()) + SafeIO.HtmlEncode(DataBinder.Eval(e.Item.DataItem, "QUNIT").ToString());

            hlkTitle.NavigateUrl = string.Format("FLAWDOC03.aspx?rtype={0}&QCODE={1}&QDATE={2}&QNO={3}", SafeIO.UrlEncode(rqrtype), SafeIO.UrlEncode(DataBinder.Eval(e.Item.DataItem, "QCODE").ToString().Trim()), SafeIO.UrlEncode(DataBinder.Eval(e.Item.DataItem, "QDATE").ToString().Trim()), SafeIO.UrlEncode(DataBinder.Eval(e.Item.DataItem, "QNO").ToString().Trim()));
            if (string.IsNullOrWhiteSpace(DataBinder.Eval(e.Item.DataItem, "QDATA").ToString().Trim())) trQDATA.Visible = false;
            litQDATA.Text = SafeIO.HtmlEncode(DataBinder.Eval(e.Item.DataItem, "QDATA").ToString()).ToPRE();
        }
        if (e.Item.ItemType == ListItemType.Footer)
        {
            controls_pagerFLAWDOC02_SearchButtom pagerFLAWDOC02_SearchButtom = (controls_pagerFLAWDOC02_SearchButtom)e.Item.FindControl("pagerFLAWDOC02_SearchButtom");
            BoundPagerButtom(ref pagerFLAWDOC02_SearchButtom);
        }
    }
    protected void rptE_ItemDataBound(object sender, RepeaterItemEventArgs e)
    {
        if (e.Item.ItemType == ListItemType.Header)
        {
            controls_pagerFLAWDOC02_SearchTop pagerFLAWDOC02_SearchTop = (controls_pagerFLAWDOC02_SearchTop)e.Item.FindControl("pagerFLAWDOC02_SearchTop");
            BoundPager(ref pagerFLAWDOC02_SearchTop);
        }
        if (e.Item.ItemType == ListItemType.AlternatingItem || e.Item.ItemType == ListItemType.Item)
        {
            Literal litRowNo = (Literal)e.Item.FindControl("litRowNo");
            HyperLink hlkTitle = (HyperLink)e.Item.FindControl("hlkTitle");
            Image imgFPE = (Image)e.Item.FindControl("imgFPE");
            HtmlTableRow trEDATA = (HtmlTableRow)e.Item.FindControl("trEDATA");
            Literal litEDATA = (Literal)e.Item.FindControl("litEDATA");

            litRowNo.Text = SafeIO.HtmlEncode(DataBinder.Eval(e.Item.DataItem, "RowNo").ToString());
            if (DataBinder.Eval(e.Item.DataItem, "EUNUSE").ToString().Trim() == "*") hlkTitle.Text = "<img src=\"/images/Fei.gif\" align=\"absmiddle\" border=\"0\" alt=\"廢\">";
            hlkTitle.Text += string.Format("{0}字第 {1} 號", SafeIO.HtmlEncode(DataBinder.Eval(e.Item.DataItem, "ECASE").ToString()), SafeIO.HtmlEncode(DataBinder.Eval(e.Item.DataItem, "ENO").ToString()));
            hlkTitle.NavigateUrl = string.Format("FLAWDOC03.aspx?rtype={0}&ecode={1}&ecase={2}&eno={3}", SafeIO.UrlEncode(rqrtype), SafeIO.UrlEncode(DataBinder.Eval(e.Item.DataItem, "ECODE").ToString().Trim()), SafeIO.UrlEncode(DataBinder.Eval(e.Item.DataItem, "ECASE").ToString().Trim()), SafeIO.UrlEncode(DataBinder.Eval(e.Item.DataItem, "ENO").ToString().Trim()));
            if (oLawRela.HasFPEFile(DataBinder.Eval(e.Item.DataItem, "ECODE").ToString().Trim(), DataBinder.Eval(e.Item.DataItem, "ENO").ToString().Trim()))
            {
                imgFPE.ImageUrl = "/images/file.gif";
                imgFPE.ImageAlign = ImageAlign.Middle;
                imgFPE.AlternateText = "附件檔案";
            }
            else
            {
                imgFPE.Visible = false;
            }
            if (string.IsNullOrWhiteSpace(DataBinder.Eval(e.Item.DataItem, "EDATA").ToString().Trim())) trEDATA.Visible = false;
            litEDATA.Text = SafeIO.HtmlEncode(DataBinder.Eval(e.Item.DataItem, "EDATA").ToString()).ToPRE();
        }
        if (e.Item.ItemType == ListItemType.Footer)
        {
            controls_pagerFLAWDOC02_SearchButtom pagerFLAWDOC02_SearchButtom = (controls_pagerFLAWDOC02_SearchButtom)e.Item.FindControl("pagerFLAWDOC02_SearchButtom");
            BoundPagerButtom(ref pagerFLAWDOC02_SearchButtom);
        }
    }
}