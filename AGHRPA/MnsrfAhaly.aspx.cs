using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace AGHRPA
{
    public partial class MnsrfAhaly : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            if (Page.Request.UrlReferrer == null)
            {
                Response.Redirect("index.aspx");
            }
            if (Page.IsPostBack == false)
            {
                SqlDataSource1.SelectCommand = "SELECT [id], [nam], [plac], [adrs],car_no, [phon], [phon2], [qunt], [ghrpt], [dat_hgz], [drivr],car_no, [dat_tw], [dat_endtw],[tim_entw], [kind], [num], [ghrpmnsrf], [port], [review] FROM [korap] where id=0 ORDER BY [id], [dat_hgz]";
        }
            else
            {
                SqlDataSource1.SelectCommand = "SELECT [id], [nam], [plac], [adrs],car_no, [phon], [phon2], [qunt], [ghrpt], [dat_hgz], [drivr],car_no, [dat_tw], [dat_endtw],[tim_entw], [kind], [num], [ghrpmnsrf], [port], [review] FROM [korap]  ORDER BY [id], [dat_hgz]";
            }
        }

        protected void LinkButton1_Click(object sender, EventArgs e)
        {
            if (Convert.ToString(Session["z"]) == "qaas")
            {
                
                Response.Redirect("kaas.aspx");
                return;
            }
            
            Response.Redirect("morghorap.aspx");
        }
    }
}