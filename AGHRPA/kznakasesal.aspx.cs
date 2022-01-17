using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using DevExpress.XtraReports.Web;
namespace AGHRPA
{
    public partial class kznakasesal : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {

            //   kznakasrepp1 rp = new kznakasrepp1();
            esal2 rp = new esal2();
            rp.Parameters["idkzna"].Value = int.Parse(Request.QueryString["kz"].ToString());
            rp.Parameters["pdat"].Value = Request.QueryString["dat"].ToString();
            //Convert.ToInt32(Request.QueryString["parameter1"]);
            ASPxWebDocumentViewer1.OpenReport(new CachedReportSourceWeb(rp));
        }

        protected void Button1_Click(object sender, EventArgs e)
        {
            Response.Redirect("~/KznaKasCpons.aspx?kz=" + int.Parse(Request.QueryString["kz"].ToString()) + "&dat=" + Request.QueryString["dat"].ToString() + "");
        }
    }
}