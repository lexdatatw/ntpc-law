using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

public partial class Scripts_FLAWDAT07 : System.Web.UI.Page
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
        litPath.Text = string.Format("{0}&nbsp;&gt;&nbsp;<a href='{1}'>法規檢索</a>", SafeIO.ToClear(Session["Path"].ToString()), SafeIO.ToClear(Request.RawUrl));
        #endregion

        #region 取得前頁資料
        if (Request.QueryString["fname"] != null) rqfname = SafeIO.ToClear(Request.QueryString["fname"].ToString()).Trim().ToUpper();
        #endregion

        #region 檢查資料
        if (rqfname.Length != 8) Server.TransferErrPage();
        #endregion

        if (!IsPostBack)
        {
            printer.PageUrl = Request.Url.Query;
            printer.PrintType = printerType.FLAWDAT07;
            GetDataList();
        }
    }
    protected void GetDataList()
    {
        //lawheader.tWidth = "86";
        //lawheader.tHeight = "23";
        //lawheader.tAlign = "right";
        //lawheader.lWidth = "510";
        //lawheader.lHeight = "23";
        lawheader.LSID = rqfname;
        litLNODATE.Text = SafeIO.ToClear(lawheader.LNODATE);
        if (lawheader.REPEALDATE!="")
        {
            litTitleDATE.Text = SafeIO.ToClear(lawheader.TITLEDATE);
            litDATE.Text = SafeIO.ToClear(lawheader.REPEALDATE);
        }
        else
        {
            litTitleDATE.Text = SafeIO.ToClear(lawheader.TITLEDATE);
            litDATE.Text = SafeIO.ToClear(lawheader.LNNDATE);
        }
        litLNSDATE.Text = SafeIO.ToClear(lawheader.LNSDATE);
        litLNSOURCE.Text = (oLawData.GetFilterLawContent(lawheader.LNSOURCE));
    }
}