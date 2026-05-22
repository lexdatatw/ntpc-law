using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

public partial class Scripts_FLAWDAT0202 : System.Web.UI.Page
{
    //QueryString 參數
    public string rqfcode = "";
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
        litPath.Text = string.Format("{0}&nbsp;&gt;&nbsp;<a href='{1}'>條文內容</a>", SafeIO.ToClear(Session["Path"].ToString()), SafeIO.ToClear(Request.RawUrl));
        #endregion

        #region 取得前頁資料
        if (Request.QueryString["fcode"] != null) rqfcode = SafeIO.ToClear(Request.QueryString["fcode"].ToString()).Trim().ToUpper();
        #endregion

        #region 檢查資料
        if (rqfcode.Length != 8) Server.TransferErrPage();
        #endregion

        if (!IsPostBack)
        {
            printer.PageUrl = Request.Url.Query;
            printer.PrintType = printerType.LAW;
            GetDataList();
        }
    }
    protected void GetDataList()
    {
        lawheader.LSID = rqfcode;
        DataTable dt = oLawData.GetLawContent(rqfcode);
        if (dt.Rows.Count > 0)
        {
            rptList.DataSource = dt;
            rptList.DataBind();
        }
        else
        {
            Server.TransferErrPage();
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

            hlkFLAWDOC01.NavigateUrl = string.Format("FLAWDOC01.aspx?fcode={0}&flno={1}", SafeIO.UrlEncode(rqfcode), SafeIO.UrlEncode(DataBinder.Eval(e.Item.DataItem, "FLNO").ToString()));
            hlkFLAWDOC01.Text = SafeIO.HtmlEncode(SafeIO.HtmlDecode(SafeIO.ToClear(oLawData.GetLawNo(DataBinder.Eval(e.Item.DataItem, "FLNO").ToString(), lawheader.isCommand))));
            if (oLawData.HasFlnoFile(rqfcode, DataBinder.Eval(e.Item.DataItem, "FLNO").ToString())) litFile.Text = "<img src=\"/images/file.gif\" align=\"middle\" alt=\"附件檔案\" />";
            string isFull = oLawData.GetLawContentFull(rqfcode, DataBinder.Eval(e.Item.DataItem, "FLNO").ToString());
            if (isFull != "")
            {
                litFplaFull.Text = "<div style='color:red;'>（因條文排版無法完整呈現內容，請詳閱<a href='../Download.ashx?pfid=" + SafeIO.ToClear(isFull) + "'>完整條文</a>檔案）</div>";
            }
            litFLDATA.Text = SafeIO.ToClear(oLawData.GetFilterLawContent(DataBinder.Eval(e.Item.DataItem, "FLDATA").ToString()));
        }
    }
}