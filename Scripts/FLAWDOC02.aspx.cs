using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

public partial class Scripts_FLAWDOC02 : System.Web.UI.Page
{
    //QueryString 參數
    public string rqrtype = "", rqrcode1 = "", rqrcode2 = "", rqrno = "", rqrsu = "";
    //Repeater暫存lsid
    string strTmpLsid = "";
    //法規資料類別
    CLawData oLawData = new CLawData();
    //相關法規資料類別
    CLawRela oLawRela = new CLawRela();

    string _select = string.Empty;

    protected void Page_Init(object sender, EventArgs e)
    {
        _select = (string.IsNullOrWhiteSpace(Request["ctl00$cph_content$rptH$ctl00$ddlLOTIME"])) ? "" : SafeIO.ClearHtmlFrag(Request["ctl00$cph_content$rptH$ctl00$ddlLOTIME"].Trim());
    }
    protected void Page_Load(object sender, EventArgs e)
    {
        #region 當前路徑
        Literal litPath = (Literal)Master.FindControl("litPath");
        if (Session["Path"] == null)
        {
            Session["Path"] = "";
        }
        litPath.Text = string.Format("{0}&nbsp;&gt;&nbsp;<a href='{1}'>相關實務見解</a>", SafeIO.ToClear(Session["Path"].ToString()), SafeIO.ToClear(Request.RawUrl));
        #endregion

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
            printer.PageUrl = Request.Url.Query;
            printer.PrintType = printerType.FLAWDOC02;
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
            HyperLink hlkTitle = (HyperLink)e.Item.FindControl("hlkTitle");
            Literal litCDATA = (Literal)e.Item.FindControl("litCDATA");

            litRowNo.Text = (e.Item.ItemIndex + 1).ToString();
            hlkTitle.Text = string.Format("{0}字第 {1} 號", SafeIO.HtmlEncode(DataBinder.Eval(e.Item.DataItem, "CCASE").ToString()), SafeIO.HtmlEncode(DataBinder.Eval(e.Item.DataItem, "CNO").ToString()));
            hlkTitle.NavigateUrl = string.Format("FLAWDOC03.aspx?rtype={0}&ccode={1}&cno={2}", SafeIO.UrlEncode(rqrtype), SafeIO.UrlEncode(DataBinder.Eval(e.Item.DataItem, "CCODE").ToString().Trim()), SafeIO.UrlEncode(DataBinder.Eval(e.Item.DataItem, "CNO").ToString().Trim()));
            litCDATA.Text = SafeIO.ToClear(DataBinder.Eval(e.Item.DataItem, "CDATA").ToString());//.ToPRE();
        }
    }
    protected void rptJ_ItemDataBound(object sender, RepeaterItemEventArgs e)
    {
        if (e.Item.ItemType == ListItemType.Header)
        {
            HyperLink hlkrtype = (HyperLink)e.Item.FindControl("hlkrtype");
            Literal litRNO = (Literal)e.Item.FindControl("litRNO");

            hlkrtype.NavigateUrl = string.Format("FLAWDAT01.aspx?lncode={0}", "1" + rqrcode2);
            hlkrtype.Text = SafeIO.ToClear(oLawData.GetLawHeader(rqrcode2).Rows[0]["LNNAME"].ToString());
            litRNO.Text = rqrno;
        }
        if (e.Item.ItemType == ListItemType.AlternatingItem || e.Item.ItemType == ListItemType.Item)
        {
            Literal litRowNo = (Literal)e.Item.FindControl("litRowNo");
            HyperLink hlkTitle = (HyperLink)e.Item.FindControl("hlkTitle");
            Literal litJDATA = (Literal)e.Item.FindControl("litJDATA");

            litRowNo.Text = (e.Item.ItemIndex + 1).ToString();
            hlkTitle.Text = string.Format("{0}年{1}字第 {2} 號", SafeIO.HtmlEncode(DataBinder.Eval(e.Item.DataItem, "JYEAR").ToString().Trim()), SafeIO.HtmlEncode(DataBinder.Eval(e.Item.DataItem, "JCASE").ToString().Trim()), SafeIO.HtmlEncode(DataBinder.Eval(e.Item.DataItem, "JNO").ToString().Trim()));
            hlkTitle.NavigateUrl = string.Format("FLAWDOC03.aspx?rtype={0}&jcode={1}&jyear={2}&jcase={3}&jno={4}&jnumber={5}", SafeIO.UrlEncode(rqrtype), SafeIO.UrlEncode(DataBinder.Eval(e.Item.DataItem, "JCODE").ToString().Trim()), SafeIO.UrlEncode(DataBinder.Eval(e.Item.DataItem, "JYEAR").ToString().Trim()), SafeIO.UrlEncode(DataBinder.Eval(e.Item.DataItem, "JCASE").ToString().Trim()), SafeIO.UrlEncode(DataBinder.Eval(e.Item.DataItem, "JNO").ToString().Trim()), SafeIO.UrlEncode(DataBinder.Eval(e.Item.DataItem, "JNUMBER").ToString().Trim()));
            litJDATA.Text = SafeIO.ToClear(DataBinder.Eval(e.Item.DataItem, "JDATA").ToString());//.ToPRE();
        }
    }
    protected void rptD_ItemDataBound(object sender, RepeaterItemEventArgs e)
    {
        if (e.Item.ItemType == ListItemType.AlternatingItem || e.Item.ItemType == ListItemType.Item)
        {
            Literal litRowNo = (Literal)e.Item.FindControl("litRowNo");
            HyperLink hlkTitle = (HyperLink)e.Item.FindControl("hlkTitle");
            Literal litDDATA = (Literal)e.Item.FindControl("litDDATA");

            litRowNo.Text = (e.Item.ItemIndex + 1).ToString();
            hlkTitle.Text = string.Format("{0}", SafeIO.HtmlEncode(DataBinder.Eval(e.Item.DataItem, "DMEETING").ToString()));
            hlkTitle.NavigateUrl = string.Format("FLAWDOC03.aspx?rtype={0}&dcode={1}&ddate={2}&dno={3}", SafeIO.UrlEncode(rqrtype), SafeIO.UrlEncode(DataBinder.Eval(e.Item.DataItem, "DCODE").ToString().Trim()), SafeIO.UrlEncode(DataBinder.Eval(e.Item.DataItem, "DDATE").ToString().Trim()), SafeIO.UrlEncode(DataBinder.Eval(e.Item.DataItem, "DNO").ToString().Trim()));
            litDDATA.Text = SafeIO.ToClear(DataBinder.Eval(e.Item.DataItem, "DDATA").ToString());//.ToPRE();
        }
    }
    protected void rptQ_ItemDataBound(object sender, RepeaterItemEventArgs e)
    {
        if (e.Item.ItemType == ListItemType.AlternatingItem || e.Item.ItemType == ListItemType.Item)
        {
            Literal litRowNo = (Literal)e.Item.FindControl("litRowNo");
            HyperLink hlkTitle = (HyperLink)e.Item.FindControl("hlkTitle");
            Literal litQDATA = (Literal)e.Item.FindControl("litQDATA");

            litRowNo.Text = (e.Item.ItemIndex + 1).ToString();
            string strQWORD = DataBinder.Eval(e.Item.DataItem, "QWORD").ToString().Trim();

            if (strQWORD.Length > 0)
                hlkTitle.Text = SafeIO.HtmlEncode(strQWORD);
            else
                hlkTitle.Text = SafeIO.HtmlEncode(DataBinder.Eval(e.Item.DataItem, "QDATE").ToString().ToFullCDate()) + SafeIO.HtmlEncode(DataBinder.Eval(e.Item.DataItem, "QUNIT").ToString());

            hlkTitle.NavigateUrl = string.Format("FLAWDOC03.aspx?rtype={0}&QCODE={1}&QDATE={2}&QNO={3}", SafeIO.UrlEncode(rqrtype), SafeIO.UrlEncode(DataBinder.Eval(e.Item.DataItem, "QCODE").ToString().Trim()), SafeIO.UrlEncode(DataBinder.Eval(e.Item.DataItem, "QDATE").ToString().Trim()), SafeIO.UrlEncode(DataBinder.Eval(e.Item.DataItem, "QNO").ToString().Trim()));
            litQDATA.Text = SafeIO.ToClear(DataBinder.Eval(e.Item.DataItem, "QDATA").ToString());//.ToPRE();
        }
    }
    protected void rptE_ItemDataBound(object sender, RepeaterItemEventArgs e)
    {
        if (e.Item.ItemType == ListItemType.AlternatingItem || e.Item.ItemType == ListItemType.Item)
        {
            Literal litRowNo = (Literal)e.Item.FindControl("litRowNo");
            HyperLink hlkTitle = (HyperLink)e.Item.FindControl("hlkTitle");
            Image imgFPE = (Image)e.Item.FindControl("imgFPE");
            Literal litEDATA = (Literal)e.Item.FindControl("litEDATA");

            litRowNo.Text = (e.Item.ItemIndex + 1).ToString();
            hlkTitle.Text = string.Format("{0}字第 {1} 號", SafeIO.HtmlEncode(DataBinder.Eval(e.Item.DataItem, "ECASE").ToString()), SafeIO.HtmlEncode(DataBinder.Eval(e.Item.DataItem, "ENO").ToString()));
            hlkTitle.NavigateUrl = string.Format("FLAWDOC03.aspx?rtype={0}&ecode={1}&ecase={2}&eno={3}", SafeIO.UrlEncode(rqrtype), SafeIO.UrlEncode(DataBinder.Eval(e.Item.DataItem, "ECODE").ToString().Trim()), SafeIO.UrlEncode(DataBinder.Eval(e.Item.DataItem, "ECASE").ToString().Trim()), SafeIO.UrlEncode(DataBinder.Eval(e.Item.DataItem, "ENO").ToString().Trim()));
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
            litEDATA.Text = SafeIO.ToClear(DataBinder.Eval(e.Item.DataItem, "EDATA").ToString());//.ToPRE();
        }
    }
    protected void rptS_ItemDataBound(object sender, RepeaterItemEventArgs e)
    {
        if (e.Item.ItemType == ListItemType.AlternatingItem || e.Item.ItemType == ListItemType.Item)
        {
            Literal litRowNo = (Literal)e.Item.FindControl("litRowNo");
            Literal litEDATE = (Literal)e.Item.FindControl("litEDATE");
            HyperLink hlkEDATA = (HyperLink)e.Item.FindControl("hlkEDATA");
            Image imgFPE = (Image)e.Item.FindControl("imgFPE");
            Literal litEANO = (Literal)e.Item.FindControl("litEANO");

            litRowNo.Text = (e.Item.ItemIndex + 1).ToString();
            litEDATE.Text = SafeIO.ToClear(DataBinder.Eval(e.Item.DataItem, "EDATE").ToString().ToShortCDate("."));
            hlkEDATA.Text = SafeIO.ToClear(DataBinder.Eval(e.Item.DataItem, "EDATA").ToString());
            hlkEDATA.NavigateUrl = string.Format("/Scripts/Su_contents03.aspx?NO={0}&ecode={1}&ecase={2}&eno={3}&EANO={4}&EDATE={5}", SafeIO.UrlEncode("3"), SafeIO.UrlEncode(DataBinder.Eval(e.Item.DataItem, "ECODE").ToString()), SafeIO.UrlEncode(DataBinder.Eval(e.Item.DataItem, "ECASE").ToString()), SafeIO.UrlEncode(DataBinder.Eval(e.Item.DataItem, "ENO").ToString()), SafeIO.UrlEncode(DataBinder.Eval(e.Item.DataItem, "EANO").ToString()), SafeIO.UrlEncode(DataBinder.Eval(e.Item.DataItem, "EDATE").ToString()));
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
            litEANO.Text = SafeIO.ToClear(DataBinder.Eval(e.Item.DataItem, "EANO").ToString());
        }
    }
    protected void rptL_ItemDataBound(object sender, RepeaterItemEventArgs e)
    {
        if (e.Item.ItemType == ListItemType.AlternatingItem || e.Item.ItemType == ListItemType.Item)
        {
            controls_lawheader lawheader = (controls_lawheader)e.Item.FindControl("lawheader");
            HyperLink hlkFLNO = (HyperLink)e.Item.FindControl("hlkFLNO");
            Literal litFLDATA = (Literal)e.Item.FindControl("litFLDATA");

            if (strTmpLsid != DataBinder.Eval(e.Item.DataItem, "RCODE2").ToString())
            {
                //lawheader.tNoWarp = true;
                //lawheader.tAlign = "right";
                lawheader.LSID = DataBinder.Eval(e.Item.DataItem, "RCODE2").ToString();
                strTmpLsid = DataBinder.Eval(e.Item.DataItem, "RCODE2").ToString();
            }
            else
            {
                lawheader.Visible = false;
            }
            hlkFLNO.Text = oLawData.GetLawNo(SafeIO.HtmlEncode(DataBinder.Eval(e.Item.DataItem, "FLNO").ToString()), lawheader.isCommand, "doc02");
            hlkFLNO.NavigateUrl = string.Format("FLAWDOC01.aspx?fcode={0}&flno={1}", SafeIO.UrlEncode(DataBinder.Eval(e.Item.DataItem, "RCODE2").ToString().Trim()), SafeIO.UrlEncode(DataBinder.Eval(e.Item.DataItem, "RNO").ToString().Trim()));
            //litFLDATA.Text = SafeIO.ToClear(DataBinder.Eval(e.Item.DataItem, "FLDATA").ToString()).RemoveGist(lawheader.isCommand);//.ToPRE();
            litFLDATA.Text = SafeIO.ToClear(oLawData.GetFilterLawContent(DataBinder.Eval(e.Item.DataItem, "FLDATA").ToString())).RemoveGist(lawheader.isCommand);
        }
    }
    protected void rptH_ItemDataBound(object sender, RepeaterItemEventArgs e)
    {
        if (e.Item.ItemType == ListItemType.Header)
        {
            controls_lawheader lawheader = (controls_lawheader)e.Item.FindControl("lawheader");
            Literal litFLDATA = (Literal)e.Item.FindControl("litFLDATA");
            DropDownList ddlLOTIME = (DropDownList)e.Item.FindControl("ddlLOTIME");

            DataTable dt = oLawRela.GetFlnoLawContent(rqrcode2, rqrno);
            DataTable dtR = oLawData.GetFLOIDXList(rqrcode2, rqrno);

            //lawheader.tNoWarp = true;
            //lawheader.tAlign = "right";
            lawheader.lFLNO = true;
            lawheader.LSID = rqrcode2;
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

            litLOTIME.Text = string.Format("{0}", SafeIO.ToClear(DataBinder.Eval(e.Item.DataItem, "LOTIME").ToString().ToFullCDate()));
            hlkTag.Attributes["name"] = string.Format("{0}", SafeIO.HtmlEncode((e.Item.ItemIndex + 1).ToString()));
            litLODATA.Text = string.Format("{0}", SafeIO.ToClear(oLawData.GetFilterLawContent(DataBinder.Eval(e.Item.DataItem, "LODATA").ToString())));
        }
       

    }
    //protected void btnExec_Click(object sender, EventArgs e)
    //{
    //    Server.Transfer(
    //            string.Format("FLAWDOC02.aspx?rtype=H&RCODE2={0}&RNO={1}#{2}", SafeIO.ToClear(Request.QueryString["RCODE2"].ToString()), SafeIO.ToClear(Request.QueryString["RNO"].ToString()), SafeIO.ToClear(_select), true)
    //        );
    //}

}