using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

public partial class Printnews : System.Web.UI.Page
{
    //QueryString 參數
    public string rqmsgid = "";
    //宣告 檢查資料變數
    int msgid;
    //中文通報類別
    CNews oNews = new CNews();

    protected void Page_Load(object sender, EventArgs e)
    {

        Response.Cache.SetCacheability(HttpCacheability.NoCache);
        Response.Cache.SetNoStore();
        Response.AppendHeader("Pragma", "no-cache");
        Response.Expires = -1;

        #region 取得前頁資料
        if (Request.QueryString["msgid"] != null) rqmsgid = SafeIO.ToClear(Request.QueryString["msgid"].ToString()).Trim();
        #endregion

        #region 檢查資料
        if (!int.TryParse(rqmsgid, out msgid)) Server.TransferErrPage();
        #endregion

        if (!IsPostBack)
        {
            GetDataList();
        }
    }
    protected void GetDataList()
    {
        DataTable dt = oNews.GetNewsContent(msgid);
        if (dt.Rows.Count > 0)
        {
            if (dt.Rows[0]["CLASS"].ToString().Trim() == "s") litTitle.Text = "法規草案";
            litPOSTDATE.Text = SafeIO.HtmlEncode(dt.Rows[0]["POSTDATE"].ToString()).ADDateSplit(".");
            if (dt.Rows[0]["CHECKERR"].ToString().Trim() == "1") litABSTRACT.Text += "<img src=../images/checkerr.gif border=0 align=absmiddle alt=勘誤>";
            litABSTRACT.Text += SafeIO.ToClear(dt.Rows[0]["ABSTRACT"].ToString().Trim());
            if (dt.Rows[0]["CFORMAT"].ToString().Trim() == "H")
                litCOMMENT.Text = SafeIO.HtmlEncode(dt.Rows[0]["COMMENT"].ToString());
            else
                litCOMMENT.Text = SafeIO.ToClearXssNewLine(dt.Rows[0]["COMMENT"].ToString()).COMMENTtoHTML();
            rptZFILES.DataSource = oNews.GetNewsContentFile(msgid);
            rptZFILES.DataBind();
        }
        else
        {
            Server.TransferErrPage("目前資料庫中無該最新動態法規");
        }
    }
    protected void rptZFILES_ItemDataBound(object sender, RepeaterItemEventArgs e)
    {
        if (e.Item.ItemType == ListItemType.AlternatingItem || e.Item.ItemType == ListItemType.Item)
        {
            //HyperLink hlkFILENAME = (HyperLink)e.Item.FindControl("hlkFILENAME");
            Label hlkFILENAME = (Label)e.Item.FindControl("hlkFILENAME");
            //hlkFILENAME.NavigateUrl += string.Format("{0}&fileid={1}", SafeIO.UrlEncode(rqmsgid), SafeIO.UrlEncode(DataBinder.Eval(e.Item.DataItem, "FILEID").ToString()));
            hlkFILENAME.Text += string.Format("{0}&fileid={1}", SafeIO.UrlEncode(rqmsgid), SafeIO.UrlEncode(DataBinder.Eval(e.Item.DataItem, "FILEID").ToString()));
            hlkFILENAME.Text = SafeIO.HtmlEncode(DataBinder.Eval(e.Item.DataItem, "FILENAME").ToString());
        }
    }
}