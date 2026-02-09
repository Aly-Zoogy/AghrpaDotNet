using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using DevExpress.XtraReports.Web;
namespace AGHRPA
{
    public partial class KznaKasCpons : System.Web.UI.Page
    {
        aghrpaEntities2 a = new aghrpaEntities2();
        protected void Page_Load(object sender, EventArgs e)
        {
            if (Page.Request.UrlReferrer == null)
            {
                Response.Redirect("index.aspx");
            }
            if (Session["z"] == null)
            {
                Session.Abandon();
                Response.Redirect("index.aspx");
            }
           copon report = new copon();
            report.Parameters["idkzna"].Value = int.Parse(Request.QueryString["kz"].ToString());
            report.Parameters["dathgz"].Value = Request.QueryString["dat"].ToString();
            //Convert.ToInt32(Request.QueryString["parameter1"]);
            ASPxWebDocumentViewer1.OpenReport(new CachedReportSourceWeb(report));
        }

        protected void Button1_Click(object sender, EventArgs e)
        {
            Response.Redirect("~/KznaKas.aspx");
        }
    }
}