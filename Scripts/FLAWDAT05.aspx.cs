using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

public partial class Scripts_FLAWDAT05 : System.Web.UI.Page
{
    //QueryString 參數
    public string rqfname = "";
    //法規資料類別
    CLawData oLawData = new CLawData();
    //起始條號
    public string firstNo;
    //結尾條號
    public string lastNo;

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

        GetDataList();
    }
    protected void GetDataList()
    {
        //lawheader.tWidth = "29%";
        //lawheader.tAlign = "right";
        //lawheader.tNoWarp = true;
        lawheader.lWidth = "";
        //lawheader.lColSpan = 2;
        lawheader.LSID = rqfname;
        DataTable dt = oLawData.GetLawContent(rqfname);
        if (dt.Rows.Count > 0)
        {
            firstNo = SafeIO.ToClear(dt.Rows[0]["FLNO"].ToString());
            lastNo = SafeIO.ToClear(dt.Rows[dt.Rows.Count - 1]["FLNO"].ToString());
            tdArticleNoRange.InnerHtml = string.Format("自第 {0} 條至 {1} 條", firstNo, lastNo);
        }
        else
        {
            Server.TransferErrPage();
        }
    }
    protected void btnEXEC_Click(object sender, EventArgs e)
    {
        //Server.Transfer(
        //    SafeIO.IsLocalUrl(
        //        string.Format("/Scripts/FLAWDAT09.aspx?fcode={0}&flno={1}", SafeIO.ToClear(rqfname), SafeIO.ToClear(txtFLNO.Text.Trim()))
        //        )
        //    );
        Response.Redirect(string.Format("/Scripts/FLAWDAT09.aspx?fcode={0}&flno={1}",(rqfname), (txtFLNO.Text.Trim())));
    }
    protected void btnFullDoc_Click(object sender, EventArgs e)
    {
        if (oLawData.HasChapter(rqfname))
        {
            Server.Transfer(
                string.Format("/Scripts/FLAWDAT0201.aspx?lcode={0}", SafeIO.ToClear(rqfname))
                );
        }
        else
        {
            Server.Transfer(
                string.Format("/Scripts/FLAWDAT0202.aspx?fcode={0}", SafeIO.ToClear(rqfname))
                );
        }
    }
}