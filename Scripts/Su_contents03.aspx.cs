using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Web;
using System.Web.UI;
using System.Web.UI.HtmlControls;
using System.Web.UI.WebControls;

public partial class Scripts_Su_contents03 : System.Web.UI.Page
{
    //QueryString 參數
    public string rqno = "", rqecode = "", rqecase = "", rqeno = "", rqk1 = "", rqk2 = "", rqk3 = "", rqk4 = "", rqn1 = "", rqn2 = "", rqeano = "", rqedate = "", rqstartdate = "", rqenddate = "";
    //法規資料類別
    CLawData oLawData = new CLawData();
    //相關法規資料類別
    CLawRela oLawRela = new CLawRela();

    protected void Page_Load(object sender, EventArgs e)
    {
        #region 當前路徑
        Literal litPath = (Literal)Master.FindControl("litPath");
        if (Session["Path"] == null)
        {
            Session["Path"] = "";
        }
        litPath.Text = string.Format("{0}&nbsp;&gt;&nbsp;<a href='{1}'>查閱內容</a>", SafeIO.ToClear(Session["Path"].ToString()), SafeIO.ToClear(Request.RawUrl));
        #endregion

        #region 取得前頁資料
        if (Request.QueryString["NO"] != null) rqno = SafeIO.ToClear(Request.QueryString["NO"].ToString()).Trim();
        if (Request.QueryString["ecode"] != null) rqecode = SafeIO.ToClear(Request.QueryString["ecode"].ToString()).Trim();
        if (Request.QueryString["ecase"] != null) rqecase = SafeIO.ToClear(Request.QueryString["ecase"].ToString()).Trim();
        if (Request.QueryString["eno"] != null) rqeno = SafeIO.ToClear(Request.QueryString["eno"].ToString()).Trim();
        if (Request.QueryString["K1"] != null) rqk1 = SafeIO.ToClear(Request.QueryString["K1"].ToString()).Trim();
        if (Request.QueryString["K2"] != null) rqk2 = SafeIO.ToClear(Request.QueryString["K2"].ToString()).Trim();
        if (Request.QueryString["K3"] != null) rqk3 = SafeIO.ToClear(Request.QueryString["K3"].ToString()).Trim();
        if (Request.QueryString["K4"] != null) rqk4 = SafeIO.ToClear(Request.QueryString["K4"].ToString()).Trim();
        if (Request.QueryString["N1"] != null) rqn1 = SafeIO.ToClear(Request.QueryString["N1"].ToString()).Trim();
        if (Request.QueryString["N2"] != null) rqn2 = SafeIO.ToClear(Request.QueryString["N2"].ToString()).Trim();
        if (Request.QueryString["EANO"] != null) rqeano = SafeIO.ToClear(Request.QueryString["EANO"].ToString()).Trim();
        if (Request.QueryString["EDATE"] != null) rqedate = SafeIO.ToClear(Request.QueryString["EDATE"].ToString()).Trim();
        if (Request.QueryString["startdate"] != null) rqstartdate = SafeIO.ToClear(Request.QueryString["startdate"].ToString()).Trim();
        if (Request.QueryString["enddate"] != null) rqenddate = SafeIO.ToClear(Request.QueryString["enddate"].ToString()).Trim();
        #endregion

        #region 檢查資料
        if (rqno.Length > 1) Server.TransferErrPage();
        if (rqecode.Length > 6) Server.TransferErrPage();
        if (rqecase.Length == 0) Server.TransferErrPage();
        if (rqeno.Length > 20) Server.TransferErrPage();
        string alert = "";
        if (!Validation.submitForm(rqk1, ref alert)) Server.TransferErrPage(alert);
        if (!Validation.submitForm(rqk2, ref alert)) Server.TransferErrPage(alert);
        if (!Validation.submitForm(rqk3, ref alert)) Server.TransferErrPage(alert);
        if (!Validation.submitForm(rqk4, ref alert)) Server.TransferErrPage(alert);
        if (!Validation.submitForm(rqn1, ref alert)) Server.TransferErrPage(alert);
        if (!Validation.submitForm(rqn2, ref alert)) Server.TransferErrPage(alert);
        if (!Validation.submitForm(rqeano, ref alert)) Server.TransferErrPage(alert);
        if (!Validation.submitForm(rqedate, ref alert)) Server.TransferErrPage(alert);
        if (!Validation.check_date(rqstartdate, rqenddate)) Server.TransferErrPage("輸入日期期間錯誤！請檢查後重新輸入...");
        #endregion

        if (!IsPostBack)
        {
            printer.PageUrl = Request.Url.Query;
            printer.PrintType = printerType.Su_contents03;
            GetDataList();
        }
    }
    protected void GetDataList()
    {
        DataTable dt = oLawRela.GetAppealData(rqeano, rqedate);
        if (dt.Rows.Count > 0)
        {
            litEANO.Text = SafeIO.HtmlEncode(dt.Rows[0]["EANO"].ToString());
            litEDATA.Text = SafeIO.HtmlEncode(dt.Rows[0]["EDATA"].ToString()).ToHighlight(rqk1).ToHighlight(rqk2).ToHighlight(rqk3).ToHighlight(rqk4);
            litEDATE.Text = SafeIO.HtmlEncode(dt.Rows[0]["EDATE"].ToString().ToFullCDate());
            if (dt.Rows[0]["ECASE"].ToString() != "*無*")
            {
                litECASE.Text = string.Format("{0}字第 {1} 號", SafeIO.HtmlEncode(dt.Rows[0]["ECASE"].ToString()), SafeIO.HtmlEncode(dt.Rows[0]["ENO"].ToString()));
            }
            else
            {
                trECASE.Visible = false;
            }
            hlkRelaLawTitle.NavigateUrl = string.Format("FLAWHIS02.aspx?type=S&rcode1={0}&rcode2=&rsu=S&rdate={1}", SafeIO.UrlEncode(string.Format("{0}{1}{2}", rqecode, rqecase.PadRight(20 - (Encoding.Default.GetBytes(rqecase).Length - rqecase.Length),' '), rqeno)), SafeIO.UrlEncode(rqedate));
            DataTable dtS = oLawRela.GetAppealRelaLaw(rqecode, rqecase, rqeno, rqedate);
            if (dtS.Rows.Count > 0)
            {
                string fcode = "";
                string tmp = "", stmp = "";
                int i = 0;
                fcode = dtS.Rows[0]["RCODE2"].ToString();
                foreach (DataRow item in dtS.Rows)
                {
                    if (fcode == item["RCODE2"].ToString())
                    {
                        tmp += item["RNO"].ToString() + ",";
                    }
                    else
                    {
                        if (tmp.Substring(tmp.Length - 1, 1) == ",")
                        {
                            tmp = tmp.Substring(0, tmp.Length - 1);
                        }
                        if (tmp.IndexOf(',') > -1)
                        {
                            stmp = tmp.Replace(',', '、');
                        }
                        else
                        {
                            stmp = tmp;
                        }
                        DataTable dtHeader = oLawData.GetLawHeader(fcode);
                        if (dtHeader.Rows.Count > 0)
                        {
                            if (!string.IsNullOrWhiteSpace(dtHeader.Rows[0]["REPEALDATE"].ToString()))
                            {
                                if (dtHeader.Rows[0]["REPEALDATE"].ToString().CompareTo(DateTime.Now.ToString("yyyyMMdd")) <= 0)
                                {
                                    litRelaLaw.Text += string.Format("<a href=\"FLAWHIS02.aspx?type=S&rcode1={0}&rcode2={1}&rsu=S&rdate={2}\"><img src=\"/images/Fei.gif\" align=\"absmiddle\" border=\"0\" alt=\"廢\">{3}</a><br>", SafeIO.UrlEncode(string.Format("{0}{1}{2}", rqecode, rqecase.PadRight(20 - (Encoding.Default.GetBytes(rqecase).Length - rqecase.Length), ' '), rqeno)), SafeIO.UrlEncode(fcode), SafeIO.UrlEncode(rqedate), SafeIO.HtmlEncode(dtHeader.Rows[0]["LNNAME"].ToString() + " 第 " + stmp + " 條"));
                                }
                                else
                                {
                                    litRelaLaw.Text += string.Format("<a href=\"FLAWHIS02.aspx?type=S&rcode1={0}&rcode2={1}&rsu=S&rdate={2}\">{3}</a><br>", SafeIO.UrlEncode(string.Format("{0}{1}{2}", rqecode, rqecase.PadRight(20 - (Encoding.Default.GetBytes(rqecase).Length - rqecase.Length), ' '), rqeno)), SafeIO.UrlEncode(fcode), SafeIO.UrlEncode(rqedate), SafeIO.HtmlEncode(dtHeader.Rows[0]["LNNAME"].ToString() + " 第 " + stmp + " 條"));
                                }
                            }
                            else if (dtHeader.Rows[0]["LNABNDN"].ToString().Trim() == "*")
                            {
                                litRelaLaw.Text += string.Format("<a href=\"FLAWHIS02.aspx?type=S&rcode1={0}&rcode2={1}&rsu=S&rdate={2}\"><img src=\"/images/Fei.gif\" align=\"absmiddle\" border=\"0\" alt=\"廢\">{3}</a><br>", SafeIO.UrlEncode(string.Format("{0}{1}{2}", rqecode, rqecase.PadRight(20 - (Encoding.Default.GetBytes(rqecase).Length - rqecase.Length), ' '), rqeno)), SafeIO.UrlEncode(fcode), SafeIO.UrlEncode(rqedate), SafeIO.HtmlEncode(dtHeader.Rows[0]["LNNAME"].ToString() + " 第 " + stmp + " 條"));
                            }
                            else
                            {
                                litRelaLaw.Text += string.Format("<a href=\"FLAWHIS02.aspx?type=S&rcode1={0}&rcode2={1}&rsu=S&rdate={2}\">{3}</a><br>", SafeIO.UrlEncode(string.Format("{0}{1}{2}", rqecode, rqecase.PadRight(20 - (Encoding.Default.GetBytes(rqecase).Length - rqecase.Length), ' '), rqeno)), SafeIO.UrlEncode(fcode), SafeIO.UrlEncode(rqedate), SafeIO.HtmlEncode(dtHeader.Rows[0]["LNNAME"].ToString() + " 第 " + stmp + " 條"));
                            }
                            fcode = item["RCODE2"].ToString();
                            tmp = item["RNO"].ToString() + ",";
                        }
                        else
                        {

                        }//end if
                    }
                    i++;
                }
                if (fcode != "")
                {
                    if (tmp.Substring(tmp.Length - 1, 1) == ",")
                    {
                        tmp = tmp.Substring(0, tmp.Length - 1);
                    }
                    if (tmp.IndexOf(',') > -1)
                    {
                        stmp = tmp.Replace(',', '、');
                    }
                    else
                    {
                        stmp = tmp;
                    }
                    DataTable dtHeader = oLawData.GetLawHeader(fcode);
                    if(dtHeader.Rows.Count > 0)
                    {
                        if (!string.IsNullOrWhiteSpace(dtHeader.Rows[0]["REPEALDATE"].ToString()))
                        {
                            if (dtHeader.Rows[0]["REPEALDATE"].ToString().CompareTo(DateTime.Now.ToString("yyyyMMdd")) <= 0)
                            {
                                litRelaLaw.Text += string.Format("<a href=\"FLAWHIS02.aspx?type=S&rcode1={0}&rcode2={1}&rsu=S&rdate={2}\"><img src=\"/images/Fei.gif\" align=\"absmiddle\" border=\"0\" alt=\"廢\">{3}</a><br>", SafeIO.UrlEncode(string.Format("{0}{1}{2}", rqecode, rqecase.PadRight(20 - (Encoding.Default.GetBytes(rqecase).Length - rqecase.Length), ' '), rqeno)), SafeIO.UrlEncode(fcode), SafeIO.UrlEncode(rqedate), SafeIO.HtmlEncode(dtHeader.Rows[0]["LNNAME"].ToString() + " 第 " + stmp + " 條"));
                            }
                            else
                            {
                                litRelaLaw.Text += string.Format("<a href=\"FLAWHIS02.aspx?type=S&rcode1={0}&rcode2={1}&rsu=S&rdate={2}\">{3}</a><br>", SafeIO.UrlEncode(string.Format("{0}{1}{2}", rqecode, rqecase.PadRight(20 - (Encoding.Default.GetBytes(rqecase).Length - rqecase.Length), ' '), rqeno)), SafeIO.UrlEncode(fcode), SafeIO.UrlEncode(rqedate), SafeIO.HtmlEncode(dtHeader.Rows[0]["LNNAME"].ToString() + " 第 " + stmp + " 條"));
                            }
                        }
                        else if (dtHeader.Rows[0]["LNABNDN"].ToString().Trim() == "*")
                        {
                            litRelaLaw.Text += string.Format("<a href=\"FLAWHIS02.aspx?type=S&rcode1={0}&rcode2={1}&rsu=S&rdate={2}\"><img src=\"/images/Fei.gif\" align=\"absmiddle\" border=\"0\" alt=\"廢\">{3}</a><br>", SafeIO.UrlEncode(string.Format("{0}{1}{2}", rqecode, rqecase.PadRight(20 - (Encoding.Default.GetBytes(rqecase).Length - rqecase.Length), ' '), rqeno)), SafeIO.UrlEncode(fcode), SafeIO.UrlEncode(rqedate), SafeIO.HtmlEncode(dtHeader.Rows[0]["LNNAME"].ToString() + " 第 " + stmp + " 條"));
                        }
                        else
                        {
                            litRelaLaw.Text += string.Format("<a href=\"FLAWHIS02.aspx?type=S&rcode1={0}&rcode2={1}&rsu=S&rdate={2}\">{3}</a><br>", SafeIO.UrlEncode(string.Format("{0}{1}{2}", rqecode, rqecase.PadRight(20 - (Encoding.Default.GetBytes(rqecase).Length - rqecase.Length), ' '), rqeno)), SafeIO.UrlEncode(fcode), SafeIO.UrlEncode(rqedate), SafeIO.HtmlEncode(dtHeader.Rows[0]["LNNAME"].ToString() + " 第 " + stmp + " 條"));
                        }
                    }//end if
                }
            }
            else
            {
                trRelaLaw.Controls.Clear();
                HtmlTableCell td = new HtmlTableCell("td");
                td.ColSpan = 2;
                trRelaLaw.Controls.Add(td);
            }
            litEFULL.Text = SafeIO.HtmlEncode(dt.Rows[0]["EFULL"].ToString()).ToHighlight(rqk1).ToHighlight(rqk2).ToHighlight(rqk3).ToHighlight(rqk4);
            if (oLawRela.HasFPEFile(dt.Rows[0]["ECODE"].ToString().Trim(), dt.Rows[0]["ENO"].ToString().Trim()))
            {
                rptFPE.DataSource = oLawRela.GetAppealFPE(dt.Rows[0]["ECODE"].ToString().Trim(), dt.Rows[0]["ENO"].ToString().Trim());
                rptFPE.DataBind();
            }
        }
    }
    protected void rptFPE_ItemDataBound(object sender, RepeaterItemEventArgs e)
    {
        if (e.Item.ItemType == ListItemType.AlternatingItem || e.Item.ItemType == ListItemType.Item)
        {
            HyperLink hlkFPE = (HyperLink)e.Item.FindControl("hlkFPE");

            hlkFPE.Text = string.Format("{0}{1}", SafeIO.HtmlEncode(DataBinder.Eval(e.Item.DataItem, "PFNAME").ToString()), SafeIO.HtmlEncode(DataBinder.Eval(e.Item.DataItem, "PFEXT").ToString()));
            hlkFPE.NavigateUrl = string.Format("/Download.ashx?pfid={0}", SafeIO.UrlEncode(DataBinder.Eval(e.Item.DataItem, "PFID").ToString()));
        }
    }
}