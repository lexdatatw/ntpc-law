using System;
using System.Data;
using System.Configuration;
using System.Collections;
using System.Web;
using System.Web.Security;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Web.UI.WebControls.WebParts;
using System.Web.UI.HtmlControls;
using System.IO;
using System.Xml;
using System.Text;
using System.Data.SqlClient;
using System.Text.RegularExpressions;
using System.Data.Odbc;
using System.Web.Configuration;

public partial class RSS : System.Web.UI.Page
{
    protected SqlConnection OdbcConn = new SqlConnection(WebConfigurationManager.ConnectionStrings["TPCNEWSvSQL"].ConnectionString);
    protected SqlCommand Cmd;

    protected void Page_Load(object sender, EventArgs e)
    {
        Response.Cache.SetCacheability(HttpCacheability.NoCache);
        Response.Cache.SetNoStore();
        Response.AppendHeader("Pragma", "no-cache");
        Response.Expires = -1;

        string strSQL = "";
        string strPostDate = (Convert.ToInt32((DateTime.Now.AddMonths(-3).Year).ToString()) - 1911) + DateTime.Now.AddMonths(-3).Month.ToString().PadLeft(2, '0') + DateTime.Now.Day.ToString().PadLeft(2, '0');
        strSQL = "Select a.MSGID,a.CLASS,a.ABSTRACT,Convert(nvarchar,a.POSTDATE,102) as POSTDATE,convert(nvarchar,a.COMMENT,25) AS COMMENT FROM ZCONTENT AS a  WHERE POSTDATE >= @POSTDATE order by a.POSTDATE desc";
        Cmd = new SqlCommand(strSQL, OdbcConn);
        Cmd.Parameters.Add("@POSTDATE", SqlDbType.Char).Value = strPostDate;
        //Response.Write(strPostDate);
        //Response.End();
        OdbcConn.Open();
        SqlDataReader Rdr = Cmd.ExecuteReader();

        Response.Clear();
        Response.ContentType = "text/xml";
        //設定http mime
        XmlTextWriter xmlTw = new XmlTextWriter(Response.OutputStream, Encoding.UTF8);
        //產生RSS檔頭開始
        xmlTw.WriteStartDocument();
        xmlTw.WriteStartElement("rss");
        xmlTw.WriteAttributeString("version", "2.0");
        xmlTw.WriteStartElement("channel");
        xmlTw.WriteElementString("title", "新北市政府法規動態");
        //產生RSS檔頭結束
        string strContent = "";
        string sTmpDate = "";
        while (Rdr.Read())
        {
            xmlTw.WriteStartElement("item");
            xmlTw.WriteElementString("title", Regex.Replace(Rdr["ABSTRACT"].ToString().Trim(), @"<[^>]*>", "", RegexOptions.None).Replace("&nbsp;", ""));

            String strHost = Request.Url.AbsoluteUri;
            strHost = strHost.Substring(0, strHost.LastIndexOf('/'));
            xmlTw.WriteElementString("link", strHost + "/news.aspx?msgid=" + Rdr["MSGID"].ToString());
            strContent = Rdr["COMMENT"].ToString().Trim();
            if (strContent.Length > 0)
            {
                strContent = Regex.Replace(strContent, @"<[^>]*>", "", RegexOptions.None).Replace("&nbsp;", "");
                if (strContent.Length >= 25)
                {
                    strContent = strContent.Substring(0, 25) + "...";
                }
            }
            xmlTw.WriteElementString("description", strContent);
            sTmpDate = Rdr["POSTDATE"].ToString().PadLeft(7, '0');
            sTmpDate = (Convert.ToInt32(sTmpDate.Substring(0, 3)) + 1911).ToString() + "-" + sTmpDate.Substring(3, 2) + "-" + sTmpDate.Substring(5, 2);
            xmlTw.WriteElementString("pubDate", sTmpDate);
            xmlTw.WriteEndElement();
        }

        Rdr.Dispose();
        OdbcConn.Close();
        xmlTw.WriteEndElement();
        xmlTw.WriteEndElement();
        xmlTw.WriteEndDocument();
        xmlTw.Flush();
        xmlTw.Close();
        Response.End();
        Cmd.Dispose();


    }
}
