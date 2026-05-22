using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

public partial class Fchange : System.Web.UI.Page
{
    //驗證日期參數
    int intY1, intM1, intD1, intY2, intM2, intD2;

    protected void Page_Load(object sender, EventArgs e)
    {
        #region 當前路徑
        Session["Path"] = string.Format("<a href='{0}'>法規異動</a>", SafeIO.Verify_SQLString(Request.RawUrl));
        #endregion

        if (!IsPostBack)
        {
            GetDataList();
        }
    }
    protected void GetDataList()
    {
        DateTime tnow = DateTime.Now;//現在時間 
        int i;
        ArrayList AlYear = new ArrayList();
        AlYear.Add("");
        for (i = tnow.Year - 1911; i >= 1; i--)
            AlYear.Add(i);
        ArrayList AlMonth = new ArrayList();
        AlMonth.Add("");
        for (i = 1; i <= 12; i++)
            AlMonth.Add(i);
        ArrayList AlDay = new ArrayList();
        AlDay.Add("");
        for (i = 1; i <= 31; i++)
            AlDay.Add(i);
        Y1.DataSource = AlYear;
        Y1.DataBind();//綁定年 
        //選擇當前年 
        //Y1.SelectedValue = tnow.Year.ToString();
        Y2.DataSource = AlYear;
        Y2.DataBind();//綁定年 
        //選擇當前年 
        //Y2.SelectedValue = tnow.Year.ToString();
        M1.DataSource = AlMonth;
        M1.DataBind();//綁定月 
        //選擇當前月 
        //M1.SelectedValue = tnow.Month.ToString();
        M2.DataSource = AlMonth;
        M2.DataBind();//綁定月 
        //選擇當前月 
        //M2.SelectedValue = tnow.Month.ToString();
        D1.DataSource = AlDay;
        D1.DataBind();//綁定日 
        //選擇當前日 
        //D1.SelectedValue = tnow.Day.ToString();
        D2.DataSource = AlDay;
        D2.DataBind();//綁定日 
        //選擇當前日 
        //D2.SelectedValue = tnow.Day.ToString();
    }
    protected void btnEXEC_Click(object sender, EventArgs e)
    {
        string resultURL = "/Scripts/flist.aspx";
        if (CA.Checked)
        {
            if (resultURL.IndexOf('?') > -1)
                resultURL += "&CA=" + SafeIO.UrlEncode("A");
            else
                resultURL += "?CA=" + SafeIO.UrlEncode("A");
        }
        if (CB.Checked)
        {
            if (resultURL.IndexOf('?') > -1)
                resultURL += "&CB=" + SafeIO.UrlEncode("B");
            else
                resultURL += "?CB=" + SafeIO.UrlEncode("B");
        }
        if (CC.Checked)
        {
            if (resultURL.IndexOf('?') > -1)
                resultURL += "&CC=" + SafeIO.UrlEncode("C");
            else
                resultURL += "?CC=" + SafeIO.UrlEncode("C");
        }
        if (CD.Checked)
        {
            if (resultURL.IndexOf('?') > -1)
                resultURL += "&CD=" + SafeIO.UrlEncode("D");
            else
                resultURL += "?CD=" + SafeIO.UrlEncode("D");
        }
        string Y = "0000", M = "00", D = "00";
        if (Request.Form[hfldY1.UniqueID] != null)
            if (Request.Form[hfldY1.UniqueID].ToString() != "" && int.TryParse(Request.Form[hfldY1.UniqueID].ToString(), out intY1))
                Y = (intY1 + 1911).ToString();
        if (Request.Form[hfldM1.UniqueID] != null)
            if (Request.Form[hfldM1.UniqueID].ToString() != "" && int.TryParse(Request.Form[hfldM1.UniqueID].ToString(), out intM1))
                M = Request.Form[hfldM1.UniqueID].ToString().PadLeft(2, '0');
        if (Request.Form[hfldD1.UniqueID] != null)
            if (Request.Form[hfldD1.UniqueID].ToString() != "" && int.TryParse(Request.Form[hfldD1.UniqueID].ToString(), out intD1))
                D = Request.Form[hfldD1.UniqueID].ToString().PadLeft(2, '0');
        if (resultURL.IndexOf('?') > -1)
            resultURL += "&sdate=" + SafeIO.UrlEncode(Y + M + D);
        else
            resultURL += "?sdate=" + SafeIO.UrlEncode(Y + M + D);
        Y = "9999";
        M = "12";
        D = "31";
        if (Request.Form[hfldY2.UniqueID] != null)
            if (Request.Form[hfldY2.UniqueID].ToString() != "" && int.TryParse(Request.Form[hfldY2.UniqueID].ToString(), out intY2))
                Y = (intY2 + 1911).ToString();
        if (Request.Form[hfldM2.UniqueID] != null)
            if (Request.Form[hfldM2.UniqueID].ToString() != "" && int.TryParse(Request.Form[hfldM2.UniqueID].ToString(), out intM2))
                M = Request.Form[hfldM2.UniqueID].ToString().PadLeft(2, '0');
        if (Request.Form[hfldD2.UniqueID] != null)
            if (Request.Form[hfldD2.UniqueID].ToString() != "" && int.TryParse(Request.Form[hfldD2.UniqueID].ToString(), out intD2))
                D = Request.Form[hfldD2.UniqueID].ToString().PadLeft(2, '0');
        if (resultURL.IndexOf('?') > -1)
            resultURL += "&edate=" + SafeIO.UrlEncode(Y + M + D);
        else
            resultURL += "?edate=" + SafeIO.UrlEncode(Y + M + D);
        Server.Transfer(SafeIO.IsLocalUrl(resultURL));
    }
}