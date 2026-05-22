using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Optimization;

/// <summary>
/// BundleConfig 的摘要描述
/// </summary>
public class BundleConfig
{
    // 如需「搭配」的詳細資訊，請瀏覽 http://go.microsoft.com/fwlink/?LinkId=301862
    public static void RegisterBundles(BundleCollection bundles)
    {

        bundles.Add(new ScriptBundle("~/bundles/jstop").Include(
                  "~/js/jquery.js"));

        bundles.Add(new ScriptBundle("~/bundles/jsbottom").Include(
                  "~/js/Common.js",
                  "~/js/html5shiv.min.js",
                  "~/js/respond.min.js",
                  "~/js/selectivizr-min.js",
				  "~/js/jquery-3.6.0.slim.js",
                  "~/js/jquery-3.6.0.min.js",
				  "~/js/bootstrap.bundle.min.js"));

        bundles.Add(new ScriptBundle("~/bundles/pager").Include(
                  "~/js/pager.js"));

        bundles.Add(new ScriptBundle("~/bundles/autocomplete").Include(
                  "~/js/jquery-ui.min.js"));

        bundles.Add(new StyleBundle("~/Content/css").Include(
                  "~/css/bootstrap.min.css",
				  "~/css/layout.css",
                  "~/css/style.css",
                  "~/css/mobile.css"));

        bundles.Add(new StyleBundle("~/Content/print").Include(
                  "~/css/reset.css",
                  "~/css/print.css"));

        bundles.Add(new StyleBundle("~/Content/autocomplete").Include(
                  "~/css/jquery-ui.min.css"));

        BundleTable.EnableOptimizations = true;
    }
}