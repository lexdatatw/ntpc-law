using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

public partial class Scripts_PrintFLAWDOC02 : System.Web.UI.Page
{
    //QueryString 參數
    public string rqrtype = "", rqrcode1 = "", rqrcode2 = "", rqrno = "", rqrsu = "";
    //Repeater暫存lsid
    string strTmpLsid = "";
    //法規資料類別
    CLawData oLawData = new CLawData();
    //相關法規資料類別
    CLawRela oLawRela = new CLawRela();

    protected void Page_Load(object sender, EventArgs e)
    {
        #region 取得前頁資料
        if (Request.QueryString["rtype"] != null) rqrtype = SafeIO.ToClear(Request.QueryString["rtype"].ToString()).Trim().ToUpper();
        if (Request.QueryString["RCODE1"] != null) rqrcode1 = SafeIO.ToClear(Request.QueryString["RCODE1"].ToString()).Trim().ToUpper();
        if (Request.QueryString["RCODE2"] != null) rqrcode2 = SafeIO.ToClear(Request.QueryString["RCODE2"].ToString()).Trim().ToUpper();
        if (Request.QueryString["RNO"] != null) rqrno = SafeIO.ToClear(Request.QueryString["RNO"].ToString()).Trim();
        if (Request.QueryString["RSU"] != null) rqrsu = SafeIO.ToClear(Request.QueryString["RSU"].ToString()).Trim().ToUpper();
        #endregion

        #region 檢查資料
        if (rqrtype != "C" && rqrtype != "J1" && rqrtype != "J2" && rqrtype != "D" && rqrtype != "Q" && rqrtype != "E" && rqrtype != "L" && rqrtype != "H" && rqrtype != "S") Server.TransferErrPage();
        if (rqrcode1 != "" && rqrcode1.Length < 8) Server.TransferErrPage();
        if (rqrtype == "L" && rqrcode1 == "") Server.TransferErrPage();
        if ((rqrtype == "J1" || rqrtype == "J2") && rqrcode2 == "") Server.TransferErrPage();
        if (rqrtype == "H" && rqrno == "") Server.TransferErrPage();
        if (rqrcode2 != "" && rqrcode2.Length != 8) Server.TransferErrPage();
        if (rqrsu != "" && rqrsu != "S") Server.TransferErrPage();
        #endregion

        if (!IsPostBack)
        {
            GetDataList();
        }
    }
    protected void GetDataList()
    {
        switch (rqrtype)
        {
            case "C":
                DataTable dtC = oLawRela.GetLawRelaSQLList(rqrtype, rqrcode2, rqrno);
                rptC.DataSource = dtC;
                rptC.DataBind();
                break;
            case "J1":
                DataTable dtJ1 = oLawRela.GetLawRelaSQLList(rqrtype, rqrcode2, rqrno);
                rptJ.DataSource = dtJ1;
                rptJ.DataBind();
                break;
            case "J2":
                DataTable dtJ2 = oLawRela.GetLawRelaSQLList(rqrtype, rqrcode2, rqrno);
                rptJ.DataSource = dtJ2;
                rptJ.DataBind();
                break;
            case "D":
                DataTable dtD = oLawRela.GetLawRelaSQLList(rqrtype, rqrcode2, rqrno);
                rptD.DataSource = dtD;
                rptD.DataBind();
                break;
            case "Q":
                DataTable dtQ = oLawRela.GetLawRelaSQLList(rqrtype, rqrcode2, rqrno);
                rptQ.DataSource = dtQ;
                rptQ.DataBind();
                break;
            case "E":
                DataTable dtE = oLawRela.GetLawRelaSQLList(rqrtype, rqrcode2, rqrno);
                rptE.DataSource = dtE;
                rptE.DataBind();
                break;
            case "L":
                DataTable dtL = oLawRela.GetLawRelaSQLList(rqrtype, rqrcode1.Substring(0, 8), rqrcode1.Substring(8, rqrcode1.Length - 8));
                rptL.DataSource = dtL;
                rptL.DataBind();
                break;
            case "H":
                DataTable dtH = oLawRela.GetLawRelaSQLList(rqrtype, rqrcode2, rqrno);
                rptH.DataSource = dtH;
                rptH.DataBind();
                break;
            case "S":
                DataTable dtS = oLawRela.GetLawRelaSQLList(rqrtype, rqrcode2, rqrno);
                rptS.DataSource = dtS;
                rptS.DataBind();
                break;
        }
    }
    protected void rptC_ItemDataBound(object sender, RepeaterItemEventArgs e)
    {
        if (e.Item.ItemType == ListItemType.AlternatingItem || e.Item.ItemType == ListItemType.Item)
        {
            Literal litRowNo = (Literal)e.Item.FindControl("litRowNo");
            Literal litTitle = (Literal)e.Item.FindControl("litTitle");
            Literal litCDATA = (Literal)e.Item.FindControl("litCDATA");

            litRowNo.Text = (e.Item.ItemIndex + 1).ToString();
            litTitle.Text = string.Format("{0}字第 {1} 號", SafeIO.ToClear(DataBinder.Eval(e.Item.DataItem, "CCASE").ToString()), SafeIO.ToClear(DataBinder.Eval(e.Item.DataItem, "CNO").ToString()));
            litCDATA.Text = SafeIO.HtmlEncode(DataBinder.Eval(e.Item.DataItem, "CDATA").ToString()).ToPRE();
        }
    }
    protected void rptJ_ItemDataBound(object sender, RepeaterItemEventArgs e)
    {
        if (e.Item.ItemType == ListItemType.Header)
        {
            Literal litrtype = (Literal)e.Item.FindControl("litrtype");
            Literal litRNO = (Literal)e.Item.FindControl("litRNO");

            litrtype.Text = SafeIO.ToClear(oLawData.GetLawHeader(rqrcode2).Rows[0]["LNNAME"].ToString());
            litRNO.Text = rqrno;
        }
        if (e.Item.ItemType == ListItemType.AlternatingItem || e.Item.ItemType == ListItemType.Item)
        {
            Literal litRowNo = (Literal)e.Item.FindControl("litRowNo");
            Literal litTitle = (Literal)e.Item.FindControl("litTitle");
            Literal litJDATA = (Literal)e.Item.FindControl("litJDATA");

            litRowNo.Text = (e.Item.ItemIndex + 1).ToString();
            litTitle.Text = string.Format("{0}年{1}字第 {2} 號", SafeIO.ToClear(DataBinder.Eval(e.Item.DataItem, "JYEAR").ToString().Trim()), SafeIO.ToClear(DataBinder.Eval(e.Item.DataItem, "JCASE").ToString().Trim()), SafeIO.ToClear(DataBinder.Eval(e.Item.DataItem, "JNO").ToString().Trim()));
            litJDATA.Text = SafeIO.HtmlEncode(DataBinder.Eval(e.Item.DataItem, "JDATA").ToString()).ToPRE();
        }
    }
    protected void rptD_ItemDataBound(object sender, RepeaterItemEventArgs e)
    {
        if (e.Item.ItemType == ListItemType.AlternatingItem || e.Item.ItemType == ListItemType.Item)
        {
            Literal litRowNo = (Literal)e.Item.FindControl("litRowNo");
            Literal litTitle = (Literal)e.Item.FindControl("litTitle");
            Literal litDDATA = (Literal)e.Item.FindControl("litDDATA");

            litRowNo.Text = (e.Item.ItemIndex + 1).ToString();
            litTitle.Text = string.Format("{0}", SafeIO.HtmlEncode(DataBinder.Eval(e.Item.DataItem, "DMEETING").ToString()));
            litDDATA.Text = SafeIO.HtmlEncode(DataBinder.Eval(e.Item.DataItem, "DDATA").ToString()).ToPRE();
        }
    }
    protected void rptQ_ItemDataBound(object sender, RepeaterItemEventArgs e)
    {
        if (e.Item.ItemType == ListItemType.AlternatingItem || e.Item.ItemType == ListItemType.Item)
        {
            Literal litRowNo = (Literal)e.Item.FindControl("litRowNo");
            Literal litTitle = (Literal)e.Item.FindControl("litTitle");
            Literal litQDATA = (Literal)e.Item.FindControl("litQDATA");

            litRowNo.Text = (e.Item.ItemIndex + 1).ToString();
            string strQWORD = DataBinder.Eval(e.Item.DataItem, "QWORD").ToString().Trim();

            if (strQWORD.Length > 0)
                litTitle.Text = SafeIO.HtmlEncode(strQWORD);
            else
                litTitle.Text = SafeIO.HtmlEncode(DataBinder.Eval(e.Item.DataItem, "QDATE").ToString().ToFullCDate()) + SafeIO.HtmlEncode(DataBinder.Eval(e.Item.DataItem, "QUNIT").ToString());

            litQDATA.Text = SafeIO.HtmlEncode(DataBinder.Eval(e.Item.DataItem, "QDATA").ToString()).ToPRE();
        }
    }
    protected void rptE_ItemDataBound(object sender, RepeaterItemEventArgs e)
    {
        if (e.Item.ItemType == ListItemType.AlternatingItem || e.Item.ItemType == ListItemType.Item)
        {
            Literal litRowNo = (Literal)e.Item.FindControl("litRowNo");
            Literal litTitle = (Literal)e.Item.FindControl("litTitle");
            Image imgFPE = (Image)e.Item.FindControl("imgFPE");
            Literal litEDATA = (Literal)e.Item.FindControl("litEDATA");

            litRowNo.Text = (e.Item.ItemIndex + 1).ToString();
            litTitle.Text = string.Format("{0}字第 {1} 號", SafeIO.ToClear(DataBinder.Eval(e.Item.DataItem, "ECASE").ToString()), SafeIO.ToClear(DataBinder.Eval(e.Item.DataItem, "ENO").ToString()));
            if (oLawRela.HasFPEFile(DataBinder.Eval(e.Item.DataItem, "ECODE").ToString().Trim(), DataBinder.Eval(e.Item.DataItem, "ENO").ToString().Trim()))
            {
                imgFPE.ImageUrl = "/images/file.gif";
                imgFPE.ImageAlign = ImageAlign.Middle;
                imgFPE.AlternateText = "附件檔案";
            }
            else
            {
                imgFPE.Visible = false;
            }
            litEDATA.Text = SafeIO.HtmlEncode(DataBinder.Eval(e.Item.DataItem, "EDATA").ToString()).ToPRE();
        }
    }
    protected void rptS_ItemDataBound(object sender, RepeaterItemEventArgs e)
    {
        if (e.Item.ItemType == ListItemType.AlternatingItem || e.Item.ItemType == ListItemType.Item)
        {
            Literal litRowNo = (Literal)e.Item.FindControl("litRowNo");
            Literal litEDATE = (Literal)e.Item.FindControl("litEDATE");
            Literal litEDATA = (Literal)e.Item.FindControl("litEDATA");
            Image imgFPE = (Image)e.Item.FindControl("imgFPE");
            Literal litEANO = (Literal)e.Item.FindControl("litEANO");

            litRowNo.Text = (e.Item.ItemIndex + 1).ToString();
            litEDATE.Text = SafeIO.HtmlEncode(DataBinder.Eval(e.Item.DataItem, "EDATE").ToString().ToShortCDate("."));
            litEDATA.Text = SafeIO.HtmlEncode(DataBinder.Eval(e.Item.DataItem, "EDATA").ToString());
            if (oLawRela.HasFPEFile(DataBinder.Eval(e.Item.DataItem, "ECODE").ToString().Trim(), DataBinder.Eval(e.Item.DataItem, "ENO").ToString().Trim()))
            {
                imgFPE.ImageUrl = "/images/file.gif";
                imgFPE.ImageAlign = ImageAlign.Middle;
                imgFPE.AlternateText = "附件檔案";
            }
            else
            {
                imgFPE.Visible = false;
            }
            litEANO.Text = SafeIO.HtmlEncode(SafeIO.HtmlEncode(DataBinder.Eval(e.Item.DataItem, "EANO").ToString()));
        }
    }
    protected void rptL_ItemDataBound(object sender, RepeaterItemEventArgs e)
    {
        if (e.Item.ItemType == ListItemType.AlternatingItem || e.Item.ItemType == ListItemType.Item)
        {
            controls_printerlawheader printerlawheader = (controls_printerlawheader)e.Item.FindControl("printerlawheader");
            Literal litFLNO = (Literal)e.Item.FindControl("litFLNO");
            Literal litFLDATA = (Literal)e.Item.FindControl("litFLDATA");

            if (strTmpLsid != DataBinder.Eval(e.Item.DataItem, "RCODE2").ToString())
            {
                printerlawheader.tNoWarp = true;
                printerlawheader.LSID = DataBinder.Eval(e.Item.DataItem, "RCODE2").ToString();
                strTmpLsid = SafeIO.ToClear(DataBinder.Eval(e.Item.DataItem, "RCODE2").ToString());
            }
            else
            {
                printerlawheader.Visible = false;
            }
            litFLNO.Text = SafeIO.ToClear(oLawData.GetLawNo(DataBinder.Eval(e.Item.DataItem, "FLNO").ToString(), printerlawheader.isCommand, "doc02"));
            litFLDATA.Text = SafeIO.ToClear(DataBinder.Eval(e.Item.DataItem, "FLDATA").ToString()).RemoveGist(printerlawheader.isCommand).ToPRE();
        }
    }
    protected void rptH_ItemDataBound(object sender, RepeaterItemEventArgs e)
    {
        if (e.Item.ItemType == ListItemType.Header)
        {
            controls_printerlawheader printerlawheader = (controls_printerlawheader)e.Item.FindControl("printerlawheader");
            Literal litFLDATA = (Literal)e.Item.FindControl("litFLDATA");
            DropDownList ddlLOTIME = (DropDownList)e.Item.FindControl("ddlLOTIME");

            DataTable dt = oLawRela.GetFlnoLawContent(rqrcode2, rqrno);
            DataTable dtR = oLawData.GetFLOIDXList(rqrcode2, rqrno);

            printerlawheader.tWidth = "86";
            printerlawheader.tNoWarp = true;
            printerlawheader.lFLNO = true;
            printerlawheader.LSID = rqrcode2;
            litFLDATA.Text = SafeIO.ToClear(oLawData.GetFilterLawContent(dt.Rows[0]["FLDATA"].ToString()));
            int i = 0;
            foreach (DataRow item in dtR.Rows)
            {
                i++;
                ddlLOTIME.Items.Add(new ListItem(SafeIO.ToClear(item["LOTIME"].ToString()).ToFullCDate() + "修正前原條文", i.ToString()));
            }
        }
        if (e.Item.ItemType == ListItemType.AlternatingItem || e.Item.ItemType == ListItemType.Item)
        {
            Literal litLOTIME = (Literal)e.Item.FindControl("litLOTIME");
            HyperLink hlkTag = (HyperLink)e.Item.FindControl("hlkTag");
            Literal litLODATA = (Literal)e.Item.FindControl("litLODATA");

            litLOTIME.Text = string.Format("{0}", SafeIO.HtmlEncode(DataBinder.Eval(e.Item.DataItem, "LOTIME").ToString().ToFullCDate()));
            hlkTag.Attributes["name"] = string.Format("{0}", SafeIO.HtmlEncode((e.Item.ItemIndex + 1).ToString()));
            litLODATA.Text = string.Format("{0}", oLawData.GetFilterLawContent(SafeIO.HtmlEncode(DataBinder.Eval(e.Item.DataItem, "LODATA").ToString())));
        }
    }
}