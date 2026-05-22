using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

public partial class ONewsPrint : System.Web.UI.Page
{
    //QueryString 參數
    public string rqRDateS = "", rqRDateE = "";
    //中文通報類別
    CNews oNews = new CNews();

    protected void Page_Load(object sender, EventArgs e)
    {
        Response.Cache.SetCacheability(HttpCacheability.NoCache);
        Response.Cache.SetNoStore();
        Response.AppendHeader("Pragma", "no-cache");
        Response.Expires = -1;

        #region 取得前頁資料
        if (Request.QueryString["RDateS"] != null) rqRDateS = SafeIO.ToClear(Request.QueryString["RDateS"].ToString()).Trim();
        if (Request.QueryString["RDateE"] != null) rqRDateE = SafeIO.ToClear(Request.QueryString["RDateE"].ToString()).Trim();
        #endregion

        #region 檢查資料
        if (rqRDateS.Length != 0 && rqRDateS.Length != 7) Server.TransferErrPage();
        if (rqRDateE.Length != 0 && rqRDateE.Length != 7) Server.TransferErrPage();
        #endregion

        if (!IsPostBack)
        {
            txtRDateS.Text = HttpUtility.HtmlEncode(rqRDateS);
            txtRDateE.Text = HttpUtility.HtmlEncode(rqRDateE);
            litRDate.Text = HttpUtility.HtmlEncode(string.Format("新北市政府法規異動通報報表(查詢期間：{0} ～ {1})", rqRDateS.ADDateSplit("."), rqRDateE.ADDateSplit(".")));
            if (rqRDateS != "" && rqRDateE != "")
            {
                DataTable dt = oNews.GetNewsBAKList(rqRDateS, rqRDateE);
                litCount.Text = string.Format("共 {0} 筆", dt.Rows.Count);
                if (dt.Rows.Count > 0)
                {
                    rptList.DataSource = dt;
                    rptList.DataBind();
                }
                else
                {
                    pnlNoData.Visible = true;
                }
            }
            else
            {
                pnlNoData.Visible = true;
            }
        }
    }

    protected void rptList_ItemDataBound(object sender, RepeaterItemEventArgs e)
    {
        if (e.Item.ItemType == ListItemType.AlternatingItem || e.Item.ItemType == ListItemType.Item)
        {
            Literal litRowNo = (Literal)e.Item.FindControl("litRowNo");
            Literal litPOSTDATE = (Literal)e.Item.FindControl("litPOSTDATE");
            Literal litCLASS = (Literal)e.Item.FindControl("litCLASS");
            Literal litLEVELNAME = (Literal)e.Item.FindControl("litLEVELNAME");
            Literal litABSTRACT = (Literal)e.Item.FindControl("litABSTRACT");
            Literal litNAME = (Literal)e.Item.FindControl("litNAME");
            Literal litRDATE = (Literal)e.Item.FindControl("litRDATE");

            litRowNo.Text = (e.Item.ItemIndex + 1).ToString();
            litPOSTDATE.Text = HttpUtility.HtmlEncode(DataBinder.Eval(e.Item.DataItem, "POSTDATE").ToString().ADDateSplit("."));
            litCLASS.Text = oNews.getClass(DataBinder.Eval(e.Item.DataItem, "CLASS").ToString().Trim());
            litLEVELNAME.Text = HttpUtility.HtmlEncode(DataBinder.Eval(e.Item.DataItem, "LEVELNAME").ToString());
            if (DataBinder.Eval(e.Item.DataItem, "CHECKERR").ToString().Trim() == "1") litABSTRACT.Text += "<img src=\"/images/checkerr.gif\" border=\"0\" align=\"absmiddle\" alt=\"勘誤\">";
            litABSTRACT.Text += SafeIO.HtmlEncode(DataBinder.Eval(e.Item.DataItem, "ABSTRACT").ToString());
            if (DataBinder.Eval(e.Item.DataItem, "CLASS").ToString().Trim() == "s") litABSTRACT.Text += HttpUtility.HtmlEncode(string.Format("(預告終止日{0})", DataBinder.Eval(e.Item.DataItem, "MSGID").ToString().ADDateSplit(".")));
            litNAME.Text = HttpUtility.HtmlEncode(DataBinder.Eval(e.Item.DataItem, "NAME").ToString());
            litRDATE.Text = HttpUtility.HtmlEncode(DataBinder.Eval(e.Item.DataItem, "RDATE").ToString().ADDateSplit("."));
        }
    }

    protected void btnSearch_Click(object sender, EventArgs e)
    {
        string resultURL = "ONewsPrint.aspx";
        if (txtRDateS.Text.Trim() != "") resultURL += string.Format("?RDateS={0}", HttpUtility.UrlEncode(txtRDateS.Text.Trim()));
        if (txtRDateE.Text.Trim() != "")
        {
            if (resultURL.IndexOf('?') > -1)
            {
                resultURL += string.Format("&RDateE={0}", HttpUtility.UrlEncode(txtRDateE.Text.Trim()));
            }
            else
            {
                resultURL += string.Format("?RDateE={0}", HttpUtility.UrlEncode(txtRDateE.Text.Trim()));
            }
        }
        //Server.Transfer(SafeIO.IsLocalUrl(resultURL));
        Response.Redirect(resultURL);
    }
}