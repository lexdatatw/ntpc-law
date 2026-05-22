<%@ WebHandler Language="C#" Class="DownloadNews" %>

using System;
using System.Web;
using System.Web.SessionState;

public class DownloadNews : IHttpHandler, IRequiresSessionState
{
    public void ProcessRequest(HttpContext context)
    {
        context.Response.Cache.SetCacheability(HttpCacheability.NoCache);
        context.Response.Cache.SetNoStore();
        context.Response.AppendHeader("Pragma", "no-cache");
        context.Response.Expires = -1;

        string rqmsgId = (context.Request.QueryString["msgId"] == null) ? "" : SafeIO.ToClear(context.Request.QueryString["msgId"].ToString().Trim());
        string rqfileid = (context.Request.QueryString["fileid"] == null) ? "" : SafeIO.ToClear(context.Request.QueryString["fileid"].ToString().Trim());
        if ((String.IsNullOrEmpty(rqmsgId) || !rqmsgId.IsNumeric()) || String.IsNullOrEmpty(rqfileid))
            context.Server.TransferErrPage();
        else
        {
            CNews oNews = new CNews();
            DLCFile file = oNews.GetFileContext(SafeIO.ToClear(rqmsgId), SafeIO.ToClear(rqfileid));

            if (file != null)
            {
                context.Response.ContentType = "application/octet-stream";
                context.Response.HeaderEncoding = System.Text.Encoding.GetEncoding("utf-8");
                //context.Response.AddHeader("content-disposition", "attachment; filename=" + SafeIO.UrlEncode(file.FileName).Replace("+", ""));
                context.Response.AddHeader("content-disposition", "attachment; filename*=utf-8''" + HttpUtility.UrlEncode(file.FileName).Replace("+", ""));
                context.Response.BinaryWrite(file.FileContent);
                context.Response.Flush();
                context.Response.End();
            }
            else
                context.Server.TransferErrPage();
        }
    }

    public bool IsReusable
    {
        get
        {
            return false;
        }
    }

}