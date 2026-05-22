using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

public partial class controls_pagerFLAWDOC02_SearchButtom : System.Web.UI.UserControl
{
    private int m_iPageCount = 1;//總頁數
    private int m_iRecordCount = 1;//總筆數
    private int m_iCurrentPage = 1;//目前所在頁數
    private string m_strPageUrl = "";//目前網址及參數

    //public override bool Visible
    //{
    //    set { plPager.Visible = value; }
    //}
    public string PageUrl
    {
        set { m_strPageUrl = value.Trim(); }
    }

    public void BindPager(int PageSize, int RecordCount, int CurrentPage)
    {
        m_iRecordCount = RecordCount;
        m_iCurrentPage = CurrentPage;

        //計算頁數
        m_iPageCount = Convert.ToInt32(Math.Ceiling(System.Math.Ceiling(Convert.ToDouble(RecordCount) / Convert.ToDouble(PageSize))));

        //顯示資訊
        lblPageCount.Text = m_iPageCount.ToString();
        //lblRecordCount.Text = m_iRecordCount.ToString();
        lblCurrentPage.Text = m_iCurrentPage.ToString();

        ChangeButtomStatus();

    }

    protected void Page_Init(object sender, EventArgs e)
    {
        m_strPageUrl = SafeIO.UrlPathEncode(HttpContext.Current.Request.RawUrl);//目前網址及參數
    }

    //在網址加上頁碼的參數
    private string GetUrlString(string URL)
    {
        string strNoPageURL = System.Text.RegularExpressions.Regex.Replace(URL, @"&?page=[0-9]+&?", "");
        return (strNoPageURL.IndexOf("?") > 0) ? strNoPageURL + "&" : strNoPageURL + "?";
    }

    private void ChangeButtomStatus()
    {
        lblCurrentPage.Text = m_iCurrentPage.ToString();

        m_strPageUrl = GetUrlString(m_strPageUrl);
        //plControl.Visible = (m_iPageCount > 1);
        hlFirst.NavigateUrl = m_strPageUrl + "page=1";
        hlLast.NavigateUrl = m_strPageUrl + "page=" + m_iPageCount.ToString();
        hlPriv.NavigateUrl = m_strPageUrl + "page=" + (m_iCurrentPage - 1).ToString();
        hlNext.NavigateUrl = m_strPageUrl + "page=" + (m_iCurrentPage + 1).ToString();

        hlFirst.Visible = (m_iCurrentPage > 1);
        hlPriv.Visible = (m_iCurrentPage > 1);
        hlLast.Visible = (m_iCurrentPage < m_iPageCount);
        hlNext.Visible = (m_iCurrentPage < m_iPageCount);

        litInterval1.Visible = (m_iCurrentPage > 1);
        litInterval2.Visible = (m_iCurrentPage > 1) && (m_iCurrentPage < m_iPageCount);
        litInterval3.Visible = (m_iCurrentPage < m_iPageCount);
    }
}