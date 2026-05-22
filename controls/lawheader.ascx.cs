using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

public partial class controls_lawheader : System.Web.UI.UserControl
{
    private bool m_isCommand = false;
    private string m_LNODATE = "";
    private string m_REPEALDATE = "";
    private string m_TITLEDATE = "";
    private string m_LNNDATE = "";
    private string m_LNSDATE = "";
    private string m_LNSOURCE = "";
    private string titleWidth = "";
    private string titleHeight = "";
    private string titleAlign = "";
    private bool titleNoWarp = false;
    private string lawWidth = "";
    private string lawHeight = "";
    private string lawAlign = "";
    private int lawColSpan = 0;
    private bool lawFLNO = false;

    protected void Page_Load(object sender, EventArgs e)
    {
        Response.Cache.SetCacheability(HttpCacheability.NoCache);
        Response.Cache.SetNoStore();
        Response.AppendHeader("Pragma", "no-cache");
        Response.Expires = -1;
    }

    public string LNODATE
    {
        get { return m_LNODATE; }
    }

    public string REPEALDATE
    {
        get { return m_REPEALDATE; }
    }

    public string TITLEDATE
    {
        get { return m_TITLEDATE; }
    }

    public string LNNDATE
    {
        get { return m_LNNDATE; }
    }

    public string LNSDATE
    {
        get { return m_LNSDATE; }
    }

    public string LNSOURCE
    {
        get { return m_LNSOURCE; }
    }

    public string tWidth
    {
        set { titleWidth = value.Trim(); }
    }

    public string tHeight
    {
        set { titleHeight = value.Trim(); }
    }

    public string tAlign
    {
        set { titleAlign = value.Trim(); }
    }

    public bool tNoWarp
    {
        set { titleNoWarp = value; }
    }

    public string lWidth
    {
        set { lawWidth = value.Trim(); }
    }

    public string lHeight
    {
        set { lawHeight = value.Trim(); }
    }

    public string lAlign
    {
        set { lawAlign = value.Trim(); }
    }

    public int lColSpan
    {
        set { lawColSpan = value; }
    }

    public bool lFLNO
    {
        set { lawFLNO = value; }
    }

    public string LSID
    {
        set { GetLawName(value.Trim()); }
    }

    public bool isCommand
    {
        get { return m_isCommand; }
    }

    private void GetLawName(string LSID)
    {
        if (String.IsNullOrEmpty(LSID)) Server.TransferErrPage();
        title.Width = titleWidth;
        if (titleHeight != "") title.Height = titleHeight;
        title.Align = titleAlign;
        if (titleNoWarp) title.NoWrap = titleNoWarp;
        law.Width = lawWidth;
        if (lawHeight != "") law.Height = lawHeight;
        law.Align = lawAlign;
        if (lawColSpan != 0) law.ColSpan = lawColSpan;
        CLawData oLawData = new CLawData();
        DataTable dt = oLawData.GetLawHeader(LSID);
        if (dt.Rows.Count > 0)
        {
            m_LNODATE = (dt.Rows[0]["LNODATE"].ToString()).ToFullCDate();
            m_LNSOURCE = (dt.Rows[0]["LNSOURCE"].ToString());
            if (!string.IsNullOrWhiteSpace(dt.Rows[0]["REPEALDATE"].ToString()))
            {
                if (dt.Rows[0]["REPEALDATE"].ToString().CompareTo(DateTime.Now.ToString("yyyyMMdd")) <= 0) hlkLNNAME.Text = "<img src=\"/images/Fei.gif\" align=\"absmiddle\" border=\"0\" alt=\"廢\">";
            }
            else if (dt.Rows[0]["LNABNDN"].ToString().Trim() == "*")
            {
                hlkLNNAME.Text = "<img src=\"/images/Fei.gif\" align=\"absmiddle\" border=\"0\" alt=\"廢\">";
            }
            hlkLNNAME.Text += SafeIO.HtmlEncode(dt.Rows[0]["LNNAME"].ToString());
            hlkLNNAME.NavigateUrl = string.Format("/Scripts/FLAWDAT01.aspx?lncode=1{0}", SafeIO.UrlEncode(LSID));
            if (dt.Rows[0]["REPEALDATE"].ToString() != "")
            {
                if (dt.Rows[0]["REPEALDATE"].ToString().CompareTo(DateTime.Now.ToString("yyyyMMdd")) <= 0)
                {
                    litLNNDATE.Text += string.Format(" ({0} 廢止)", SafeIO.ToClear(dt.Rows[0]["REPEALDATE"].ToString()).ToFullCDate());
                    m_REPEALDATE = SafeIO.ToClear(dt.Rows[0]["REPEALDATE"].ToString()).ToFullCDate();
                    m_TITLEDATE = "廢止時間：";
                }
                else
                {
                    litLNNDATE.Text += string.Format(" ({0} 修正)", SafeIO.ToClear(dt.Rows[0]["LNNDATE"].ToString()).ToFullCDate());
                    m_REPEALDATE = SafeIO.ToClear(dt.Rows[0]["LNNDATE"].ToString()).ToFullCDate();
                    m_TITLEDATE = "修正時間：";
                }
            }
            else
            {
                string mLNABNDN;
                if (dt.Rows[0]["LNNDATE"].ToString() != "")
                {
                    if (dt.Rows[0]["LNNDATE"].ToString() == dt.Rows[0]["LNODATE"].ToString())
                    {
                        mLNABNDN = " 公發布)";
						m_TITLEDATE = "修正時間：";
                    }
                    else if (dt.Rows[0]["LNABNDN"].ToString().Trim() == "*")
                    {
                        mLNABNDN = " 廢止)";
                        m_TITLEDATE = "廢止時間：";
                    }
                    else
                    {
                        mLNABNDN = " 修正)";
                        m_TITLEDATE = "修正時間：";
                    }
                    litLNNDATE.Text += string.Format(" ({0}{1}", SafeIO.ToClear(dt.Rows[0]["LNNDATE"].ToString()).ToFullCDate(), mLNABNDN);
                    m_LNNDATE = SafeIO.ToClear(dt.Rows[0]["LNNDATE"].ToString()).ToFullCDate();
                }
                else
                {
                    litLNNDATE.Text += string.Format(" ({0} 公發布)", SafeIO.ToClear(dt.Rows[0]["LNODATE"].ToString()).ToFullCDate());
                }
            }
            m_LNSDATE = SafeIO.ToClear(dt.Rows[0]["LNSDATE"].ToString()).ToFullCDate();
            m_isCommand = (dt.Rows[0]["LNDEFINE"].ToString().Trim() == "*");
            if (lawFLNO)
            {
                litLNNDATE.Visible = false;
                litFLNO.Text = "第 " + SafeIO.ToClear(HttpContext.Current.Request.QueryString["RNO"].ToString()).Trim() + " 條";
            }
        }
        else
        {
            Server.TransferErrPage();
        }
    }
}