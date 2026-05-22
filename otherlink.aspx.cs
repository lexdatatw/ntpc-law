using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

public partial class otherlink : System.Web.UI.Page
{
    protected void Page_Load(object sender, EventArgs e)
    {
        #region 當前路徑
        //Session["Path"] = "相關網站";
        Session["Path"] = string.Format("<a href='{0}'>相關網站</a>", SafeIO.Verify_SQLString(Request.RawUrl));
        #endregion
    }
}