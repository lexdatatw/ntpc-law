using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

public partial class ncom : System.Web.UI.Page
{
    //驗證日期參數
    int intY1, intM1, intD1, intY2, intM2, intD2;

    protected void Page_Load(object sender, EventArgs e)
    {
        #region 當前路徑
        Session["Path"] = string.Format("<a href='{0}'>綜合查詢</a>", SafeIO.Verify_SQLString(Request.RawUrl));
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
        string resultURL = "/Scripts/SimpleQ2.aspx";
        if (C1.Checked)
        {
            if (resultURL.IndexOf('?') > -1)
                resultURL += "&C1=" + SafeIO.UrlEncode("L");
            else
                resultURL += "?C1=" + SafeIO.UrlEncode("L");
        }
        if (C2.Checked)
        {
            if (resultURL.IndexOf('?') > -1)
                resultURL += "&C2=" + SafeIO.UrlEncode("J");
            else
                resultURL += "?C2=" + SafeIO.UrlEncode("J");
        }
        if (C3.Checked)
        {
            if (resultURL.IndexOf('?') > -1)
                resultURL += "&C3=" + SafeIO.UrlEncode("E");
            else
                resultURL += "?C3=" + SafeIO.UrlEncode("E");
        }
        if (K1.Text.Trim() != "")
        {
            if (resultURL.IndexOf('?') > -1)
                resultURL += "&K1=" + SafeIO.UrlEncode(K1.Text.Trim());
            else
                resultURL += "?K1=" + SafeIO.UrlEncode(K1.Text.Trim());
        }
        if (K2.Text.Trim() != "")
        {
            if (resultURL.IndexOf('?') > -1)
                resultURL += "&K2=" + SafeIO.UrlEncode(K2.Text.Trim());
            else
                resultURL += "?K2=" + SafeIO.UrlEncode(K2.Text.Trim());
        }
        if (K3.Text.Trim() != "")
        {
            if (resultURL.IndexOf('?') > -1)
                resultURL += "&K3=" + SafeIO.UrlEncode(K3.Text.Trim());
            else
                resultURL += "?K3=" + SafeIO.UrlEncode(K3.Text.Trim());
        }
        if (K4.Text.Trim() != "")
        {
            if (resultURL.IndexOf('?') > -1)
                resultURL += "&K4=" + SafeIO.UrlEncode(K4.Text.Trim());
            else
                resultURL += "?K4=" + SafeIO.UrlEncode(K4.Text.Trim());
        }
        if (N1.Text.Trim() != "")
        {
            if (resultURL.IndexOf('?') > -1)
                resultURL += "&N1=" + SafeIO.UrlEncode(N1.Text.Trim());
            else
                resultURL += "?N1=" + SafeIO.UrlEncode(N1.Text.Trim());
        }
        if (N2.Text.Trim() != "")
        {
            if (resultURL.IndexOf('?') > -1)
                resultURL += "&N2=" + SafeIO.UrlEncode(N2.Text.Trim());
            else
                resultURL += "?N2=" + SafeIO.UrlEncode(N2.Text.Trim());
        }
        string Y = "0000", M = "00", D = "00";
        if (Request.Form[hfldY1.UniqueID] != null)
            if (Request.Form[hfldY1.UniqueID].ToString() != "" && int.TryParse(Request.Form[hfldY1.UniqueID].ToString(), out intY1))
                Y = (intY1 + 1911).ToString();
            else if (Y1.Text != "" && int.TryParse(Y1.Text, out intY1))
                Y = (intY1 + 1911).ToString();
        if (Request.Form[hfldM1.UniqueID] != null)
            if (Request.Form[hfldM1.UniqueID].ToString() != "" && int.TryParse(Request.Form[hfldM1.UniqueID].ToString(), out intM1))
                M = Request.Form[hfldM1.UniqueID].ToString().PadLeft(2, '0');
            else if (M1.Text != "" && int.TryParse(M1.Text, out intM1))
                M = intM1.ToString().PadLeft(2, '0');
        if (Request.Form[hfldD1.UniqueID] != null)
            if (Request.Form[hfldD1.UniqueID].ToString() != "" && int.TryParse(Request.Form[hfldD1.UniqueID].ToString(), out intD1))
                D = Request.Form[hfldD1.UniqueID].ToString().PadLeft(2, '0');
            else if (D1.Text != "" && int.TryParse(D1.Text, out intD1))
                D = intD1.ToString().PadLeft(2, '0');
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
            else if (Y2.Text != "" && int.TryParse(Y2.Text, out intY2))
                Y = (intY2 + 1911).ToString();
        if (Request.Form[hfldM2.UniqueID] != null)
            if (Request.Form[hfldM2.UniqueID].ToString() != "" && int.TryParse(Request.Form[hfldM2.UniqueID].ToString(), out intM2))
                M = Request.Form[hfldM2.UniqueID].ToString().PadLeft(2, '0');
            else if (M2.Text != "" && int.TryParse(M2.Text, out intM2))
                M = intM2.ToString().PadLeft(2, '0');
        if (Request.Form[hfldD2.UniqueID] != null)
            if (Request.Form[hfldD2.UniqueID].ToString() != "" && int.TryParse(Request.Form[hfldD2.UniqueID].ToString(), out intD2))
                D = Request.Form[hfldD2.UniqueID].ToString().PadLeft(2, '0');
            else if (D2.Text != "" && int.TryParse(D2.Text, out intD2))
                D = intD2.ToString().PadLeft(2, '0');
        if (resultURL.IndexOf('?') > -1)
            resultURL += "&edate=" + SafeIO.UrlEncode(Y + M + D);
        else
            resultURL += "?edate=" + SafeIO.UrlEncode(Y + M + D);
        Response.Redirect(SafeIO.IsLocalUrl(resultURL));
    }
}