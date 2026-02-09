using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace AGHRPA
{
    public partial class reads : System.Web.UI.Page
    {
        aghrpaEntities2 a = new aghrpaEntities2();
        protected void Page_Load(object sender, EventArgs e)
        {
            TextBox1.Text = DateTime.Now.ToString("dd/MM/yyyy");
            //string id = Session["x"].ToString();

            //DateTime d = DateTime.Now.Date;
            //var c = a.read_data.FirstOrDefault(i=>i.mnfaz_id ==id && i.date==d);

            //if(c!=null)
            //{
            //    TextBox2.Text = c.start;
            //    TextBox3.Text = c.read_end;
            //}
        }

        protected void Button1_Click(object sender, EventArgs e)
        {
            
            string id = Session["x"].ToString();
            DateTime d = DateTime.Now.Date;
            var c = a.read_data.FirstOrDefault(i => i.mnfaz_id == id && i.date ==d&&i.int_id==TextBox4.Text);

            if (c != null)
            {
                if (c.start == "")
                    c.start = TextBox2.Text;
                if (c.read_end == "")
                {
                    c.read_end = TextBox3.Text;
                    Label2.Text = (decimal.Parse(TextBox3.Text) - decimal.Parse(TextBox2.Text)).ToString();
                }
                    a.SaveChanges();
            }
            else
            {
                read_data r = new read_data();
                r.mnfaz_id = id;
                r.int_id = TextBox4.Text;
                r.date = DateTime.Now.Date;
                r.mnfaz_id = Session["x"].ToString();
                r.start = TextBox2.Text;
                r.read_end = TextBox3.Text;
                a.read_data.Add(r);
                a.SaveChanges();
            }
            Label1.Text = "تم الحفظ بنجاح";
        }

        protected void TextBox4_TextChanged(object sender, EventArgs e)
        {
            TextBox1.Text = DateTime.Now.ToString("dd/MM/yyyy");
            string id = Session["x"].ToString();
            Label2.Text = "0";
            DateTime d = DateTime.Now.Date;
            var c = a.read_data.FirstOrDefault(i => i.mnfaz_id == id && i.date == d &&i.int_id==TextBox4.Text);

            if (c != null)
            {
                TextBox2.Text = c.start;
                TextBox3.Text = c.read_end;
                if(TextBox3.Text!="")
                    Label2.Text = (decimal.Parse(TextBox3.Text) - decimal.Parse(TextBox2.Text)).ToString();
            }
            else
            {
                TextBox3.Text = TextBox2.Text  = "";
            }
            Label1.Text = "";
            
        }

        protected void TextBox3_TextChanged(object sender, EventArgs e)
        {
            Label2.Text = (decimal.Parse(TextBox3.Text) - decimal.Parse(TextBox2.Text)).ToString();
        }
    }
}