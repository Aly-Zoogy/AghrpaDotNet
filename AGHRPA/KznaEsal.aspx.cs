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
            if (!IsPostBack)
            if (Page.Request.UrlReferrer == null)
            {
                Response.Redirect("index.aspx");
            }
            if (Session["z"] == null)
            {
                Session.Abandon();
                Response.Redirect("index.aspx");
            }
            esalahaly3 rp = new esalahaly3();
            long x = Convert.ToInt64(Request.QueryString["kz"].ToString());
            rp.Parameters["id"].Value = Convert.ToInt64(Request.QueryString["kz"].ToString());
            rp.Parameters["dat"].Value = Request.QueryString["dat"].ToString();
            //Convert.ToInt32(Request.QueryString["parameter1"]);
            ASPxWebDocumentViewer1.OpenReport(new CachedReportSourceWeb(rp));
            
            
        }

        protected void LinkButton1_Click(object sender, EventArgs e)
        {
            Response.Redirect("kzyna.aspx");
        }

        protected void ASPxWebDocumentViewer1_Unload(object sender, EventArgs e)
        {

        }
        protected void ASPxWebDocumentViewer1_EndCallback(object sender, EventArgs e)
        {
          /*  ASPxWebDocumentViewer viewer = sender as ASPxWebDocumentViewer;

            // كتابة سكريبت JavaScript لتحويل الصفحة
            string script = @"<script>
                        function redirectToKzyna() {
                            window.location.href = 'kzyna.aspx';
                        }
                        redirectToKzyna();
                    </script>";

            // تسجيل السكريبت في WebDocumentViewer
            
            viewer.RegisterClientScripts();*/
        }
    }
}