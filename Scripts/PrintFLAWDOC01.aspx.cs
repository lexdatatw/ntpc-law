using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

public partial class Scripts_PrintFLAWDOC01 : System.Web.UI.Page
{
    //QueryString 參數
    public string rqfcode = "", rqflno = "", rqk1 = "", rqk2 = "", rqk3 = "", rqk4 = "", rqn1 = "", rqn2 = "", rqsdate = "", rqedate = "";
    //法規資料類別
    CLawData oLawData = new CLawData();
    //相關法規資料類別
    CLawRela oLawRela = new CLawRela();

    protected void Page_Load(object sender, EventArgs e)
    {
        #region 取得前頁資料
        if (Request.QueryString["fcode"] != null) rqfcode = SafeIO.ToClear(Request.QueryString["fcode"].ToString()).Trim().ToUpper();
        if (Request.QueryString["flno"] != null) rqflno = SafeIO.ToClear(Request.QueryString["flno"].ToString()).Trim().ToUpper();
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
        if (rqfcode.Length != 8) Server.TransferErrPage();
        if (rqflno.Length == 0) Server.TransferErrPage("請輸入條號範圍！");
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
            GetDataList();
        }
    }
    protected void GetDataList()
    {
        printerlawheader.tWidth = "110";
        printerlawheader.lWidth = "";
        printerlawheader.LSID = rqfcode;
        DataTable dt = oLawRela.GetFlnoLawContent(rqfcode, rqflno);
        if (dt.Rows.Count > 0)
        {
            litFLNO.Text = SafeIO.HtmlEncode(SafeIO.HtmlDecode(SafeIO.ToClear(oLawData.GetLawNo(dt.Rows[0]["FLNO"].ToString(), printerlawheader.isCommand).Replace("&nbsp;&nbsp;", "&nbsp;"))));
            litFLDATA.Text = SafeIO.ToClear(oLawData.GetFilterLawContent(dt.Rows[0]["FLDATA"].ToString())).ToHighlight(rqk1).ToHighlight(rqk2).ToHighlight(rqk3).ToHighlight(rqk4);
            string isFull = oLawData.GetLawContentFull(rqfcode, rqflno);
            if (isFull != "")
            {
                litFplaFull.Text = "<div>（因條文排版無法完整呈現內容，請詳閱完整條文檔案）</div>";
            }
        }
        else
        {
            Server.TransferErrPage();
        }
    }
}