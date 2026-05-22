using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Web;
using System.Web.UI;
using System.Web.UI.HtmlControls;
using System.Web.UI.WebControls;

public partial class Scripts_FLAWDOC03 : System.Web.UI.Page
{
    //QueryString 參數
    public string rqrtype = "", rqccode = "", rqcno = "", rqjcode = "", rqjyear = "", rqjcase = "", rqjno = "", rqjnumber = "", rqdcode = "", rqddate = "", rqdno = "", rqqcode = "", rqqdate = "", rqqno = "", rqecode = "", rqecase = "", rqeno = "";
    //該行政函釋是否為本府主管
    public string NTPC = "";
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
        if (Request.QueryString["rtype"] != null) rqrtype = SafeIO.ToClear(Request.QueryString["rtype"].ToString()).Trim().ToUpper();
        if (Request.QueryString["ccode"] != null) rqccode = SafeIO.ToClear(Request.QueryString["ccode"].ToString()).Trim().ToUpper();
        if (Request.QueryString["cno"] != null) rqcno = SafeIO.ToClear(Request.QueryString["cno"].ToString()).Trim();
        if (Request.QueryString["jcode"] != null) rqjcode = SafeIO.ToClear(Request.QueryString["jcode"].ToString()).Trim().ToUpper();
        if (Request.QueryString["jyear"] != null) rqjyear = SafeIO.ToClear(Request.QueryString["jyear"].ToString()).Trim();
        if (Request.QueryString["jcase"] != null) rqjcase = SafeIO.ToClear(Request.QueryString["jcase"].ToString()).Trim();
        if (Request.QueryString["jno"] != null) rqjno = SafeIO.ToClear(Request.QueryString["jno"].ToString()).Trim();
        if (Request.QueryString["jnumber"] != null) rqjnumber = SafeIO.ToClear(Request.QueryString["jnumber"].ToString()).Trim();
        if (Request.QueryString["dcode"] != null) rqdcode = SafeIO.ToClear(Request.QueryString["dcode"].ToString()).Trim().ToUpper();
        if (Request.QueryString["ddate"] != null) rqddate = SafeIO.ToClear(Request.QueryString["ddate"].ToString()).Trim();
        if (Request.QueryString["dno"] != null) rqdno = SafeIO.ToClear(Request.QueryString["dno"].ToString()).Trim();
        if (Request.QueryString["qcode"] != null) rqqcode = SafeIO.ToClear(Request.QueryString["qcode"].ToString()).Trim().ToUpper();
        if (Request.QueryString["qdate"] != null) rqqdate = SafeIO.ToClear(Request.QueryString["qdate"].ToString()).Trim();
        if (Request.QueryString["qno"] != null) rqqno = SafeIO.ToClear(Request.QueryString["qno"].ToString()).Trim();
        if (Request.QueryString["ecode"] != null) rqecode = SafeIO.ToClear(Request.QueryString["ecode"].ToString()).Trim().ToUpper();
        if (Request.QueryString["ecase"] != null) rqecase = SafeIO.ToClear(Request.QueryString["ecase"].ToString()).Trim();
        if (Request.QueryString["eno"] != null) rqeno = SafeIO.ToClear(Request.QueryString["eno"].ToString()).Trim();
        #endregion

        #region 檢查資料
        if (rqrtype.Length > 2) Server.TransferErrPage();
        if (rqccode.Length > 1) Server.TransferErrPage();
        if (rqcno.Length > 4) Server.TransferErrPage();
        if (rqjcode.Length > 1) Server.TransferErrPage();
        if (rqjyear.Length > 3) Server.TransferErrPage();
        if (rqjcase.Length > 16) Server.TransferErrPage();
        if (rqjno.Length > 5) Server.TransferErrPage();
        if (rqjnumber.Length > 3) Server.TransferErrPage();
        if (rqdcode.Length > 1) Server.TransferErrPage();
        if (rqddate.Length > 8) Server.TransferErrPage();
        if (rqdno.Length > 3) Server.TransferErrPage();
        if (rqqcode.Length > 1) Server.TransferErrPage();
        if (rqqdate.Length > 8) Server.TransferErrPage();
        if (rqqno.Length > 3) Server.TransferErrPage();
        if (rqecode.Length > 6) Server.TransferErrPage();
        if (rqecase.Length > 20) Server.TransferErrPage();
        if (rqeno.Length > 20) Server.TransferErrPage();
        #endregion

        if (!IsPostBack)
        {
            printer.PageUrl = Request.Url.Query;
            printer.PrintType = printerType.FLAWDOC03;
            GetDataList();
        }
    }
    protected void GetDataList()
    {
        switch (rqrtype)
        {
            case "C":
                DataTable dtC = oLawRela.GetCData(rqccode, rqcno);
                if (dtC.Rows.Count > 0)
                {
                    plctype.Visible = true;
                    if (dtC.Rows[0]["CUNUSE"].ToString().Trim() == "*") litCCASE.Text = "<img src=\"/images/Fei.gif\" align=\"absmiddle\" border=\"0\" alt=\"廢\">";
                    litCCASE.Text += string.Format("{0}字第 {1} 號", SafeIO.HtmlEncode(dtC.Rows[0]["CCASE"].ToString()), SafeIO.HtmlEncode(dtC.Rows[0]["CNO"].ToString()));
                    litCDATE.Text = SafeIO.HtmlEncode(dtC.Rows[0]["CDATE"].ToString().ToFullCDate());
                    litCSOURCE.Text = SafeIO.HtmlEncode(dtC.Rows[0]["CSOURCE"].ToString());
                    #region 相關法條
                    hlkCRelaLawTitle.NavigateUrl = string.Format("FLAWHIS02.aspx?type={0}&rcode1={1}&rcode2=", SafeIO.UrlEncode(rqrtype), SafeIO.UrlEncode(string.Format("{0}{1}", rqccode, rqcno)));
                    DataTable dtCRela = oLawRela.GetCRelaLaw(rqccode, rqcno);
                    if (dtCRela.Rows.Count > 0)
                    {
                        string fcode = "";
                        string tmp = "", stmp = "";
                        int i = 0;
                        fcode = dtCRela.Rows[0]["RCODE2"].ToString();
                        foreach (DataRow item in dtCRela.Rows)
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
                                if(dtHeader.Rows.Count > 0)
                                {
                                    if (!string.IsNullOrWhiteSpace(dtHeader.Rows[0]["REPEALDATE"].ToString()))
                                    {
                                        if (dtHeader.Rows[0]["REPEALDATE"].ToString().CompareTo(DateTime.Now.ToString("yyyyMMdd")) <= 0)
                                        {
                                            litCRelaLaw.Text += string.Format("<a href=\"FLAWHIS02.aspx?type={0}&rcode1={1}&rcode2={2}\"><img src=\"/images/Fei.gif\" align=\"absmiddle\" border=\"0\" alt=\"廢\">{3}</a><br>", SafeIO.UrlEncode(rqrtype), SafeIO.UrlEncode(string.Format("{0}{1}", rqccode, rqcno)), SafeIO.UrlEncode(fcode), SafeIO.HtmlEncode(dtHeader.Rows[0]["LNNAME"].ToString() + " 第 " + stmp + " 條"));
                                        }
                                        else
                                        {
                                            litCRelaLaw.Text += string.Format("<a href=\"FLAWHIS02.aspx?type={0}&rcode1={1}&rcode2={2}\">{3}</a><br>", SafeIO.UrlEncode(rqrtype), SafeIO.UrlEncode(string.Format("{0}{1}", rqccode, rqcno)), SafeIO.UrlEncode(fcode), SafeIO.HtmlEncode(dtHeader.Rows[0]["LNNAME"].ToString() + " 第 " + stmp + " 條"));
                                        }
                                    }
                                    else if (dtHeader.Rows[0]["LNABNDN"].ToString().Trim() == "*")
                                    {
                                        litCRelaLaw.Text += string.Format("<a href=\"FLAWHIS02.aspx?type={0}&rcode1={1}&rcode2={2}\"><img src=\"/images/Fei.gif\" align=\"absmiddle\" border=\"0\" alt=\"廢\">{3}</a><br>", SafeIO.UrlEncode(rqrtype), SafeIO.UrlEncode(string.Format("{0}{1}", rqccode, rqcno)), SafeIO.UrlEncode(fcode), SafeIO.HtmlEncode(dtHeader.Rows[0]["LNNAME"].ToString() + " 第 " + stmp + " 條"));
                                    }
                                    else
                                    {
                                        litCRelaLaw.Text += string.Format("<a href=\"FLAWHIS02.aspx?type={0}&rcode1={1}&rcode2={2}\">{3}</a><br>", SafeIO.UrlEncode(rqrtype), SafeIO.UrlEncode(string.Format("{0}{1}", rqccode, rqcno)), SafeIO.UrlEncode(fcode), SafeIO.HtmlEncode(dtHeader.Rows[0]["LNNAME"].ToString() + " 第 " + stmp + " 條"));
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
                                        litCRelaLaw.Text += string.Format("<a href=\"FLAWHIS02.aspx?type={0}&rcode1={1}&rcode2={2}\"><img src=\"/images/Fei.gif\" align=\"absmiddle\" border=\"0\" alt=\"廢\">{3}</a><br>", SafeIO.UrlEncode(rqrtype), SafeIO.UrlEncode(string.Format("{0}{1}", rqccode, rqcno)), SafeIO.UrlEncode(fcode), SafeIO.HtmlEncode(dtHeader.Rows[0]["LNNAME"].ToString() + " 第 " + stmp + " 條"));
                                    }
                                    else
                                    {
                                        litCRelaLaw.Text += string.Format("<a href=\"FLAWHIS02.aspx?type={0}&rcode1={1}&rcode2={2}\">{3}</a><br>", SafeIO.UrlEncode(rqrtype), SafeIO.UrlEncode(string.Format("{0}{1}", rqccode, rqcno)), SafeIO.UrlEncode(fcode), SafeIO.HtmlEncode(dtHeader.Rows[0]["LNNAME"].ToString() + " 第 " + stmp + " 條"));
                                    }
                                }
                                else if (dtHeader.Rows[0]["LNABNDN"].ToString().Trim() == "*")
                                {
                                    litCRelaLaw.Text += string.Format("<a href=\"FLAWHIS02.aspx?type={0}&rcode1={1}&rcode2={2}\"><img src=\"/images/Fei.gif\" align=\"absmiddle\" border=\"0\" alt=\"廢\">{3}</a><br>", SafeIO.UrlEncode(rqrtype), SafeIO.UrlEncode(string.Format("{0}{1}", rqccode, rqcno)), SafeIO.UrlEncode(fcode), SafeIO.HtmlEncode(dtHeader.Rows[0]["LNNAME"].ToString() + " 第 " + stmp + " 條"));
                                }
                                else
                                {
                                    litCRelaLaw.Text += string.Format("<a href=\"FLAWHIS02.aspx?type={0}&rcode1={1}&rcode2={2}\">{3}</a><br>", SafeIO.UrlEncode(rqrtype), SafeIO.UrlEncode(string.Format("{0}{1}", rqccode, rqcno)), SafeIO.UrlEncode(fcode), SafeIO.HtmlEncode(dtHeader.Rows[0]["LNNAME"].ToString() + " 第 " + stmp + " 條"));
                                }
                            }
                            else
                            {

                            }//end if
                        }
                    }
                    else
                    {
                        trCRelaLaw.Controls.Clear();
                        HtmlTableCell td = new HtmlTableCell("td");
                        td.ColSpan = 2;
                        trCRelaLaw.Controls.Add(td);
                    }
                    #endregion
                    if (dtC.Rows[0]["CDATA"].ToString() != "")
                    {
                        trCDATA.Visible = true;
                        litCDATA.Text = SafeIO.HtmlEncode(dtC.Rows[0]["CDATA"].ToString());
                    }
                    if (dtC.Rows[0]["CFULL"].ToString() != "")
                    {
                        trCFULL.Visible = true;
                        litCFULL.Text = SafeIO.HtmlEncode(dtC.Rows[0]["CFULL"].ToString());
                    }
                }
                else
                {
                    Server.TransferErrPage();
                }
                break;
            case "J1":
            case "J2":
                DataTable dtJ = oLawRela.GetJData(rqjcode, rqjyear, rqjcase, rqjno);
                if (dtJ.Rows.Count > 0)
                {
                    pljtype.Visible = true;
                    if (dtJ.Rows[0]["JUNUSE"].ToString().Trim() == "*") litJCASE.Text = "<img src=\"/images/Fei.gif\" align=\"absmiddle\" border=\"0\" alt=\"廢\">";
                    litJCASE.Text += string.Format("{0}年{1}字第 {2} 號", SafeIO.HtmlEncode(dtJ.Rows[0]["JYEAR"].ToString().Trim()), SafeIO.HtmlEncode(dtJ.Rows[0]["JCASE"].ToString().Trim()), SafeIO.HtmlEncode(dtJ.Rows[0]["JNO"].ToString().Trim()));
                    litJDATE.Text = SafeIO.HtmlEncode(dtJ.Rows[0]["JDATE"].ToString().ToFullCDate());
                    litJSOURCE.Text = SafeIO.HtmlEncode(dtJ.Rows[0]["JSOURCE"].ToString());
                    #region 相關法條
                    hlkJRelaLawTitle.NavigateUrl = string.Format("FLAWHIS02.aspx?type={0}&rcode1={1}&rcode2=", SafeIO.UrlEncode(rqrtype), SafeIO.UrlEncode(string.Format("{0}{1}{2}{3}{4}", rqjcode, rqjyear.PadRight(3, ' '), rqjcase.PadRight(16 - (Encoding.Default.GetBytes(rqjcase).Length - rqjcase.Length), ' '), rqjno.PadRight(5, ' '), rqjnumber.PadRight(3, ' '))));
                    DataTable dtJRela = oLawRela.GetJRelaLaw(rqrtype, rqjcode, rqjyear, rqjcase, rqjno, rqjnumber);
                    if (dtJRela.Rows.Count > 0)
                    {
                        string fcode = "";
                        string tmp = "", stmp = "";
                        int i = 0;
                        fcode = dtJRela.Rows[0]["RCODE2"].ToString();
                        foreach (DataRow item in dtJRela.Rows)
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
                                            litJRelaLaw.Text += string.Format("<a href=\"FLAWHIS02.aspx?type={0}&rcode1={1}&rcode2={2}\"><img src=\"/images/Fei.gif\" align=\"absmiddle\" border=\"0\" alt=\"廢\">{3}</a><br>", SafeIO.UrlEncode(rqrtype), SafeIO.UrlEncode(string.Format("{0}{1}{2}{3}{4}", rqjcode, rqjyear.PadRight(3, ' '), rqjcase.PadRight(16 - (Encoding.Default.GetBytes(rqjcase).Length - rqjcase.Length), ' '), rqjno.PadRight(5, ' '), rqjnumber.PadRight(3, ' '))), SafeIO.UrlEncode(fcode), SafeIO.HtmlEncode(dtHeader.Rows[0]["LNNAME"].ToString() + " 第 " + stmp + " 條"));
                                        }
                                        else
                                        {
                                            litJRelaLaw.Text += string.Format("<a href=\"FLAWHIS02.aspx?type={0}&rcode1={1}&rcode2={2}\">{3}</a><br>", SafeIO.UrlEncode(rqrtype), SafeIO.UrlEncode(string.Format("{0}{1}{2}{3}{4}", rqjcode, rqjyear.PadRight(3, ' '), rqjcase.PadRight(16 - (Encoding.Default.GetBytes(rqjcase).Length - rqjcase.Length), ' '), rqjno.PadRight(5, ' '), rqjnumber.PadRight(3, ' '))), SafeIO.UrlEncode(fcode), SafeIO.HtmlEncode(dtHeader.Rows[0]["LNNAME"].ToString() + " 第 " + stmp + " 條"));
                                        }
                                    }
                                    else if (dtHeader.Rows[0]["LNABNDN"].ToString().Trim() == "*")
                                    {
                                        litJRelaLaw.Text += string.Format("<a href=\"FLAWHIS02.aspx?type={0}&rcode1={1}&rcode2={2}\"><img src=\"/images/Fei.gif\" align=\"absmiddle\" border=\"0\" alt=\"廢\">{3}</a><br>", SafeIO.UrlEncode(rqrtype), SafeIO.UrlEncode(string.Format("{0}{1}{2}{3}{4}", rqjcode, rqjyear.PadRight(3, ' '), rqjcase.PadRight(16 - (Encoding.Default.GetBytes(rqjcase).Length - rqjcase.Length), ' '), rqjno.PadRight(5, ' '), rqjnumber.PadRight(3, ' '))), SafeIO.UrlEncode(fcode), SafeIO.HtmlEncode(dtHeader.Rows[0]["LNNAME"].ToString() + " 第 " + stmp + " 條"));
                                    }
                                    else
                                    {
                                        litJRelaLaw.Text += string.Format("<a href=\"FLAWHIS02.aspx?type={0}&rcode1={1}&rcode2={2}\">{3}</a><br>", SafeIO.UrlEncode(rqrtype), SafeIO.UrlEncode(string.Format("{0}{1}{2}{3}{4}", rqjcode, rqjyear.PadRight(3, ' '), rqjcase.PadRight(16 - (Encoding.Default.GetBytes(rqjcase).Length - rqjcase.Length), ' '), rqjno.PadRight(5, ' '), rqjnumber.PadRight(3, ' '))), SafeIO.UrlEncode(fcode), SafeIO.HtmlEncode(dtHeader.Rows[0]["LNNAME"].ToString() + " 第 " + stmp + " 條"));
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
                            if (dtHeader.Rows.Count > 0)
                            {
                                if (!string.IsNullOrWhiteSpace(dtHeader.Rows[0]["REPEALDATE"].ToString()))
                                {
                                    if (dtHeader.Rows[0]["REPEALDATE"].ToString().CompareTo(DateTime.Now.ToString("yyyyMMdd")) <= 0)
                                    {
                                        litJRelaLaw.Text += string.Format("<a href=\"FLAWHIS02.aspx?type={0}&rcode1={1}&rcode2={2}\"><img src=\"/images/Fei.gif\" align=\"absmiddle\" border=\"0\" alt=\"廢\">{3}</a><br>", SafeIO.UrlEncode(rqrtype), SafeIO.UrlEncode(string.Format("{0}{1}{2}{3}{4}", rqjcode, rqjyear.PadRight(3, ' '), rqjcase.PadRight(16 - (Encoding.Default.GetBytes(rqjcase).Length - rqjcase.Length), ' '), rqjno.PadRight(5, ' '), rqjnumber.PadRight(3, ' '))), SafeIO.UrlEncode(fcode), SafeIO.HtmlEncode(dtHeader.Rows[0]["LNNAME"].ToString() + " 第 " + stmp + " 條"));
                                    }
                                    else
                                    {
                                        litJRelaLaw.Text += string.Format("<a href=\"FLAWHIS02.aspx?type={0}&rcode1={1}&rcode2={2}\">{3}</a><br>", SafeIO.UrlEncode(rqrtype), SafeIO.UrlEncode(string.Format("{0}{1}{2}{3}{4}", rqjcode, rqjyear.PadRight(3, ' '), rqjcase.PadRight(16 - (Encoding.Default.GetBytes(rqjcase).Length - rqjcase.Length), ' '), rqjno.PadRight(5, ' '), rqjnumber.PadRight(3, ' '))), SafeIO.UrlEncode(fcode), SafeIO.HtmlEncode(dtHeader.Rows[0]["LNNAME"].ToString() + " 第 " + stmp + " 條"));
                                    }
                                }
                                else if (dtHeader.Rows[0]["LNABNDN"].ToString().Trim() == "*")
                                {
                                    litJRelaLaw.Text += string.Format("<a href=\"FLAWHIS02.aspx?type={0}&rcode1={1}&rcode2={2}\"><img src=\"/images/Fei.gif\" align=\"absmiddle\" border=\"0\" alt=\"廢\">{3}</a><br>", SafeIO.UrlEncode(rqrtype), SafeIO.UrlEncode(string.Format("{0}{1}{2}{3}{4}", rqjcode, rqjyear.PadRight(3, ' '), rqjcase.PadRight(16 - (Encoding.Default.GetBytes(rqjcase).Length - rqjcase.Length), ' '), rqjno.PadRight(5, ' '), rqjnumber.PadRight(3, ' '))), SafeIO.UrlEncode(fcode), SafeIO.HtmlEncode(dtHeader.Rows[0]["LNNAME"].ToString() + " 第 " + stmp + " 條"));
                                }
                                else
                                {
                                    litJRelaLaw.Text += string.Format("<a href=\"FLAWHIS02.aspx?type={0}&rcode1={1}&rcode2={2}\">{3}</a><br>", SafeIO.UrlEncode(rqrtype), SafeIO.UrlEncode(string.Format("{0}{1}{2}{3}{4}", rqjcode, rqjyear.PadRight(3, ' '), rqjcase.PadRight(16 - (Encoding.Default.GetBytes(rqjcase).Length - rqjcase.Length), ' '), rqjno.PadRight(5, ' '), rqjnumber.PadRight(3, ' '))), SafeIO.UrlEncode(fcode), SafeIO.HtmlEncode(dtHeader.Rows[0]["LNNAME"].ToString() + " 第 " + stmp + " 條"));
                                }
                            }
                            else
                            {

                            }//end if
                        }
                    }
                    else
                    {
                        trJRelaLaw.Controls.Clear();
                        HtmlTableCell td = new HtmlTableCell("td");
                        td.ColSpan = 2;
                        trJRelaLaw.Controls.Add(td);
                    }
                    #endregion
                    if (dtJ.Rows[0]["JDATA"].ToString() != "")
                    {
                        trJDATA.Visible = true;
                        litJDATA.Text = SafeIO.HtmlEncode(dtJ.Rows[0]["JDATA"].ToString());
                    }
                    DataTable dtJEDITNOTE = oLawRela.GetJEDITNOTE(dtJ.Rows[0]["JID"].ToString());
                    if (dtJEDITNOTE.Rows.Count > 0 && !string.IsNullOrWhiteSpace(dtJEDITNOTE.Rows[0]["EDITNOTE"].ToString().Trim()))
                    {
                        trJEDITNOTE.Visible = true;
                        litJEDITNOTE.Text = SafeIO.HtmlEncode(dtJEDITNOTE.Rows[0]["EDITNOTE"].ToString());
                    }
                }
                else
                {
                    Server.TransferErrPage();
                }
                break;
            case "D":
                DataTable dtD = oLawRela.GetDData(rqdcode, rqddate, rqdno);
                if (dtD.Rows.Count > 0)
                {
                    pldtype.Visible = true;
                    if (dtD.Rows[0]["DUNUSE"].ToString().Trim() == "*") litDMEETING.Text = "<img src=\"/images/Fei.gif\" align=\"absmiddle\" border=\"0\" alt=\"廢\">";
                    litDMEETING.Text += string.Format("{0}", SafeIO.HtmlEncode(dtD.Rows[0]["DMEETING"].ToString()));
                    litDDATE.Text = SafeIO.HtmlEncode(dtD.Rows[0]["DDATE"].ToString().ToFullCDate());
                    litDSOURCE.Text = SafeIO.HtmlEncode(dtD.Rows[0]["DSOURCE"].ToString());
                    #region 相關法條
                    hlkDRelaLawTitle.NavigateUrl = string.Format("FLAWHIS02.aspx?type={0}&rcode1={1}&rcode2=", SafeIO.UrlEncode(rqrtype), SafeIO.UrlEncode(string.Format("{0}{1}{2}", rqdcode, rqddate, rqdno)));
                    DataTable dtDRela = oLawRela.GetDRelaLaw(rqdcode, rqddate, rqdno);
                    if (dtDRela.Rows.Count > 0)
                    {
                        string fcode = "";
                        string tmp = "", stmp = "";
                        int i = 0;
                        fcode = dtDRela.Rows[0]["RCODE2"].ToString();
                        foreach (DataRow item in dtDRela.Rows)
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
                                            litDRelaLaw.Text += string.Format("<a href=\"FLAWHIS02.aspx?type={0}&rcode1={1}&rcode2={2}\"><img src=\"/images/Fei.gif\" align=\"absmiddle\" border=\"0\" alt=\"廢\">{3}</a><br>", SafeIO.UrlEncode(rqrtype), SafeIO.UrlEncode(string.Format("{0}{1}{2}", rqdcode, rqddate, rqdno)), SafeIO.UrlEncode(fcode), SafeIO.HtmlEncode(dtHeader.Rows[0]["LNNAME"].ToString() + " 第 " + stmp + " 條"));
                                        }
                                        else
                                        {
                                            litDRelaLaw.Text += string.Format("<a href=\"FLAWHIS02.aspx?type={0}&rcode1={1}&rcode2={2}\">{3}</a><br>", SafeIO.UrlEncode(rqrtype), SafeIO.UrlEncode(string.Format("{0}{1}{2}", rqdcode, rqddate, rqdno)), SafeIO.UrlEncode(fcode), SafeIO.HtmlEncode(dtHeader.Rows[0]["LNNAME"].ToString() + " 第 " + stmp + " 條"));
                                        }
                                    }
                                    else if (dtHeader.Rows[0]["LNABNDN"].ToString().Trim() == "*")
                                    {
                                        litDRelaLaw.Text += string.Format("<a href=\"FLAWHIS02.aspx?type={0}&rcode1={1}&rcode2={2}\"><img src=\"/images/Fei.gif\" align=\"absmiddle\" border=\"0\" alt=\"廢\">{3}</a><br>", SafeIO.UrlEncode(rqrtype), SafeIO.UrlEncode(string.Format("{0}{1}{2}", rqdcode, rqddate, rqdno)), SafeIO.UrlEncode(fcode), SafeIO.HtmlEncode(dtHeader.Rows[0]["LNNAME"].ToString() + " 第 " + stmp + " 條"));
                                    }
                                    else
                                    {
                                        litDRelaLaw.Text += string.Format("<a href=\"FLAWHIS02.aspx?type={0}&rcode1={1}&rcode2={2}\">{3}</a><br>", SafeIO.UrlEncode(rqrtype), SafeIO.UrlEncode(string.Format("{0}{1}{2}", rqdcode, rqddate, rqdno)), SafeIO.UrlEncode(fcode), SafeIO.HtmlEncode(dtHeader.Rows[0]["LNNAME"].ToString() + " 第 " + stmp + " 條"));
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
                            if (dtHeader.Rows.Count > 0)
                            {

                                if (!string.IsNullOrWhiteSpace(dtHeader.Rows[0]["REPEALDATE"].ToString()))
                                {
                                    if (dtHeader.Rows[0]["REPEALDATE"].ToString().CompareTo(DateTime.Now.ToString("yyyyMMdd")) <= 0)
                                    {
                                        litDRelaLaw.Text += string.Format("<a href=\"FLAWHIS02.aspx?type={0}&rcode1={1}&rcode2={2}\"><img src=\"/images/Fei.gif\" align=\"absmiddle\" border=\"0\" alt=\"廢\">{3}</a><br>", SafeIO.UrlEncode(rqrtype), SafeIO.UrlEncode(string.Format("{0}{1}{2}", rqdcode, rqddate, rqdno)), SafeIO.UrlEncode(fcode), SafeIO.HtmlEncode(dtHeader.Rows[0]["LNNAME"].ToString() + " 第 " + stmp + " 條"));
                                    }
                                    else
                                    {
                                        litDRelaLaw.Text += string.Format("<a href=\"FLAWHIS02.aspx?type={0}&rcode1={1}&rcode2={2}\">{3}</a><br>", SafeIO.UrlEncode(rqrtype), SafeIO.UrlEncode(string.Format("{0}{1}{2}", rqdcode, rqddate, rqdno)), SafeIO.UrlEncode(fcode), SafeIO.HtmlEncode(dtHeader.Rows[0]["LNNAME"].ToString() + " 第 " + stmp + " 條"));
                                    }
                                }
                                else if (dtHeader.Rows[0]["LNABNDN"].ToString().Trim() == "*")
                                {
                                    litDRelaLaw.Text += string.Format("<a href=\"FLAWHIS02.aspx?type={0}&rcode1={1}&rcode2={2}\"><img src=\"/images/Fei.gif\" align=\"absmiddle\" border=\"0\" alt=\"廢\">{3}</a><br>", SafeIO.UrlEncode(rqrtype), SafeIO.UrlEncode(string.Format("{0}{1}{2}", rqdcode, rqddate, rqdno)), SafeIO.UrlEncode(fcode), SafeIO.HtmlEncode(dtHeader.Rows[0]["LNNAME"].ToString() + " 第 " + stmp + " 條"));
                                }
                                else
                                {
                                    litDRelaLaw.Text += string.Format("<a href=\"FLAWHIS02.aspx?type={0}&rcode1={1}&rcode2={2}\">{3}</a><br>", SafeIO.UrlEncode(rqrtype), SafeIO.UrlEncode(string.Format("{0}{1}{2}", rqdcode, rqddate, rqdno)), SafeIO.UrlEncode(fcode), SafeIO.HtmlEncode(dtHeader.Rows[0]["LNNAME"].ToString() + " 第 " + stmp + " 條"));
                                }
                            }
                            else
                            {

                            }//end if
                        }
                    }
                    else
                    {
                        trDRelaLaw.Controls.Clear();
                        HtmlTableCell td = new HtmlTableCell("td");
                        td.ColSpan = 2;
                        trDRelaLaw.Controls.Add(td);
                    }
                    #endregion
                    if (dtD.Rows[0]["DDATA"].ToString() != "")
                    {
                        trDDATA.Visible = true;
                        litDDATA.Text = SafeIO.HtmlEncode(dtD.Rows[0]["DDATA"].ToString());
                    }
                    DataTable dtDEDITNOTE = oLawRela.GetDEDITNOTE(dtD.Rows[0]["DID"].ToString());
                    if (dtDEDITNOTE.Rows.Count > 0 && !string.IsNullOrWhiteSpace(dtDEDITNOTE.Rows[0]["EDITNOTE"].ToString().Trim()))
                    {
                        trDEDITNOTE.Visible = true;
                        litDEDITNOTE.Text = SafeIO.HtmlEncode(dtDEDITNOTE.Rows[0]["EDITNOTE"].ToString());
                    }
                    if (dtD.Rows[0]["DFULL"].ToString() != "")
                    {
                        trDFULL.Visible = true;
                        litDFULL.Text = SafeIO.HtmlEncode(dtD.Rows[0]["DFULL"].ToString());
                    }
                }
                else
                {
                    Server.TransferErrPage();
                }
                break;
            case "Q":
                DataTable dtQ = oLawRela.GetQData(rqqcode, rqqdate, rqqno);
                if (dtQ.Rows.Count > 0)
                {
                    plqtype.Visible = true;
                    if (dtQ.Rows[0]["QUNUSE"].ToString().Trim() == "*") litQWORD.Text = "<img src=\"/images/Fei.gif\" align=\"absmiddle\" border=\"0\" alt=\"廢\">";
                    litQWORD.Text += string.Format("{0}", SafeIO.HtmlEncode(dtQ.Rows[0]["QWORD"].ToString()));
                    litQDATE.Text = SafeIO.HtmlEncode(dtQ.Rows[0]["QDATE"].ToString().ToFullCDate());
                    litQUNIT.Text = SafeIO.HtmlEncode(dtQ.Rows[0]["QUNIT"].ToString());
                    litQSOURCE.Text = SafeIO.HtmlEncode(dtQ.Rows[0]["QSOURCE"].ToString()).Replace(Environment.NewLine, "<br />");
                    #region 相關法條
                    hlkQRelaLawTitle.NavigateUrl = string.Format("FLAWHIS02.aspx?type={0}&rcode1={1}&rcode2=", SafeIO.UrlEncode(rqrtype), SafeIO.UrlEncode(string.Format("{0}{1}{2}", rqqcode, rqqdate, rqqno)));
                    DataTable dtQRela = oLawRela.GetQRelaLaw(rqqcode, rqqdate, rqqno);
                    if (dtQRela.Rows.Count > 0)
                    {
                        string fcode = "";
                        string tmp = "", stmp = "";
                        int i = 0;
                        fcode = dtQRela.Rows[0]["RCODE2"].ToString();
                        foreach (DataRow item in dtQRela.Rows)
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
                                            litQRelaLaw.Text += string.Format("<a href=\"FLAWHIS02.aspx?type={0}&rcode1={1}&rcode2={2}\"><img src=\"/images/Fei.gif\" align=\"absmiddle\" border=\"0\" alt=\"廢\">{3}</a><br>", SafeIO.UrlEncode(rqrtype), SafeIO.UrlEncode(string.Format("{0}{1}{2}", rqqcode, rqqdate, rqqno)), SafeIO.UrlEncode(fcode), SafeIO.HtmlEncode(dtHeader.Rows[0]["LNNAME"].ToString() + " 第 " + stmp + " 條"));
                                        }
                                        else
                                        {
                                            litQRelaLaw.Text += string.Format("<a href=\"FLAWHIS02.aspx?type={0}&rcode1={1}&rcode2={2}\">{3}</a><br>", SafeIO.UrlEncode(rqrtype), SafeIO.UrlEncode(string.Format("{0}{1}{2}", rqqcode, rqqdate, rqqno)), SafeIO.UrlEncode(fcode), SafeIO.HtmlEncode(dtHeader.Rows[0]["LNNAME"].ToString() + " 第 " + stmp + " 條"));
                                        }
                                    }
                                    else if (dtHeader.Rows[0]["LNABNDN"].ToString().Trim() == "*")
                                    {
                                        litQRelaLaw.Text += string.Format("<a href=\"FLAWHIS02.aspx?type={0}&rcode1={1}&rcode2={2}\"><img src=\"/images/Fei.gif\" align=\"absmiddle\" border=\"0\" alt=\"廢\">{3}</a><br>", SafeIO.UrlEncode(rqrtype), SafeIO.UrlEncode(string.Format("{0}{1}{2}", rqqcode, rqqdate, rqqno)), SafeIO.UrlEncode(fcode), SafeIO.HtmlEncode(dtHeader.Rows[0]["LNNAME"].ToString() + " 第 " + stmp + " 條"));
                                    }
                                    else
                                    {
                                        litQRelaLaw.Text += string.Format("<a href=\"FLAWHIS02.aspx?type={0}&rcode1={1}&rcode2={2}\">{3}</a><br>", SafeIO.UrlEncode(rqrtype), SafeIO.UrlEncode(string.Format("{0}{1}{2}", rqqcode, rqqdate, rqqno)), SafeIO.UrlEncode(fcode), SafeIO.HtmlEncode(dtHeader.Rows[0]["LNNAME"].ToString() + " 第 " + stmp + " 條"));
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
                            if (dtHeader.Rows.Count > 0)
                            {
                                if (!string.IsNullOrWhiteSpace(dtHeader.Rows[0]["REPEALDATE"].ToString()))
                                {
                                    if (dtHeader.Rows[0]["REPEALDATE"].ToString().CompareTo(DateTime.Now.ToString("yyyyMMdd")) <= 0)
                                    {
                                        litQRelaLaw.Text += string.Format("<a href=\"FLAWHIS02.aspx?type={0}&rcode1={1}&rcode2={2}\"><img src=\"/images/Fei.gif\" align=\"absmiddle\" border=\"0\" alt=\"廢\">{3}</a><br>", SafeIO.UrlEncode(rqrtype), SafeIO.UrlEncode(string.Format("{0}{1}{2}", rqqcode, rqqdate, rqqno)), SafeIO.UrlEncode(fcode), SafeIO.HtmlEncode(dtHeader.Rows[0]["LNNAME"].ToString() + " 第 " + stmp + " 條"));
                                    }
                                    else
                                    {
                                        litQRelaLaw.Text += string.Format("<a href=\"FLAWHIS02.aspx?type={0}&rcode1={1}&rcode2={2}\">{3}</a><br>", SafeIO.UrlEncode(rqrtype), SafeIO.UrlEncode(string.Format("{0}{1}{2}", rqqcode, rqqdate, rqqno)), SafeIO.UrlEncode(fcode), SafeIO.HtmlEncode(dtHeader.Rows[0]["LNNAME"].ToString() + " 第 " + stmp + " 條"));
                                    }
                                }
                                else if (dtHeader.Rows[0]["LNABNDN"].ToString().Trim() == "*")
                                {
                                    litQRelaLaw.Text += string.Format("<a href=\"FLAWHIS02.aspx?type={0}&rcode1={1}&rcode2={2}\"><img src=\"/images/Fei.gif\" align=\"absmiddle\" border=\"0\" alt=\"廢\">{3}</a><br>", SafeIO.UrlEncode(rqrtype), SafeIO.UrlEncode(string.Format("{0}{1}{2}", rqqcode, rqqdate, rqqno)), SafeIO.UrlEncode(fcode), SafeIO.HtmlEncode(dtHeader.Rows[0]["LNNAME"].ToString() + " 第 " + stmp + " 條"));
                                }
                                else
                                {
                                    litQRelaLaw.Text += string.Format("<a href=\"FLAWHIS02.aspx?type={0}&rcode1={1}&rcode2={2}\">{3}</a><br>", SafeIO.UrlEncode(rqrtype), SafeIO.UrlEncode(string.Format("{0}{1}{2}", rqqcode, rqqdate, rqqno)), SafeIO.UrlEncode(fcode), SafeIO.HtmlEncode(dtHeader.Rows[0]["LNNAME"].ToString() + " 第 " + stmp + " 條"));
                                }
                            }
                            else
                            {

                            }//end if
                        }
                    }
                    else
                    {
                        trQRelaLaw.Controls.Clear();
                        HtmlTableCell td = new HtmlTableCell("td");
                        td.ColSpan = 2;
                        trQRelaLaw.Controls.Add(td);
                    }
                    #endregion
                    DataTable dtQEDITNOTE = oLawRela.GetQEDITNOTE(dtQ.Rows[0]["QID"].ToString());
                    if (dtQEDITNOTE.Rows.Count > 0 && !string.IsNullOrWhiteSpace(dtQEDITNOTE.Rows[0]["EDITNOTE"].ToString().Trim()))
                    {
                        trQEDITNOTE.Visible = true;
                        litQEDITNOTE.Text = SafeIO.HtmlEncode(dtQEDITNOTE.Rows[0]["EDITNOTE"].ToString());
                    }
                    if (dtQ.Rows[0]["QDATA"].ToString() != "" && dtQ.Rows[0]["QFULL"].ToString() != "")
                    {
                        trQFULL.Visible = true;
                        litQFULL.Text = SafeIO.HtmlEncode(dtQ.Rows[0]["QFULL"].ToString());
                    }
                }
                else
                {
                    Server.TransferErrPage();
                }
                break;
            case "E":
                DataTable dtE = oLawRela.GetEData(rqecode, rqecase, rqeno);
                if (dtE.Rows.Count > 0)
                {
                    pletype.Visible = true;
                    litEUNIT.Text = SafeIO.HtmlEncode(dtE.Rows[0]["EUNIT"].ToString());
                    NTPC = dtE.Rows[0]["EUNIT"].ToString();
                    if (dtE.Rows[0]["EUNUSE"].ToString().Trim() == "*") litECASE.Text = "<img src=\"/images/Fei.gif\" align=\"absmiddle\" border=\"0\" alt=\"廢\">";
                    litECASE.Text = string.Format("{0}字第 {1} 號", SafeIO.HtmlEncode(dtE.Rows[0]["ECASE"].ToString()), SafeIO.HtmlEncode(dtE.Rows[0]["ENO"].ToString()));
                    litEDATE.Text = SafeIO.HtmlEncode(dtE.Rows[0]["EDATE"].ToString().ToFullCDate());
                    litESOURCE.Text = SafeIO.HtmlEncode(dtE.Rows[0]["ESOURCE"].ToString());
                    #region 相關法條
                    hlkERelaLawTitle.NavigateUrl = string.Format("FLAWHIS02.aspx?type={0}&rcode1={1}&rcode2=", SafeIO.UrlEncode(rqrtype), SafeIO.UrlEncode(string.Format("{0}{1}{2}", rqecode.PadRight(6, ' '), rqecase.PadRight(20 - (Encoding.Default.GetBytes(rqecase).Length - rqecase.Length), ' '), rqeno.PadRight(20, ' '))));
                    DataTable dtERela = oLawRela.GetERelaLaw(rqecode, rqecase, rqeno);
                    if (dtERela.Rows.Count > 0)
                    {
                        string fcode = "";
                        string tmp = "", stmp = "";
                        int i = 0;
                        fcode = dtERela.Rows[0]["RCODE2"].ToString();
                        foreach (DataRow item in dtERela.Rows)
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
                                            litERelaLaw.Text += string.Format("<a href=\"FLAWHIS02.aspx?type={0}&rcode1={1}&rcode2={2}\"><img src=\"/images/Fei.gif\" align=\"absmiddle\" border=\"0\" alt=\"廢\">{3}</a><br>", SafeIO.UrlEncode(rqrtype), SafeIO.UrlEncode(string.Format("{0}{1}{2}", rqecode.PadRight(6, ' '), rqecase.PadRight(20 - (Encoding.Default.GetBytes(rqecase).Length - rqecase.Length), ' '), rqeno.PadRight(20, ' '))), SafeIO.UrlEncode(fcode), SafeIO.HtmlEncode(dtHeader.Rows[0]["LNNAME"].ToString() + " 第 " + stmp + " 條"));
                                        }
                                        else
                                        {
                                            litERelaLaw.Text += string.Format("<a href=\"FLAWHIS02.aspx?type={0}&rcode1={1}&rcode2={2}\">{3}</a><br>", SafeIO.UrlEncode(rqrtype), SafeIO.UrlEncode(string.Format("{0}{1}{2}", rqecode.PadRight(6, ' '), rqecase.PadRight(20 - (Encoding.Default.GetBytes(rqecase).Length - rqecase.Length), ' '), rqeno.PadRight(20, ' '))), SafeIO.UrlEncode(fcode), SafeIO.HtmlEncode(dtHeader.Rows[0]["LNNAME"].ToString() + " 第 " + stmp + " 條"));
                                        }
                                    }
                                    else if (dtHeader.Rows[0]["LNABNDN"].ToString().Trim() == "*")
                                    {
                                        litERelaLaw.Text += string.Format("<a href=\"FLAWHIS02.aspx?type={0}&rcode1={1}&rcode2={2}\"><img src=\"/images/Fei.gif\" align=\"absmiddle\" border=\"0\" alt=\"廢\">{3}</a><br>", SafeIO.UrlEncode(rqrtype), SafeIO.UrlEncode(string.Format("{0}{1}{2}", rqecode.PadRight(6, ' '), rqecase.PadRight(20 - (Encoding.Default.GetBytes(rqecase).Length - rqecase.Length), ' '), rqeno.PadRight(20, ' '))), SafeIO.UrlEncode(fcode), SafeIO.HtmlEncode(dtHeader.Rows[0]["LNNAME"].ToString() + " 第 " + stmp + " 條"));
                                    }
                                    else
                                    {
                                        litERelaLaw.Text += string.Format("<a href=\"FLAWHIS02.aspx?type={0}&rcode1={1}&rcode2={2}\">{3}</a><br>", SafeIO.UrlEncode(rqrtype), SafeIO.UrlEncode(string.Format("{0}{1}{2}", rqecode.PadRight(6, ' '), rqecase.PadRight(20 - (Encoding.Default.GetBytes(rqecase).Length - rqecase.Length), ' '), rqeno.PadRight(20, ' '))), SafeIO.UrlEncode(fcode), SafeIO.HtmlEncode(dtHeader.Rows[0]["LNNAME"].ToString() + " 第 " + stmp + " 條"));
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
                            if (dtHeader.Rows.Count > 0)
                            {
                                if (!string.IsNullOrWhiteSpace(dtHeader.Rows[0]["REPEALDATE"].ToString()))
                                {
                                    if (dtHeader.Rows[0]["REPEALDATE"].ToString().CompareTo(DateTime.Now.ToString("yyyyMMdd")) <= 0)
                                    {
                                        litERelaLaw.Text += string.Format("<a href=\"FLAWHIS02.aspx?type={0}&rcode1={1}&rcode2={2}\"><img src=\"/images/Fei.gif\" align=\"absmiddle\" border=\"0\" alt=\"廢\">{3}</a><br>", SafeIO.UrlEncode(rqrtype), SafeIO.UrlEncode(string.Format("{0}{1}{2}", rqecode.PadRight(6, ' '), rqecase.PadRight(20 - (Encoding.Default.GetBytes(rqecase).Length - rqecase.Length), ' '), rqeno.PadRight(20, ' '))), SafeIO.UrlEncode(fcode), SafeIO.HtmlEncode(dtHeader.Rows[0]["LNNAME"].ToString() + " 第 " + stmp + " 條"));
                                    }
                                    else
                                    {
                                        litERelaLaw.Text += string.Format("<a href=\"FLAWHIS02.aspx?type={0}&rcode1={1}&rcode2={2}\">{3}</a><br>", SafeIO.UrlEncode(rqrtype), SafeIO.UrlEncode(string.Format("{0}{1}{2}", rqecode.PadRight(6, ' '), rqecase.PadRight(20 - (Encoding.Default.GetBytes(rqecase).Length - rqecase.Length), ' '), rqeno.PadRight(20, ' '))), SafeIO.UrlEncode(fcode), SafeIO.HtmlEncode(dtHeader.Rows[0]["LNNAME"].ToString() + " 第 " + stmp + " 條"));
                                    }
                                }
                                else if (dtHeader.Rows[0]["LNABNDN"].ToString().Trim() == "*")
                                {
                                    litERelaLaw.Text += string.Format("<a href=\"FLAWHIS02.aspx?type={0}&rcode1={1}&rcode2={2}\"><img src=\"/images/Fei.gif\" align=\"absmiddle\" border=\"0\" alt=\"廢\">{3}</a><br>", SafeIO.UrlEncode(rqrtype), SafeIO.UrlEncode(string.Format("{0}{1}{2}", rqecode.PadRight(6, ' '), rqecase.PadRight(20 - (Encoding.Default.GetBytes(rqecase).Length - rqecase.Length), ' '), rqeno.PadRight(20, ' '))), SafeIO.UrlEncode(fcode), SafeIO.HtmlEncode(dtHeader.Rows[0]["LNNAME"].ToString() + " 第 " + stmp + " 條"));
                                }
                                else
                                {
                                    litERelaLaw.Text += string.Format("<a href=\"FLAWHIS02.aspx?type={0}&rcode1={1}&rcode2={2}\">{3}</a><br>", SafeIO.UrlEncode(rqrtype), SafeIO.UrlEncode(string.Format("{0}{1}{2}", rqecode.PadRight(6, ' '), rqecase.PadRight(20 - (Encoding.Default.GetBytes(rqecase).Length - rqecase.Length), ' '), rqeno.PadRight(20, ' '))), SafeIO.UrlEncode(fcode), SafeIO.HtmlEncode(dtHeader.Rows[0]["LNNAME"].ToString() + " 第 " + stmp + " 條"));
                                }
                            }
                            else
                            {

                            }//end if
                        }
                    }
                    else
                    {
                        trERelaLaw.Controls.Clear();
                        HtmlTableCell td = new HtmlTableCell("td");
                        td.ColSpan = 2;
                        trERelaLaw.Controls.Add(td);
                    }
                    #endregion
                    if (string.IsNullOrWhiteSpace(dtE.Rows[0]["EDATA"].ToString().Trim())) trEDATA.Visible = false;
                    litEDATA.Text = SafeIO.HtmlEncode(dtE.Rows[0]["EDATA"].ToString());
                    DataTable dtEEDITNOTE = oLawRela.GetEEDITNOTE(dtE.Rows[0]["ECODE"].ToString(), dtE.Rows[0]["ECASE"].ToString(), dtE.Rows[0]["ENO"].ToString(), dtE.Rows[0]["EDATE"].ToString());
                    if (dtEEDITNOTE.Rows.Count > 0 && !string.IsNullOrWhiteSpace(dtEEDITNOTE.Rows[0]["EDITNOTE"].ToString().Trim()))
                    {
                        trEEDITNOTE.Visible = true;
                        litEEDITNOTE.Text = SafeIO.HtmlEncode(dtEEDITNOTE.Rows[0]["EDITNOTE"].ToString());
                    }
                    litEFULL.Text = SafeIO.HtmlEncode(dtE.Rows[0]["EFULL"].ToString());
                    DataTable dtF = oLawRela.GetEFile(rqecode, rqecase, rqeno);
                    if (dtF.Rows.Count > 0)
                    {
                        tableFile.Visible = true;
                        HtmlTableRow tr;
                        HtmlTableCell td;
                        HtmlAnchor a;
                        bool first = true;
                        foreach (DataRow item in dtF.Rows)
                        {
                            tr = new HtmlTableRow();
                            td = new HtmlTableCell("td");
                            a = new HtmlAnchor();
                            a.HRef = string.Format("/Download.ashx?pfid={0}", HttpUtility.UrlEncode(item["PFID"].ToString().Trim()));
                            a.InnerText = SafeIO.HtmlEncode(item["PFNAME"].ToString().Trim()) + SafeIO.HtmlEncode(item["PFEXT"].ToString().Trim());
                            td.Align = "left";
                            if (first)
                            {
                                first = false;
                                td.InnerText = "相關圖表：";
                            }
                            else
                            {
                                td.InnerText = "　　　　　";
                            }
                            td.Controls.Add(a);
                            tr.Controls.Add(td);
                            tableFile.Controls.Add(tr);
                        }
                    }
                }
                else
                {
                    Server.TransferErrPage();
                }
                break;
            default:
                break;
        }
    }
}