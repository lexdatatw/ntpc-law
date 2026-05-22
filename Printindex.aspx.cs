using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

public partial class Printindex : System.Web.UI.Page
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
        Response.Cache.SetCacheability(HttpCacheability.NoCache);
        Response.Cache.SetNoStore();
        Response.AppendHeader("Pragma", "no-cache");
        Response.Expires = -1;

        #region 取得前頁資料
        if (Request.QueryString["type"] != null) rqtype = SafeIO.ToClear(Request.QueryString["type"].ToString()).Trim().ToLower();
        if (Request.QueryString["page"] != null) rqpage = SafeIO.ToClear(Request.QueryString["page"].ToString()).Trim();
        #endregion

        #region 檢查資料
        if (rqtype.Length > 1) Server.TransferErrPage("法規類別不存在，請重新查詢！");
        if (!int.TryParse(rqpage, out iCurrentPage)) Server.TransferErrPage("輸入資料有誤，請重新輸入！");
        #endregion

        if (!IsPostBack)
        {
            GetDataList();
        }
    }
    protected void GetDataList()
    {
        iRecordCount = oNews.GetNewsCount(rqtype);
        if (iRecordCount > 0)
        {
            rptNews.DataSource = oNews.GetNewsList(rqtype);
            rptNews.DataBind();
        }
        else
        {
            pnlNoData.Visible = true;
        }
    }
    protected void rptNews_ItemDataBound(object sender, RepeaterItemEventArgs e)
    {
        if (e.Item.ItemType == ListItemType.AlternatingItem || e.Item.ItemType == ListItemType.Item)
        {
            Literal litPOSTDATE = (Literal)e.Item.FindControl("litPOSTDATE");
            Literal litCLASS = (Literal)e.Item.FindControl("litCLASS");
            Image imgFID = (Image)e.Item.FindControl("imgFID");
            Literal litABSTRACT = (Literal)e.Item.FindControl("litABSTRACT");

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
            if (DataBinder.Eval(e.Item.DataItem, "CHECKERR").ToString().Trim() == "1") litABSTRACT.Text += "<img src=\"/images/checkerr.gif\" border=\"0\" align=\"absmiddle\" alt=\"勘誤\">";
            litABSTRACT.Text += SafeIO.HtmlEncode(DataBinder.Eval(e.Item.DataItem, "ABSTRACT").ToString());
            if (DataBinder.Eval(e.Item.DataItem, "CLASS").ToString().Trim() == "s") litABSTRACT.Text += SafeIO.HtmlEncode(string.Format("(預告終止日{0})", DataBinder.Eval(e.Item.DataItem, "MSGID").ToString().ADDateSplit(".")));
        }
    }
}