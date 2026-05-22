using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.HtmlControls;
using System.Web.UI.WebControls;

public partial class Scripts_FLAWDAT03 : System.Web.UI.Page
{
    //QueryString 參數
    public string rqfname = "";
    //法規資料類別
    CLawData oLawData = new CLawData();

    protected void Page_Load(object sender, EventArgs e)
    {
        #region 當前路徑
        Literal litPath = (Literal)Master.FindControl("litPath");
        if (Session["Path"] == null)
        {
            Session["Path"] = "";
        }
        litPath.Text = string.Format("{0}&nbsp;&gt;&nbsp;<a href='{1}'>法規檢索</a>",SafeIO.ToClear(Session["Path"].ToString()), SafeIO.ToClear(Request.RawUrl));
        #endregion

        #region 取得前頁資料
        if (Request.QueryString["fname"] != null) rqfname = SafeIO.ToClear(Request.QueryString["fname"].ToString()).Trim().ToUpper();
        #endregion

        #region 檢查資料
        if (rqfname.Length != 8) Server.TransferErrPage();
        #endregion

        if (!IsPostBack)
        {
            GetDataList();
        }
    }
    protected void GetDataList()
    {
        lawheader.LSID = rqfname;
        DataTable dt = oLawData.GetLawContentSelectChapter(rqfname);
        //組Html
        //章節
        HtmlAnchor a;
        Literal lit;
        //HtmlTableRow tr = new HtmlTableRow();
        //HtmlTableCell td = new HtmlTableCell("td");
        //td.NoWrap = true;
        //td.Width = "88px";
        //td.InnerHtml = "&nbsp;";
        //tr.Cells.Add(td);
        //td = new HtmlTableCell("td");
        for (int i = 0; i < dt.Rows.Count; i++)
        {
            DataRow drSelectChapter = dt.Rows[i];
            
            a = new HtmlAnchor();
            lit = new Literal();
            a.HRef = string.Format("FLAWDAT0201.aspx?lcode={0}&beginpos={1}", SafeIO.UrlEncode(rqfname), SafeIO.UrlEncode((i + 1).ToString()));
            a.InnerHtml = string.Format("{0}", SafeIO.ToClear(drSelectChapter["LCDATA"].ToString()).Replace(" ", "&nbsp;"));
            lit.Text = string.Format("&nbsp;&nbsp;§&nbsp;{0}<br />", SafeIO.ToClear(drSelectChapter["LCNO"].ToString()));
            //td.NoWrap = true;
            //td.Align = "left";
            //td.Attributes["class"] = "my-chapter";
            mytable.Controls.Add(a);
            mytable.Controls.Add(lit);
        }
        //tr.Cells.Add(td);
        //mytable.Rows.Add(tr);
    }
}