using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

public partial class Scripts_Query2 : System.Web.UI.Page
{
    //QueryString 參數
    public string rqno = "", rqname = "";
    //法規資料類別
    CLawData oLawData = new CLawData();

    protected void Page_Load(object sender, EventArgs e)
    {
        #region 取得前頁資料
        if (Request.QueryString["no"] != null) rqno = SafeIO.ToClear(Request.QueryString["no"].ToString()).Trim().ToUpper();
        if (Request.QueryString["name"] != null) rqname = SafeIO.ToClear(Request.QueryString["name"].ToString()).Trim();
        #endregion

        #region 檢查資料
        if (rqno.Length != 4) Server.TransferErrPage();
        if (rqname.Length == 0) Server.TransferErrPage();
        #endregion

        #region 當前路徑
        Session["Path"] = string.Format("<a href='{0}'>法規體系</a>&nbsp;&gt;&nbsp;<a href='{1}'>法規體系查詢結果</a>", "/Level.aspx", Request.RawUrl);
        #endregion

        if (!IsPostBack)
        {
            GetDataList();
        }
    }
    protected void GetDataList()
    {
        litFMNAME.Text = SafeIO.HtmlEncode(rqname);
        DataTable dt = oLawData.GetSystemList(rqno);
        if (dt.Rows.Count > 0)
        {
            rptList.DataSource = dt;
            rptList.DataBind();
        }
        else
        {
            Server.TransferErrPage("目前資料庫中無該類別法規");
        }
    }
    protected void rptList_ItemDataBound(object sender, RepeaterItemEventArgs e)
    {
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