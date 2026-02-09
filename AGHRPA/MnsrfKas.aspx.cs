using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace AGHRPA
{
    public partial class MnsrfKas : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            /* if (Page.Request.UrlReferrer == null)
             {
                 Response.Redirect("index.aspx");
             }*/
            if (Convert.ToString(Session["z"]) == "qaas" || Convert.ToString(Session["z"]) == "ghrap")
            {

            }
            else
            {
                Session.Abandon();
                Response.Redirect("index.aspx");
            }
            
            if (Page.IsPostBack == false)
            {
                SqlDataSource3.SelectCommand = "SELECT [IdKzna], [IdOp], [IdCopon], [id], [nam], [CatId], [SecId], [SecName], [prvblnc], [qunt], [crntblnc], format([DateHgz],'dd/MM/yyyy') as DateHgz, [DatSrf], format([DateSrf],'dd/MM/yyyy') as DateSrf, [DatSrf], [Mnfth], [NklKind], [CarNum],right(CONVERT(varchar,tim_srf ,100),7) as tim_srf, [review] FROM [CoponsHistoryView] where id=0 order by [IdCounter],[IdKzna]";
            }
            else
            {
                SqlDataSource3.SelectCommand = "SELECT [IdKzna], [IdOp], [IdCopon], [id], [nam], [CatId], [SecId], [SecName], [prvblnc], [qunt], [crntblnc], format([DateHgz],'dd/MM/yyyy') as DateHgz, [DatSrf], format([DateSrf],'dd/MM/yyyy') as DateSrf, [DatSrf], [Mnfth], [NklKind], [CarNum],right(CONVERT(varchar,tim_srf ,100),7) as tim_srf, [review] FROM [CoponsHistoryView] order by [IdCounter],[IdKzna]";
            }
        }

        protected void LinkButton1_Click(object sender, EventArgs e)
        {
            if (Convert.ToString(Session["z"]) == "qaas" ) 
                Response.Redirect("Kaas.aspx");
            else if(Convert.ToString(Session["z"]) == "ghrap")
                Response.Redirect("MnafthKass.aspx");
        }

        protected void Button1_Click(object sender, EventArgs e)
        {
            ASPxGridViewExporter1.WritePdfToResponse();
        }
    }
}