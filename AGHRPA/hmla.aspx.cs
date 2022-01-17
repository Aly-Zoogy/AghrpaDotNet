using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace AGHRPA 
{
    public partial class hmla : PClass
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            if (Page.Request.UrlReferrer == null)
            {
                Response.Redirect("index.aspx");
            }
            if (Convert.ToString(Session["z"]) != "ghrap")
            {

                Session.Abandon();
                Response.Redirect("morghorap.aspx");
            }
        }

        protected void Button1_Click(object sender, EventArgs e)
        {
            Class1 add = new Class1();
            add.Add_driver_car(TextBox2.Text, TextBox1.Text);
            TextBox2.Text = "";
            TextBox1.Text = "";
            GridView1.DataBind();
        }
       
    }
}