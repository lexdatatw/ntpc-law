using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

public partial class Scripts_FLAWQRY03 : System.Web.UI.Page
{
    //QueryString 參數
    public string rqfname = "", rqk1 = "", rqk2 = "", rqk3 = "", rqk4 = "", rqn1 = "", rqn2 = "", rqsdate = "", rqedate = "";
    public string lsid = "";
    //QueryString 連結參數
    public string querystring = "";
    //法規資料類別
    CLawData oLawData = new CLawData();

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
        if (Request.QueryString["fname"] != null) rqfname = SafeIO.ToClear(Request.QueryString["fname"].ToString()).Trim().ToUpper();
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
        if (rqfname.Length != 8 && rqfname.Length != 9) Server.TransferErrPage();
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
            QueryString();
            printer.PageUrl = Request.Url.Query.Replace("fname=", "fcode=");
            printer.PrintType = printerType.LAW;
            GetDataList();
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
    protected void GetDataList()
    {
        if (rqfname.Length == 9)
            lsid = rqfname.Substring(1, 8);
        else if (rqfname.Length == 8)
            lsid = rqfname;
        lawheader.LSID = lsid;
        DataTable dt = oLawData.GetLawContentBySearch(lsid, rqk1, rqk2, rqk3, rqk4);
        if (dt.Rows.Count > 0)
        {
            rptList.DataSource = dt;
            rptList.DataBind();
        }
        else
        {
            Server.TransferErrPage("查無資料，請重新設定查詢條件！");
        }
    }
    protected void rptList_ItemDataBound(object sender, RepeaterItemEventArgs e)
    {
        if (e.Item.ItemType == ListItemType.AlternatingItem || e.Item.ItemType == ListItemType.Item)
        {
            HyperLink hlkFLAWDOC01 = (HyperLink)e.Item.FindControl("hlkFLAWDOC01");
            Literal litFile = (Literal)e.Item.FindControl("litFile");
            Literal litFLDATA = (Literal)e.Item.FindControl("litFLDATA");
            Literal litFplaFull = (Literal)e.Item.FindControl("litFplaFull");

            hlkFLAWDOC01.NavigateUrl = string.Format("FLAWDOC01.aspx?fcode={0}&flno={1}{2}", SafeIO.UrlEncode(lsid), SafeIO.UrlEncode(DataBinder.Eval(e.Item.DataItem, "FLNO").ToString()), querystring);
            hlkFLAWDOC01.Text = SafeIO.HtmlEncode(SafeIO.HtmlDecode(SafeIO.ToClear(oLawData.GetLawNo(DataBinder.Eval(e.Item.DataItem, "FLNO").ToString(), lawheader.isCommand))));
            if (oLawData.HasFlnoFile(lsid, DataBinder.Eval(e.Item.DataItem, "FLNO").ToString())) litFile.Text = "<img src=\"/images/file.gif\" align=\"middle\" alt=\"附件檔案\" />";
            string isFull = oLawData.GetLawContentFull(lsid, SafeIO.HtmlEncode(DataBinder.Eval(e.Item.DataItem, "FLNO").ToString()));
            if (isFull != "")
            {
                litFplaFull.Text = "<div style='color:red;'>（因條文排版無法完整呈現內容，請詳閱<a href='../Download.ashx?pfid=" + SafeIO.ToClear(isFull) + "'>完整條文</a>檔案）</div>";
            }
            litFLDATA.Text = oLawData.GetFilterLawContent(SafeIO.HtmlEncode(DataBinder.Eval(e.Item.DataItem, "FLDATA").ToString())).ToHighlight(rqk1).ToHighlight(rqk2).ToHighlight(rqk3).ToHighlight(rqk4);
        }
    }
}