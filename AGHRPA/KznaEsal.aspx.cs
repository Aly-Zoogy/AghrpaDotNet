using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using DevExpress.XtraReports.Web;
namespace AGHRPA
{
    public partial class KznaEsal : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            esalahaly2 rp = new esalahaly2();
            rp.Parameters["id"].Value = int.Parse(Request.QueryString["kz"].ToString());
            rp.Parameters["dat"].Value = Request.QueryString["dat"].ToString();
            //Convert.ToInt32(Request.QueryString["parameter1"]);
            ASPxWebDocumentViewer1.OpenReport(new CachedReportSourceWeb(rp));
            
        }

        protected void LinkButton1_Click(object sender, EventArgs e)
        {
            Response.Redirect("kzyna.aspx");
        }
    }
}