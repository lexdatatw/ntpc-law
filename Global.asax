<%@ Application Language="C#" %>
<%@ Import Namespace="System.Web.Configuration" %>
<%@ Import Namespace="System.Data" %>
<%@ Import Namespace="System.Data.SqlClient" %>

<%@ Import Namespace="System.Net" %>
<%@ Import Namespace="System.Collections.Specialized" %>

<script RunAt="server">

    protected void Application_PreSendRequestHeaders(object sender, EventArgs e)
    {
        //Response Headers的Server屬性僅能在Global.asax刪除與設定，
        //Web.config並不能對其進行修改
        HttpResponse response = HttpContext.Current.Response;
        //移除 Response Header 裡的 Server 資訊也是相當重要的，
        //因為沒有必要大剌剌的就讓所有人知道你的網站是用那一個版本的 IIS，
        //而移除的方式就是在 Application_PreSendRequestHeaders() 事件裡去增加移除 Server 資訊的處理，
        //response.Headers.Remove("Server");
    }

    void Application_Start(object sender, EventArgs e)
    {
        // 在應用程式啟動時執行的程式碼
        //大幅降低Request的載入JS/CSS時間
        BundleConfig.RegisterBundles(BundleTable.Bundles);
    }

    void Application_End(object sender, EventArgs e)
    {
        //  在應用程式關閉時執行的程式碼

    }

    void Application_Error(object sender, EventArgs e)
    {
        // 在發生未處理的錯誤時執行的程式碼
        //防止發生疑似XSS(Cross Site Script)攻擊時，所產生的錯誤訊息
        if (Server.GetLastError().GetType().ToString().Trim() == "System.Web.HttpRequestValidationException")
        {
            Server.ClearError();
            Server.TransferErrPage("您的要求可能具有潛在攻擊性質，若操作非屬攻擊性質，請稍後再試或洽系統管理員。");
        }
    }

    void Session_Start(object sender, EventArgs e)
    {
        // 在新的工作階段啟動時執行的程式碼
        SqlConnection cn = new SqlConnection(WebConfigurationManager.ConnectionStrings["TPCNEWSvSQL"].ConnectionString);
        SqlCommand cmd = new SqlCommand("UPDATE COUNTER SET CNT = CNT + 1", cn);
        cn.Open();
        cmd.ExecuteNonQuery();
        cmd.CommandText = "SELECT CNT FROM COUNTER";
        SqlDataReader dr = cmd.ExecuteReader();
        if (dr.HasRows)
        {
            while (dr.Read())
            {
                Application.Lock();
                Application["TPCCNT"] = Convert.ToInt64(dr["CNT"].ToString());
                Application.UnLock();
            }
        }
        dr.Close();
        cn.Close();
        cn.Dispose();
    }

    void Session_End(object sender, EventArgs e)
    {
        // 在工作階段結束時執行的程式碼
        // 注意: 只有在  Web.config 檔案中將 sessionstate 模式設定為 InProc 時，
        // 才會引起 Session_End 事件。如果將 session 模式設定為 StateServer 
        // 或 SQLServer，則不會引起該事件。

    }

</script>
