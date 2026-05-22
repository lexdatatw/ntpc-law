using System;
using System.Collections.Generic;
using System.Data;
using System.Web;
using System.Web.UI;
using System.Web.UI.HtmlControls;
using System.Web.UI.WebControls;

public partial class Scripts_PrintFLAWDAT07 : System.Web.UI.Page
{
    public string rqfname = "";
    public string lcode = "";
    CLawData oLawData = new CLawData();

    protected void Page_Load(object sender, EventArgs e)
    {
        #region 取得並處理參數
        if (Request.QueryString["fname"] != null)
        {
            rqfname = SafeIO.ToClear(Request.QueryString["fname"].ToString()).Trim().ToUpper();

            // 執行 Substring(1, 8) 邏輯
            if (rqfname.Length >= 9)
            {
                lcode = rqfname.Substring(1, 8);
            }
            else
            {
                lcode = rqfname; // 長度不足則取原值
            }
        }
        #endregion

        if (string.IsNullOrEmpty(lcode) || lcode.Length != 8)
        {
            Response.Write("<script>alert('法規代碼格式錯誤'); window.close();</script>");
            Response.End();
        }

        if (!IsPostBack)
        {
            GetDataList();
        }
    }

    protected void GetDataList()
    {
        // 設定 Header 控制項 ID
        printerlawheader.LSID = lcode;

        // 1. 公布日期 (固定顯示)
        AddRow("公布日期：", SafeIO.ToClear(printerlawheader.LNODATE));

        // 2. 修正日期 (固定標題，避免 TITLEDATE 為空時文字消失)
        string dateValue = "";

        // 判斷日期的優先順序：廢止日期 > 修正日期(LNNDATE) > 公布日期(LNODATE)
        if (!string.IsNullOrEmpty(printerlawheader.REPEALDATE))
        {
            dateValue = SafeIO.ToClear(printerlawheader.REPEALDATE);
        }
        else if (!string.IsNullOrEmpty(printerlawheader.LNNDATE))
        {
            dateValue = SafeIO.ToClear(printerlawheader.LNNDATE);
        }
        else
        {
            // 如果都沒有，至少顯示公布日期，確保頁面不留白
            dateValue = SafeIO.ToClear(printerlawheader.LNODATE);
        }

        // 這裡標題固定寫死為 "修正日期："，確保文字不會消失
        AddRow("修正日期：", dateValue);

        // 3. 沿革內容
        string sourceContent = oLawData.GetFilterLawContent(printerlawheader.LNSOURCE);
        AddFullRow(sourceContent);
    }

    private void AddRow(string title, string content)
    {
        HtmlTableRow tr = new HtmlTableRow();

        HtmlTableCell th = new HtmlTableCell("th");
        th.InnerText = title; // 這裡會因為 CSS 設定而靠右齊頭
        tr.Cells.Add(th);

        HtmlTableCell td = new HtmlTableCell("td");
        td.InnerHtml = content;
        tr.Cells.Add(td);

        mytable.Rows.Add(tr);
    }

    private void AddFullRow(string htmlContent)
    {
        HtmlTableRow tr = new HtmlTableRow();
        HtmlTableCell td = new HtmlTableCell("td");
        td.ColSpan = 2;
        td.Attributes["style"] = "padding-top:20px; line-height:1.7;";
        td.InnerHtml = htmlContent;
        tr.Cells.Add(td);
        mytable.Rows.Add(tr);
    }
}