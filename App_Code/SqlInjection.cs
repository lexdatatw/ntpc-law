using System;
using System.Web;

/// <summary>
/// SqlInjection 的摘要描述
/// </summary>
namespace SQLINJECTION
{
    public class SqlInjection : IHttpModule
    {
        HttpRequest Request;

        public SqlInjection()
        {
        }

        public void Dispose()
        {
        }

        //當網站每一個ASPX網頁執行時,會先跑Init事件   
        public void Init(HttpApplication app)
        {
            app.BeginRequest += new EventHandler(app_BeginRequest);
        }
        //加入要驗證的參數類型,包含QueryString,Form,Cookies   
        void app_BeginRequest(object sender, EventArgs e)
        {
            //HttpRequest Request = (sender as HttpApplication).Context.Request;
            Request = (sender as HttpApplication).Context.Request;
            
            if (System.IO.Path.GetExtension(Request.PhysicalPath).ToLower() == ".asp")
            {
                HttpContext.Current.Response.Redirect("~/index.aspx");
                return;
            }

            bool PageNoSafe = false;
            foreach (string key in Request.QueryString)
            {
                //避免WebResource產生的參數有阻擋字串而出錯
                if (System.IO.Path.GetFileName(Request.PhysicalPath) == "WebResource.axd") break;

                //HTTP Method Override ( 11534 ) 
                if (key != null && key.Equals("_method", StringComparison.OrdinalIgnoreCase))
                {
                    HttpContext.Current.Response.StatusCode = 400;
                    return;
                }
                else
                {
                    PageNoSafe = Verify_Value(Request.QueryString[key]);
                    if (PageNoSafe == true) break;
                }
            }
            RedErrPage(PageNoSafe);

            foreach (string key in Request.Form)
            {
                //HTTP Method Override ( 11534 ) 
                if (key != null && key.Equals("_method", StringComparison.OrdinalIgnoreCase))
                {
                    HttpContext.Current.Response.StatusCode = 400;
                    return;
                }
                else
                {
                    PageNoSafe = Verify_Value(Request.Form[key]);
                    if (PageNoSafe == true) break;
                }
            }
            RedErrPage(PageNoSafe);

            foreach (string key in Request.Cookies)
            {
                PageNoSafe = Verify_Value(Request.Cookies[key].Value);
                if (PageNoSafe == true) break;
            }
            RedErrPage(PageNoSafe);

            //檢查Scripts/FLAWDOC03.aspx/%27%20%6f%4e%6d%4f%75%53%65%4f%76%45%72%3d%61%6c%65%72%74%28%32%33%31%35%37%29%20%27 這一種的
            PageNoSafe = Verify_Value(Request.Url.PathAndQuery);
            RedErrPage(PageNoSafe);
        }

        protected void RedErrPage(bool PageNoSafe)
        {
            if (PageNoSafe == true)
            {
                //HttpContext.Current.Response.Redirect("~/ErrorSqlInjection.aspx");
                HttpContext.Current.Response.Redirect("/ErrorMsg.aspx");
                HttpContext.Current.Response.End();
            }
        }

        protected bool Verify_Value(string strInput)
        {
            bool bResult = false;
            strInput = strInput.Trim();
            string[] arrayStrSQLInjection = {
               "A(WeBiNsPeCt",
               "%27+oNmOuSeOvEr",
                "/'",
                "%u6",
                "%u932",
                "&#39",
                "--",
                "\"",
                "'",
                ";",
                "’",
                "<",
                "&lt;",
                ">",
                "&gt;",
                "javascript",
                "alert",
                "/*",
                "*/",
                "#",
                "&#35",
                "&#38",
                ";--",
                "/*",
                "*/",
                "@@",
                "%3E",
                "%3C",
                "%27",
                "%3B",
                "alter",
                "create ",
                "cursor ",
                "declare ",
                "delete ",
                "drop ",
                "exec ",
                "execute ",
                "fetch",
                "kill ",
                "select ",
                "insert ",
                "having ",
                "sysobjects ",
                "syscolumns ",
                "table ",
                "update ",
                "%uFF07",
                "＇",
                "%26",
                "onmousedown",
                "onmousemove",
                "onmouseover",
                "onmouseout",
                "onmouseup",
                "onclick",
                "onkeydown",
                "onkeypress",
                "onkeyup",
                "onload",
                "onblur",
                "onfocus",
                "onselect",
                "onreset"
            };

            for (int x = 0; x <= arrayStrSQLInjection.Length - 1; x++)
            {
                if (strInput.Contains(arrayStrSQLInjection[x]))
                {
                    bResult = true;
                    break;
                }
            }
            return bResult;
        }
    }
}

