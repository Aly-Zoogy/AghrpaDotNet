using DevExpress.XtraReports.Web;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace AGHRPA
{
    public partial class kazrep2 : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            reports.XtraReport6 rp = new reports.XtraReport6();
            rp.Parameters["parameter1"].Value =Request.QueryString["dat"].ToString();
            string x = Request.QueryString["prv"].ToString();
            rp.Parameters["parameter2"].Value = x;
            //Convert.ToInt32(Request.QueryString["parameter1"]);
            ASPxWebDocumentViewer1.OpenReport(new CachedReportSourceWeb(rp));
            
        }
    }
}