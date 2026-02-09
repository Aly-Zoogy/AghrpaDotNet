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
    public partial class kzyna : PClass
    {SqlDataReader dread;
       static  int k;
       static  string n;
        SqlDataReader dr;
        SqlCommand cmd = new SqlCommand();
        Dictionary<string, int> d = new Dictionary<string, int>();
        protected decimal val;
        protected string lblvlue;
        protected string lblgnh;
        protected string lblkrsh;
        void drop1()
        {
            //   DropDownList3.ClearSelection();

           DropDownList2.Items.Add("اختر الغراب");
           DropDownList2.Text = "اختر الغراب";
            DropDownList1.Items.Add("ادخل الحمولة");
            DropDownList1.Text = "ادخل الحمولة";
            /*   DropDownList2.Items.Add("الريفية");
               DropDownList2.Items.Add("ك8");*/
            // DropDownList1.Items.Add("أدخل الحمولة");
            //  DropDownList1.Items.Add("8");
            //   DropDownList1.Items.Add("10");
            // DropDownList1.Items.Add("25");

        }
        void veiwdata(string sq, string id)
        {
            SqlCommand cmd = new SqlCommand(sq, cl.cn);
            cmd.Parameters.AddWithValue("@id", id);
            dr = cmd.ExecuteReader();
            if (dr.HasRows)
            {
                while (dr.Read())
                {
                    string xssasdasdas = "";
                    
                    string y ="";try { y = dr["qunt"].ToString(); }
                    catch { y = dr["quan"].ToString(); }

                    TextBox10.Text = dr["nam"].ToString();
                    TextBox14.Text = dr["plac"].ToString();
                    TextBox11.Text = dr["adrs"].ToString();
                    TextBox12.Text = dr["phon1"].ToString();
                    TextBox13.Text = dr["phon2"].ToString();
                    try
                    { TextBox17.Text = dr["distn"].ToString(); }
                    catch { }
                    try { TextBox1.Text = y; } catch { }

                    try {  xssasdasdas = dr["sarf"].ToString(); TextBox16.Text = xssasdasdas; } catch { }

                    try { TextBox17.Text = dr["distnace"].ToString(); } catch { }

                    try { DropDownList2.SelectedValue = dr["mnfz"].ToString(); }catch { }


                    Button1.Enabled = true;
                }
            }
            else
            {
                TextBox10.Text = "";
                TextBox14.Text = "";
                TextBox11.Text = "";
                TextBox12.Text = "";
                TextBox13.Text = "";
                Button1.Enabled = false;
                Response.Write("<script>alert('غير مسموح له بالصرف')</script>");
                
            }
             
            cl.cn.Close();
            dr.Close();
        }
   
        void graptmp(int kind, string num)
        {
            cl.cn.Open();
            SqlCommand cmd = new SqlCommand("select nam,qunt,ghrpt,dat_hgz from koraptmp where (MONTH (CONVERT(DATE,dat_hgz,103))= MONTH(getdate()) or MONTH(CONVERT(DATE,dat_hgz,103))= MONTH(getdate())-1) and kind=@kind and num=@num", cl.cn);
            cmd.Parameters.AddWithValue("@kind", kind);
            cmd.Parameters.AddWithValue("@num", num);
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
            cl.cn.Close();
        }

        void grap(int kind, string num)
        {
            cl.cn.Open();
            SqlCommand cmd = new SqlCommand("select nam,qunt,ghrpt,dat_hgz,dat_endtw from korap where (MONTH (CONVERT(DATE,dat_hgz,103))= MONTH(getdate()) or MONTH(CONVERT(DATE,dat_hgz,103))= MONTH(getdate())-1) and kind=@kind and num=@num", cl.cn);
            cmd.Parameters.AddWithValue("@kind", kind);
            cmd.Parameters.AddWithValue("@num", num);
            DataTable dt = new DataTable();
            dt.Load(cmd.ExecuteReader());
            int x = dt.Rows.Count;
            if (x > 0)
            {
                GridView2.Visible = true;
                GridView2.DataSource = dt;
                GridView2.DataBind();
            }
            else
            {
                GridView2.Visible = false;
            }
            cl.cn.Close();

        }
        void clear()
        {
            TextBox10.Text = "";
            TextBox14.Text = "";
            TextBox11.Text = "";
            TextBox12.Text = "";
            TextBox13.Text = "";
            Button1.Enabled = false;
            GridView1.Visible = false;
            GridView2.Visible = false;
        }
        protected void Page_Load(object sender, EventArgs e)
        {
           if (Page.Request.UrlReferrer == null)
            {
                Response.Redirect("index.aspx");
            }

           lblprnt.Text = "";

           int postBackCount = (Session["postbacks"] == null) ? 0 : (int)Session["postbacks"];
           if (Page.IsPostBack)
           {
               if (postBackCount >= 1)
               {
                   Button1.Enabled = false;
               }
               else
               {
                   if (Convert.ToString(Session["z"]) != "kzna")
                   {
                       Session.Abandon();
                       Response.Redirect("index.aspx");
                   }
                   Session["update"] = Server.UrlEncode(System.DateTime.Now.ToString());

                   drop1();
               }
               Session["postbacks"] = postBackCount + 1;
           }
           else
           {
               clear();
               Session["postbacks"] = 0;
           }
            /*   if (Page.IsPostBack == false)
           {
               if (Convert.ToString(Session["z"]) != "kzna")
               {
                   Session.Abandon();
                   Response.Redirect("index.aspx");
               }
               Session["update"] = Server.UrlEncode(System.DateTime.Now.ToString());

               drop1();


           }
           else
           {

               clear();
           }*/
        }
        protected void page_PreRender(object sender, EventArgs e)
        {
            ViewState["update"] = Session["update"];
        }

        protected void Button2_Click(object sender, EventArgs e)
        {
         
           
           //     try
        //        {
                 //   if (ViewState["update"].ToString()==Session["update"].ToString())
             //       {
                        k = 1;
                        n = TextBox7.Text;
                        string sq = "select * from carts2 where newid=@id";
                        veiwdata(sq, TextBox7.Text);
                        graptmp(k, TextBox7.Text);
                        grap(k, TextBox7.Text);
                        cl.cn.Open();
                        cmd.Connection = cl.cn;
                        cmd.CommandText = "select * from carts2 where newid=@id";
                        cmd.Parameters.AddWithValue("@id", TextBox7.Text);
                        SqlDataReader dre = cmd.ExecuteReader();
                        dre.Read();
                        string stat = "";
                        int num = 0, qunt = 0;
                        bool allow=false;
                        if (dre.HasRows)
                        {
                            stat = dre["stat"].ToString();
                            num = int.Parse(dre["num"].ToString());
                            qunt = int.Parse(dre["qunt"].ToString());
                            allow=bool.Parse(dre["allow"].ToString());
                        }
                        dre.Close();
                        cmd.Clone();
                        
             if (stat == "ساري" &&  allow==false)
                        {
                            cmd.Connection = cl.cn;
                             sq = "select num from show_gt where id =3";
                            cmd.CommandText = sq;
                            //(Session["postbacks"] == null) ? 0 : (int)Session["postbacks"];
                            int quntw = int.Parse(cmd.ExecuteScalar().ToString());

                            cmd.Clone();
                            sq = "select num from show_gt where id =2";
                            cmd.CommandText = sq;
                            int numcar = int.Parse(cmd.ExecuteScalar().ToString());
                            cmd.Clone();
                            sq = "select num from show_gt where id =4";
                            cmd.CommandText = sq;
                            int priod= int.Parse(cmd.ExecuteScalar().ToString());
                            cmd.Clone();
                            sq = "select isnull(DATEDIFF(DAY, dat_hgz, GETDATE()),0) as df from koraptmp where id=(select max(id) from koraptmp where  num='" + TextBox7.Text + "' and kind=1)";
                                cmd.CommandText = sq;
                                int df ;
                                df = (cmd.ExecuteScalar()==null)?30:int.Parse(cmd.ExecuteScalar().ToString());
                                cmd.Clone();
                             sq = "select isnull(DATEDIFF(DAY, dat_hgz, GETDATE()),0) as df from korap where id=(select max(id) from korap where  num='" + TextBox7.Text + "' and kind=1)";
                             cmd.CommandText = sq;
                             int df2;
                             df2 = (cmd.ExecuteScalar() == null) ? 30 : int.Parse(cmd.ExecuteScalar().ToString());
                             cmd.Clone();
                            if (num * qunt <= quntw)
                            {
                                if (df < priod || df2 < priod)
                                {
                                    Button1.Enabled = false;
                                    Response.Write("<script>alert(' لا يمكن الصرف لعدم تجاوز الفترة المحددة للسماح بالقطع')</script>"); }
                                else
                                {
                                  /*  sq = "select * from carts2 where newid=@id";
                                    veiwdata(sq, TextBox7.Text);
                                    graptmp(k, TextBox7.Text);
                                    grap(k, TextBox7.Text);*/
                                    Button1.Enabled = true;
                                }
                            }
                           else
                            {  
                                if (df < 30/num)
                                {
                                    Button1.Enabled = false;
                                    Response.Write("<script>alert(' لا يمكن الصرف لعدم تجاوز الفترة المحددة للسماح بالقطع')</script>"); }
                                else
                                {
                                   /* sq = "select * from carts2 where newid=@id";
                                    veiwdata(sq, TextBox7.Text);
                                    graptmp(k, TextBox7.Text);
                                    grap(k, TextBox7.Text);*/
                                    Button1.Enabled = true;
                                }
                            }
                            }
             else if ((stat == "ساري" && allow == true) || (stat == "غير ساري" && allow == true))
                        {
                                  /*  sq = "select * from carts2 where newid=@id";
                                    veiwdata(sq, TextBox7.Text);
                                    graptmp(k, TextBox7.Text);
                                    grap(k, TextBox7.Text);   */
                                    Button1.Enabled = true;
  
                       }
            else
                        {
                            Response.Write("<script>alert('رقم الكرتة غير ساري يجب التجديد')</script>");
                            clear();
                        }
                       
         
              /*         else
                       {
                   // cmd.Connection = cl.cn;
                    cmd.CommandText = "select isnull(SUM(qunt),0) from koraptmp where MONTH (CONVERT(DATE,dat_hgz,103))= MONTH(getdate()) and kind=1 and num=" + TextBox7.Text + " ";
                    int tst1 = int.Parse(cmd.ExecuteScalar().ToString());
                    cmd.Clone();
                    // int tst2=0;
                    //int tst = 0;
                    cmd.CommandText = "select isnull(SUM(qunt),0) from korap where MONTH (CONVERT(DATE,dat_hgz,103))= MONTH(getdate()) and kind=1 and num=" + TextBox7.Text + " ";
                    int tst2 = (int)cmd.ExecuteScalar();
                    int tst = tst1 + tst2;
                    cmd.Clone();
                    cmd.CommandText = "select num*qunt as tot from carts2 where newid=@id2";
                    cmd.Parameters.AddWithValue("@id2", TextBox7.Text);

                   SqlDataReader  dre2 = cmd.ExecuteReader();
                    dre2.Read();
                    int oth = 0;
                   
                    if (dre2.HasRows)
                    {
                        oth = int.Parse(dre2["tot"].ToString());
                        
                    }
                    dre2.Close();
                   
                    sq = "select * from carts2 where newid=@id";
                    veiwdata(sq, TextBox7.Text);
                    graptmp(k, TextBox7.Text);
                    grap(k, TextBox7.Text);
                    
                        if (tst >= oth)
                        {
                            Button1.Enabled = false;
                            Response.Write("<script>alert('غير مسموح بالصرف لاستكمال الحصة المقررة')</script>");

                        }
                        else
                        {
                            Button1.Enabled = true;
                        }
                    }
                    else
                    {
                        Response.Write("<script>alert('رقم الكرتة غير ساري يجب التجديد')</script>");
                        clear();
                    }
                    } Session["update"] = Server.UrlEncode(System.DateTime.Now.ToString());
             */ //  }
           /*     catch
                {
                    Response.Write("<script>alert('لقد ادخلت رقم غير صحيح')</script>");
                    clear();
                }*/
            }

        aghrpaEntities2 a = new aghrpaEntities2();
        protected void Button3_Click(object sender, EventArgs e)
        {
            k = 2;
            n = TextBox8.Text;
            string sq = "select * from eshtrakat where esh_id=@id and stat=1";
            veiwdata(sq, TextBox8.Text);
            graptmp(k, TextBox8.Text);
            grap(k, TextBox8.Text);

        /*    var x = a.eshtrakats.FirstOrDefault(i => i.esh_id == TextBox8.Text && i.stat=="1");

            if(x!=null)
            {
                TextBox1.Text = x.quan.ToString(); 
                TextBox17.Text = x.distnace;
                TextBox16.Text = x.sarf;
            }*/
            cmd.Clone();
            cl.cn.Open();
            cmd.Connection = cl.cn;
            sq = "select isnull(DATEDIFF(DAY, dat_hgz, GETDATE()),0) as df from koraptmp where id=(select max(id) from koraptmp where "+
                "num='" + TextBox8.Text + "' and kind=2)";
            cmd.CommandText = sq;
            int df ;
            df = (cmd.ExecuteScalar()==null)?30:int.Parse(cmd.ExecuteScalar().ToString());
            cmd.Clone();
            sq = "select num from show_gt where id =4";
            cmd.CommandText = sq;
            int priod = int.Parse(cmd.ExecuteScalar().ToString());
            if (df < priod)
            {
                Button1.Enabled = false;
                Response.Write("<script>alert(' لا يمكن الصرف لعدم تجاوز الفترة المحددة للسماح بالقطع')</script>");
                
            }
       //     cmd.Clone();
            cl.cn.Close();
        }

        protected void Button4_Click(object sender, EventArgs e)
        {
            k = 3;
            n = TextBox9.Text;
            string sq = "select * from komy where kid=@id and stat=1";
            veiwdata(sq, TextBox9.Text);
            graptmp(k, TextBox9.Text);
            grap(k, TextBox9.Text);

            var x = a.komies.FirstOrDefault(i => i.kid == TextBox9.Text && i.stat == 1);

            if (x != null)
            {
                TextBox1.Text = x.quan.ToString();
                TextBox17.Text = x.distnace;
                TextBox16.Text = x.sarf;
            }
        }

        protected void Button1_Click(object sender, EventArgs e)
        {
            if (Session["x"] == null)
            {
                Response.Redirect("index.aspx");
            }
            else
            {
                if (Session["update"].ToString() == ViewState["update"].ToString())
                {
                    if (DropDownList2.Text == "اختر الغراب")
                    {
                        Label12.Visible = true;
                        Label12.Text = "حددالغراب ";
                    }
                    else
                    {
                        if (k == 1 && n != TextBox7.Text)
                            Response.Write("<script> alert ('يجب البحث عن العميل قبل عملية الارسال ')</script>");
                        else if (k == 2 && n != TextBox8.Text)
                            Response.Write("<script> alert ('يجب البحث عن العميل قبل عملية الارسال ')</script>");
                        else if (k == 3 && n != TextBox9.Text)
                            Response.Write("<script> alert ('يجب البحث عن العميل قبل عملية الارسال ')</script>");
                        else
                        {
                            Label12.Visible = false;
                            DateTime nd = DateTime.Now;
                            TimeSpan ts = new TimeSpan(12, 59, 59);
                            Boolean tm = false;
                            if (DateTime.Now.TimeOfDay > ts)
                            {
                                tm = true;
                                Label13.Text = DateTime.Now.AddDays(1).ToString();
                                Label14.Text = DateTime.Now.AddDays(1).ToString();
                            }
                                else
                            {
                                Label13.Text = DateTime.Now.ToString();
                                Label14.Text = DateTime.Now.ToString();
                            }
                  // adding to koraptemp
                            Class1 add = new Class1();
                            add.Add_Cust(TextBox10.Text, TextBox14.Text, TextBox11.Text, TextBox12.Text, TextBox13.Text, int.Parse(TextBox1.Text), DropDownList2.Text, DropDownList2.SelectedItem.ToString(), DateTime.Parse(Label13.Text), DateTime.Parse(Label14.Text), k, n);
                 // get max id from koraptemp
                            cmd.Connection = cl.cn;
                            string sq = "select * from koraptmp where id=(select max(id) from koraptmp where  nam=@nam)";
                            cmd.Parameters.AddWithValue("@nam", TextBox10.Text);
                            cmd.CommandText = sq;
                            SqlDataReader dd = cmd.ExecuteReader();
                            int id = 0;
                            while (dd.Read())
                            {
                                if (dd.HasRows)
                                { id = int.Parse(dd["id"].ToString()); }
                            }
                            dd.Close();
                            cmd.Clone();
                            
                            cmd.Connection = cl.cn;
                            Boolean bo = false;
                            if (TextBox16.Text == "متصل")
                                bo = true;
                            int quan = 1;
                 // get from tarifa
                            cmd.CommandText = "select * from tarifa where id='" + TextBox1.Text + "' and sarf = '"+bo+"'";
                            dread = cmd.ExecuteReader();
                            if (!dread.HasRows)
                            {
                                dread.Close();
                                cmd.Clone();
                                cmd.Connection = cl.cn;
                                cmd.CommandText = "select * from tarifa where id='1' and sarf = '" + bo + "'";
                                dread = cmd.ExecuteReader();
                                quan = int.Parse(TextBox1.Text);
                            }
                                aghrpaEntities2 ag = new aghrpaEntities2();
                            var nkl_k = ag.TarifaKasses.FirstOrDefault(i => i.id == 4).nkl;
                            while (dread.Read())
                            {
                                if (dread.HasRows)
                                {
                                    int dis = 0;
                                    try
                                    {
                                        if (int.Parse(TextBox17.Text) > 10)
                                            dis = int.Parse(TextBox17.Text) - 10;
                                    }
                                    catch
                                    {

                                    }
                                    var tot_dis = dis * Convert.ToDecimal(0.7) * int.Parse(TextBox1.Text) ;
                                    tot_dis = tot_dis + (tot_dis * 20 / 100) + ((tot_dis * 20 / 100)*14/100);
                                    var val2 = Convert.ToDecimal(dread["sm"]) + Convert.ToDecimal(tot_dis);
                                    val = val2;
                                    alphapetecal();
                                    ag.SaveChanges();
                      // add to kzyna
                                    kzy kz = new kzy();
                                    kz.phone = TextBox12.Text;
                                    kz.id = id;
                                    kz.nam = TextBox10.Text;
                                    kz.num_tw = n;
                                    kz.knd_tw = k;
                                    kz.watrk =quan * Convert.ToDecimal(dread["watrk"]);
                                    kz.watrg = quan * Convert.ToInt16(dread["watrg"]);
                                    kz.shpk = quan * Convert.ToDecimal(dread["shpk"]);
                                    kz.shpg = quan * Convert.ToInt16(dread["shpg"]);
                                    kz.drypak = quan * Convert.ToDecimal(dread["drypak"]);
                                    kz.drypag = quan * Convert.ToInt16(dread["drypag"]);
                                    kz.nklk = quan * Convert.ToDecimal(dread["nklk"]);
                                    kz.nklg = quan * Convert.ToInt16(dread["nklg"]);
                                    kz.frokk = quan * Convert.ToDecimal(dread["frokk"]);
                                    kz.frokg = quan * Convert.ToInt16(dread["frokg"]);
                                    kz.othrk = quan * Convert.ToDecimal(dread["othrk"]);
                                    kz.othrg = quan * Convert.ToInt16(dread["othrg"]);
                                    kz.sm = quan * Convert.ToDecimal(val2);
                                    TimeSpan end = new TimeSpan(12, 59, 59);
                                    if (DateTime.Now.TimeOfDay > end)
                                        kz.dat = DateTime.Now.Date.AddDays(1);
                                    else
                                        kz.dat = DateTime.Now.Date;
                                    kz.prv = Convert.ToString(Session["x"]);
                                    kz.totalstring = lblvlue;
                                    int c = lblvlue.Length;
                                    kz.qunt = int.Parse(TextBox1.Text);
                                    kz.sarf = quan * Convert.ToInt16(dread["sarf_val"]);
                                    kz.address = TextBox11.Text;
                                    ag.kzies.Add(kz);
                                    ag.SaveChanges();
                                 //      add.Add_ksyma(id, TextBox10.Text, n, k, Convert.ToSingle(dread["watrk"]), Convert.ToInt16(dread["watrg"]), Convert.ToSingle(dread["shpk"]),  Convert.ToInt16(dread["shpg"]), Convert.ToSingle(dread["drypak"]), Convert.ToInt16(dread["drypag"]), Convert.ToDecimal( tot_dis), Convert.ToInt16(dread["nklg"]), Convert.ToSingle(dread["frokk"]), Convert.ToInt16(dread["frokg"]), Convert.ToSingle(dread["othrk"]),Convert.ToInt16(dread["othrg"]), Convert.ToDecimal(val2), DateTime.Parse(DateTime.Now.ToShortDateString()),  Convert.ToString(Session["x"]),lblvlue, int.Parse(TextBox1.Text));
                                }

                            }
                            dread.Close();
// update carta
                            if (k == 1)
                            {
                                cmd.CommandText = "select * from carts2 where newid=@id";
                                cmd.Parameters.AddWithValue("@id", TextBox7.Text);
                                SqlDataReader dre = cmd.ExecuteReader();
                                dre.Read();
                                bool allow = false;
                                if (dre.HasRows)
                                {
                                    allow = bool.Parse(dre["allow"].ToString());
                                }
                                dre.Close();
                                cmd.Clone();
                                if (allow == true)
                                {
                                    cmd.CommandText = "update carts2 set allow=0 where newid=" + TextBox7.Text + "";
                                    cmd.ExecuteNonQuery();
                                }
                            }
//update eshtrakat
                            if (k == 2)
                            {

                                cmd.CommandText = "update eshtrakat set stat=0 where esh_id='" + TextBox8.Text + "'";
                                cmd.ExecuteNonQuery();
                            }
                            if (k == 3)
                            {

                                cmd.CommandText = "update komy set stat=0 where kid='" + TextBox9.Text + "'";
                                cmd.ExecuteNonQuery();
                            }


                            GridView1.Visible = false;
                            GridView2.Visible = false;
                            /*
                            lblnum.Text = id.ToString();
                            lblnum2.Text = id.ToString();
                            lblname.Text = TextBox10.Text;
                            lblname2.Text = TextBox10.Text;
                            lbldate.Text = DateTime.Now.ToString("yyyy/MM/dd");
                            lbldate2.Text = DateTime.Now.ToString("yyyy/MM/dd");*/
                            cmd.Clone();
                          //  cmd.Connection = cl.cn;
                         /*   cmd.CommandText = "select * from esal where id='" + DropDownList1.Text + "'";
                            dread = cmd.ExecuteReader();
                            while (dread.Read())
                            {
                                if (dread.HasRows)
                                {

                                    lblpound.Text = dread["pound"].ToString();
                                    lblpound2.Text = dread["pound"].ToString();
                                    lblcent.Text = dread["cent"].ToString();
                                    lblcent2.Text = dread["cent"].ToString();
                                    lblstrinvalue.Text = dread["stringvalue"].ToString();
                                    lblstringvalue2.Text = dread["stringvalue"].ToString();
                                    lblqunt.Text = dread["qunt"].ToString();
                                    lblqunt2.Text = dread["qunt"].ToString();
                                    lblphon1.Text = dread["phon1"].ToString();
                                    lblphon2.Text = dread["phon2"].ToString();
                                }

                            }
                            dread.Close();
                            // if ( DropDownList1.Text == "4")
                            //{
                            lblprnt.Text = " <script type='text/javascript'>CallPrint('dv3');</script>";
                            //}*/

                            // cl.cn.Close();

                            TextBox11.Text = "";
                            TextBox14.Text = "";
                            TextBox10.Text = "";
                            TextBox12.Text = "";
                            TextBox13.Text = "";
                            TextBox7.Text = "";
                            TextBox8.Text = "";
                            TextBox9.Text = "";
                            //   DropDownList1.Text = "أدخل الحمولة";
                    //        DropDownList2.Text = "اختر الغراب";
                   //         DropDownList1.Text = "ادخل الحمولة";
                            //SqlDataAdapter ad = new SqlDataAdapter(sq, cl.cn);
                            //DataSet ds = new DataSet();
                            //ad.Fill(ds, "koraptmp");
                            //rd.SetDataSource(ds);
                            //    rd.PrintOptions.PaperOrientation = CrystalDecisions.Shared.PaperOrientation.DefaultPaperOrientation;
                            //rd.PrintToPrinter(1, true, 0, 0);
                            // rd.PrintToPrinter(1, true, 0, 0);
                            //   CrystalReportViewer1.ReportSource = rd;
                            cl.cn.Close();
                            //ad.Dispose();
                            //ds.Dispose();
                            Button1.Enabled = false;
                            Session["update"] = Server.UrlEncode(System.DateTime.Now.ToString());
                            DateTime nd2 = DateTime.Now;
                            TimeSpan ts2 = new TimeSpan(12, 59, 59);
                            if (tm==true)
                                nd2=   nd2.AddDays(1);
                            Response.Redirect("~/kznaesal.aspx?kz=" + id + "&dat=" + nd2.ToString("yyyy-MM-dd") + "");
                        }

                    }

                }

            }

        }

        void alphapetecal()
        {
            decimal x = decimal.Parse(val.ToString());
            decimal y = Convert.ToInt64(x);//جنيه
            string str =y.ToString("0");

            y = decimal.Parse(str);
            decimal z2 = 0;//قرش



            if (x > y)
                z2 = x - y;
            else
                z2 = y - x;
            if (z2 < 0)
                z2 = z2 * -1;
            z2 = z2 * 100;
            int z = Convert.ToInt16(z2);
            if (z == 0)
            {
                lblvlue = (NumberstoAlpha.ConvertToArabic(ulong.Parse(y.ToString()))).ToString() + " جنية ";
            }
            else
            {
                lblvlue = (NumberstoAlpha.ConvertToArabic(ulong.Parse(y.ToString()))).ToString() + " جنية " + " و " + (NumberstoAlpha.ConvertToArabic(ulong.Parse(z.ToString()))).ToString() + "  قرِش ";
            }
            lblgnh = y.ToString();
            lblkrsh = z.ToString();
        }

        protected void Button5_Click(object sender, EventArgs e)
        {
            string dat ;

            if (TextBox15.Text == "")
            {
                TextBox15.Text = DateTime.Now.ToShortDateString();
            }
            
            
            Response.Redirect("~/kazrep2.aspx?dat=" + TextBox15.Text + "&prv="+ Session["x"].ToString());
            
            
        
        }

        protected void SqlDataSource1_Selecting(object sender, SqlDataSourceSelectingEventArgs e)
        {

        }

        protected void TextBox15_TextChanged(object sender, EventArgs e)
        {

        }

        protected void Page_UnLoad(object sender, EventArgs e)
        {
            if (cl.cn.State == ConnectionState.Open)
            {
               cl.cn.Close();
            }
        }

        protected void LinkButton1_Click(object sender, EventArgs e)
        {
            Response.Redirect("~/KznaKas.aspx?emp=" + Session["y"] + "");
        }

        invEntities inv = new invEntities();
        protected void TextBox8_TextChanged(object sender, EventArgs e)
        {
            try
            {
                if (TextBox8.Text.Length <= 15)
                {
                    int D = TextBox8.Text.Length;
                    string X = TextBox8.Text.Substring(1,D-1);

                    int co = int.Parse(X);

                    var c = inv.unit_mnth_view.FirstOrDefault(i => i.inv_serial == co);
                    TextBox8.Text = c.CENTER_CODE + c.DISTRICT_CODE + c.SECTION_CODE + c.BLOCK_CODE + c.BLOCK_M_CODE + c.BUILD_CODE + c.BUILD_M_CODE + c.UNIT_SERIAL;

                }
            }
            catch
            {

            }
        }

     
    }
}