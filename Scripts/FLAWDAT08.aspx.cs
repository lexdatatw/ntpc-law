using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

public partial class Scripts_FLAWDAT08 : System.Web.UI.Page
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
            GetDataList();
        }
    }
    protected void GetDataList()
    {
        lawheader.tAlign = "right";
        lawheader.tNoWarp = true;
        lawheader.LSID = rqfname;
        DataTable dt = oLawData.GetFLORIGList(rqfname);
        if (dt.Rows.Count > 0)
        {
            int i = 0;
            foreach (DataRow item in dt.Rows)
            {
                i++;
                ddlLOTIME.Items.Add(new ListItem(SafeIO.HtmlEncode(item["LOTIME"].ToString().ToFullCDate()) + "修正前原條文", i.ToString()));
            }
            rptList.DataSource = dt;
            rptList.DataBind();
        }
        else
        {
            Server.TransferErrPage();
        }
    }
    protected void rptList_ItemDataBound(object sender, RepeaterItemEventArgs e)
    {
        if (e.Item.ItemType == ListItemType.AlternatingItem || e.Item.ItemType == ListItemType.Item)
        {
            Literal litLOTIME = (Literal)e.Item.FindControl("litLOTIME");
            HyperLink hlkTag = (HyperLink)e.Item.FindControl("hlkTag");
            Literal litLODATA = (Literal)e.Item.FindControl("litLODATA");

            litLOTIME.Text = string.Format("{0}", SafeIO.ToClear(DataBinder.Eval(e.Item.DataItem, "LOTIME").ToString().ToFullCDate()));
            hlkTag.Attributes["name"] = string.Format("{0}", SafeIO.HtmlEncode((e.Item.ItemIndex + 1).ToString()));
            litLODATA.Text = string.Format("{0}", SafeIO.ToClear(oLawData.GetFilterLawContent(DataBinder.Eval(e.Item.DataItem, "LODATA").ToString())));

        }
    }
    //protected void btnExec_Click(object sender, EventArgs e)
    //{
    //    Server.Transfer(
    //        SafeIO.IsLocalUrl(
    //            string.Format("FLAWDAT08.aspx?fname={0}#{1}", SafeIO.Verify_SQLString(Request.QueryString["fname"].ToString()), SafeIO.Verify_SQLString(ddlLOTIME.SelectedValue), true)
    //            )
    //        );
    //}
}