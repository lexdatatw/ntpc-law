using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

public partial class Scripts_flist : System.Web.UI.Page
{
    //QueryString 參數
    public string rqca = "", rqcb = "", rqcc = "", rqcd = "", rqsdate = "", rqedate = "";
    //QueryString 連結參數
    public string querystring = "";
    //法規資料類別
    CLawData oLawData = new CLawData();

    protected void Page_Load(object sender, EventArgs e)
    {
        #region 當前路徑
        Session["Path"] = string.Format("<a href='{0}'>法規異動</a>&nbsp;&gt;&nbsp;<a href='{1}'>法規異動查詢結果</a>", "/Fchange.aspx", SafeIO.Verify_SQLString(Request.RawUrl));
        #endregion

        #region 取得前頁資料
        if (Request.QueryString["CA"] != null) rqca = SafeIO.ToClear(Request.QueryString["CA"].ToString()).Trim().ToUpper();
        if (Request.QueryString["CB"] != null) rqcb = SafeIO.ToClear(Request.QueryString["CB"].ToString()).Trim().ToUpper();
        if (Request.QueryString["CC"] != null) rqcc = SafeIO.ToClear(Request.QueryString["CC"].ToString()).Trim().ToUpper();
        if (Request.QueryString["CD"] != null) rqcd = SafeIO.ToClear(Request.QueryString["CD"].ToString()).Trim().ToUpper();
        if (Request.QueryString["sdate"] != null) rqsdate = SafeIO.ToClear(Request.QueryString["sdate"].ToString()).Trim();
        if (Request.QueryString["edate"] != null) rqedate = SafeIO.ToClear(Request.QueryString["edate"].ToString()).Trim();
        #endregion

        #region 檢查資料
        if ((rqca != "" && rqca != "A") || (rqcb != "" && rqcb != "B") || (rqcc != "" && rqcc != "C") || (rqcd != "" && rqcd != "D")) Server.TransferErrPage("請勾選正確的檢索項目！");
        if (rqca == "" && rqcb == "" && rqcc == "" && rqcd == "") Server.TransferErrPage("請勾選您所要檢索的檢索項目！");
        if (!Validation.check_date(rqsdate, rqedate)) Server.TransferErrPage("輸入日期期間錯誤！請檢查後重新輸入...");
        #endregion

        if (!IsPostBack)
        {
            QueryString();
            GetDataList();
        }
    }
    //查詢字串
    protected void QueryString()
    {
        if (rqsdate != "") querystring += string.Format("&sdate={0}", SafeIO.UrlEncode(rqsdate));
        if (rqedate != "") querystring += string.Format("&edate={0}", SafeIO.UrlEncode(rqedate));
    }
    protected string GetClassName(string C)
    {
        switch (C)
        {
            case "A":
                return "自治條例";
            case "B":
                return "自治規則";
            case "C":
                return "委辦規則";
            case "D":
                return "行政規則";
            case "E":
                return "原鄉鎮市自治條例";
            case "F":
                return "原鄉鎮市自治規則";
            case "G":
                return "原鄉鎮市行政規則";
            default:
                return "";
        }
    }
    protected void GetDataList()
    {
        if (rqca != "")
        {
            DataTable dtA = oLawData.GetAlertList(rqca, rqsdate, rqedate);
            if (dtA.Rows.Count > 0)
            {
                rptListA.DataSource = dtA;
                rptListA.DataBind();
            }
            else
            {
                ListA2.Visible = true;
                ListA3.Visible = true;
                litTitleA.Text = GetClassName(rqca);
            }
        }
        if (rqcb != "")
        {
            DataTable dtB = oLawData.GetAlertList(rqcb, rqsdate, rqedate);
            if (dtB.Rows.Count > 0)
            {
                rptListB.DataSource = dtB;
                rptListB.DataBind();
            }
            else
            {
                ListB2.Visible = true;
                ListB3.Visible = true;
                litTitleB.Text = GetClassName(rqcb);
            }
        }
        if (rqcc != "")
        {
            DataTable dtC = oLawData.GetAlertList(rqcc, rqsdate, rqedate);
            if (dtC.Rows.Count > 0)
            {
                rptListC.DataSource = dtC;
                rptListC.DataBind();
            }
            else
            {
                ListC2.Visible = true;
                ListC3.Visible = true;
                litTitleC.Text = GetClassName(rqcc);
            }
        }
        if (rqcd != "")
        {
            DataTable dtD = oLawData.GetAlertList(rqcd, rqsdate, rqedate);
            if (dtD.Rows.Count > 0)
            {
                rptListD.DataSource = dtD;
                rptListD.DataBind();
            }
            else
            {
                ListD2.Visible = true;
                ListD3.Visible = true;
                litTitleD.Text = GetClassName(rqcd);
            }
        }

    }
    protected void rptListA_ItemDataBound(object sender, RepeaterItemEventArgs e)
    {
        if (e.Item.ItemType == ListItemType.Header)
        {
            Literal litTitle = (Literal)e.Item.FindControl("litTitle");

            litTitle.Text = GetClassName(rqca);
        }
        if (e.Item.ItemType == ListItemType.AlternatingItem || e.Item.ItemType == ListItemType.Item)
        {
            Literal litRowNo = (Literal)e.Item.FindControl("litRowNo");
            Literal litFILE = (Literal)e.Item.FindControl("litFILE");
            HyperLink hlkLNCODE = (HyperLink)e.Item.FindControl("hlkLNCODE");

            litRowNo.Text = (e.Item.ItemIndex + 1).ToString();
            hlkLNCODE.NavigateUrl = string.Format("/Scripts/FLAWDAT01.aspx?lncode=1{0}", SafeIO.UrlEncode(DataBinder.Eval(e.Item.DataItem, "LNCODE").ToString()));
            if (DataBinder.Eval(e.Item.DataItem, "FPLNID").ToString() != "" || DataBinder.Eval(e.Item.DataItem, "FPLAID").ToString() != "")
            {
                litFILE.Text = "<img src=\"/images/file.gif\" align=\"middle\" alt=\"附件檔案\">";
            }
            string fei = "", rno;
            if (!string.IsNullOrWhiteSpace(DataBinder.Eval(e.Item.DataItem, "REPEALDATE").ToString()))
            {
                if (DataBinder.Eval(e.Item.DataItem, "REPEALDATE").ToString().CompareTo(DateTime.Now.ToString("yyyyMMdd")) <= 0) fei = "<img src=\"/images/fei.gif\" border=\"0\" align=\"absmiddle\" alt=\"廢\">";
            }
            else if (DataBinder.Eval(e.Item.DataItem, "LNABNDN").ToString().Trim() == "*")
            {
                fei = "<img src=\"/images/fei.gif\" border=\"0\" align=\"absmiddle\" alt=\"廢\">";
            }
            if (DataBinder.Eval(e.Item.DataItem, "RNO").ToString() != "")
            {
                rno = string.Format(" ─ {0}", DataBinder.Eval(e.Item.DataItem, "RNO").ToString());
            }
            else
            {
                rno = "";
            }
            if (DataBinder.Eval(e.Item.DataItem, "TYPENO").ToString() != "")
            {
                hlkLNCODE.Text = string.Format("{0}{1}　【{2}{3} ─ {4}{5}】", SafeIO.ToClear(fei), SafeIO.HtmlEncode(DataBinder.Eval(e.Item.DataItem, "LNNAME").ToString()), SafeIO.HtmlEncode(DataBinder.Eval(e.Item.DataItem, "TYPENO").ToString()), SafeIO.HtmlEncode(DataBinder.Eval(e.Item.DataItem, "TNUM").ToString()), SafeIO.HtmlEncode(DataBinder.Eval(e.Item.DataItem, "UNUM").ToString()), SafeIO.HtmlEncode(rno));
            }
            else
            {
                hlkLNCODE.Text = string.Format("{0}{1}", SafeIO.ToClear(fei), SafeIO.HtmlEncode(DataBinder.Eval(e.Item.DataItem, "LNNAME").ToString()));
            }
        }
    }
    protected void rptListB_ItemDataBound(object sender, RepeaterItemEventArgs e)
    {
        if (e.Item.ItemType == ListItemType.Header)
        {
            Literal litTitle = (Literal)e.Item.FindControl("litTitle");

            litTitle.Text = GetClassName(rqcb);
        }
        if (e.Item.ItemType == ListItemType.AlternatingItem || e.Item.ItemType == ListItemType.Item)
        {
            Literal litRowNo = (Literal)e.Item.FindControl("litRowNo");
            Literal litFILE = (Literal)e.Item.FindControl("litFILE");
            HyperLink hlkLNCODE = (HyperLink)e.Item.FindControl("hlkLNCODE");

            litRowNo.Text = (e.Item.ItemIndex + 1).ToString();
            hlkLNCODE.NavigateUrl = string.Format("/Scripts/FLAWDAT01.aspx?lncode=1{0}", SafeIO.UrlEncode(DataBinder.Eval(e.Item.DataItem, "LNCODE").ToString()));
            if (DataBinder.Eval(e.Item.DataItem, "FPLNID").ToString() != "" || DataBinder.Eval(e.Item.DataItem, "FPLAID").ToString() != "")
            {
                litFILE.Text = "<img src=\"/images/file.gif\" align=\"middle\" alt=\"附件檔案\">";
            }
            string fei = "", rno;
            if (!string.IsNullOrWhiteSpace(DataBinder.Eval(e.Item.DataItem, "REPEALDATE").ToString()))
            {
                if (DataBinder.Eval(e.Item.DataItem, "REPEALDATE").ToString().CompareTo(DateTime.Now.ToString("yyyyMMdd")) <= 0) fei = "<img src=\"/images/fei.gif\" border=\"0\" align=\"absmiddle\" alt=\"廢\">";
            }
            else if (DataBinder.Eval(e.Item.DataItem, "LNABNDN").ToString().Trim() == "*")
            {
                fei = "<img src=\"/images/fei.gif\" border=\"0\" align=\"absmiddle\" alt=\"廢\">";
            }
            if (DataBinder.Eval(e.Item.DataItem, "RNO").ToString() != "")
            {
                rno = string.Format(" ─ {0}", DataBinder.Eval(e.Item.DataItem, "RNO").ToString());
            }
            else
            {
                rno = "";
            }
            if (DataBinder.Eval(e.Item.DataItem, "TYPENO").ToString() != "")
            {
                hlkLNCODE.Text = string.Format("{0}{1}　【{2}{3} ─ {4}{5}】", SafeIO.ToClear(fei), SafeIO.HtmlEncode(DataBinder.Eval(e.Item.DataItem, "LNNAME").ToString()), SafeIO.HtmlEncode(DataBinder.Eval(e.Item.DataItem, "TYPENO").ToString()), SafeIO.HtmlEncode(DataBinder.Eval(e.Item.DataItem, "TNUM").ToString()), SafeIO.HtmlEncode(DataBinder.Eval(e.Item.DataItem, "UNUM").ToString()), SafeIO.HtmlEncode(rno));
            }
            else
            {
                hlkLNCODE.Text = string.Format("{0}{1}", SafeIO.ToClear(fei), SafeIO.HtmlEncode(DataBinder.Eval(e.Item.DataItem, "LNNAME").ToString()));
            }
        }
    }
    protected void rptListC_ItemDataBound(object sender, RepeaterItemEventArgs e)
    {
        if (e.Item.ItemType == ListItemType.Header)
        {
            Literal litTitle = (Literal)e.Item.FindControl("litTitle");

            litTitle.Text = GetClassName(rqcc);
        }
        if (e.Item.ItemType == ListItemType.AlternatingItem || e.Item.ItemType == ListItemType.Item)
        {
            Literal litRowNo = (Literal)e.Item.FindControl("litRowNo");
            Literal litFILE = (Literal)e.Item.FindControl("litFILE");
            HyperLink hlkLNCODE = (HyperLink)e.Item.FindControl("hlkLNCODE");

            litRowNo.Text = (e.Item.ItemIndex + 1).ToString();
            hlkLNCODE.NavigateUrl = string.Format("/Scripts/FLAWDAT01.aspx?lncode=1{0}", SafeIO.UrlEncode(DataBinder.Eval(e.Item.DataItem, "LNCODE").ToString()));
            if (DataBinder.Eval(e.Item.DataItem, "FPLNID").ToString() != "" || DataBinder.Eval(e.Item.DataItem, "FPLAID").ToString() != "")
            {
                litFILE.Text = "<img src=\"/images/file.gif\" align=\"middle\" alt=\"附件檔案\">";
            }
            string fei = "", rno;
            if (!string.IsNullOrWhiteSpace(DataBinder.Eval(e.Item.DataItem, "REPEALDATE").ToString()))
            {
                if (DataBinder.Eval(e.Item.DataItem, "REPEALDATE").ToString().CompareTo(DateTime.Now.ToString("yyyyMMdd")) <= 0) fei = "<img src=\"/images/fei.gif\" border=\"0\" align=\"absmiddle\" alt=\"廢\">";
            }
            else if (DataBinder.Eval(e.Item.DataItem, "LNABNDN").ToString().Trim() == "*")
            {
                fei = "<img src=\"/images/fei.gif\" border=\"0\" align=\"absmiddle\" alt=\"廢\">";
            }
            if (DataBinder.Eval(e.Item.DataItem, "RNO").ToString() != "")
            {
                rno = string.Format(" ─ {0}", DataBinder.Eval(e.Item.DataItem, "RNO").ToString());
            }
            else
            {
                rno = "";
            }
            if (DataBinder.Eval(e.Item.DataItem, "TYPENO").ToString() != "")
            {
                hlkLNCODE.Text = string.Format("{0}{1}　【{2}{3} ─ {4}{5}】", SafeIO.ToClear(fei), SafeIO.HtmlEncode(DataBinder.Eval(e.Item.DataItem, "LNNAME").ToString()), SafeIO.HtmlEncode(DataBinder.Eval(e.Item.DataItem, "TYPENO").ToString()), SafeIO.HtmlEncode(DataBinder.Eval(e.Item.DataItem, "TNUM").ToString()), SafeIO.HtmlEncode(DataBinder.Eval(e.Item.DataItem, "UNUM").ToString()), SafeIO.HtmlEncode(rno));
            }
            else
            {
                hlkLNCODE.Text = string.Format("{0}{1}", SafeIO.ToClear(fei), SafeIO.HtmlEncode(DataBinder.Eval(e.Item.DataItem, "LNNAME").ToString()));
            }
        }
    }
    protected void rptListD_ItemDataBound(object sender, RepeaterItemEventArgs e)
    {
        if (e.Item.ItemType == ListItemType.Header)
        {
            Literal litTitle = (Literal)e.Item.FindControl("litTitle");

            litTitle.Text = GetClassName(rqcd);
        }
        if (e.Item.ItemType == ListItemType.AlternatingItem || e.Item.ItemType == ListItemType.Item)
        {
            Literal litRowNo = (Literal)e.Item.FindControl("litRowNo");
            Literal litFILE = (Literal)e.Item.FindControl("litFILE");
            HyperLink hlkLNCODE = (HyperLink)e.Item.FindControl("hlkLNCODE");

            litRowNo.Text = (e.Item.ItemIndex + 1).ToString();
            hlkLNCODE.NavigateUrl = string.Format("/Scripts/FLAWDAT01.aspx?lncode=1{0}", SafeIO.UrlEncode(DataBinder.Eval(e.Item.DataItem, "LNCODE").ToString()));
            if (DataBinder.Eval(e.Item.DataItem, "FPLNID").ToString() != "" || DataBinder.Eval(e.Item.DataItem, "FPLAID").ToString() != "")
            {
                litFILE.Text = "<img src=\"/images/file.gif\" align=\"middle\" alt=\"附件檔案\">";
            }
            string fei = "", rno;
            if (!string.IsNullOrWhiteSpace(DataBinder.Eval(e.Item.DataItem, "REPEALDATE").ToString()))
            {
                if (DataBinder.Eval(e.Item.DataItem, "REPEALDATE").ToString().CompareTo(DateTime.Now.ToString("yyyyMMdd")) <= 0) fei = "<img src=\"/images/fei.gif\" border=\"0\" align=\"absmiddle\" alt=\"廢\">";
            }
            else if (DataBinder.Eval(e.Item.DataItem, "LNABNDN").ToString().Trim() == "*")
            {
                fei = "<img src=\"/images/fei.gif\" border=\"0\" align=\"absmiddle\" alt=\"廢\">";
            }
            if (DataBinder.Eval(e.Item.DataItem, "RNO").ToString() != "")
            {
                rno = string.Format(" ─ {0}", DataBinder.Eval(e.Item.DataItem, "RNO").ToString());
            }
            else
            {
                rno = "";
            }
            if (DataBinder.Eval(e.Item.DataItem, "TYPENO").ToString() != "")
            {
                hlkLNCODE.Text = string.Format("{0}{1}　【{2}{3} ─ {4}{5}】", SafeIO.ToClear(fei), SafeIO.HtmlEncode(DataBinder.Eval(e.Item.DataItem, "LNNAME").ToString()), SafeIO.HtmlEncode(DataBinder.Eval(e.Item.DataItem, "TYPENO").ToString()), SafeIO.HtmlEncode(DataBinder.Eval(e.Item.DataItem, "TNUM").ToString()), SafeIO.HtmlEncode(DataBinder.Eval(e.Item.DataItem, "UNUM").ToString()), SafeIO.HtmlEncode(rno));
            }
            else
            {
                hlkLNCODE.Text = string.Format("{0}{1}", SafeIO.ToClear(fei), SafeIO.HtmlEncode(DataBinder.Eval(e.Item.DataItem, "LNNAME").ToString()));
            }
        }
    }
}