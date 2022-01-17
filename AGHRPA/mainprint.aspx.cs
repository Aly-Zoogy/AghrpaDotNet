using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using NumberToText;

namespace safe
{
    public partial class mainprint : System.Web.UI.Page
    {
        void sess()
        {
            Label7.Text = Session["pay1"].ToString();
            Label8.Text = Session["pay2"].ToString();
            Label1.Text = Session["far3"].ToString();
            Label2.Text = Session["id"].ToString();
            Label3.Text = Session["name"].ToString();
            Label5.Text = Session["of"].ToString();
            Label6.Text = Session["date"].ToString();
           // Label4.Text=(NumberToText.NumberToText.ConvertToArabic(ulong.Parse(Session["pay1"].ToString()))).ToString()+" جنية " +" و "+ (NumberToText.ConvertToArabic(ulong.Parse(Session["pay2"].ToString()))).ToString()+"  قرِش ";


            Label9.Text = Session["pay1"].ToString();
            Label10.Text = Session["pay2"].ToString();
            Label11.Text = Session["far3"].ToString();
            Label12.Text = Session["id"].ToString();
            Label13.Text = Session["name"].ToString();
            Label15.Text = Session["of"].ToString();
            Label16.Text = Session["date"].ToString();
       //     Label14.Text = (NumberToText.NumberToText.ConvertToArabic(ulong.Parse(Session["pay1"].ToString()))).ToString() + " جنية " + " و " + (NumberToText.ConvertToArabic(ulong.Parse(Session["pay2"].ToString()))).ToString() + "  قرِش ";


            Label17.Text = Session["pay1"].ToString();
            Label18.Text = Session["pay2"].ToString();
            Label19.Text = Session["far3"].ToString();
            Label20.Text = Session["id"].ToString();
            Label21.Text = Session["name"].ToString();
            Label23.Text = Session["of"].ToString();
            Label24.Text = Session["date"].ToString();
         //   Label22.Text = (NumberToText.NumberToText.ConvertToArabic(ulong.Parse(Session["pay1"].ToString()))).ToString() + " جنية " + " و " + (NumberToText.ConvertToArabic(ulong.Parse(Session["pay2"].ToString()))).ToString() + "  قرِش ";


            Label25.Text = Session["pay1"].ToString();
            Label26.Text = Session["pay2"].ToString();
            Label27.Text = Session["far3"].ToString();
            Label28.Text = Session["id"].ToString();
            Label29.Text = Session["name"].ToString();
            Label31.Text = Session["of"].ToString();
            Label32.Text = Session["date"].ToString();
            Label30.Text = (NumberToText.NumberToText.ConvertToArabic(ulong.Parse(Session["pay1"].ToString()))).ToString() + " جنية " + " و " + (NumberToText.NumberToText.ConvertToArabic(ulong.Parse(Session["pay2"].ToString()))).ToString() + "  قرِش ";
           // Label10.Text=NumberToText.NumberToText.NumberToText(ulong.Parse(Session["pay1"].ToString()))).ToString() + " جنية ";
            Response.Write("<script> window.print();</script>");
        }
        protected void Page_Load(object sender, EventArgs e)
        {
            sess();
        }

        protected void Button1_Click(object sender, EventArgs e)
        {
            Button1.Visible = false;

            Response.Write("<script> window.print();</script>");
        }
    }
}