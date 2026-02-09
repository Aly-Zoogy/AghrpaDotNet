using DevExpress.XtraReports.Web;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace AGHRPA
{
    public partial class drivrep : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            driverrep rp = new driverrep();
          //  int x = int.Parse(Request.QueryString["kz"].ToString());
            rp.Parameters["n"].Value = Request.QueryString["n"].ToString();
            rp.Parameters["go"].Value = Request.QueryString["gh"].ToString();

            //Convert.ToInt32(Request.QueryString["parameter1"]);

        
            ASPxWebDocumentViewer1.OpenReport(new CachedReportSourceWeb(rp));

        }

        protected void LinkButton1_Click(object sender, EventArgs e)
        {
            Response.Redirect("morghorap.aspx");
        }
    }
}