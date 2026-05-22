using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

public partial class Fname : System.Web.UI.Page
{
    protected void Page_Load(object sender, EventArgs e)
    {
        if (Request.HttpMethod == "GET" && Request.QueryString.Count > 0)
        {
            foreach (string key in Request.QueryString.AllKeys)
            {
                if (key != null && (key.Contains("ctl00") || key.Contains("__VIEWSTATE") || key.Contains("btnEXEC")))
                {
                    Server.TransferErrPage("非法請求方式。");
                }
            }
        }
        
        if (Page.IsPostBack && Request.HttpMethod.ToUpper() != "POST")
        {
            Server.TransferErrPage("本操作僅接受 POST 請求，拒絕不合法的存取！");
            return;
        }
        
        if (!Page.IsPostBack)
        {
            txtFN.Text = string.Empty;
        }

        #region 當前路徑
        Session["Path"] = string.Format("<a href='{0}'>法規名稱</a>", SafeIO.Verify_SQLString(Request.RawUrl));
        #endregion
    }
    protected void btnEXEC_Click(object sender, EventArgs e)
    {
        string resultURL = "/Scripts/Query3.aspx";
        if (txtFN.Text.Trim() != "")
        {
            resultURL += string.Format("?keyword={0}", SafeIO.UrlEncode(txtFN.Text.Trim()));
        }
        else
        {
            Server.TransferErrPage("法規名稱關鍵字輸入錯誤!!");
        }
        Server.Transfer(SafeIO.IsLocalUrl(resultURL));
    }
}