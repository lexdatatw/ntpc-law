using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

public partial class Fclass : System.Web.UI.Page
{
    protected void Page_Load(object sender, EventArgs e)
    {
        #region 當前路徑
        Session["Path"] = string.Format("<a href='{0}'>法規位階</a>", SafeIO.Verify_SQLString(Request.RawUrl));
        #endregion
    }
}