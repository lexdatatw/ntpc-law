using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

public partial class Scripts_FLAWDAT01 : System.Web.UI.Page
{
    //QueryString 參數
    public string rqlncode = "";
    //連結
    string B0URL = "", B1URL = "", B2URL = "", B3URL = "", B4URL = "", B5URL = "";
    //法規資料類別
    CLawData oLawData = new CLawData();

    protected void Page_Load(object sender, EventArgs e)
    {
        #region 取得前頁資料
        if (Request.QueryString["lncode"] != null) rqlncode = SafeIO.ToClear(Request.QueryString["lncode"].ToString()).Trim().ToUpper();
        #endregion

        #region 檢查資料
        if (rqlncode.Length != 9) Server.TransferErrPage();
        #endregion

        #region 當前路徑
        Literal litPath = (Literal)Master.FindControl("litPath");
        if (Session["Path"] == null)
        {
            Session["Path"] = "";
        }
        litPath.Text = string.Format("{0}&nbsp;&gt;&nbsp;<a href='{1}'>法規查詢</a>", SafeIO.ToClear(Session["Path"].ToString()), SafeIO.ToClear(Request.RawUrl));
        #endregion

        GetLawButtons();

        if (!IsPostBack)
        {
            GetDataList();
        }
    }
    protected void GetDataList()
    {
        DataTable dt = oLawData.GetLawHeader(rqlncode.Substring(1, 8));
        if (dt.Rows.Count > 0)
        {
            hfldLNNAME.Value = dt.Rows[0]["LNNAME"].ToString();
            if (!string.IsNullOrWhiteSpace(dt.Rows[0]["REPEALDATE"].ToString()))
            {
                if (dt.Rows[0]["REPEALDATE"].ToString().CompareTo(DateTime.Now.ToString("yyyyMMdd")) <= 0)
                {
                    litLNNAME.Text = string.Format("<img src=\"/images/Fei.gif\" align=\"absmiddle\" border=\"0\" alt=\"廢\">{0}", SafeIO.HtmlEncode(dt.Rows[0]["LNNAME"].ToString()));
                }
                else
                {
                    litLNNAME.Text = SafeIO.HtmlEncode(dt.Rows[0]["LNNAME"].ToString());
                }
            }
            else if (dt.Rows[0]["LNABNDN"].ToString().Trim() == "*")
            {
                litLNNAME.Text = string.Format("<img src=\"/images/Fei.gif\" align=\"absmiddle\" border=\"0\" alt=\"廢\">{0}", SafeIO.HtmlEncode(dt.Rows[0]["LNNAME"].ToString()));
            }
            else
            {
                litLNNAME.Text = SafeIO.HtmlEncode(dt.Rows[0]["LNNAME"].ToString());
            }
            if (dt.Rows[0]["REPEALDATE"].ToString() != "")
            {
                if (dt.Rows[0]["REPEALDATE"].ToString().CompareTo(DateTime.Now.ToString("yyyyMMdd")) <= 0)
                {
                    litTitle.Text = "廢止時間";
                    litDATE.Text = SafeIO.HtmlEncode(dt.Rows[0]["REPEALDATE"].ToString().ToFullCDate());
                }
                else
                {
                    litTitle.Text = "修正時間";
                    litDATE.Text = SafeIO.HtmlEncode(dt.Rows[0]["LNNDATE"].ToString().ToFullCDate());
                }
            }
            else
            {
                if (dt.Rows[0]["LNNDATE"] == DBNull.Value || dt.Rows[0]["LNNDATE"].ToString() == dt.Rows[0]["LNODATE"].ToString())
                {
                    litTitle.Text = "公發布時間";
                    litDATE.Text = SafeIO.HtmlEncode(dt.Rows[0]["LNODATE"].ToString().ToFullCDate());
                }
                else
                {
                    if (dt.Rows[0]["LNABNDN"].ToString().Trim() == "*")
                    {
                        litTitle.Text = "廢止時間";
                    }
                    else
                    {
                        litTitle.Text = "修正時間";
                    }
                    litDATE.Text = SafeIO.HtmlEncode(dt.Rows[0]["LNNDATE"].ToString().ToFullCDate());
                }
            }
            int ZFILESCount = oLawData.HasAllFileCount(rqlncode.Substring(1, 8));
            if (ZFILESCount > 0)
            {
                DataTable dtZFILES = oLawData.GetAllFile(rqlncode.Substring(1, 8));
                rptZFILES.DataSource = dtZFILES;
                rptZFILES.DataBind();
            }
        }
        else
        {
            Server.TransferErrPage("目前資料庫中無該法規");
        }
    }
    protected void GetLawButtons()
    {
        // 計算各個功能的 URL
        if (oLawData.HasChapter(rqlncode.Substring(1, 8)))
        {
            B4.Visible = true;
            B4URL = string.Format("/Scripts/FLAWDAT03.aspx?fname={0}", SafeIO.UrlEncode(rqlncode.Substring(1, 8)));
            B5URL = string.Format("/Scripts/FLAWDAT0201.aspx?lcode={0}", SafeIO.UrlEncode(rqlncode.Substring(1, 8)));
        }
        else
        {
            B5URL = string.Format("/Scripts/FLAWDAT0202.aspx?fcode={0}", SafeIO.UrlEncode(rqlncode.Substring(1, 8)));
        }

        B0URL = string.Format("/Scripts/FLAWDAT04.aspx?fname={0}", SafeIO.UrlEncode(rqlncode.Substring(1, 8)));
        B1URL = string.Format("/Scripts/FLAWDAT05.aspx?fname={0}", SafeIO.UrlEncode(rqlncode.Substring(1, 8)));
        B2URL = string.Format("/Scripts/FLAWDAT07.aspx?fname={0}", SafeIO.UrlEncode(rqlncode.Substring(1, 8)));

        if (oLawData.HasFLORIG(rqlncode.Substring(1, 8)))
        {
            B3.Visible = true;
            B3URL = string.Format("/Scripts/FLAWDAT08.aspx?fname={0}", SafeIO.UrlEncode(rqlncode.Substring(1, 8)));
        }
    }
    protected void rptZFILES_ItemDataBound(object sender, RepeaterItemEventArgs e)
    {
        if (e.Item.ItemType == ListItemType.AlternatingItem || e.Item.ItemType == ListItemType.Item)
        {
            Literal litFLNO = (Literal)e.Item.FindControl("litFLNO");
            Literal litTitle = (Literal)e.Item.FindControl("litTitle");
            HyperLink hlkPFNAME = (HyperLink)e.Item.FindControl("hlkPFNAME");

            if (e.Item.ItemIndex == 0) litTitle.Visible = true;
            hlkPFNAME.NavigateUrl += SafeIO.UrlEncode(DataBinder.Eval(e.Item.DataItem, "PFID").ToString());
            hlkPFNAME.Text = string.Format("{0}{1}", SafeIO.ToClear(DataBinder.Eval(e.Item.DataItem, "PFNAME").ToString()), SafeIO.ToClear(DataBinder.Eval(e.Item.DataItem, "PFEXT").ToString()));

            if (DataBinder.Eval(e.Item.DataItem, "FLNO").ToString().Trim().Equals("0"))
            {
                litFLNO.Visible = false;
            }
            else {
                litFLNO.Visible = true;
                litFLNO.Text = "（第" + DataBinder.Eval(e.Item.DataItem, "FLNO").ToString() + "條 條文附件）";
            }
        }
    }
    protected void B5_Click(object sender, EventArgs e)
    {
        Response.Redirect(B5URL);
    }

    protected void B4_Click(object sender, EventArgs e)
    {
        Response.Redirect(B4URL);
    }

    protected void B0_Click(object sender, EventArgs e)
    {
        Response.Redirect(B0URL);
    }

    protected void B1_Click(object sender, EventArgs e)
    {
        Response.Redirect(B1URL);
    }

    protected void B2_Click(object sender, EventArgs e)
    {
        Response.Redirect(B2URL);
    }

    protected void B3_Click(object sender, EventArgs e)
    {
        Response.Redirect(B3URL);
    }
}