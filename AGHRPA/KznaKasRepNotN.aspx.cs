using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace AGHRPA
{
    public partial class KznaKasRepNotN : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            TextBox2.Text = Request.QueryString["emp"].ToString();
            TextBox1.Text = Request.QueryString["dat"].ToString();
        }

      
        protected void LinkButton1_Click(object sender, EventArgs e)
        {
            if (Convert.ToString(Session["z"]) == "kzna")
            {
                Response.Redirect("KznaKas.aspx");
            }
            else if (Convert.ToString(Session["z"]) == "mor")
            {
                Response.Redirect("morga.aspx");
            }

        }

        protected void Button2_Click(object sender, EventArgs e)
        {
            ASPxGridViewExporter1.WritePdfToResponse();
        }

        protected void Button1_Click(object sender, EventArgs e)
        {
            ASPxGridView1.DataBind();
        }
    }
}