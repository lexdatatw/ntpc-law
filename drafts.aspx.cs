using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

public partial class drafts : System.Web.UI.Page
{
    //QueryString 參數
    public string rqtype = "s", rqpage = "1";
    //目前所在頁數
    int iCurrentPage = 1;
    //每頁筆數
    int iPageSize = 10;
    //總筆數
    int iRecordCount = 0;
    //中文通報類別
    CNews oNews = new CNews();

    protected void Page_Load(object sender, EventArgs e)
    {
        #region 當前路徑
        //Session["Path"] = string.Format("法規草案");
        Session["Path"] = string.Format("<a href='{0}'>法規草案</a>", SafeIO.Verify_SQLString(Request.RawUrl));
        #endregion

        #region 取得前頁資料
        if (Request.QueryString["page"] != null) rqpage = SafeIO.ToClear(Request.QueryString["page"].ToString()).Trim();
        #endregion

        #region 檢查資料
        if (!int.TryParse(rqpage, out iCurrentPage)) Server.TransferErrPage("輸入資料有誤，請重新輸入！");
        #endregion

        if (!IsPostBack)
        {
            GetDataList();
        }
    }
    protected void GetDataList()
    {
        iRecordCount = oNews.GetDraftsCount(rqtype);
        if (iRecordCount > 0)
        {
            rptDrafts.DataSource = oNews.GetDraftsList(rqtype, iCurrentPage, iPageSize);
            rptDrafts.DataBind();
        }
        else
        {
            pnlNoData.Visible = true;
        }
    }
    protected void BoundPager(ref controls_pager Pager)
    {
        if (Pager == null) return;
        Pager.BindPager(iPageSize, iRecordCount, iCurrentPage);
    }
    protected void rptDrafts_ItemDataBound(object sender, RepeaterItemEventArgs e)
    {

            controls_pager PagerButtom = (controls_pager)e.Item.FindControl("pager");
            BoundPager(ref PagerButtom);
    
        if (e.Item.ItemType == ListItemType.AlternatingItem || e.Item.ItemType == ListItemType.Item)
        {
            Literal litPOSTDATE = (Literal)e.Item.FindControl("litPOSTDATE");
            Literal litCLASS = (Literal)e.Item.FindControl("litCLASS");
            Image imgFID = (Image)e.Item.FindControl("imgFID");
            HyperLink hlkMSGID = (HyperLink)e.Item.FindControl("hlkMSGID");

            litPOSTDATE.Text = SafeIO.HtmlEncode(DataBinder.Eval(e.Item.DataItem, "POSTDATE").ToString()).ADDateSplit(".");
            litCLASS.Text = oNews.getClass(SafeIO.HtmlEncode(DataBinder.Eval(e.Item.DataItem, "CLASS").ToString().Trim()));
            if (!String.IsNullOrEmpty(DataBinder.Eval(e.Item.DataItem, "FID").ToString()))
            {
                imgFID.ImageUrl = "/images/file.gif";
				imgFID.AlternateText = "附件檔案";
            }
            else
            {
                imgFID.Visible = false;
            }
            hlkMSGID.NavigateUrl += SafeIO.UrlEncode(DataBinder.Eval(e.Item.DataItem, "MSGID").ToString());
            if (DataBinder.Eval(e.Item.DataItem, "CHECKERR").ToString().Trim() == "1") hlkMSGID.Text += "<img src=\"/images/checkerr.gif\" border=\"0\" align=\"absmiddle\" alt=\"勘誤\">";
            hlkMSGID.Text += SafeIO.HtmlEncode(DataBinder.Eval(e.Item.DataItem, "ABSTRACT").ToString());
            if (DataBinder.Eval(e.Item.DataItem, "CLASS").ToString().Trim() == "s") hlkMSGID.Text += SafeIO.HtmlEncode(string.Format("(預告終止日{0})", DataBinder.Eval(e.Item.DataItem, "ENDDATE").ToString().ADDateSplit(".")));
        }
    }
}