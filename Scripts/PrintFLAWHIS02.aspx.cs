using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

public partial class Scripts_PrintFLAWHIS02 : System.Web.UI.Page
{
    //QueryString 參數
    public string rqtype = "", rqrcode1 = "", rqrcode2 = "", rqrdate = "";
    //Repeater暫存lsid
    string strTmpLsid = "";
    //法規資料類別
    CLawData oLawData = new CLawData();
    //相關法規資料類別
    CLawRela oLawRela = new CLawRela();

    protected void Page_Load(object sender, EventArgs e)
    {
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
            controls_printerlawheader printerlawheader = (controls_printerlawheader)e.Item.FindControl("printerlawheader");
            Literal hlkFLNO = (Literal)e.Item.FindControl("hlkFLNO");
            Literal litFLDATA = (Literal)e.Item.FindControl("litFLDATA");

            if (strTmpLsid != DataBinder.Eval(e.Item.DataItem, "RCODE2").ToString())
            {
                printerlawheader.tHeight = "30";
                printerlawheader.tWidth = "82px";
                printerlawheader.lWidth = "";
                printerlawheader.LSID = DataBinder.Eval(e.Item.DataItem, "RCODE2").ToString();
                strTmpLsid = DataBinder.Eval(e.Item.DataItem, "RCODE2").ToString();
            }
            else
            {
                printerlawheader.Visible = false;
            }
            hlkFLNO.Text = SafeIO.ToClear(oLawData.GetLawNo(SafeIO.ToClear(DataBinder.Eval(e.Item.DataItem, "FLNO").ToString()), printerlawheader.isCommand, "doc02"));
            //hlkFLNO.NavigateUrl = string.Format("FLAWDOC01.aspx?fcode={0}&flno={1}", SafeIO.UrlEncode(DataBinder.Eval(e.Item.DataItem, "RCODE2").ToString().Trim()), SafeIO.UrlEncode(DataBinder.Eval(e.Item.DataItem, "RNO").ToString().Trim()));
            litFLDATA.Text = SafeIO.HtmlEncode(DataBinder.Eval(e.Item.DataItem, "FLDATA").ToString()).RemoveGist(printerlawheader.isCommand).ToPRE();
        }
    }
}