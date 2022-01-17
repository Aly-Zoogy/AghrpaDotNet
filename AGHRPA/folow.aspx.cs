using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Data;
using System.Data.SqlClient;
using System.Configuration;
using CrystalDecisions.Shared;
using CrystalDecisions.CrystalReports.Engine;
namespace AGHRPA
{
    public partial class folow : PClass
    {
     SqlConnection cn = new SqlConnection();
        SqlCommand cmd = new SqlCommand();
        SqlDataReader dread;
        string s;
        
        void lst1(string sql)
        {
           // cl.cn.Open();
           SqlCommand cmd = new SqlCommand("select num from show_gt where id=1",cl.cn);
            int nm = int.Parse(cmd.ExecuteScalar().ToString());
            cmd.Clone();
           // cmd.Connection = cn;
            cmd = new SqlCommand(sql, cl.cn);
           // cmd.Parameters.AddWithValue("@ghrpt", Session["x"].ToString());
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
            ListBox2.DataBind();
         //   cl.cn.Close();

        }
        void list()
        {
            ListBox1.DataBind();
            ListBox2.DataBind();
            //    DropDownList1.DataBind();
            //  DropDownList3.DataBind();
        }
        void clear()
        {
            TextBox5.Text = "";
            TextBox1.Text = "";
            TextBox7.Text = "";
            TextBox2.Text = "";
            TextBox3.Text = "";
            TextBox11.Text = "";
            TextBox8.Text = "";
            TextBox9.Text = "";
            TextBox4.Text = "";
            TextBox10.Text = "";
            TextBox6.Text = "";
            DropDownList1.Text = "اختر سائق";

        }
        void num()
        {
            if (DropDownList2.Text == "اختر الغراب")
            {
                Label10.Text = "";
                Label14.Text = "";
            }
            else
            {
                cmd.CommandText = "SELECT COUNT(*) FROM koraptmp where isnull(DATEDIFF(DAY, dat_hgz, GETDATE()),0)<(select num from show_gt where id=1) AND flg=0 and ghrp=@gm ";
                cmd.Parameters.AddWithValue("@gm", DropDownList2.Text);
                Label10.Text = cmd.ExecuteScalar().ToString();
                cmd.CommandText = "SELECT COUNT(*) FROM koraptmp where isnull(DATEDIFF(DAY, dat_hgz, GETDATE()),0)<(select num from show_gt where id=1) AND flg=1 and ghrp=@ghrp1";
                cmd.Parameters.AddWithValue("@ghrp1", DropDownList2.Text);
                Label14.Text = cmd.ExecuteScalar().ToString();
            }
        }

        protected void Page_Load(object sender, EventArgs e)
        {


            if (Page.Request.UrlReferrer == null)
            {
                Response.Redirect("index.aspx");
            }
            if (Convert.ToString(Session["z"]) != "folow")
            {
                Session.Abandon();
                Response.Redirect("index.aspx");
            }
           // string sql;
            lblprnt.Text = "";
            if (cn.State == ConnectionState.Closed)
            {
                cn.ConnectionString = ConfigurationManager.ConnectionStrings["aghrpaConnectionString"].ConnectionString;
                cn.Open();

            }
            if (Page.IsPostBack == false)
            {
                Session["update"] = Server.UrlEncode(System.DateTime.Now.ToString());
                DropDownList1.Text = "اختر سائق";
                DropDownList3.Text = "اختر سائق";
                DropDownList2.Items.Add("اختر الغراب");
                DropDownList2.SelectedValue = "اختر الغراب";

             /*   cmd.Connection = cn;
                sql ="select id from koraptmp where ghrpt = '" + Session["x"].ToString() + "' AND flg = 0 and DATEDIFF(day,dat_hgz,GETDATE())<@nm";
                lst1(sql);
                num();*/
            }
           // else
          //  {
                cmd.Connection = cn;
             //   s = "select id from koraptmp where ghrp = '" + DropDownList2.SelectedValue + "' AND flg = 0 and DATEDIFF(day,dat_hgz,GETDATE())<@nm";
              //  lst1(s);
                num();
          //  }
         


            
            
            // list();

              /*  if (TextBox1.Text != "")
                {
                    Button1.Enabled = true;
                    Button2.Enabled = true;
                }
                else
                {*/
                    Button1.Enabled = false;
                    Button2.Enabled = false;

             //   }
          
        }
        protected void page_PreRender(object sender, EventArgs e)
        {
            ViewState["update"] = Session["update"];
        }
        protected void Button1_Click(object sender, EventArgs e)
        {
            if (Session["update"].ToString() == ViewState["update"].ToString())
            {
                if (TextBox5.Text != "")
                {
                    cmd.CommandText = "update koraptmp set flg=1,drivr=@driver,dat_tw=@dat_tw,tim_tw=@tim_tw,nots=@nots  where id=" + TextBox5.Text + "";
                    cmd.Parameters.AddWithValue("@driver", DropDownList1.Text);
                    cmd.Parameters.AddWithValue("@dat_tw", DateTime.Now);
                    cmd.Parameters.AddWithValue("@tim_tw", DateTime.Now);
                    cmd.Parameters.AddWithValue("@nots", TextBox13.Text);
                    cmd.ExecuteNonQuery();
                  //  s = "select id from koraptmp where ghrp = '" + DropDownList2.SelectedValue + "' AND flg = 0 and DATEDIFF(day,dat_hgz,GETDATE())<@nm";
                   // lst1(s);
                    list();
                     //   num();
                    Button1.Enabled = false;
                    Button2.Enabled = false;

                    // ReportDocument rd = new ReportDocument();
                    // rd.Load(Server.MapPath("img.rpt"));
                    // string sq;
                    //  sq = "SELECT id,nam,plac,adrs,phon,phon2,qunt,ghrp,dat_hgz,tim_hgz from koraptmp where id='" + TextBox5.Text + "'";
                    // cmd.CommandText = sq;
                    //    SqlDataReader dd = cmd.ExecuteReader();
                    //   while (dd.Read())
                    //    {
                    //     if (dd.HasRows)
                    //    {
                    lbldrv.Text = DropDownList1.Text;
                    lblnum.Text = TextBox5.Text;
                    lblname.Text = TextBox1.Text;
                    lblplac.Text = TextBox7.Text;
                    lbladrs.Text = TextBox2.Text;
                    lblphon1.Text = TextBox3.Text;
                    lblphon2.Text = TextBox11.Text;
                    lbldate.Text = DateTime.Now.ToShortDateString();
                    lbltime.Text = DateTime.Now.ToShortTimeString();

                    //        }
                    //    }
                    lblprnt.Text = " <script type='text/javascript'>CallPrint('dv3');</script>";
                    DropDownList1.Text = "اختر سائق";
                    clear();
                    /* SqlDataAdapter ad = new SqlDataAdapter(sq, cn);
                    DataSet ds = new DataSet();
                    ad.Fill(ds, "koraptmp");
                    rd.SetDataSource(ds);
                    //    rd.PrintOptions.PaperOrientation = CrystalDecisions.Shared.PaperOrientation.DefaultPaperOrientation;
                    rd.PrintToPrinter(1, true, 0, 0);*/
                    //   rd.PrintToPrinter(1, true, 0, 0);
                    //   CrystalReportViewer1.ReportSource = rd;
                    cn.Close();
                    // ad.Dispose();
                    // ds.Dispose();
                    Session["update"] = Server.UrlEncode(System.DateTime.Now.ToString());
                }
            }
        }

        

        protected void ListBox2_SelectedIndexChanged(object sender, EventArgs e)
        {
            try
            {
                cmd.CommandText = "select * from koraptmp where id='" + ListBox2.SelectedValue + "'";
                dread = cmd.ExecuteReader();
                while (dread.Read())
                {
                    if (dread.HasRows)
                    {
                        TextBox5.Text = dread["id"].ToString();
                        TextBox1.Text = dread["nam"].ToString();
                        TextBox7.Text = dread["plac"].ToString();
                        TextBox2.Text = dread["adrs"].ToString();
                        TextBox3.Text = dread["phon"].ToString();
                        TextBox11.Text = dread["phon2"].ToString();
                        TextBox8.Text = dread["qunt"].ToString();
                        TextBox9.Text = DateTime.Parse(dread["dat_hgz"].ToString()).ToShortDateString();
                        TextBox6.Text = DateTime.Parse(dread["tim_hgz"].ToString()).ToShortTimeString();
                        TextBox4.Text = DateTime.Parse(dread["dat_tw"].ToString()).ToShortDateString();
                        TextBox10.Text = DateTime.Parse(dread["tim_tw"].ToString()).ToShortTimeString();
                        DropDownList1.Text = dread["drivr"].ToString();
                        TextBox13.Text = "";

                    }
                    else
                    {
                        Response.Write("<script>alert('سجل غير موجود')</script>");
                    }
                }
                list();
                Button2.Enabled = false;
                Button1.Enabled = false;
            }
            catch
            {
                Response.Write("<script>alert('تعذر الحفظ لحذف السائق من الحملة')</script>");
            }
        }

        protected void Button2_Click(object sender, EventArgs e)
        {
            //  try
            //      {
            if (Session["update"].ToString() == ViewState["update"].ToString())
            {
                cmd.CommandText = "update koraptmp set dat_endtw=@dat_endtw,tim_entw=@tim_entw  where id=" + TextBox5.Text + " insert into korap select * from koraptmp where id=" + TextBox5.Text + " delete from koraptmp where id=" + TextBox5.Text + " ";
                cmd.Parameters.AddWithValue("@dat_endtw", DateTime.Now);
                cmd.Parameters.AddWithValue("@tim_entw", DateTime.Now);
                cmd.ExecuteNonQuery();
                clear();
                list();
                // num();
                Button1.Enabled = false;
                Button2.Enabled = false;

                Response.Write("<script>alert('تم الحفظ')</script>");
                Session["update"] = Server.UrlEncode(System.DateTime.Now.ToString());
            }
            /*   }
               catch
               {
                   Response.Write("<script>alert(' تعذر الحفظ يرجي الاتصال بالمختص')</script>");
               }
               list();*/
        }

        protected void Timer1_Tick(object sender, EventArgs e)
        {
            //cmd.CommandText = "SELECT COUNT(*) FROM koraptmp where flg=0";
            //Label10.Text = cmd.ExecuteScalar().ToString();
         //   s = "select id from koraptmp where ghrp = '" + DropDownList2.SelectedValue + "' AND flg = 0 and DATEDIFF(day,dat_hgz,GETDATE())<@nm";
           // lst1(s);
            list();
            // num();
        }

        protected void DropDownList2_SelectedIndexChanged(object sender, EventArgs e)
        {
            list();
            // num();
        }

        protected void LinkButton1_Click(object sender, EventArgs e)
        {
            if (Panel4.Visible == true)
            { Panel4.Visible = false; }
            else
            {
                Panel4.Visible = true;
                DropDownList3.Text = "اختر سائق";
            }
        }

        protected void btndriv_Click(object sender, EventArgs e)
        {
            string dat, drv;

            if (TextBox12.Text == "")
            {
                TextBox12.Text = DateTime.Now.ToShortDateString();
            }

            Response.Redirect("~/drvrep2.aspx?dat=" + TextBox12.Text + "&drv=" + DropDownList3.SelectedValue + "");
        }

        protected void ListBox1_SelectedIndexChanged(object sender, EventArgs e)
        {
       
            // cmd.CommandText = "select * from koraptmp where id='" + ListBox1.SelectedValue + "'";
            cmd.CommandText = "SELECT id,nam,plac,adrs,phon,phon2,qunt,ghrp,ghrpt,convert(date,dat_hgz,103) dathgz,right(convert(varchar,tim_hgz,100),8) timhgz,drivr,dat_tw,tim_tw,dat_endtw,tim_entw,flg,kind,num,nots FROM koraptmp where id='" + ListBox1.SelectedValue + "'";
            dread = cmd.ExecuteReader();
            while (dread.Read())
            {
                if (dread.HasRows)
                {
                    TextBox5.Text = dread["id"].ToString();
                    TextBox1.Text = dread["nam"].ToString();
                    TextBox7.Text = dread["plac"].ToString();
                    TextBox2.Text = dread["adrs"].ToString();
                    TextBox3.Text = dread["phon"].ToString();
                    TextBox11.Text = dread["phon2"].ToString();
                    TextBox8.Text = dread["qunt"].ToString();
                    TextBox9.Text = DateTime.Parse(dread["dathgz"].ToString()).ToShortDateString();
                    TextBox6.Text = dread["timhgz"].ToString();
                    //(cmd.ExecuteScalar()==null)?30:int.Parse(cmd.ExecuteScalar().ToString());
                    //string nots = dread["nots"].ToString();
                    TextBox13.Text = dread["nots"].ToString();
                    TextBox4.Text = "";
                    TextBox10.Text = "";
                    DropDownList1.Text = "اختر سائق";
                }
                else
                {
                    Response.Write("<script>alert('سجل غير موجود')</script>");
                }
            }
            list();
            Button1.Enabled = false;
            Button2.Enabled = false;
            Button3.Enabled = true;
       
        }

        protected void Button3_Click(object sender, EventArgs e)
        {
            if (TextBox5.Text != "")
            {
                cmd.CommandText = "update koraptmp set nots=@nots  where id=" + TextBox5.Text + "";
                cmd.Parameters.AddWithValue("@nots", TextBox13.Text);
                cmd.ExecuteNonQuery();
                TextBox13.Text = "";
                list();
                Button3.Enabled = false;
                cn.Close();
            }
        }
        protected void Page_UnLoad(object sender, EventArgs e)
        {
            if (cl.cn.State == ConnectionState.Open)
            {
                cl.cn.Close();
            }
        }
    }
}