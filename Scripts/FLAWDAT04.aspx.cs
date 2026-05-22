using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

public partial class Scripts_FLAWDAT04 : System.Web.UI.Page
{
    //QueryString 參數
    public string rqfname = "";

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
            GetDataList();
        }
    }
    protected void GetDataList()
    {
        //lawheader.tWidth = "30%";
        //lawheader.tAlign = "right";
        //lawheader.lWidth = "70%";
        lawheader.LSID = rqfname;
    }
    protected void btnEXEC2_Click(object sender, EventArgs e)
    {
        Response.Redirect(
            string.Format("FLAWQRY03.aspx?fname={0}&K1={1}&K2={2}&K3={3}&K4={4}", SafeIO.ToClear(rqfname), SafeIO.ToClear(txtK1.Text.Trim()), SafeIO.ToClear(txtK2.Text.Trim()), SafeIO.ToClear(txtK3.Text.Trim()), SafeIO.ToClear(txtK4.Text.Trim()))
            );
    }
}