using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

public partial class Su_search01 : System.Web.UI.Page
{
    //驗證日期參數
    int intY1, intM1, intD1, intY2, intM2, intD2;

    protected void Page_Load(object sender, EventArgs e)
    {
        #region 當前路徑
        Session["Path"] = string.Format("<a href='{0}'>訴願決定書</a>", SafeIO.Verify_SQLString(Request.RawUrl));
        #endregion

        if (!IsPostBack)
        {
            GetDataList();
        }
    }
    protected void GetDataList()
    {
        Y1.Items.Add("");
        Y2.Items.Add("");
        M1.Items.Add("");
        M2.Items.Add("");
        D1.Items.Add("");
        D2.Items.Add("");
        for (int i = DateTime.Now.Year - 1911; i >= 1; i--)
        {
            Y1.Items.Add(new ListItem(i.ToString(), i.ToString()));
            Y2.Items.Add(new ListItem(i.ToString(), i.ToString()));
        }
        for (int i = 1; i <= 12; i++)
        {
            M1.Items.Add(new ListItem(i.ToString(), i.ToString()));
            M2.Items.Add(new ListItem(i.ToString(), i.ToString()));
        }
        for (int i = 1; i <= 31; i++)
        {
            D1.Items.Add(new ListItem(i.ToString(), i.ToString()));
            D2.Items.Add(new ListItem(i.ToString(), i.ToString()));
        }
    }
    protected void btnSEARCH_Click(object sender, EventArgs e)
    {
        string resultURL = "/Scripts/Su_list02.aspx";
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
        if (EANO.Text.Trim() != "")
        {
            if (resultURL.IndexOf('?') > -1)
                resultURL += "&EANO=" + SafeIO.UrlEncode(EANO.Text.Trim());
            else
                resultURL += "?EANO=" + SafeIO.UrlEncode(EANO.Text.Trim());
        }
        string Y = "0000", M = "00", D = "00";
        if (Y1.SelectedValue != "") Y = (Convert.ToInt32(Y1.SelectedValue) + 1911).ToString();
        if (M1.SelectedValue != "") M = M1.SelectedValue.PadLeft(2, '0');
        if (D1.SelectedValue != "") D = D1.SelectedValue.PadLeft(2, '0');
        if (resultURL.IndexOf('?') > -1)
            resultURL += "&sdate=" + SafeIO.UrlEncode(Y + M + D);
        else
            resultURL += "?sdate=" + SafeIO.UrlEncode(Y + M + D);
        Y = "9999";
        M = "12";
        D = "31";
        if (Y2.SelectedValue != "") Y = (Convert.ToInt32(Y2.SelectedValue) + 1911).ToString();
        if (M2.SelectedValue != "") M = M2.SelectedValue.PadLeft(2, '0');
        if (D2.SelectedValue != "") D = D2.SelectedValue.PadLeft(2, '0');
        if (resultURL.IndexOf('?') > -1)
            resultURL += "&edate=" + SafeIO.UrlEncode(Y + M + D);
        else
            resultURL += "?edate=" + SafeIO.UrlEncode(Y + M + D);

        //Server.Transfer(SafeIO.IsLocalUrl(resultURL));
        Response.Redirect(resultURL);
    }
}