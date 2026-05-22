using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

public partial class Scripts_PrintFLAWDAT0202 : System.Web.UI.Page
{
    //QueryString 參數
    public string rqfcode = "", rqk1 = "", rqk2 = "", rqk3 = "", rqk4 = "", rqflno = "";
    //法規資料類別
    CLawData oLawData = new CLawData();

    protected void Page_Load(object sender, EventArgs e)
    {
        #region 取得前頁資料
        if (Request.QueryString["fcode"] != null) rqfcode = SafeIO.ToClear(Request.QueryString["fcode"].ToString()).Trim().ToUpper();
        if(rqfcode == "")
            if (Request.QueryString["fname"] != null) rqfcode = SafeIO.ToClear(Request.QueryString["fname"].ToString()).Trim().ToUpper();
        if (Request.QueryString["K1"] != null) rqk1 = SafeIO.ToClear(Request.QueryString["K1"].ToString()).Trim();
        if (Request.QueryString["K2"] != null) rqk2 = SafeIO.ToClear(Request.QueryString["K2"].ToString()).Trim();
        if (Request.QueryString["K3"] != null) rqk3 = SafeIO.ToClear(Request.QueryString["K3"].ToString()).Trim();
        if (Request.QueryString["K4"] != null) rqk4 = SafeIO.ToClear(Request.QueryString["K4"].ToString()).Trim();
        if (Request.QueryString["flno"] != null) rqflno = SafeIO.ToClear(Request.QueryString["flno"].ToString()).Trim();
        #endregion

        #region 檢查資料
        if (rqfcode.Length != 8 && rqfcode.Length != 9) Server.TransferErrPage();
        string alert = "";
        if (!Validation.submitForm(rqk1, ref alert)) Server.TransferErrPage(alert);
        if (!Validation.submitForm(rqk2, ref alert)) Server.TransferErrPage(alert);
        if (!Validation.submitForm(rqk3, ref alert)) Server.TransferErrPage(alert);
        if (!Validation.submitForm(rqk4, ref alert)) Server.TransferErrPage(alert);
        #endregion

        if (!IsPostBack)
        {
            GetDataList();
        }
    }
    protected void GetDataList()
    {
	if(rqfcode.Length == 9)
		rqfcode = rqfcode.Substring(1,8);

        printerlawheader.LSID = rqfcode;
        DataTable dt = oLawData.GetLawContentByPrintFLAWDAT0202_20240417(rqfcode, rqk1, rqk2, rqk3, rqk4, rqflno);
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
            Literal litFLAWDOC01 = (Literal)e.Item.FindControl("litFLAWDOC01");
            Literal litFLDATA = (Literal)e.Item.FindControl("litFLDATA");
            Literal litFplaFull = (Literal)e.Item.FindControl("litFplaFull");

            litFLAWDOC01.Text = SafeIO.HtmlEncode(SafeIO.HtmlDecode(oLawData.GetLawNo(SafeIO.HtmlEncode(DataBinder.Eval(e.Item.DataItem, "FLNO").ToString()), printerlawheader.isCommand)));
            litFLDATA.Text = oLawData.GetFilterLawContent(SafeIO.HtmlEncode(DataBinder.Eval(e.Item.DataItem, "FLDATA").ToString())).ToHighlight(rqk1).ToHighlight(rqk2).ToHighlight(rqk3).ToHighlight(rqk4);
            string isFull = oLawData.GetLawContentFull(rqfcode, SafeIO.HtmlEncode(DataBinder.Eval(e.Item.DataItem, "FLNO").ToString()));
            if (isFull != "")
            {
                litFplaFull.Text = "<div>（因條文排版無法完整呈現內容，請詳閱完整條文檔案）</div>";
            }
        }
    }
}