using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

public partial class MasterPage : System.Web.UI.MasterPage
{
    protected string GATagID = System.Configuration.ConfigurationManager.AppSettings["GATagID"].ToString();
    protected void Page_Load(object sender, EventArgs e)
    {

        Response.Cache.SetCacheability(HttpCacheability.NoCache);
        Response.Cache.SetNoStore();
        Response.AppendHeader("Pragma", "no-cache");
        Response.Expires = -1;

        if (Session["Path"] == null)
        {
            Session["Path"] = "";
        }
        if (litPath.Text == "") litPath.Text = Session["Path"].ToString();
        litPeople.Text = Application["TPCCNT"].ToString();

        string OffLineS = System.Configuration.ConfigurationManager.AppSettings["OffLineS"].ToString();
        string OffLineE = System.Configuration.ConfigurationManager.AppSettings["OffLineE"].ToString();

        try
        {
            DateTime SDate = Convert.ToDateTime(OffLineS);
            DateTime EDate = Convert.ToDateTime(OffLineE);

            if(EDate.Hour == 0 && EDate.Minute == 0 && EDate.Second == 0)
            {
                EDate = new DateTime(
                    EDate.Year,
                    EDate.Month,
                    EDate.Day,
                    23,
                    59,
                    59
                    );
            }

            if(DateTime.Now >= SDate && DateTime.Now <= EDate)
            {
                Response.Redirect("off_系統維護中.htm");
            }
        }
        catch (Exception ex) { }
    }
}
