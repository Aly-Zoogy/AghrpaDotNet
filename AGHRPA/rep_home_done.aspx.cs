using DevExpress.XtraReports.Web;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace AGHRPA
{
    public partial class rep_home_done : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {

            AGHRPA.reports.XtraReport4 r = new reports.XtraReport4();
            r.RequestParameters = false;

            //   r.DataSource = x.ToList();
            r.Parameters["parameter1"].Value = Request.QueryString["d"].ToString();
            r.Parameters["parameter2"].Value = Request.QueryString["k"].ToString();
            var cachedReportSource = new CachedReportSourceWeb(r);
            ASPxWebDocumentViewer1.OpenReport(cachedReportSource);
        }
    }
}