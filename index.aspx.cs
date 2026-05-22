using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

public partial class index : System.Web.UI.Page
{
    //QueryString 參數
    public string rqtype = "", rqpage = "1";
    //目前所在頁數
    int iCurrentPage = 1;
    //每頁筆數
    int iPageSize = 10;
    //總筆數
    int iRecordCount = 0;
    //中文通報類別
    CNews oNews = new CNews();

    protected void Page_Load(object sender, EventArgs e)
    {
        //OffLineS
        //OffLineE

        #region 取得前頁資料
        if (Request.QueryString["type"] != null) rqtype = SafeIO.ToClear(Request.QueryString["type"].ToString()).Trim().ToLower();
        if (Request.QueryString["page"] != null) rqpage = SafeIO.ToClear(Request.QueryString["page"].ToString()).Trim();
        #endregion

        #region 檢查資料
        if (rqtype.Length > 1) Server.TransferErrPage("法規類別不存在，請重新查詢！");
        if (!int.TryParse(rqpage, out iCurrentPage)) Server.TransferErrPage("輸入資料有誤，請重新輸入！");
        #endregion

        #region 當前路徑
        Session["Path"] = string.Format("<a href='{0}'>法規動態</a>", SafeIO.Verify_SQLString(Request.RawUrl));
        #endregion

        if (!IsPostBack)
        {
            printer.PageUrl = Request.Url.Query;
            printer.PrintType = printerType.NEWSLIST;
            GetDataList();
        }
    }
    protected void GetDataList()
    {
        if (rqtype == "") hlkRSS.Visible = true;
        iRecordCount = oNews.GetNewsCount(rqtype);
        if (oNews.GetNewsCount("d") > 0) ld.Visible = true;
        if (iRecordCount > 0)
        {
            rptNews.DataSource = oNews.GetNewsList(rqtype, iCurrentPage, iPageSize);
            rptNews.DataBind();
        }
        else
        {
            pnlNoData.Visible = true;
        }
    }
    protected void BoundPager(ref controls_pager Pager)
    {
        if (Pager == null) return;
        Pager.BindPager(iPageSize, iRecordCount, iCurrentPage);
    }
    protected void rptNews_ItemDataBound(object sender, RepeaterItemEventArgs e)
    {
       controls_pager PagerButtom = (controls_pager)e.Item.FindControl("pager");
        BoundPager(ref PagerButtom);
      
        if (e.Item.ItemType == ListItemType.AlternatingItem || e.Item.ItemType == ListItemType.Item)
        {
            Literal litPOSTDATE = (Literal)e.Item.FindControl("litPOSTDATE");
            Literal litCLASS = (Literal)e.Item.FindControl("litCLASS");
            Image imgFID = (Image)e.Item.FindControl("imgFID");
            HyperLink hlkMSGID = (HyperLink)e.Item.FindControl("hlkMSGID");

            litPOSTDATE.Text = SafeIO.HtmlEncode(DataBinder.Eval(e.Item.DataItem, "POSTDATE").ToString()).ADDateSplit(".");
            litCLASS.Text = oNews.getClass(SafeIO.HtmlEncode(DataBinder.Eval(e.Item.DataItem, "CLASS").ToString().Trim()));
            if (!String.IsNullOrEmpty(DataBinder.Eval(e.Item.DataItem, "FID").ToString()))
            {
                imgFID.ImageUrl = "/images/file.gif";
				imgFID.AlternateText = "附件檔案";
            }
            else
            {
                imgFID.Visible = false;
            }
            hlkMSGID.NavigateUrl += SafeIO.UrlEncode(DataBinder.Eval(e.Item.DataItem, "MSGID").ToString());
            if (DataBinder.Eval(e.Item.DataItem, "CHECKERR").ToString().Trim() == "1") hlkMSGID.Text += "<img src=\"/images/checkerr.gif\" border=\"0\" align=\"absmiddle\" alt=\"勘誤\">";
            hlkMSGID.Text += SafeIO.HtmlEncode(DataBinder.Eval(e.Item.DataItem, "ABSTRACT").ToString());
            if (DataBinder.Eval(e.Item.DataItem, "CLASS").ToString().Trim() == "s") hlkMSGID.Text += SafeIO.UrlEncode(string.Format("(預告終止日{0})", DataBinder.Eval(e.Item.DataItem, "MSGID").ToString().ADDateSplit(".")));
        }
    }
}