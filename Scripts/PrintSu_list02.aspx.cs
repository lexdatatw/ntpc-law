using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

public partial class Scripts_PrintSu_list02 : System.Web.UI.Page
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

    protected void Page_Load(object sender, EventArgs e)
    {
        #region 當前路徑
        if (Session["Path"] != null)
        {
            if (Session["Path"].ToString().IndexOf("訴願決定書查詢結果") == -1) Session["Path"] += string.Format("&nbsp;&gt;&nbsp;訴願決定書查詢結果");
        }
        else
        {
            Session["Path"] = string.Format("訴願決定書查詢結果");
        }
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
            GetDataList();
        }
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
    protected void rptAppeal_ItemDataBound(object sender, RepeaterItemEventArgs e)
    {
        if (e.Item.ItemType == ListItemType.AlternatingItem || e.Item.ItemType == ListItemType.Item)
        {
            Literal litRowNo = (Literal)e.Item.FindControl("litRowNo");
            Literal litEDATE = (Literal)e.Item.FindControl("litEDATE");
            Literal litEDATA = (Literal)e.Item.FindControl("litEDATA");
            Literal litEANO = (Literal)e.Item.FindControl("litEANO");

            litRowNo.Text = SafeIO.HtmlEncode(DataBinder.Eval(e.Item.DataItem, "RowNo").ToString());
            litEDATE.Text = SafeIO.HtmlEncode(DataBinder.Eval(e.Item.DataItem, "EDATE").ToString().ToShortCDate("."));
            litEDATA.Text = SafeIO.HtmlEncode(DataBinder.Eval(e.Item.DataItem, "EDATA").ToString()).ToHighlight(rqk1).ToHighlight(rqk2).ToHighlight(rqk3).ToHighlight(rqk4);
            litEANO.Text = SafeIO.HtmlEncode(DataBinder.Eval(e.Item.DataItem, "EANO").ToString());
        }
    }
}