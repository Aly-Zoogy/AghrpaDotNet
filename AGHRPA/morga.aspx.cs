using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace AGHRPA
{
    public partial class gho2 : System.Web.UI.Page
    {
        int mn;
        string btn;
        protected void Page_Load(object sender, EventArgs e)
        {
            if (Page.Request.UrlReferrer == null)
            {
                Response.Redirect("index.aspx");
            }
            if (Convert.ToString(Session["z"]) != "mor")
            {
                Session.Abandon();
                Response.Redirect("index.aspx");
            }
            if (Convert.ToString(Session["x"]) == "morga" || Convert.ToString(Session["x"]) == "morgaa")
            {
                Panel2.Enabled = true;
                Panel5.Enabled = false;
                Panel4.Enabled = true;
                Panel3.Enabled = true;
            }
            else
            {
                Panel2.Enabled =false;
                Panel5.Enabled =true;
                Panel4.Enabled =false;
                Panel3.Enabled = false;

            
            }
            
        }

        protected void Button2_Click(object sender, EventArgs e)
        {
            string dat,kor ;
            if (TextBox2.Text == "")
            {
                TextBox2.Text = DateTime.Now.ToShortDateString();
            }
            DateTime d = DateTime.Parse(TextBox2.Text);
            string da = d.Date.ToString("dd/MM/yyyy");
            //  Response.Redirect("~/wtrmn.aspx?dat=" + TextBox2.Text + "&kor=" + DropDownList2.Text + "");
            Response.Redirect("~/rep_home_done.aspx?d=" + da+ "&k=" + DropDownList2.Text + "");

        }

        
        

        protected void Button1_Click(object sender, EventArgs e)
        {
            string dat,emp;

            if (TextBox1.Text == "")
            {
                TextBox1.Text = DateTime.Now.ToShortDateString();
            }

            Response.Redirect("~/kazrep2.aspx?dat=" + TextBox1.Text + "&prv=" + DropDownList1.SelectedValue + "");
            

        }

        protected void SqlDataSource1_Selecting(object sender, SqlDataSourceSelectingEventArgs e)
        {

        }

        protected void LinkButton1_Click(object sender, EventArgs e)
        {
            
            Response.Redirect("~/watqnt.aspx?mn=" + DropDownList3.SelectedValue + "&btn=l1");
        }

        protected void LinkButton3_Click(object sender, EventArgs e)
        {
            
            Response.Redirect("~/watqnt.aspx?mn=" + DropDownList6.SelectedValue + "&btn=l3");
        }

        protected void LinkButton2_Click(object sender, EventArgs e)
        {
            
            Response.Redirect("~/watqnt.aspx?mn=" + DropDownList4.SelectedValue + "&btn=l2");
        }

        protected void Button3_Click(object sender, EventArgs e)
        {
            string dat, emp;

            if (TextBox1.Text == "")
            {
                TextBox1.Text = DateTime.Now.ToString("dd/MM/yyyy"); 
            }

            Response.Redirect("~/KznaKasRep.aspx?dat=" + TextBox1.Text + "&emp=" + DropDownList5.SelectedItem.Text + "");
        }

        protected void Button4_Click(object sender, EventArgs e)
        {
            string dat, emp;

            if (TextBox1.Text == "")
            {
                TextBox1.Text = DateTime.Now.ToString("dd/MM/yyyy");
            }

            Response.Redirect("~/KznaKasRepNotN.aspx?dat=" + TextBox1.Text + "&emp=" + DropDownList5.SelectedItem.Text + "");
        }

        protected void LinkButton4_Click(object sender, EventArgs e)
        {
            if (Convert.ToString(Session["x"]) == "morgaa")
            { Response.Redirect("~/deletesal.aspx"); }
            else
            { Response.Write("<script> alert ('غير مسموح لهذا الحساب بإجراء عمليات حذف ')</script>"); }
        }
    }
}