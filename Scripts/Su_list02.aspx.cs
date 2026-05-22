using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

public partial class Scripts_Su_list02 : System.Web.UI.Page
{
    //QueryString 參數
    public string rqk1 = "", rqk2 = "", rqk3 = "", rqk4 = "", rqn1 = "", rqn2 = "", rqeano = "", rqsdate = "", rqedate = "", rqpage = "1";
    //QueryString 連結參數
    public string querystring = "";
    //目前所在頁數
    int iCurrentPage = 1;
    //每頁筆數
    int iPageSize = 20;
    //總筆數
    int iRecordCount = 0;
    //法規資料類別
    CLawData oLawData = new CLawData();
    //相關法規資料類別
    CLawRela oLawRela = new CLawRela();

    protected void Page_Load(object sender, EventArgs e)
    {
        #region 當前路徑
        Session["Path"] = string.Format("<a href='{0}'>訴願決定書</a>&nbsp;&gt;&nbsp;<a href='{1}'>訴願決定書查詢結果</a>", "/Su_search01.aspx", (Request.RawUrl));
        #endregion

        #region 取得前頁資料
        if (Request.QueryString["K1"] != null) rqk1 = SafeIO.ToClear(Request.QueryString["K1"].ToString()).Trim();
        if (Request.QueryString["K2"] != null) rqk2 = SafeIO.ToClear(Request.QueryString["K2"].ToString()).Trim();
        if (Request.QueryString["K3"] != null) rqk3 = SafeIO.ToClear(Request.QueryString["K3"].ToString()).Trim();
        if (Request.QueryString["K4"] != null) rqk4 = SafeIO.ToClear(Request.QueryString["K4"].ToString()).Trim();
        if (Request.QueryString["N1"] != null) rqn1 = SafeIO.ToClear(Request.QueryString["N1"].ToString()).Trim();
        if (Request.QueryString["N2"] != null) rqn2 = SafeIO.ToClear(Request.QueryString["N2"].ToString()).Trim();
        if (Request.QueryString["EANO"] != null) rqeano = SafeIO.ToClear(Request.QueryString["EANO"].ToString()).Trim();
        if (Request.QueryString["sdate"] != null) rqsdate = SafeIO.ToClear(Request.QueryString["sdate"].ToString()).Trim();
        if (Request.QueryString["edate"] != null) rqedate = SafeIO.ToClear(Request.QueryString["edate"].ToString()).Trim();
        if (Request.QueryString["page"] != null) rqpage = SafeIO.ToClear(Request.QueryString["page"].ToString()).Trim();
        #endregion

        #region 檢查資料
        string alert = "";
        if (!Validation.submitForm(rqk1, ref alert)) Server.TransferErrPage(alert);
        if (!Validation.submitForm(rqk2, ref alert)) Server.TransferErrPage(alert);
        if (!Validation.submitForm(rqk3, ref alert)) Server.TransferErrPage(alert);
        if (!Validation.submitForm(rqk4, ref alert)) Server.TransferErrPage(alert);
        if (!Validation.submitForm(rqn1, ref alert)) Server.TransferErrPage(alert);
        if (!Validation.submitForm(rqn2, ref alert)) Server.TransferErrPage(alert);
        if (!Validation.submitForm(rqeano, ref alert)) Server.TransferErrPage(alert);
        if (!Validation.check_date(rqsdate, rqedate)) Server.TransferErrPage("輸入日期期間錯誤！請檢查後重新輸入...");
        if (!int.TryParse(rqpage, out iCurrentPage)) Server.TransferErrPage("輸入資料有誤，請重新輸入！");
        #endregion

        if (!IsPostBack)
        {
            QueryString();
            printer.PageUrl = Request.Url.Query;
            printer.PrintType = printerType.Su_list02;
            GetDataList();
            BoundPager(ref Su_list02pager);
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
        if (rqsdate != "") querystring += string.Format("&startdate={0}", SafeIO.UrlEncode(rqsdate));
        if (rqedate != "") querystring += string.Format("&enddate={0}", SafeIO.UrlEncode(rqedate));
    }
    protected void GetDataList()
    {
        iRecordCount = oLawData.GetAppealCount(rqk1, rqk2, rqk3, rqk4, rqn1, rqn2, rqeano, rqsdate, rqedate);
        if (iRecordCount > 0)
        {
            rptAppeal.DataSource = oLawData.GetAppealList(rqk1, rqk2, rqk3, rqk4, rqn1, rqn2, rqeano, rqsdate, rqedate, iCurrentPage, iPageSize);
            rptAppeal.DataBind();
        }
        else
        {

        }
    }
    protected void BoundPager(ref ASP.controls_su_list02pager_ascx Pager)
    {
        if (Pager == null) return;
        Pager.BindPager(iPageSize, iRecordCount, iCurrentPage);
    }
    protected void rptAppeal_ItemDataBound(object sender, RepeaterItemEventArgs e)
    {
        if (e.Item.ItemType == ListItemType.AlternatingItem || e.Item.ItemType == ListItemType.Item)
        {
            Literal litRowNo = (Literal)e.Item.FindControl("litRowNo");
            Literal litEDATE = (Literal)e.Item.FindControl("litEDATE");
            HyperLink hlkEDATA = (HyperLink)e.Item.FindControl("hlkEDATA");
            Image imgFPE = (Image)e.Item.FindControl("imgFPE");
            Literal litEANO = (Literal)e.Item.FindControl("litEANO");

            litRowNo.Text = SafeIO.HtmlEncode(DataBinder.Eval(e.Item.DataItem, "RowNo").ToString());
            litEDATE.Text = SafeIO.HtmlEncode(DataBinder.Eval(e.Item.DataItem, "EDATE").ToString().ToShortCDate("."));
            hlkEDATA.Text = SafeIO.HtmlEncode(DataBinder.Eval(e.Item.DataItem, "EDATA").ToString()).ToHighlight(rqk1).ToHighlight(rqk2).ToHighlight(rqk3).ToHighlight(rqk4);
            hlkEDATA.NavigateUrl = string.Format("/Scripts/Su_contents03.aspx?NO={0}&ecode={1}&ecase={2}&eno={3}{4}&EANO={5}&EDATE={6}", SafeIO.UrlEncode("3"), SafeIO.UrlEncode(DataBinder.Eval(e.Item.DataItem, "ECODE").ToString()), SafeIO.UrlEncode(DataBinder.Eval(e.Item.DataItem, "ECASE").ToString()), SafeIO.UrlEncode(DataBinder.Eval(e.Item.DataItem, "ENO").ToString()), querystring, SafeIO.UrlEncode(DataBinder.Eval(e.Item.DataItem, "EANO").ToString()), SafeIO.UrlEncode(DataBinder.Eval(e.Item.DataItem, "EDATE").ToString()));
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
            litEANO.Text = SafeIO.HtmlEncode(DataBinder.Eval(e.Item.DataItem, "EANO").ToString());
        }
    }
}