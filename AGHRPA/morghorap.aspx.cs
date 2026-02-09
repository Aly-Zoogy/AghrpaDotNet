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
using System.Windows.Forms;

namespace AGHRPA
{
    public partial class morghorap : PClass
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
            ListBox3.DataBind();
            ListBox3.DataBind();
            ListBox4.DataBind();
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
     //       TextBox4.Text = "";
            TextBox10.Text = "";
            TextBox6.Text = "";
            DropDownList1.Text = "اختر سائق";
            txtport.Text = "";

        }
        void notenable()
        { 
                Button1.Enabled = false;
                Button2.Enabled = false;
                Button3.Enabled = false;
                Button5.Enabled = false;
                LinkButton3.Visible= false;
                LinkButton2.Visible = false;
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
                cmd.CommandText = "SELECT COUNT(*) FROM koraptmp where isnull(DATEDIFF(DAY, dat_hgz, GETDATE()),0)<(select num from show_gt where id=1) AND flg=0 and ghrp=@gm AND nots is null ";
                cmd.Parameters.AddWithValue("@gm", DropDownList2.Text);
                Label10.Text = cmd.ExecuteScalar().ToString();
                cmd.CommandText = "SELECT COUNT(*) FROM koraptmp where isnull(DATEDIFF(DAY, dat_hgz, GETDATE()),0)<(select num from show_gt where id=1) AND (flg=0 or flg=2) and ghrp=@gm2 AND nots!=''";
                cmd.Parameters.AddWithValue("@gm2", DropDownList2.Text);
                Label26.Text = cmd.ExecuteScalar().ToString();
                cmd.CommandText = "SELECT COUNT(*) FROM koraptmp where isnull(DATEDIFF(DAY, dat_hgz, GETDATE()),0)<(select num from show_gt where id=1) AND flg=1 and ghrp=@ghrp1";
                cmd.Parameters.AddWithValue("@ghrp1", DropDownList2.Text);
                Label14.Text = cmd.ExecuteScalar().ToString();
              //  cmd.CommandText = "SELECT COUNT(*) FROM koraptmp where isnull(DATEDIFF(DAY, dat_hgz, GETDATE()),0)<(select num from show_gt where id=1) AND flg=2 and ghrp=@gm AND nots is null ";
              //  cmd.Parameters.AddWithValue("@gm", DropDownList2.Text);
             //   Label10.Text = cmd.ExecuteScalar().ToString();
            }
        }

        protected void Page_Load(object sender, EventArgs e)
        {
           
           // int tt = int.Parse(Session["x"].ToString());
            if (Page.Request.UrlReferrer == null)
            {
                Response.Redirect("index.aspx");
            }
            if (Convert.ToString(Session["z"]) == "ghrap")
            { 
            }
            else if (Convert.ToString(Session["z"]) == "folow")
            {
                notenable();
            }
            else 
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
               // TextBox4.Text = DateTime.Now.Date.ToString("dd/MM/yyyy");
                SqlDataSource4.DataBind();
                DropDownList2.DataBind();

                SqlDataSource3.DataBind();
                DropDownList1.DataBind();

                Session["update"] = Server.UrlEncode(System.DateTime.Now.ToString());
                DropDownList1.Text = "اختر سائق";
                DropDownList3.Text = "اختر سائق";
              //  DropDownList2.Items.Add("اختر الغراب");
                //DropDownList2.SelectedValue = "اختر الغراب";
                if (Session["x"].ToString() != "all")
                {
                    
                  //  tt = 0;
               //     tt = int.Parse(Session["x"].ToString());
               //     tt = 0;
                    DropDownList2.SelectedValue = Session["x"].ToString();
                //    tt = int.Parse(DropDownList2.SelectedValue.ToString());
                    DropDownList2.Enabled = false;
                //    tt = 0;
                //    tt = int.Parse(Session["x"].ToString());
                }
                else
                {
                    DropDownList2.SelectedValue = "2011";
                }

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

                if (TextBox1.Text != "")
                {
                    Button1.Enabled = true;
                    Button2.Enabled = true;
                    Button3.Enabled = true;
                }
                else
                {
                    Button1.Enabled = false;
                    Button2.Enabled = false;
                    Button3.Enabled = false;

                }
          
        }
        protected void page_PreRender(object sender, EventArgs e)
        {
            ViewState["update"] = Session["update"];
        }
        protected void Button1_Click(object sender, EventArgs e)
        {
            if (DropDownList2.SelectedValue != "2011")
            {
                if (Session["update"].ToString() == ViewState["update"].ToString())
                {
                    if (TextBox5.Text != "")
                    {
                        if (TextBox4.Text == "")
                            TextBox4.Text= DateTime.Now.ToString("dd/MM/yyyy"); 
                        cmd.CommandText = "update koraptmp set flg=1,drivr=@driver,car_no=@car_no,dat_tw=@dat_tw,tim_tw=@tim_tw,nots=@nots,ghrpmnsrf=@ghrpmnsrf,ghrpmnsrfn=@ghrpmnsrfn,port=@port  where id=" + TextBox5.Text + "";
                        cmd.Parameters.AddWithValue("@driver", DropDownList1.Text);
                        if(TextBox4.Text=="")
                        cmd.Parameters.AddWithValue("@dat_tw", DateTime.Now.ToString("dd/MM/yyyy"));
                        else
                            cmd.Parameters.AddWithValue("@dat_tw", DateTime.Parse(TextBox4.Text));

                        if (TextBox4.Text == "")
                            cmd.Parameters.AddWithValue("@tim_tw", DateTime.Now);
                        else
                            cmd.Parameters.AddWithValue("@tim_tw",DateTime.Parse( TextBox4.Text));


                        cmd.Parameters.AddWithValue("@nots", TextBox13.Text);
                        cmd.Parameters.AddWithValue("@car_no", TextBox17.Text);
                        cmd.Parameters.AddWithValue("@ghrpmnsrf", DropDownList2.SelectedItem.ToString());
                        cmd.Parameters.AddWithValue("@ghrpmnsrfn", DropDownList2.Text);
                        cmd.Parameters.AddWithValue("@port", txtport.Text);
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
            else
            {
                Response.Write("<script>alert('حدد جهة الصرف')</script>");
            }
        }

        

        protected void ListBox2_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (TextBox4.Text == "")
                TextBox4.Text = DateTime.Now.ToString("dd/MM/yyyy");
     //       try
    //        {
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
                    
                    TextBox9.Text = DateTime.Parse(dread["dat_hgz"].ToString()).ToString("dd/MM/yyyy");
                        TextBox6.Text = DateTime.Parse(dread["tim_hgz"].ToString()).ToShortTimeString();
                        TextBox4.Text = DateTime.Parse(dread["dat_tw"].ToString()).ToString("dd/MM/yyyy");
                        TextBox10.Text = DateTime.Parse(dread["tim_tw"].ToString()).ToShortTimeString();
                        TextBox14.Visible = true;
                        TextBox14.Text = dread["drivr"].ToString();
                        DropDownList1.Visible = false;
                        // DropDownList1.Text = dread["drivr"].ToString();
                        TextBox13.Text = "";
                        TextBox15.Text = "";
                        TextBox16.Text = "";
                    }
                    else
                    {
                        Response.Write("<script>alert('سجل غير موجود')</script>");
                    }
                }
                list();

                Button2.Enabled = true;
                Button1.Enabled = false;
                if (Convert.ToString(Session["z"]) == "folow")
                {
                    notenable();
                }
                cn.Close();
          //  }
     /*       catch
            {
                Response.Write("<script>alert('تعذر الحفظ لحذف السائق من الحملة')</script>");
            }*/
        }

        protected void Button2_Click(object sender, EventArgs e)
        {
            //  try
            //      {
            if (Session["update"].ToString() == ViewState["update"].ToString())
            {
                if (DropDownList2.SelectedValue != "2011")
                {
                    cmd.CommandText = "update koraptmp set dat_endtw=@dat_endtw,tim_entw=@tim_entw,car_no=@c,drivr = @d,ghrpmnsrf=@ghrpmnsrf,ghrpmnsrfn=@ghrpmnsrfn,port=@port  where id=" + TextBox5.Text + " insert into korap select * from koraptmp where id=" + TextBox5.Text + " delete from koraptmp where id=" + TextBox5.Text + " ";
                    // cmd.CommandText = "update koraptmp set dat_endtw=@dat_endtw,tim_entw=@tim_entw  where id=" + TextBox5.Text + " insert into korap select * from koraptmp where id=" + TextBox5.Text + " delete from koraptmp where id=" + TextBox5.Text + " ";
                    // cmd.Parameters.AddWithValue("@dat_endtw", DateTime.Parse(TextBox4.Text));
                    //  cmd.Parameters.AddWithValue("@tim_entw",DateTime.Parse(TextBox4.Text));
                    cmd.Parameters.AddWithValue("@dat_endtw", DateTime.ParseExact(TextBox4.Text, "dd/MM/yyyy", null));
                    cmd.Parameters.AddWithValue("@tim_entw", DateTime.ParseExact(DateTime.Now.ToString("dd/MM/yyyy"), "dd/MM/yyyy", null));
                    // cmd.Parameters.AddWithValue("@ghrpmnsrf", DropDownList2.SelectedItem.ToString());
                    cmd.Parameters.AddWithValue("@ghrpmnsrf", DropDownList2.SelectedValue);
                    cmd.Parameters.AddWithValue("@ghrpmnsrfn", DropDownList2.Text);
                    cmd.Parameters.AddWithValue("@port", txtport.Text);
                    cmd.Parameters.AddWithValue("@c", TextBox17.Text);
                    cmd.Parameters.AddWithValue("@d", DropDownList1.SelectedItem.Text);
                    cmd.ExecuteNonQuery();
                    clear();
                    list();
                    // num();
                    Button1.Enabled = false;
                    Button2.Enabled = false;
                    TextBox5.Focus();
               //     Response.Write("<script>alert('تم الحفظ')</script>");
                    Session["update"] = Server.UrlEncode(System.DateTime.Now.ToString());
                }
                else
                {
                    Response.Write("<script>alert('حدد جهة الصرف')</script>");
                }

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
            Button1.Enabled = false;
            Button2.Enabled = false;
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
            //string dat, drv;

            //if (TextBox12.Text == "")
            //{
            //    TextBox12.Text = DateTime.Now.ToShortDateString();
            //}

            //Response.Redirect("~/drvrep2.aspx?dat=" + TextBox12.Text + "&drv=" + DropDownList3.SelectedValue + "");

            Response.Redirect("~/drivrep.aspx?n=" + TextBox18.Text + "&d=" + TextBox12.Text + "");


        }

        protected void ListBox1_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (cn.State == ConnectionState.Closed)
            {
                cn.ConnectionString = ConfigurationManager.ConnectionStrings["aghrpaConnectionString"].ConnectionString;
                cn.Open();

            }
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
                    TextBox15.Text = "";
                    TextBox16.Text = "";
                    TextBox14.Visible =false;
                    DropDownList1.Visible = false;
                   DropDownList1.Text = "اختر سائق";
                    TextBox4.Text = DateTime.Now.Date.ToString("dd/MM/yyyy");

                    TextBox10.Text = DateTime.Now.ToString("hh:mm tt");
                }
                else
                {
                    Response.Write("<script>alert('سجل غير موجود')</script>");
                }
            }
            list();
           
            Button1.Enabled = true;
            Button2.Enabled = true;
            Button3.Enabled = true;
            if (Convert.ToString(Session["z"]) == "folow")
            {
                notenable();
            }
            cn.Close();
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

        protected void ListBox3_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (cn.State == ConnectionState.Closed)
            {
                cn.ConnectionString = ConfigurationManager.ConnectionStrings["aghrpaConnectionString"].ConnectionString;
                cn.Open();

            }
            cmd.CommandText = "SELECT id,nam,plac,adrs,phon,phon2,qunt,ghrp,ghrpt,convert(date,dat_hgz,103) dathgz,right(convert(varchar,tim_hgz,100),8) timhgz,drivr,dat_tw,tim_tw,dat_endtw,tim_entw,flg,kind,num,nots FROM koraptmp where id='" + ListBox3.SelectedValue + "'";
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
                    TextBox9.Text = DateTime.Parse(dread["dathgz"].ToString()).ToString();
                    TextBox6.Text = dread["timhgz"].ToString();
                    //(cmd.ExecuteScalar()==null)?30:int.Parse(cmd.ExecuteScalar().ToString());
                    //string nots = dread["nots"].ToString();
                    TextBox13.Text = dread["nots"].ToString();
                    
                    TextBox4.Text = "";
                    TextBox10.Text = "";
                    TextBox15.Text = "";
                    TextBox16.Text = "";
                    TextBox14.Visible = false;
                    DropDownList1.Visible = false;
                    DropDownList1.Text = "اختر سائق";
                }
                else
                {
                    Response.Write("<script>alert('سجل غير موجود')</script>");
                }
            }
            list();
           
            Button1.Enabled = true;
            Button2.Enabled = false;
            Button3.Enabled = true;
            if (Convert.ToString(Session["z"]) == "folow")
            {
                notenable();
            }
            cn.Close();
        }
        
        protected void Button4_Click(object sender, EventArgs e)
        {
            if (cn.State == ConnectionState.Closed)
            {
                cn.ConnectionString = ConfigurationManager
                    .ConnectionStrings["aghrpaConnectionString"].ConnectionString;
                cn.Open();
            }

            DataTable dt = new DataTable();

            SqlCommand cmd = new SqlCommand();
            cmd.Connection = cn;
            cmd.CommandText = @"
SELECT 
    id, nam, plac, adrs, phon, phon2, qunt, ghrp, ghrpt,
    CONVERT(date, dat_hgz, 103) AS dathgz,
    RIGHT(CONVERT(varchar, tim_hgz, 100), 8) AS timhgz,
    drivr, dat_tw, tim_tw, dat_endtw, tim_entw,
    flg, kind, num, nots, ghrpmnsrf,

    -- عدد الأيام منذ تاريخ الحجز
    ISNULL(DATEDIFF(DAY, dat_hgz, GETDATE()), 0) AS DaysPassed,

    -- المدة المسموح بها
    (SELECT num FROM show_gt WHERE id = 1) AS AllowedDays,

    -- هل تجاوز المدة؟
    CASE 
        WHEN ISNULL(DATEDIFF(DAY, dat_hgz, GETDATE()), 0)
             > (SELECT num FROM show_gt WHERE id = 1)
        THEN 1
        ELSE 0
    END AS IsExpired

FROM koraptmp
WHERE id = @id";

            cmd.Parameters.AddWithValue("@id", TextBox5.Text.Trim());

            SqlDataAdapter ad = new SqlDataAdapter(cmd);
            ad.Fill(dt);

            #region Validation & Messages

            // الحالة 1: الرقم غير موجود
            if (dt.Rows.Count == 0)
            {
                ClearData();
              
               Response.Write("<script>alert('رقم الحجز غير مسجل بالنظام')</script>");
                return;
            }

            DataRow dread = dt.Rows[0];

            int daysPassed = Convert.ToInt32(dread["DaysPassed"]);
            int allowedDays = Convert.ToInt32(dread["AllowedDays"]);
            bool isExpired = Convert.ToInt32(dread["IsExpired"]) == 1;

            // الحالة 2: تجاوز المدة المسموح بها
            if (isExpired)
            {
                ClearData();
                Response.Write("<script>alert('لا يمكن الصرف لتجاوز الفترة المسموح بها')</script>");
                
                return;
            }

            #endregion

            #region Fill Form (Valid Case)

            TextBox5.Text = dread["id"].ToString();
            TextBox1.Text = dread["nam"].ToString();
            TextBox7.Text = dread["plac"].ToString();
            TextBox2.Text = dread["adrs"].ToString();
            TextBox3.Text = dread["phon"].ToString();
            TextBox11.Text = dread["phon2"].ToString();
            TextBox8.Text = dread["qunt"].ToString();

            TextBox9.Text = Convert.ToDateTime(dread["dathgz"])
                .ToString("dd/MM/yyyy");

            TextBox6.Text = dread["timhgz"].ToString();
            TextBox13.Text = dread["nots"].ToString();
            TextBox16.Text = dread["ghrpt"].ToString();

            #endregion
            #region 
            if (int.Parse(dread["flg"].ToString()) == 1)
            {
                //    TextBox4.Text = DateTime.Parse(dread["dat_tw"].ToString()).ToShortDateString();
                //   TextBox10.Text = DateTime.Parse(dread["tim_tw"].ToString()).ToShortTimeString();
                TextBox14.Visible = true;
                TextBox14.Text = dread["drivr"].ToString();
                txtport.Text = dread["ghrpmnsrf"].ToString();
                DropDownList1.Visible = false;
                TextBox13.Text = "";
                TextBox15.Text = "جاري التوصيل";
            }
            else
                    {
                //   TextBox4.Text = "";
                //   TextBox10.Text = "";
                TextBox14.Visible = false;
                DropDownList1.Visible = false;
                DropDownList1.Text = "اختر سائق";
                txtport.Text = "";
                //dread.Close();
                cmd.Clone();
                if (DropDownList2.Text == "اختر الغراب")
                {
                    cmd.CommandText = "SELECT count(id) FROM [koraptmp] WHERE (isnull(DATEDIFF(DAY, dat_hgz, GETDATE()),0)<(select num from show_gt where id=1)) AND (([flg] = 0) AND ([nots] is null)) and id< '" + TextBox5.Text + "'";
                }
                else
                {
                    cmd.CommandText = "SELECT count(id) FROM [koraptmp] WHERE (isnull(DATEDIFF(DAY, dat_hgz, GETDATE()),0)<(select num from show_gt where id=1)) AND (([flg] = 0) AND ([ghrp] = @grp) AND ([nots] is null)) and id< '" + TextBox5.Text + "'";
                    cmd.Parameters.AddWithValue("@grp", DropDownList2.Text);
                }

                TextBox15.Text = cmd.ExecuteScalar().ToString();
            }
            #endregion
            #region  list();

            Button1.Enabled = true;
            Button2.Enabled = true;
            Button3.Enabled = true;
            if (Convert.ToString(Session["z"]) == "folow")
            {
                notenable();
            }
            Button5.Enabled = true;
            cn.Close();

            #endregion
        }
        void ClearData()
        {
            TextBox1.Text = "";
            TextBox7.Text = "";
            TextBox2.Text = "";
            TextBox3.Text = "";
            TextBox11.Text = "";
            TextBox8.Text = "";
            TextBox9.Text = "";
            //   TextBox4.Text = "";
            TextBox10.Text = "";
            TextBox6.Text = "";
            TextBox13.Text = "";
            TextBox15.Text = "";
            TextBox16.Text = "";
            DropDownList1.Text = "اختر سائق";
            txtport.Text = "";
        }
        protected void Button5_Click(object sender, EventArgs e)
        {
            if (TextBox5.Text != "" && TextBox3.Text != "")
            {
                cmd.CommandText = "update koraptmp set phon=@phon,phon2=@phon2  where id=" + TextBox5.Text + "";
                cmd.Parameters.AddWithValue("@phon", TextBox3.Text);
                cmd.Parameters.AddWithValue("@phon2", TextBox11.Text);
                cmd.ExecuteNonQuery();
               // list();
               
                cn.Close();
                Response.Write("<script>alert('تم التحديث')</script>");
            }
        }

        protected void ListBox4_SelectedIndexChanged(object sender, EventArgs e)
        {
            try
            {
                cmd.CommandText = "select * from koraptmp where id='" + ListBox4.SelectedValue + "'";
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
                        //  TextBox14.Visible = true;
                        //  TextBox14.Text = dread["drivr"].ToString();
                        //    DropDownList1.Visible = false;
                        //        DropDownList1.Text = dread["drivr"].ToString();
                        DropDownList1.Text = "اختر سائق";
                        TextBox13.Text = "";
                        TextBox15.Text = "";
                        TextBox16.Text = "";
                    }
                    else
                    {
                        Response.Write("<script>alert('سجل غير موجود')</script>");
                    }
                }
                list();

                Button2.Enabled = true;
                Button1.Enabled = false;
                if (Convert.ToString(Session["z"]) == "folow")
                {
                    notenable();
                }
                cn.Close();
            }
            catch
            {
                Response.Write("<script>alert('تعذر الحفظ لحذف السائق من الحملة')</script>");
            }
        }

        protected void LinkButton3_Click(object sender, EventArgs e)
        {

        }

        protected void Button6_Click(object sender, EventArgs e)
        {
            if (TextBox5.Text != "" && TextBox1.Text != "")
            {
                cmd.CommandText = "update koraptmp set flg=0  where id=" + TextBox5.Text + "";
                
                cmd.ExecuteNonQuery();
                // list();

                cn.Close();
                Response.Write("<script>alert('تم التحديث')</script>");
            }
        }

        protected void TextBox13_TextChanged(object sender, EventArgs e)
        {
        }

        protected void LinkButton7_Click(object sender, EventArgs e)
        {

            Response.Redirect("MnsrfAhaly.aspx");
        }

        protected void TextBox17_TextChanged(object sender, EventArgs e)
        {

        }
    }
}