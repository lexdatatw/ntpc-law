<%@ WebHandler Language="C#" Class="AutocompleteHandler" %>

using System;
using System.Web;
using System.Data;
using System.Collections.Generic;

public class AutocompleteHandler : IHttpHandler
{
    string rqFN = "";

    public void ProcessRequest(HttpContext context)
    {
        context.Response.Cache.SetCacheability(HttpCacheability.NoCache);
        context.Response.Cache.SetNoStore();
        context.Response.AppendHeader("Pragma", "no-cache");
        context.Response.Expires = -1;

        if (context.Request.Form["term"] != null) rqFN = SafeIO.ToClear(context.Request.Form["term"].ToString().Trim());

        List<string> arrautocomplete = new List<string>();
        if (!string.IsNullOrWhiteSpace(rqFN))
        {
            Autocomplete autocomplete = new Autocomplete();
            DataTable dt = autocomplete.GetAutocomplete(rqFN);
            if (dt != null)
            {
                foreach (DataRow item in dt.Rows)
                {
                    arrautocomplete.Add(item["LNNAME"].ToString());
                }
            }
        }
        context.Response.Write(new System.Web.Script.Serialization.JavaScriptSerializer().Serialize(arrautocomplete.ToArray()));
    }

    public bool IsReusable
    {
        get
        {
            return false;
        }
    }
}