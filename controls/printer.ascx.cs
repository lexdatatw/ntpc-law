using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

public partial class controls_printer : System.Web.UI.UserControl
{
    string m_URL = "";
    public string PageUrl
    {
        set { m_URL = value.Trim(); }
    }
    public printerType PrintType
    {
        set
        {
            switch (value)
            {
                case printerType.NEWSLIST://法規動態
                    hlkPrint.NavigateUrl = "/Printindex.aspx" + m_URL;
                    break;
                case printerType.NEWS://法規動態/內容
                    hlkPrint.NavigateUrl = "/Printnews.aspx" + m_URL;
                    break;
                case printerType.LAWNO://綜合查詢/所有條文/編章節
                    hlkPrint.NavigateUrl = "/Scripts/PrintFLAWDAT0201.aspx" + m_URL;
                    break;
                case printerType.LAW: //綜合查詢/所有條文/無編章節
                    hlkPrint.NavigateUrl = "/Scripts/PrintFLAWDAT0202.aspx" + m_URL;
                    break;
                case printerType.FLAWDOC01: //綜合查詢/所有條文/條文內容
                    hlkPrint.NavigateUrl = "/Scripts/PrintFLAWDOC01.aspx" + m_URL;
                    break;
                case printerType.FLAWDOC02: //綜合查詢/所有條文/條文內容/相關實務見解
                    hlkPrint.NavigateUrl = "/Scripts/PrintFLAWDOC02.aspx" + m_URL;
                    break;
                case printerType.FLAWDOC02_Search: //綜合查詢/所有條文/條文內容/相關實務見解
                    hlkPrint.NavigateUrl = "/Scripts/PrintFLAWDOC02_Search.aspx" + m_URL;
                    break;
                case printerType.FLAWDOC03: //綜合查詢/所有條文/條文內容/相關實務見解
                    hlkPrint.NavigateUrl = "/Scripts/PrintFLAWDOC03.aspx" + m_URL;
                    break;
                case printerType.FLAWHIS02:
                    hlkPrint.NavigateUrl = "/Scripts/PrintFLAWHIS02.aspx" + m_URL;
                    break;
                case printerType.Su_list02: //訴願決定書
                    hlkPrint.NavigateUrl = "/Scripts/PrintSu_list02.aspx" + m_URL;
                    break;
                case printerType.Su_contents03: //訴願決定書
                    hlkPrint.NavigateUrl = "/Scripts/PrintSu_contents03.aspx" + m_URL;
                    break;
                case printerType.FLAWDAT07: //法規沿革
                    hlkPrint.NavigateUrl = "/Scripts/PrintFLAWDAT07.aspx" + m_URL;
                    break;
            }
        }
    }

    protected void Page_Load(object sender, EventArgs e)
    {

    }
}