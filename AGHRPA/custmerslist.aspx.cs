using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Data.SqlClient;
using System.Data;
using System.Configuration;
using System.Collections;
using CrystalDecisions.Shared;
using CrystalDecisions.CrystalReports.Engine;

namespace AGHRPA
{
    
    public partial class custmerslist :  PClass
    {
        SqlConnection cn = new SqlConnection();
        SqlCommand cmd = new SqlCommand();
        SqlDataReader dread;
        string s;

        void lst1(string sql)
        {
            SqlCommand cmd = new SqlCommand("select num from show_gt where id=1", cl.cn);
            int nm = int.Parse(cmd.ExecuteScalar().ToString());
            cmd.Clone();
            cmd = new SqlCommand(sql, cl.cn);
            cmd.Parameters.AddWithValue("@nm", nm);
            DataTable dt = new DataTable();
            dt.Load(cmd.ExecuteReader());
            int x = dt.Rows.Count;
            if (x > 0)
            {
                ListBox1.DataSource = dt;
                ListBox1.DataTextField = "id";
                ListBox1.DataValueField = "id";

                ListBox1.DataBind();
            }
            ListBox3.DataBind();
 
        }
        void list()
        {
            SqlDataSource3.DataBind();
            SqlDataSource1.DataBind();
            SqlDataSource2.DataBind();
            SqlDataSource5.DataBind();
            ListBox1.DataBind();
            ListBox3.DataBind();
            ListBox2.DataBind();
            if (DropDownList11.SelectedItem.Text == "اختر منطقة")
            {
                ListBox1.Visible = true;
                ListBox2.Visible = false;
            }
            else
            {
                ListBox1.Visible = false;
                ListBox2.Visible = true;
            }
        }
        void clear()
        {
            TextBox5.Text = "";
            TextBox1.Text = "";
            TextBox7.Text = "";
            TextBox2.Text = "";
            TextBox3.Text = "";
            TextBox4.Text = "";
            TextBox6.Text = "";
            DropDownList1.Text = "اختر سائق";

        }
      
        void num()
        {
            if (DropDownList2.Text == "اختر الغراب")
            {
                Label10.Text = "";
                Label26.Text = "";
               
            }
            else
            {
                cmd.CommandText = "SELECT COUNT(id) FROM koraptmp where isnull(DATEDIFF(DAY, dat_hgz, GETDATE()),0)<(select num from show_gt where id=1) AND flg=0 and ghrp='" + DropDownList2.SelectedValue + "' and qunt='" + DropDownList3.SelectedValue + "' AND nots is null ";
               // cmd.Parameters.AddWithValue("@gm10", DropDownList2.Text);
                Label10.Text = cmd.ExecuteScalar().ToString();
                cmd.CommandText = "SELECT COUNT(id) FROM koraptmp where isnull(DATEDIFF(DAY, dat_hgz, GETDATE()),0)<(select num from show_gt where id=1) AND flg=0 and ghrp='" + DropDownList2.SelectedValue + "'and qunt='" + DropDownList3.SelectedValue + "' AND nots!=''";
               // cmd.Parameters.AddWithValue("@gm2", DropDownList2.Text);
                Label26.Text = cmd.ExecuteScalar().ToString();
                cmd.CommandText = "SELECT COUNT(id) FROM koraptmp where isnull(DATEDIFF(DAY, dat_hgz, GETDATE()),0)<(select num from show_gt where id=1) AND flg=2 and ghrp='" + DropDownList2.SelectedValue + "' and qunt='" + DropDownList3.SelectedValue + "'";
              //  cmd.Parameters.AddWithValue("@ghrp1", DropDownList2.Text);
              //  Label14.Text = cmd.ExecuteScalar().ToString();
            }
        }
        protected void Page_Load(object sender, EventArgs e)
        {
            if (Page.Request.UrlReferrer == null)
            {
                Response.Redirect("index.aspx");
            }
            if (Convert.ToString(Session["z"]) == "ghrap")
            {
            }
            else if (Convert.ToString(Session["z"]) == "folow")
            {
                Response.Redirect("morghorap.aspx");
            }
            else
            {
                Session.Abandon();
                Response.Redirect("index.aspx");
            }
            
            if (cn.State == ConnectionState.Closed)
            {
                cn.ConnectionString = ConfigurationManager.ConnectionStrings["aghrpaConnectionString"].ConnectionString;
                cn.Open();

            }
            if (Page.IsPostBack == false)
            {
                DropDownList1.Text = "اختر سائق";
                DropDownList2.Items.Add("اختر الغراب");
                DropDownList2.SelectedValue = "اختر الغراب";
                TextBox8.Text = DateTime.Now.ToString("dd/MM/yyyy");

            }
            cmd.Connection = cn;
            num();
            if (TextBox1.Text != "")
            {
                Button1.Enabled = true;
                
            }
            else
            {
                Button1.Enabled = false;

            }
        }
        void graptmp()
        {
            if (cn.State == ConnectionState.Closed)
            {
                cn.ConnectionString = ConfigurationManager.ConnectionStrings["aghrpaConnectionString"].ConnectionString;
                cn.Open();

            }
            SqlCommand cmd = new SqlCommand("select id,nam,plac,adrs,phon,phon2 from koraptmp where convert(varchar,dat_tw,103)=@dat_tw and drivr=@drivr", cn);
            cmd.Parameters.AddWithValue("@dat_tw", TextBox8.Text);
            cmd.Parameters.AddWithValue("@drivr", DropDownList1.Text);
            DataTable dt = new DataTable();
            dt.Load(cmd.ExecuteReader());
            int x = dt.Rows.Count;
            if (x > 0)
            {
                GridView1.Visible = true;
                GridView1.DataSource = dt;
                GridView1.DataBind();
            }
            else
            {
                GridView1.Visible = false;
            }
            list();
            cl.cn.Close();
        }

        protected void Timer1_Tick(object sender, EventArgs e)
        {
            list();
        }

        protected void ListBox1_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (cn.State == ConnectionState.Closed)
            {
                cn.ConnectionString = ConfigurationManager.ConnectionStrings["aghrpaConnectionString"].ConnectionString;
                cn.Open();

            }
            
            cmd.CommandText = "SELECT id,nam,plac,adrs,phon,phon2,nots,convert(date,dat_hgz,103) dathgz FROM koraptmp where id='" + ListBox1.SelectedValue + "'";
            dread = cmd.ExecuteReader();
            while (dread.Read())
            {
                if (dread.HasRows)
                {
                    TextBox1.Text = dread["id"].ToString();
                    TextBox2.Text = dread["nam"].ToString();
                    TextBox3.Text = dread["plac"].ToString();
                    TextBox4.Text = dread["adrs"].ToString();
                    TextBox5.Text = dread["phon"].ToString();
                    TextBox6.Text = dread["phon2"].ToString();
                    TextBox7.Text = dread["nots"].ToString();
                    TextBox11.Text = dread["dathgz"].ToString();
                    Button1.Enabled = true;


                }
                else
                {
                    Response.Write("<script>alert('سجل غير موجود')</script>");
                }
            }
            list();
            cn.Close();
        }
        protected void ListBox2_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (cn.State == ConnectionState.Closed)
            {
                cn.ConnectionString = ConfigurationManager.ConnectionStrings["aghrpaConnectionString"].ConnectionString;
                cn.Open();

            }

            cmd.CommandText = "SELECT id,nam,plac,adrs,phon,phon2,nots FROM koraptmp where id='" + ListBox2.SelectedValue + "'";
            dread = cmd.ExecuteReader();
            while (dread.Read())
            {
                if (dread.HasRows)
                {
                    TextBox1.Text = dread["id"].ToString();
                    TextBox2.Text = dread["nam"].ToString();
                    TextBox3.Text = dread["plac"].ToString();
                    TextBox4.Text = dread["adrs"].ToString();
                    TextBox5.Text = dread["phon"].ToString();
                    TextBox6.Text = dread["phon2"].ToString();
                    TextBox7.Text = dread["nots"].ToString();
                    Button1.Enabled = true;


                }
                else
                {
                    Response.Write("<script>alert('سجل غير موجود')</script>");
                }
            }
            list();
            cn.Close();
        }

        protected void ListBox3_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (cn.State == ConnectionState.Closed)
            {
                cn.ConnectionString = ConfigurationManager.ConnectionStrings["aghrpaConnectionString"].ConnectionString;
                cn.Open();

            }

            cmd.CommandText = "SELECT id,nam,plac,adrs,phon,phon2,nots FROM koraptmp where id='" + ListBox3.SelectedValue + "'";
            dread = cmd.ExecuteReader();
            while (dread.Read())
            {
                if (dread.HasRows)
                {
                    TextBox1.Text = dread["id"].ToString();
                    TextBox2.Text = dread["nam"].ToString();
                    TextBox3.Text = dread["plac"].ToString();
                    TextBox4.Text = dread["adrs"].ToString();
                    TextBox5.Text = dread["phon"].ToString();
                    TextBox6.Text = dread["phon2"].ToString();
                    TextBox7.Text = dread["nots"].ToString();
                    Button1.Enabled = true;


                }
                else
                {
                    Response.Write("<script>alert('سجل غير موجود')</script>");
                }
            }
            list();
            cn.Close();
        }

        protected void DropDownList2_SelectedIndexChanged(object sender, EventArgs e)
        {
            list();
            num();
        }

        protected void Button1_Click(object sender, EventArgs e)
        {
            
         if (TextBox8.Text == "" || DropDownList1.Text == "اختر سائق" || TextBox5.Text == "")
            {
                Response.Write("<script>alert('حدد اسم السائق و التاريخ والايصال المراد إيضافته')</script>");
            }
            else
         {
                cmd.CommandText = "update koraptmp set phon=@phon,phon2=@phon2,flg=2,drivr=@driver,dat_tw=@dat_tw,tim_tw=@tim_tw,nots=@nots  where id=" + TextBox1.Text + "";
                cmd.Parameters.AddWithValue("@phon", TextBox5.Text);
                cmd.Parameters.AddWithValue("@phon2", TextBox6.Text);
                cmd.Parameters.AddWithValue("@driver", DropDownList1.Text);
                cmd.Parameters.AddWithValue("@dat_tw", DateTime.Now);
                cmd.Parameters.AddWithValue("@tim_tw", DateTime.Now);
                cmd.Parameters.AddWithValue("@nots", TextBox7.Text);
                cmd.ExecuteNonQuery();
                list();
                num();
                Button1.Enabled = false;
                graptmp();
                cn.Close();
            }
        }

        protected void DropDownList1_SelectedIndexChanged(object sender, EventArgs e)
        {
            graptmp();
        }

        protected void Button2_Click(object sender, EventArgs e)
        {
            string dat, drv;

            if (TextBox8.Text == "" || DropDownList1.Text == "اختر سائق")
            {
                Response.Write("<script>alert('حدد اسم السائق و التاريخ')</script>");
            }
            else
            {
                // Response.Redirect("~/drverlist_html.aspx?dat=" + TextBox8.Text + "&drv=" + DropDownList1.SelectedValue + ""); 
                Response.Redirect(
   "drverlist_html.aspx" +
   "?dat=" + TextBox8.Text +
   "&drv=" + DropDownList1.SelectedItem.Text +
   "&gharb=" + DropDownList2.SelectedItem.Text
);

                //   Response.Redirect("drverlist_html.aspx?dat=" + TextBox8.Text + "&drv=" + DropDownList1.SelectedItem.Text);


            }
        }
        aghrpaEntities2 a = new aghrpaEntities2();
        protected void Button3_Click(object sender, EventArgs e)
        {
            try
            {
                string num1, num2, ghrp;
                //cmd.CommandText = "update koraptmp set flg=2,dat_tw=@dat_tw,tim_tw=@tim_tw  where (isnull(DATEDIFF(DAY, dat_hgz, GETDATE()),0)<" +
                //    "(select num from show_gt where id=1)) AND flg =0 AND ghrp = '" + DropDownList2.SelectedValue + "' AND qunt = '"
                //    + DropDownList3.SelectedValue + "' AND nots is null and id>='" + int.Parse(TextBox9.Text) + "' and id<='" + int.Parse(TextBox10.Text) + "'";
                //cmd.Parameters.AddWithValue("@dat_tw", DateTime.Now);
                //cmd.Parameters.AddWithValue("@tim_tw", DateTime.Now);
                //cmd.ExecuteNonQuery();
                
                list();


                num();
                Button1.Enabled = false;
                graptmp();
                cn.Close();

               
                int xx = int.Parse(TextBox10.Text) - 1;

                var x = ListBox1.Items[xx].ToString();
                int y = int.Parse(TextBox9.Text);
                int to = int.Parse(x);
                int q = int.Parse(DropDownList3.SelectedValue);
                var data = a.koraptmps.Where(i => i.id >= y && i.id <= to && i.flg == 0 && i.qunt == q);

                foreach(var item in data)
                {
                    item.flg = 2;
            //        item.dat_tw = DateTime.Now;
            //        item.tim_tw = DateTime.Now;


               
                }
     a.SaveChanges();
                Response.Redirect("~/drvlist2.aspx?num1=" + TextBox9.Text + "&num2=" + x + "&ghrp=" +
                    DropDownList2.SelectedValue + "&qunt=" + DropDownList3.SelectedValue + "");
            }
            catch
            {

            }
        }

        protected void Button4_Click(object sender, EventArgs e)
        {
            if (TextBox5.Text != "")
            {
                cmd.CommandText = "update koraptmp set phon=@phon,phon2=@phon2,nots=@nots  where id=" + TextBox1.Text + "";
                cmd.Parameters.AddWithValue("@phon", TextBox5.Text);
                cmd.Parameters.AddWithValue("@phon2", TextBox6.Text);
                cmd.Parameters.AddWithValue("@nots", TextBox7.Text);
                cmd.ExecuteNonQuery();
                list();
                num();
                Button1.Enabled = false;
                graptmp();
                cn.Close();
            }
        }

        protected void DropDownList11_SelectedIndexChanged(object sender, EventArgs e)
        {
           
           
            
           
            list();
            
        }

        protected void Button5_Click(object sender, EventArgs e)
        {
            cmd.CommandText = "update koraptmp set flg=0 where id='" + int.Parse(TextBox1.Text) + "'";
            
            cmd.ExecuteNonQuery();
            list();
            num();
            // Button1.Enabled = false;
            //  graptmp();
            cn.Close();
        }

        protected void DropDownList3_SelectedIndexChanged(object sender, EventArgs e)
        {
            list();
            num();
        }
    }
}