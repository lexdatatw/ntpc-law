using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

public partial class Scripts_Query3 : System.Web.UI.Page
{
    //QueryString 參數
    public string rqkeyword = "";
    //法規資料類別
    CLawData oLawData = new CLawData();

    protected void Page_Load(object sender, EventArgs e)
    {
        #region 取得前頁資料
        if (Request.QueryString["keyword"] != null) rqkeyword = SafeIO.ToClear(Request.QueryString["keyword"].ToString()).Trim();
        #endregion

        #region 檢查資料
        string alert = "";
        if (!Validation.submitForm(rqkeyword, ref alert)) Server.TransferErrPage(alert);
        if (rqkeyword.Length == 0) Server.TransferErrPage();
        #endregion

        #region 當前路徑
        Session["Path"] = string.Format("<a href='{0}'>法規名稱</a>&nbsp;&gt;&nbsp;<a href='{1}'>法規名稱查詢結果</a>", "/Fname.aspx", Request.RawUrl);
        #endregion

        if (!IsPostBack)
        {
            GetDataList();
        }
    }
    protected void GetDataList()
    {
        DataTable dt = oLawData.GetNameList(rqkeyword);
        if (dt != null && dt.Rows.Count > 0)
        {
            DataView dv = dt.DefaultView;

            dv.RowFilter = "OrgType = 1";
            rptLegislationC.DataSource = dv.ToTable();
            rptLegislationC.DataBind();
            rptLegislationC.Visible = (rptLegislationC.Items.Count > 0);

            dv.RowFilter = "OrgType = 2";
            rptLegislationB.DataSource = dv.ToTable();
            rptLegislationB.DataBind();
            rptLegislationB.Visible = (rptLegislationB.Items.Count > 0);
        }
        else
        {
            Server.TransferErrPage("查無資料!!");
        }
    }
    protected void rptLegislationC_ItemDataBound(object sender, RepeaterItemEventArgs e)
    {
        BindLegislationRow(e);
    }

    protected void rptLegislationB_ItemDataBound(object sender, RepeaterItemEventArgs e)
    {
        BindLegislationRow(e);
    }

    // 提取公用邏輯，方便維護
    private void BindLegislationRow(RepeaterItemEventArgs e)
    {
        if (e.Item.ItemType == ListItemType.Item || e.Item.ItemType == ListItemType.AlternatingItem)
        {
            DataRowView drv = (DataRowView)e.Item.DataItem;

            Literal litCount = (Literal)e.Item.FindControl("litCount");
            HyperLink hlkQuery1A = (HyperLink)e.Item.FindControl("hlkQuery1A");
            // 如果前端有加 litFILE 顯示附件圖示
            // Literal litFILE = (Literal)e.Item.FindControl("litFILE"); 

            //序號
            litCount.Text = (e.Item.ItemIndex + 1).ToString();

            //處理附件圖示
            string fileHtml = "";
            if (drv["FPLNID"].ToString() != "" || drv["FPLAID"].ToString() != "")
            {
                fileHtml = "<img src=\"/images/file.gif\" align=\"middle\" alt=\"附件檔案\">";
            }

            //廢止標記(LNABNDN)
            string feiHtml = "";
            string today = DateTime.Now.ToString("yyyyMMdd");
            if (drv["LNABNDN"].ToString().Trim() == "*")
            {
                feiHtml = "<img src=\"/images/fei.gif\" border=\"0\" align=\"absmiddle\" alt=\"廢\">";
            }

            //法規名稱格式化
            string rno = drv["RNO"].ToString() != "" ? string.Format(" ─ {0}", drv["RNO"]) : "";
            string displayName = "";

            if (drv["TYPENO"].ToString() != "")
            {
                displayName = string.Format("{0}{1}{2}　【{3}{4} ─ {5}{6}】",
                    fileHtml,
                    SafeIO.ToClear(feiHtml),
                    SafeIO.HtmlEncode(drv["LNNAME"].ToString()).ToHighlight(rqkeyword),
                    SafeIO.HtmlEncode(drv["TYPENO"].ToString()),
                    SafeIO.HtmlEncode(drv["TNUM"].ToString()),
                    SafeIO.HtmlEncode(drv["UNUM"].ToString()),
                    SafeIO.HtmlEncode(rno));
            }
            else
            {
                displayName = string.Format("{0}{1}{2}",
                    fileHtml,
                    SafeIO.ToClear(feiHtml),
                    SafeIO.HtmlEncode(drv["LNNAME"].ToString()).ToHighlight(rqkeyword));
            }

            //設定 HyperLink
            hlkQuery1A.Text = displayName;
            hlkQuery1A.NavigateUrl = string.Format("/Scripts/FLAWDAT01.aspx?lncode=1{0}", SafeIO.UrlEncode(drv["LNCODE"].ToString()));
        }
    }
}