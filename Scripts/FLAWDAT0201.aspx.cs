using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.HtmlControls;
using System.Web.UI.WebControls;

public partial class Scripts_FLAWDAT0201 : System.Web.UI.Page
{
    //QueryString 參數
    public string rqlcode = "", rqbeginpos = "";
    //宣告 檢查資料變數
    int beginpos;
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
        litPath.Text = string.Format("{0}&nbsp;&gt;&nbsp;<a href='{1}'>條文內容</a>", SafeIO.ToClear(Session["Path"].ToString()), SafeIO.ToClear(Request.RawUrl));
        #endregion

        #region 取得前頁資料
        if (Request.QueryString["lcode"] != null) rqlcode = SafeIO.ToClear(Request.QueryString["lcode"].ToString()).Trim().ToUpper();
        if (Request.QueryString["beginpos"] != null) rqbeginpos = SafeIO.ToClear(Request.QueryString["beginpos"].ToString()).Trim();
        #endregion

        #region 檢查資料
        if (rqlcode.Length != 8) Server.TransferErrPage();
        if (!int.TryParse(rqbeginpos, out beginpos) && rqbeginpos != "") Server.TransferErrPage();
        #endregion

        if (!IsPostBack)
        {
            printer.PageUrl = Request.Url.Query;
            printer.PrintType = printerType.LAWNO;
            GetDataList();
        }
    }
    protected void GetDataList()
    {
        lawheader.LSID = rqlcode;
        DataTable dt = oLawData.GetLawContentSelectChapterResult(rqlcode);
        if (dt.Rows.Count > 0)
        {
            int LCHARCODE = 0;
            bool first = true;
            //組Table
            DataTable dtContent = oLawData.GetLawContent(rqlcode);
            int k = 0;
            for (int i = 0; i < dt.Rows.Count; i++)
            {
                DataRow drSelectChapter = dt.Rows[i];
                string SelectChapterNext;
                if (i == dt.Rows.Count - 1)
                {
                    SelectChapterNext = (dtContent.Rows.Count + 1).ToString().Trim();
                }
                else
                {
                    SelectChapterNext = dt.Rows[i + 1]["LCNO"].ToString().Trim();
                }
                if (rqbeginpos != "")
                {
                    if ((i + 1).ToString() == rqbeginpos)
                    {
                        if (LCHARCODE == int.Parse(drSelectChapter["LCHARCODE"].ToString()))
                        {
                            break;
                        }
                        if (first)
                        {
                            LCHARCODE = int.Parse(drSelectChapter["LCHARCODE"].ToString());
                            first = false;
                        }
                        HtmlTableRow tr;
                        HtmlTableCell td;
                        HtmlGenericControl font;
                        if (LCHARCODE <= int.Parse(drSelectChapter["LCHARCODE"].ToString()))
                        {
                            //Table章節
                            //自己為最上層章節 或 自己的子章節 直接輸出
                            if (LCHARCODE == 1 || LCHARCODE < int.Parse(drSelectChapter["LCHARCODE"].ToString()))
                            {
                                //font = new HtmlGenericControl("font");
                                tr = new HtmlTableRow();
                                td = new HtmlTableCell("td");
                                td.ColSpan = 2;
								td.Attributes["class"]="ch01";
                                //td.Align = "left";
                                //td.Attributes["style"] = "padding:5px 0;";
                                //font.Attributes["color"] = "#0066FF";
                                td.InnerHtml = string.Format("{0}", SafeIO.ToClear(drSelectChapter["LCDATA"].ToString()).Replace(" ", "&nbsp;"));
                                //td.Controls.Add(font);
                                tr.Cells.Add(td);
                                mytable.Rows.Add(tr);
                            }
                            //印出自己及自己的所有父章節
                            else
                            {
                                int LCHARCODE2 = LCHARCODE;
                                //紀錄父章節
                                List<HtmlTableRow> llTable = new List<HtmlTableRow>();
                                for (int j = i - 1; j >= 0; j--)
                                {
                                    if (LCHARCODE2 > int.Parse(dt.Rows[j]["LCHARCODE"].ToString()))
                                    {
                                        LCHARCODE2 = int.Parse(dt.Rows[j]["LCHARCODE"].ToString());
                                        //font = new HtmlGenericControl("font");
                                        tr = new HtmlTableRow();
                                        td = new HtmlTableCell("td");
                                        td.ColSpan = 2;
										td.Attributes["class"]="ch01";
                                        //td.Align = "left";
                                        //td.Attributes["style"] = "padding:5px 0;";
                                        //font.Attributes["color"] = "#0066FF";
                                        td.InnerHtml = (string.Format("{0}", SafeIO.ToClear(dt.Rows[j]["LCDATA"].ToString()).Replace(" ", "&nbsp;")));
                                        //td.Controls.Add(font);
                                        tr.Cells.Add(td);
                                        llTable.Add(tr);
                                    }
                                }
                                for (int l = llTable.Count - 1; l >= 0; l--)
                                {
                                    mytable.Rows.Add(llTable[l]);
                                }
                                //font = new HtmlGenericControl("font");
                                tr = new HtmlTableRow();
                                td = new HtmlTableCell("td");
                                td.ColSpan = 2;
								td.Attributes["class"]="ch01";
                                //td.Align = "left";
                                //td.Attributes["style"] = "padding:5px 0;";
                                //font.Attributes["color"] = "#0066FF";
                                td.InnerHtml = (string.Format("{0}", SafeIO.ToClear(drSelectChapter["LCDATA"].ToString()).Replace(" ", "&nbsp;")));
                                //td.Controls.Add(font);
                                tr.Cells.Add(td);
                                mytable.Rows.Add(tr);
                            }
                            //Table資料
                            for (; k < dtContent.Rows.Count; k++)
                            {
                                if (SelectChapterNext == dtContent.Rows[k]["FLNO"].ToString().Trim())
                                {
                                    break;
                                }
                                tr = new HtmlTableRow();
                                td = new HtmlTableCell("td");
                                HtmlAnchor a = new HtmlAnchor();
                                //條號
                                //td.Width = "20%";
                                //td.VAlign = "top";
                                //td.NoWrap = true;
								td.Attributes["class"] = "col-th";
                                a.HRef = string.Format("FLAWDOC01.aspx?fcode={0}&flno={1}", SafeIO.ToClear(rqlcode), SafeIO.ToClear(dtContent.Rows[k]["FLNO"].ToString()));
                                a.InnerHtml = string.Format("{0}", SafeIO.ToClear(oLawData.GetLawNo(dtContent.Rows[k]["FLNO1"].ToString(), lawheader.isCommand, "dat0201")));
                                td.Controls.Add(a);
                                if (oLawData.HasFlnoFile(rqlcode, dtContent.Rows[k]["FLNO"].ToString()))
                                {
                                    HtmlImage img = new HtmlImage();
                                    img.Src = "/images/file.gif";
                                    img.Align = "middle";
                                    img.Alt = "附件檔案";
                                    td.Controls.Add(img);
                                }
                                tr.Cells.Add(td);

                                //條文內容
                                string isFull = oLawData.GetLawContentFull(rqlcode, SafeIO.ToClear(dtContent.Rows[k]["FLNO"].ToString()));
                                td = new HtmlTableCell("td");
                                //td.Width = "85%";
                                //td.Align = "left";
								td.Attributes["class"] = "col-td";
                                if (isFull != "")
                                {
                                    td.InnerHtml = "<div style='color:red;'>（因條文排版無法完整呈現內容，請詳閱<a href='../Download.ashx?pfid=" + isFull + "'>完整條文</a>檔案）</div>";
                                }
                                td.InnerHtml += (string.Format("{0}", SafeIO.ToClear(oLawData.GetFilterLawContent(dtContent.Rows[k]["FLDATA"].ToString()))));
                                tr.Cells.Add(td);

                                mytable.Rows.Add(tr);
                            }
                            rqbeginpos = (int.Parse(rqbeginpos) + 1).ToString();
                        }
                        else
                        {
                            break;
                        }
                    }
                    else
                    {
                        for (; k < dtContent.Rows.Count; k++)
                        {
                            if (SelectChapterNext == dtContent.Rows[k]["FLNO"].ToString().Trim())
                            {
                                break;
                            }
                        }
                    }
                }
                else
                {
                    //章節
                    HtmlTableRow tr = new HtmlTableRow();
                    HtmlTableCell td = new HtmlTableCell("td");
                    //HtmlGenericControl font = new HtmlGenericControl("font");
                    td.ColSpan = 2;
					td.Attributes["class"]="ch01";
                    //td.Align = "left";
                    //td.Attributes["style"] = "padding:5px 0;";
                    //font.Attributes["color"] = "#0066FF";
                    td.InnerHtml = string.Format("{0}", SafeIO.ToClear(drSelectChapter["LCDATA"].ToString()).Replace(" ", "&nbsp;"));
                    //td.Controls.Add(font);
                    tr.Cells.Add(td);
                    mytable.Rows.Add(tr);
                    //資料
                    for (; k < dtContent.Rows.Count; k++)
                    {
                        if (SelectChapterNext == dtContent.Rows[k]["FLNO"].ToString().Trim())
                        {
                            break;
                        }
                        tr = new HtmlTableRow();
                        td = new HtmlTableCell("td");
                        HtmlAnchor a = new HtmlAnchor();
                        //條號
                        //td.Width = "20%";
                        //td.VAlign = "top";
                        //td.NoWrap = true;
                        td.Attributes["class"] = "col-th";
                        a.HRef = string.Format("FLAWDOC01.aspx?fcode={0}&flno={1}", SafeIO.ToClear(rqlcode), SafeIO.ToClear(dtContent.Rows[k]["FLNO"].ToString()));
                        a.InnerHtml = (string.Format("{0}", SafeIO.ToClear(oLawData.GetLawNo(dtContent.Rows[k]["FLNO1"].ToString(), lawheader.isCommand, "dat0201"))));
                        td.Controls.Add(a);
                        if (oLawData.HasFlnoFile(rqlcode, dtContent.Rows[k]["FLNO"].ToString()))
                        {
                            HtmlImage img = new HtmlImage();
                            img.Src = "/images/file.gif";
                            img.Align = "middle";
                            img.Alt = "附件檔案";
                            td.Controls.Add(img);
                        }
                        tr.Cells.Add(td);

                        //條文內容
                        string isFull = oLawData.GetLawContentFull(rqlcode, SafeIO.ToClear(dtContent.Rows[k]["FLNO"].ToString()));
                        td = new HtmlTableCell("td");
                        //td.Width = "85%";
                        //td.Align = "left";
						td.Attributes["class"] = "col-td";
                        if (isFull != "")
                        {
                            td.InnerHtml = "<div style='color:red;'>（因條文排版無法完整呈現內容，請詳閱<a href='../Download.ashx?pfid=" + isFull + "'>完整條文</a>檔案）</div>";
                        }
                        td.InnerHtml += ((string.Format("{0}", SafeIO.ToClear(oLawData.GetFilterLawContent(dtContent.Rows[k]["FLDATA"].ToString())))));
                        tr.Cells.Add(td);

                        mytable.Rows.Add(tr);
                    }
                }
            }
            if (mytable.Rows.Count == 0)
            {
                Server.TransferErrPage();
            }
        }
        else
        {
            Server.TransferErrPage();
        }
    }
}