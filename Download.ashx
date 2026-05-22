<%@ WebHandler Language="C#" Class="Download" %>

using System;
using System.Web;
using System.Web.SessionState;

public class Download : IHttpHandler, IRequiresSessionState
{
    public void ProcessRequest(HttpContext context)
    {
        context.Response.Cache.SetCacheability(HttpCacheability.NoCache);
        context.Response.Cache.SetNoStore();
        context.Response.AppendHeader("Pragma", "no-cache");
        context.Response.Expires = -1;

        string rqpfid = (context.Request.QueryString["pfid"] == null) ? "" : SafeIO.ToClear(context.Request.QueryString["pfid"].ToString().Trim());
        if (String.IsNullOrEmpty(rqpfid))
            context.Server.TransferErrPage();
        else
        {
            CLawData oLawData = new CLawData();
            DLCFile file = oLawData.GetFileContext(SafeIO.ToClear(rqpfid));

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