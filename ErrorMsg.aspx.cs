using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

public partial class ErrorMsg : System.Web.UI.Page
{
    protected string rqMsg = "";
    protected void Page_Load(object sender, EventArgs e)
    {
        Response.Cache.SetCacheability(HttpCacheability.NoCache);
        Response.Cache.SetNoStore();
        Response.AppendHeader("Pragma", "no-cache");
        Response.Expires = -1;

        Literal litPath = (Literal)Master.FindControl("litPath");
        litPath.Text = "錯誤頁面";
        rqMsg = (Request["msg"] == null) ? "" : SafeIO.ToClear(Request["msg"].ToString().Trim());
        if (rqMsg != "")
            litMsg.Text = SafeIO.HtmlEncode(rqMsg);
        else
            litMsg.Text = "系統發生非預期錯誤，請稍後再試或洽系統管理員。";
    }
}