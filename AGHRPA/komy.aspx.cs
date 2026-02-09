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
using AGHRPA;

namespace AGHRPA
{
    public partial class komy : PClass
    {
        aghrpaEntities2 _db = new aghrpaEntities2();
        int contenio, btnEvent = 0;
        SqlDataReader dread;
        static int k;
        static string n;
        static int st;
        SqlDataReader dr;
        SqlCommand cmd;
        //= new SqlCommand();

        void drop1()
        {
            DropDownList1.Items.Add("حدد الصلاحية");
            DropDownList1.Items.Add("مسموح");
            DropDownList1.Items.Add("غير مسموح");
        }


        void veiwdata(string id, string phon1)
        {
            try
            {
                komy komyrow;
                List<komyFrequent> komyFrequentList;
                if (btnEvent == 2)
                {
                    komyrow = _db.komies.FirstOrDefault(x => x.kid == id || x.phon1 == phon1);
                    komyFrequentList = _db.komyFrequents.Where(x => x.kid == id || x.phon1 == phon1).ToList();
                }

                else
                {
                    komyrow = _db.komies.FirstOrDefault(x => x.kid == id);
                    komyFrequentList = _db.komyFrequents.Where(x => x.kid == id).ToList();
                }
                if (komyrow != null)
                {
                    TextBox10.Text = komyrow.nam;
                    DropDownList2.Visible = false;
                    TextBox1.Visible = true;
                    TextBox1.Text = komyrow.plac;
                    TextBox11.Text = komyrow.adrs;
                    TextBox12.Text = komyrow.phon1;
                    TextBox13.Text = komyrow.phon2;

                    RadioButtonList1.SelectedValue = komyrow.sarf;
                    TextBox16.Text = komyrow.distnace;
                    TextBox15.Text = komyrow.quan.ToString();

                    DropDownList3.SelectedValue = komyrow.mnfz;
                    if (komyFrequentList.Count() >= 2)
                    {
                        DropDownList1.Text = "غير مسموح";
                        DropDownList1.Enabled = false;
                        Button1.Enabled = false;

                    }
                    else
                    {
                        DropDownList1.Text = "مسموح";
                        DropDownList1.Enabled = true;
                        Button1.Enabled = true;
                    }
                    if (Session["x"].ToString() == "krtaa" && Session["z"].ToString() == "crtt")
                    {
                        Button1.Enabled = true;
                        DropDownList1.Enabled = true;
                    }
                }
                else
                {

                    TextBox10.Text = "";
                    DropDownList2.Visible = false;
                    TextBox1.Visible = false;
                    DropDownList2.Text = "اختر منطقة";
                    TextBox11.Text = "";
                    TextBox12.Text = "";
                    TextBox13.Text = "";
                    Response.Write("<script>alert('سجل غير موجود')</script>");
                    Button1.Enabled = true;
                    DropDownList1.Enabled = true;
                    GridView1.Visible = false;
                    GridView2.Visible = false;
                    contenio = 1;
                }
                }
            catch
            { Response.Write("<script>alert('يوجد مشكله')</script>"); }
        }
        /*    cmd = new SqlCommand(sq, cl.cn);
     cmd.Parameters.AddWithValue("@id", id);
     cmd.Parameters.AddWithValue("@phon1", phon1);
     dr = cmd.ExecuteReader();
     if (dr.HasRows)
     {

         while (dr.Read())
         {
             TextBox10.Text = dr["nam"].ToString();
             DropDownList2.Visible = false;
             TextBox1.Visible = true;
             TextBox1.Text = dr["plac"].ToString();
             TextBox11.Text = dr["adrs"].ToString();
             TextBox12.Text = dr["phon1"].ToString();
             TextBox13.Text = dr["phon2"].ToString();

             RadioButtonList1.SelectedValue = dr["sarf"].ToString();
             TextBox16.Text = dr["distnace"].ToString();
             TextBox15.Text = dr["quan"].ToString();
             try
             {

                 DropDownList3.SelectedValue = dr["mnfz"].ToString();
             }
             catch
             { }
             DropDownList1.Text = "غير مسموح";
             DropDownList1.Enabled = false;
             Button1.Enabled = false;
             if (Session["x"].ToString() == "krtaa" && Session["z"].ToString() == "crtt")
             {
                 Button1.Enabled = true;
                 DropDownList1.Enabled = true;
             }

         } //while
     }    //if (dr.HasRows)
     else
     {
         TextBox10.Text = "";
         DropDownList2.Visible = false;
         TextBox1.Visible = false;
         DropDownList2.Text = "اختر منطقة";
         TextBox11.Text = "";
         TextBox12.Text = "";
         TextBox13.Text = "";
         Response.Write("<script>alert('سجل غير موجود')</script>");
         Button1.Enabled = true;
         DropDownList1.Enabled = true;
     }
     cmd.Clone();
     dr.Close();
     cl.cn.Close();*/


        void graptmp(string num, string phon)
        {

            cmd = new SqlCommand("select adrs,qunt,ghrpt,dat_hgz, CASE WHEN kind = 1 THEN 'كرته' WHEN kind = 2 THEN 'اشتراك' WHEN kind = 3 THEN 'رقم قومى' ELSE 'hh' END as kind, num,phon from koraptmp where (num=@num or phon=@phon) and (YEAR(dat_hgz)=year(getdate())and month(dat_hgz)>=month(getdate())-2) order by dat_hgz desc", cl.cn);





            //  cmd.Parameters.AddWithValue("@kind", kind);
            cmd.Parameters.AddWithValue("@num", num);
            cmd.Parameters.AddWithValue("@phon", phon);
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

        void grap(string num, string phon)
        {

            cl.cn.Open();
            cmd = new SqlCommand("select adrs,qunt,ghrpt,dat_hgz, CASE WHEN kind = 1 THEN 'كرته' WHEN kind = 2 THEN 'اشتراك' WHEN kind = 3 THEN 'رقم قومى' ELSE 'hh' END as kind, num,dat_endtw,phon from korap where (num=@num or phon=@phon) and (YEAR(dat_hgz)=year(getdate())and month(dat_hgz)>=month(getdate())-2) order by dat_hgz desc", cl.cn);
            cmd.Parameters.AddWithValue("@num", num);
            cmd.Parameters.AddWithValue("@phon", phon);

            //   cmd.Parameters.AddWithValue("@phon1", phon1);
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
            cmd.Clone();

            cl.cn.Close();

        }
        void AddToKomy()
        {
            /*   var komy = new komy();

               komy.kid = TextBox9.Text;
               komy.nam = TextBox10.Text;
               komy.plac = DropDownList2.Text;
               komy.adrs = TextBox11.Text;
               komy.phon1 = TextBox12.Text;
               komy.phon2 = TextBox13.Text;
               komy.stat = 1;

               komy.sarf = RadioButtonList1.SelectedValue;
               komy.distnace = TextBox16.Text;
               komy.quan = int.Parse(TextBox15.Text);
               komy.mnfz = DropDownList3.SelectedValue;

               komy.UserUpdate = Session["y"].ToString();
               komy.CenterId = int.Parse(Session["v"].ToString());
               komy.DateUpdate = DateTime.Now.Date;
               komy.TimeUpdate = DateTime.Now.TimeOfDay;
               _db.komies.Add(komy);
               _db.SaveChanges();*/
            cmd.Clone();
            cmd.Connection = cl.cn;
            cmd.CommandText = "insert into  komy(kid,nam,plac,adrs,phon1,phon2,stat,sarf,distnace,quan,mnfz,UserUpdate,CenterId,DateUpdate,TimeUpdate) Values(@kid,@nam,@plac,@adrs,@phon,@phon2,@stat,@s,@d,@q,@m,@userUpdate,@centerId,@DateUpdate,@timeUpdate)";
            cmd.Parameters.AddWithValue("@kid", TextBox9.Text);
            cmd.Parameters.AddWithValue("@nam", TextBox10.Text);
            cmd.Parameters.AddWithValue("@plac", DropDownList2.Text);
            cmd.Parameters.AddWithValue("@adrs", TextBox11.Text);
            cmd.Parameters.AddWithValue("@phon", TextBox12.Text);
            cmd.Parameters.AddWithValue("@phon2", TextBox13.Text);
            cmd.Parameters.AddWithValue("@stat", 1);

            cmd.Parameters.AddWithValue("@s", RadioButtonList1.SelectedValue);
            cmd.Parameters.AddWithValue("@d", TextBox16.Text);
            cmd.Parameters.AddWithValue("@q", TextBox15.Text);
            cmd.Parameters.AddWithValue("@m", DropDownList3.SelectedValue);

            cmd.Parameters.AddWithValue("@userUpdate", Session["y"].ToString());
            cmd.Parameters.AddWithValue("@centerId", int.Parse(Session["v"].ToString()));
            cmd.Parameters.AddWithValue("@DateUpdate", DateTime.Now.Date);
            cmd.Parameters.AddWithValue("@timeUpdate", DateTime.Now.TimeOfDay);
            cmd.ExecuteNonQuery();
        }
        void UpdateStateInKomy()
        {
            cmd.Connection = cl.cn;
            cmd.CommandText = "UPDATE [dbo].[komy] SET stat = 1,quan=@quan WHERE kid=@kid";
            cmd.Parameters.AddWithValue("@kid", TextBox9.Text);
            cmd.Parameters.AddWithValue("@quan", TextBox15.Text);

            cmd.ExecuteNonQuery();
        }
        void AddToKomyFrequent()
        {
            var komyFrequent = new komyFrequent();
            komyFrequent.kid = TextBox9.Text;
            komyFrequent.nam = TextBox10.Text;
            komyFrequent.plac = DropDownList2.Text;
            komyFrequent.adrs = TextBox11.Text;
            komyFrequent.phon1 = TextBox12.Text;
            komyFrequent.phon2 = TextBox13.Text;
            komyFrequent.stat = 1;

            komyFrequent.sarf = RadioButtonList1.SelectedValue;
            komyFrequent.distnace = TextBox16.Text;
            komyFrequent.quan = int.Parse(TextBox15.Text);
            komyFrequent.mnfz = DropDownList3.SelectedValue;

            komyFrequent.UserUpdate = Session["y"].ToString();
            komyFrequent.CenterId = int.Parse(Session["v"].ToString());
            komyFrequent.DateUpdate = DateTime.Now.Date;
            komyFrequent.TimeUpdate = DateTime.Now.TimeOfDay;
            _db.komyFrequents.Add(komyFrequent);
            _db.SaveChanges();
            /*  cl.cn.Close();
              cmd.Clone();
              cl.cn.Open();
              cmd.Connection = cl.cn;
              cmd.CommandText = "insert into  komyFrequent(kid,nam,plac,adrs,phon1,phon2,stat,sarf,distnace,quan,mnfz,UserUpdate,CenterId,DateUpdate,TimeUpdate) Values(@kid,@nam,@plac,@adrs,@phon1,@phon2,@stat,@s,@d,@q,@m,@userUpdate,@centerId,@DateUpdate,@timeUpdate)";
              cmd.Parameters.AddWithValue("@kid", TextBox9.Text);
              cmd.Parameters.AddWithValue("@nam", TextBox10.Text);
              cmd.Parameters.AddWithValue("@plac", DropDownList2.Text);
              cmd.Parameters.AddWithValue("@adrs", TextBox11.Text);
              cmd.Parameters.AddWithValue("@phon1", TextBox12.Text);
              cmd.Parameters.AddWithValue("@phon2", TextBox13.Text);
              cmd.Parameters.AddWithValue("@stat", 1);

              cmd.Parameters.AddWithValue("@s", RadioButtonList1.SelectedValue);
              cmd.Parameters.AddWithValue("@d", TextBox16.Text);
              cmd.Parameters.AddWithValue("@q", TextBox15.Text);
              cmd.Parameters.AddWithValue("@m", DropDownList3.SelectedValue);

              cmd.Parameters.AddWithValue("@userUpdate", Session["y"].ToString());
              cmd.Parameters.AddWithValue("@centerId", int.Parse(Session["v"].ToString()));
              cmd.Parameters.AddWithValue("@DateUpdate", DateTime.Now.Date);
              cmd.Parameters.AddWithValue("@timeUpdate", DateTime.Now.TimeOfDay);
              cmd.ExecuteNonQuery();*/
        }

        protected void Page_Load(object sender, EventArgs e)
        {
            if (Page.Request.UrlReferrer == null)
            {
                Response.Redirect("index.aspx");
            }
            /*    if (Convert.ToString(Session["z"]) != "crt" || Convert.ToString(Session["z"]) != "kom")
                {
                    Session.Abandon();
                    Response.Redirect("index.aspx");
                }*/
            if (Page.IsPostBack == false)
            {
                RadioButtonList1.SelectedValue = "غير متصل";
                TextBox9.Focus();
                if (Convert.ToString(Session["x"]) == "krtaa")
                {
                    TextBox15.Enabled = true;

                }
                else
                {
                    TextBox15.Enabled = false;

                }
                //   drop1();
                /* Label7.Text = Convert.ToString(Session["x"]);
                if (Page.PreviousPage != null)
                {
                    Label9.Text = ((Label)Page.PreviousPage.FindControl("Label2")).Text.ToString();//id
                    Label10.Text = ((Label)Page.PreviousPage.FindControl("Label3")).Text.ToString();//dep
                    Label11.Text = ((Label)Page.PreviousPage.FindControl("Label4")).Text.ToString();//name

                    
                }
                else
                {
                    Response.Redirect("index.aspx");
                }*/

            }

        }

        protected void Button1_Click(object sender, EventArgs e)
        {
            if (TextBox10.Text == "" || TextBox11.Text == "" || TextBox12.Text == "" || TextBox9.Text == "" || TextBox15.Text == "0")
            {
                Response.Write("<script>alert('من فضللك استوفي إدخال البيانات')</script>");
                return;
            }

            //    string sq = "select * from komy where kid=@id or phon1=@phon1";
            string sq = "select * from komy where kid=@id";
            cmd = new SqlCommand(sq, cl.cn);
            cmd.Parameters.AddWithValue("@id", TextBox9.Text);
        //    cmd.Parameters.AddWithValue("@phon1", TextBox12.Text);
            dr = cmd.ExecuteReader();
            if (!dr.HasRows)
            {
                dr.Close();
                AddToKomy();

                AddToKomyFrequent();
            }
            else
            {
                dr.Close();
                UpdateStateInKomy();
                AddToKomyFrequent();
            }

            Button1.Enabled = false;
            DropDownList2.Text = "اختر منطقة";
            TextBox10.Text = "";
            TextBox12.Text = "";
            TextBox13.Text = "";
            TextBox11.Text = "";
            TextBox9.Text = "";

            DropDownList1.Text = "حدد الصلاحية";

            TextBox15.Text = TextBox16.Text = "10";
            TextBox9.Focus();

        }

        protected void Button2_Click(object sender, EventArgs e)
        {
            btnEvent = 1;
            k = 3;
            n = TextBox9.Text;
            string phn;
            if (btnEvent == 2)
            {
                phn = txtphon.Text;
            }
            else
            { phn = TextBox12.Text; }
            veiwdata(TextBox9.Text, phn);
            if (contenio == 1) return;
            graptmp(TextBox9.Text, phn);
            grap(TextBox9.Text, phn);
            btnEvent = 0;
            // Button1.Enabled = true;
        }
        protected void Page_UnLoad(object sender, EventArgs e)
        {
            if (cl.cn.State == ConnectionState.Open)
            {
                cl.cn.Close();
            }
        }

        protected void Button7_Click(object sender, EventArgs e)
        {
            Response.Redirect("~/mnafth3.aspx");
        }

        protected void Button8_Click(object sender, EventArgs e)
        {
            Response.Redirect("~/hsabat.aspx");
        }

        protected void LinkButton1_Click(object sender, EventArgs e)
        {

        }

        protected void Button9_Click(object sender, EventArgs e)
        {

        }

        protected void TextBox9_TextChanged(object sender, EventArgs e)
        {

        }

        protected void Button10_Click(object sender, EventArgs e)
        {
            string sqlupdate= "UPDATE [dbo].[komy] SET nam=@nam,plac=@plac,adrs=@adrs,phon1=@phon1,phon2=@phon2,UserUpdate=@UserUpdate,CenterId=@CenterId,DateUpdate=@DateUpdate,TimeUpdate=@DateUpdate WHERE kid=@kid";
            cmd = new SqlCommand(sqlupdate, cl.cn);
            //cmd.Clone();
         //   cmd.Connection = cl.cn;
         //   cmd.CommandText = "UPDATE [dbo].[komy] SET nam=@nam,plac=@plac,adrs=@adrs,phon1=@phon1,phon2=@phon2,UserUpdate=@UserUpdate,CenterId=@CenterId,DateUpdate=@DateUpdate,TimeUpdate=@DateUpdate WHERE kid=@kid";
            cmd.Parameters.AddWithValue("@kid", TextBox9.Text);
            cmd.Parameters.AddWithValue("@nam", TextBox10.Text);
            cmd.Parameters.AddWithValue("@plac", TextBox1.Text);
            cmd.Parameters.AddWithValue("@adrs", TextBox11.Text);
            cmd.Parameters.AddWithValue("@phon1", TextBox12.Text);
            cmd.Parameters.AddWithValue("@phon2", TextBox13.Text);
            cmd.Parameters.AddWithValue("@userUpdate", Session["y"].ToString());
            cmd.Parameters.AddWithValue("@centerId", int.Parse(Session["v"].ToString()));
            cmd.Parameters.AddWithValue("@DateUpdate", DateTime.Now.Date);
            cmd.Parameters.AddWithValue("@timeUpdate", DateTime.Now.TimeOfDay);
            cmd.ExecuteNonQuery();
            cl.cn.Close();
        }

        protected void Button3_Click(object sender, EventArgs e)
        {
            btnEvent = 2;
            k = 3;
            n = TextBox9.Text;

            veiwdata(TextBox9.Text, txtphon.Text);
            graptmp(TextBox9.Text, txtphon.Text);
            grap(TextBox9.Text, txtphon.Text);
            btnEvent = 0;
        }
    }
}