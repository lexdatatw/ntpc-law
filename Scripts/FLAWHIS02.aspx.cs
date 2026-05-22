using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

public partial class Scripts_FLAWHIS02 : System.Web.UI.Page
{
    //QueryString 參數
    public string rqtype = "", rqrcode1 = "", rqrcode2 = "", rqrdate = "";
    //Repeater暫存lsid
    string strTmpLsid = "";
    //法規資料類別
    CLawData oLawData = new CLawData();
    //相關法規資料類別
    CLawRela oLawRela = new CLawRela();
    bool isCommand = true;

    protected void Page_Load(object sender, EventArgs e)
    {
        #region 當前路徑
        Literal litPath = (Literal)Master.FindControl("litPath");
        if (Session["Path"] == null)
        {
            Session["Path"] = "";
        }
        litPath.Text = string.Format("{0}&nbsp;&gt;&nbsp;<a href='{1}'>相關法條</a>", SafeIO.ToClear(Session["Path"].ToString()), SafeIO.ToClear(Request.RawUrl));
        #endregion

        #region 取得前頁資料
        if (Request.QueryString["type"] != null) rqtype = SafeIO.ToClear(Request.QueryString["type"].ToString()).Trim().ToUpper();
        if (Request.QueryString["rcode1"] != null) rqrcode1 = Request.QueryString["rcode1"].ToString().ToUpper();
        if (Request.QueryString["rcode2"] != null) rqrcode2 = SafeIO.ToClear(Request.QueryString["rcode2"].ToString()).Trim();
        if (Request.QueryString["rdate"] != null) rqrdate = SafeIO.ToClear(Request.QueryString["rdate"].ToString()).Trim();
        #endregion

        #region 檢查資料
        if (rqtype.Length > 2 || rqtype.Length == 0) Server.TransferErrPage();
        if (rqrcode1.Length > 46) Server.TransferErrPage();
        if (rqrcode2.Length != 8 && rqrcode2.Length != 0) Server.TransferErrPage();
        #endregion

        if (!IsPostBack)
        {
            printer.PageUrl = Request.Url.Query;
            printer.PrintType = printerType.FLAWHIS02;
            GetDataList();
        }
    }
    protected void GetDataList()
    {
        DataTable dt = oLawRela.GetLawRelaData(rqtype, rqrcode1, rqrcode2, rqrdate);
        rptList.DataSource = dt;
        rptList.DataBind();
    }
    protected void rptList_ItemDataBound(object sender, RepeaterItemEventArgs e)
    {
        if (e.Item.ItemType == ListItemType.AlternatingItem || e.Item.ItemType == ListItemType.Item)
        {
            controls_lawheader lawheader = (controls_lawheader)e.Item.FindControl("lawheader");
            HyperLink hlkFLNO = (HyperLink)e.Item.FindControl("hlkFLNO");
            Literal litFLDATA = (Literal)e.Item.FindControl("litFLDATA");

            if (strTmpLsid != DataBinder.Eval(e.Item.DataItem, "RCODE2").ToString())
            {
                //lawheader.tHeight = "30";
                //lawheader.tWidth = "82px";
                //lawheader.lWidth = "";
                lawheader.LSID = DataBinder.Eval(e.Item.DataItem, "RCODE2").ToString();
                strTmpLsid = DataBinder.Eval(e.Item.DataItem, "RCODE2").ToString();
                isCommand = lawheader.isCommand;
            }
            else
            {
                lawheader.Visible = false;
            }
            hlkFLNO.Text = oLawData.GetLawNo(SafeIO.HtmlEncode(DataBinder.Eval(e.Item.DataItem, "FLNO").ToString()), isCommand, "doc02");
            hlkFLNO.NavigateUrl = string.Format("FLAWDOC01.aspx?fcode={0}&flno={1}", SafeIO.UrlEncode(DataBinder.Eval(e.Item.DataItem, "RCODE2").ToString().Trim()), SafeIO.UrlEncode(DataBinder.Eval(e.Item.DataItem, "RNO").ToString().Trim()));
            litFLDATA.Text = SafeIO.HtmlEncode(DataBinder.Eval(e.Item.DataItem, "FLDATA").ToString()).RemoveGist(isCommand).ToPRE();
        }
    }
}