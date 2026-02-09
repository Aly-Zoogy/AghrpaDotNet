using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Data;
using System.Data.SqlClient;
using System.Configuration;

namespace AGHRPA
{
    public partial class mnafth3 : System.Web.UI.Page
    {
        
        aghrpaEntities2 db = new aghrpaEntities2();
        static Class1 add = new Class1();
        SqlConnection cnn = add.cn;
        SqlDataReader dr;
        static int n;
        static int btn;
        void cler()
    {
        TextBox1.Text = "";
        TextBox2.Text = "";
        TextBox3.Text = "";
        TextBox4.Text = "";
        TextBox5.Text = "";
        TextBox6.Text = "";
        TextBox7.Text = "";
        TextBox8.Text = "";
        TextBox9.Text = "";
        DropDownList1.SelectedValue = "اختر منطقة";
       /* DropDownList2.Items.Add("أدخل الحصة");
        DropDownList2.Text = "أدخل الحصة";
        DropDownList3.Items.Add("أدخل العدد");
        DropDownList3.Text = "أدخل العدد";
        DropDownList4.Items.Add("حدد الحالة");
        DropDownList4.Text = "حدد الحالة";*/
        // Button1.Enabled = false;

    
    }
        void veiwdata(string sql, string id)
        {
            SqlCommand cmd = new SqlCommand(sql, cnn);
            cmd.Parameters.AddWithValue("@id", id);
            dr = cmd.ExecuteReader();
            if (dr.HasRows)
            {
                while (dr.Read())
                {
                    TextBox11.Text = dr["newid"].ToString();
                    TextBox1.Text = dr["krt_id"].ToString();
                    TextBox2.Text = dr["nam"].ToString();
                    TextBox3.Text = dr["k_id"].ToString();
                    TextBox12.Visible = true;
                    TextBox15.Text = dr["file_no"].ToString();
                    TextBox12.Text = dr["plac"].ToString();
                    TextBox4.Text = dr["adrs"].ToString();
                    TextBox5.Text = dr["phon1"].ToString();
                    TextBox6.Text = dr["phon2"].ToString();
                    DropDownList2.Text = dr["qunt"].ToString();
                    DropDownList3.Text = dr["num"].ToString();
                    TextBox7.Text = dr["dat_esh"].ToString();
                    TextBox8.Text = dr["n_esal"].ToString();
                    TextBox9.Text = dr["nmc_elec"].ToString();
                    TextBox16.Text = dr["file_no"].ToString();
                    TextBox15.Text = dr["distn"].ToString();
                   /* if (dr["stat"].ToString() == "1")
                    { DropDownList4.Text = "ساري"; }
                    else
                    { DropDownList4.Text = "غير ساري"; }*/
                    DropDownList4.Text = dr["stat"].ToString();
                    TextBox11.Enabled = false;
                    TextBox1.Enabled = false;
                 //   TextBox2.Enabled = false;
                    Label1.Visible = false;
                    Label5.Visible = false;
                    Button1.Enabled = false;
                    Button5.Enabled = true;

                }
            }
            else
            {
                TextBox11.Text = "";
                cler();
                Response.Write("<script>alert('سجل غير موجود')</script>");
            }

            cnn.Close();
        }
        void nm()
        {
            int s =int.Parse(Convert.ToString(Session["v"]));
          
            SqlCommand cmd2 = new SqlCommand("SELECT count(newid)FROM [carts2] where [CenterId]='" + s + "'", cnn);
            Label1.Text = cmd2.ExecuteScalar().ToString();
            if(Label1.Text != 0.ToString())
            {
                SqlCommand cmd = new SqlCommand("SELECT max(newid)FROM [carts2] where [CenterId]='" + s + "'", cnn);
                 int n = int.Parse(cmd.ExecuteScalar().ToString());
                TextBox11.Text = (n + 1).ToString();
            }
            else
            {
                TextBox11.Text = 1.ToString();
            }
            TextBox11.Enabled = false;
        }
        protected void Page_Load(object sender, EventArgs e)
        {
            if (Page.Request.UrlReferrer == null)
            {
                Response.Redirect("index.aspx");
            }
            if (Session["z"] == null)
            {
                Session.Abandon();
                Response.Redirect("index.aspx");
            }
            if (Page.IsPostBack == false)
            {
                TextBox7.Text = DateTime.Now.Date.ToString("dd/MM/yyyy");
                // MultiView1.ActiveViewIndex = 0;
            }
            if (cnn.State == ConnectionState.Closed)
            {
                cnn.Open();

            }
            TextBox7.Text = btn.ToString();
            
                TextBox7.Text = DateTime.Now.ToShortDateString();
                nm();
            if (Convert.ToString(Session["x"]) == "krtaa")
            {
                TextBox2.Enabled = true;
                TextBox4.Enabled = true;
                DropDownList2.Enabled = true;
                DropDownList3.Enabled = true;
            }
            else
            {
                TextBox2.Enabled =false;
                TextBox4.Enabled =false;
                DropDownList2.Enabled = false;
                DropDownList3.Enabled = false;
            }

        }

        protected void LinkButton2_Click(object sender, EventArgs e)
        {
            MultiView1.ActiveViewIndex = 0;
            if (Convert.ToString(Session["x"]) == "krtaa")
            {
                TextBox2.Enabled = true;
                TextBox4.Enabled = true;
            }
            else
            {
                TextBox2.Enabled = false;
                TextBox4.Enabled = false;
            }
        }

        protected void LinkButton1_Click1(object sender, EventArgs e)
        {
           
        //    if (Convert.ToString(Session["x"]) == "krtaa" || Convert.ToString(Session["x"]) == "krtaa2")

         //   {
                MultiView1.ActiveViewIndex = 1;
            TextBox12.Visible = false;
            cler();
            TextBox11.Enabled = true;
            TextBox1.Enabled = true;
            TextBox2.Enabled = true;
            TextBox4.Enabled = true;
            Label1.Visible = true;
            Label5.Visible = true;
            Button1.Enabled = true;
            Button5.Enabled = false;
      //  }
        }

        protected void Button1_Click1(object sender, EventArgs e)
        {
            
           /* SqlCommand cmd = new SqlCommand("SELECT count(nmc_elec)FROM [carts2] where nmc_elec='" + TextBox9.Text + "'", cnn);
            int c = int.Parse(cmd.ExecuteScalar().ToString());
            if (c > 0)
            {
                Response.Write("<script>alert('لا يمكن الحفظ لتكرار رقم العداد ')</script>");
            }
            else
            {*/
                add.Add_cart(int.Parse(TextBox11.Text),int.Parse(TextBox1.Text), TextBox2.Text, TextBox3.Text, DropDownList1.Text, TextBox4.Text, TextBox5.Text, TextBox6.Text, int.Parse(DropDownList2.Text), int.Parse(DropDownList3.Text), TextBox7.Text, TextBox8.Text, TextBox9.Text, DropDownList4.SelectedValue.ToString(), Session["y"].ToString(),int.Parse(Session["v"].ToString()),TextBox16.Text,int.Parse(TextBox15.Text));
            cart_hist c = new cart_hist();
            c.new_id = int.Parse(TextBox11.Text);
            c.cart_no = TextBox8.Text;
            c.date = DateTime.Now.Date;
            c.username = Session["y"].ToString();
            db.cart_hist.Add(c);
            db.SaveChanges();

            cler();
              //  Button1.Enabled = false;
                Response.Write("<script>alert('تم الحفظ')</script>");
                cnn.Open();
                nm();
                cnn.Close();
           // }
        }

        protected void Button2_Click(object sender, EventArgs e)
        {
            Boolean IsNumberOfCarta = false;
            string sql="";
            switch (DropDownList5.SelectedValue)
            {
                case "اسم العميل":
                    sql = "SELECT newid as 'الرقم الالي',krt_id as 'رقم الكرتة',nam as 'الاسم',k_id as 'الرقم الطلب',adrs as 'العنوان',qunt as 'الحصة المقررة شهريا',num as 'عدد مرات صرف الحصة',nmc_elec as 'رقم شاسيه عداد الكهرباء',stat as 'حالة العميل' FROM [carts2] where nam=@param";
                    n = 0;
                   
                    break;
                case "متشابهات الاسم":
                    if (DropDownList6.SelectedItem.Text == "يبدأ بـ")
                    {
                        sql = "SELECT newid as 'الرقم الالي',krt_id as 'رقم الكرتة',nam as 'الاسم',k_id as 'الرقم الطلب',adrs as 'العنوان',qunt as 'الحصة المقررة شهريا',num as 'عدد مرات صرف الحصة',nmc_elec as 'رقم شاسيه عداد الكهرباء',stat as 'حالة العميل' FROM [carts2] where nam like '" + TextBox10.Text + "%\' ";
                    }
                    else if (DropDownList6.SelectedItem.Text == "ينتهي بـ")
                    {
                        sql = "SELECT newid as 'الرقم الالي',krt_id as 'رقم الكرتة',nam as 'الاسم',k_id as 'الرقم الطلب',adrs as 'العنوان',qunt as 'الحصة المقررة شهريا',num as 'عدد مرات صرف الحصة',nmc_elec as 'رقم شاسيه عداد الكهرباء',stat as 'حالة العميل' FROM [carts2] where nam like \'%" + TextBox10.Text + "'";
                    }
                    else if (DropDownList6.SelectedItem.Text == "يحتوي علي")
                    {
                        sql = "SELECT newid as 'الرقم الالي',krt_id as 'رقم الكرتة',nam as 'الاسم',k_id as 'الرقم الطلب',adrs as 'العنوان',qunt as 'الحصة المقررة شهريا',num as 'عدد مرات صرف الحصة',nmc_elec as 'رقم شاسيه عداد الكهرباء',stat as 'حالة العميل' FROM [carts2] where nam like \'%" + TextBox10.Text + "%\'";
                    }
                    else
                    {
                        Label3.Visible = true;

                        Label3.Text = "حدد طريقة العرض";
                    }
                        n = 0;
                
                    break;
                case "رقم الكارتة":

                    sql = "SELECT newid as 'الرقم الالي',krt_id  as 'رقم الكرتة',nam as 'الاسم',k_id as 'الرقم الطلب',adrs as 'العنوان',qunt as 'الحصة المقررة شهريا',num as 'عدد مرات صرف الحصة',nmc_elec as 'رقم شاسيه عداد الكهرباء',stat as 'حالة العميل' FROM [carts2] where krt_id=@param";
                    n = 0;
                 
                    break;
                case "الرقم الألي":

                    sql = "SELECT * FROM carts2 where newid=@id";
                    n = 1;
                    IsNumberOfCarta = true;


                    break;
                case "الرقم الطلب":
                    sql = "SELECT newid as 'الرقم الالي',krt_id  as 'رقم الكرتة',nam as 'الاسم',k_id as 'الرقم الطلب',adrs as 'العنوان',qunt as 'الحصة المقررة شهريا',num as 'عدد مرات صرف الحصة',nmc_elec as 'رقم شاسيه عداد الكهرباء',stat as 'حالة العميل' FROM [carts2] where k_id=@param";
                    n = 0;
                 
                    break;
                case "رقم شاسيه عداد الكهرباء":
                    sql = "SELECT newid as 'الرقم الالي',krt_id  as 'رقم الكرتة',nam as 'الاسم',k_id as 'الرقم الطلب',adrs as 'العنوان',qunt as 'الحصة المقررة شهريا',num as 'عدد مرات صرف الحصة',nmc_elec as 'رقم شاسيه عداد الكهرباء',stat as 'حالة العميل' FROM [carts2] where nmc_elec=@param";
                    n = 0;
                 
                    break;
                default:
                    Label3.Visible=true;
                
                    Label3.Text = "حدد طريقة العرض";
                    n = 2;
                    break;

            }
            SqlCommand cmd = new SqlCommand(sql,cnn);
           
             cmd.Parameters.AddWithValue("@param",TextBox10.Text);
          
           
            if (n == 0)
            {
                MultiView1.ActiveViewIndex = 0;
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
            }
            else if (n == 1)
            {
                MultiView1.ActiveViewIndex = 1;
                veiwdata(sql,TextBox10.Text);
                btn = int.Parse(TextBox10.Text);
            }
            else
            {
                Label3.Visible = true;
                Label3.Text = "حدد طريقة العرض";
            }
            if (IsNumberOfCarta)
            { ShowHistory(); }
            cnn.Close();
           
        }
void ShowHistory()
        {
          int  k = 1;
            
            
            
            graptmp(k, TextBox10.Text);
            grap(k, TextBox10.Text);
           
        }
        void graptmp(int kind, string num)
        {
            cnn.Open();
            // SqlCommand cmd = new SqlCommand("select nam,qunt,ghrpt,dat_hgz from koraptmp where (MONTH (CONVERT(DATE,dat_hgz,103))= MONTH(getdate()) or MONTH(CONVERT(DATE,dat_hgz,103))= MONTH(getdate())-1) and kind=@kind and num=@num", cnn);
            SqlCommand cmd = new SqlCommand("select adrs,qunt,ghrpt,dat_hgz, CASE WHEN kind = 1 THEN 'كرته' WHEN kind = 2 THEN 'اشتراك' WHEN kind = 3 THEN 'رقم قومى' ELSE 'hh' END as kind, num,phon from koraptmp where (YEAR(dat_hgz)=year(getdate())and month(dat_hgz)>=month(getdate())-2) and kind=@kind and num=@num", cnn);
            cmd.Parameters.AddWithValue("@kind", kind);
            cmd.Parameters.AddWithValue("@num", num);
            DataTable dt = new DataTable();
            dt.Load(cmd.ExecuteReader());
            int x = dt.Rows.Count;
            if (x > 0)
            {
                GridView3.Visible = true;
                GridView3.DataSource = dt;
                GridView3.DataBind();
            }
            else
            {
                GridView3.Visible = false;
            }
            cnn.Close();
        }

        void grap(int kind, string num)
        {
            cnn.Open();
                       //   SqlCommand cmd = new SqlCommand("select nam,qunt,ghrpt,dat_hgz,dat_endtw from korap where (MONTH (CONVERT(DATE,dat_hgz,103))= MONTH(getdate()) or MONTH(CONVERT(DATE,dat_hgz,103))= MONTH(getdate())-1) and kind=@kind and num=@num", cnn);
            SqlCommand cmd = new SqlCommand("select adrs,qunt,ghrpt,dat_hgz, CASE WHEN kind = 1 THEN 'كرته' WHEN kind = 2 THEN 'اشتراك' WHEN kind = 3 THEN 'رقم قومى' ELSE 'hh' END as kind, num,dat_endtw,phon from korap where (YEAR(dat_hgz)=year(getdate())and month(dat_hgz)>=month(getdate())-2) and kind=@kind and num=@num order by dat_hgz desc", cnn);
            cmd.Parameters.AddWithValue("@kind", kind);
            cmd.Parameters.AddWithValue("@num", num);
            DataTable dt = new DataTable();
            dt.Load(cmd.ExecuteReader());
            int x = dt.Rows.Count;
            if (x > 0)
            {
                GridView4.Visible = true;
                GridView4.DataSource = dt;
                GridView4.DataBind();
            }
            else
            {
                GridView4.Visible = false;
            }
            cnn.Close();

        }
        protected void Button3_Click(object sender, EventArgs e)
        {
            string sql = "UPDATE [aghrpa].[dbo].[carts2]SET [stat]=@stat where [stat]!='2013'";
            SqlCommand cmd = new SqlCommand(sql, cnn);
            cmd.Parameters.AddWithValue("@stat", TextBox10.Text);
            
                cmd.ExecuteNonQuery();
        }

        protected void Button5_Click(object sender, EventArgs e)
        {
           // CrtUpdated();


           Boolean b = CheckBox1.Checked;
            if (DropDownList1.SelectedItem.Text == "اختر منطقة")
            {
                int x = int.Parse(TextBox10.Text);
                var ch1 = db.carts2.FirstOrDefault(i => i.newid == x);
                if(ch1!=null)
                {
                    
                    CartsUpdated c = new CartsUpdated();
                    c.nam = ch1.nam;
                    c.k_id =  ch1.k_id; 
                    c.plac  =ch1.plac ;
                    c.adrs= ch1.adrs ;
                    c.phon1 =ch1.phon1 ;
                    c.phon2 =ch1.phon2 ;
                    c.qunt =ch1.qunt ;
                    c.num =ch1.num;
                    c.n_esal =ch1.n_esal ;
                    c.nmc_elec= ch1.nmc_elec ;
                    c.stat =ch1.stat ;
                    c.allow =ch1.allow ;
                    c.newid = ch1.newid;
                    c.krt_id = ch1.krt_id;
                    c.UserUpdate =Session["y"].ToString();
                   c.TimeUpdate =DateTime.Now.TimeOfDay;
                    c.DateUpdate = DateTime.Now.Date;
                    
                    db.CartsUpdateds.Add(c);
                    db.SaveChanges();
                    try
                    {
                        ch1.distn = int.Parse(TextBox15.Text);
                    }
                    catch
                    {

                    }

                    if(Session["w"]!=null)
                    {
                        if (Session["w"].ToString() == "4079")
                            ch1.nam =TextBox2.Text;
                    }
                    ch1.file_no = TextBox16.Text;
                    ch1.k_id = TextBox3.Text;
                    ch1.plac= TextBox12.Text;
                    ch1.adrs= TextBox4.Text;
                    ch1.phon1 = TextBox5.Text;
                    ch1.phon2= TextBox6.Text;
                    ch1.qunt= short.Parse(DropDownList2.SelectedValue);
                    ch1.num= short.Parse(DropDownList3.SelectedItem.Text);
                    ch1.n_esal = TextBox8.Text;
                    ch1.nmc_elec= TextBox9.Text;
                    ch1.stat= DropDownList4.Text;
                    ch1.allow= CheckBox1.Checked;

                   
                    db.SaveChanges();
                }

              
            }
            else
            {
                int x = int.Parse(TextBox10.Text);
                var ch1 = db.carts2.FirstOrDefault(i => i.newid == x);
                if (ch1 != null)
                {
                    CartsUpdated c = new CartsUpdated();
                    c.nam = ch1.nam;
                    c.k_id = ch1.k_id;
                    c.plac = ch1.plac;
                    c.adrs = ch1.adrs;
                    c.phon1 = ch1.phon1;
                    c.phon2 = ch1.phon2;
                    c.qunt = ch1.qunt;
                    c.num = ch1.num;
                    c.n_esal = ch1.n_esal;
                    c.nmc_elec = ch1.nmc_elec;
                    c.stat = ch1.stat;
                    c.allow = ch1.allow;
                    c.newid = ch1.newid;
                    c.krt_id = ch1.krt_id;
                    c.UserUpdate = Session["y"].ToString();
                    c.TimeUpdate = DateTime.Now.TimeOfDay;
                    c.DateUpdate = DateTime.Now.Date;

                    db.CartsUpdateds.Add(c);
                    db.SaveChanges();

                    ch1.distn = int.Parse(TextBox15.Text);
                    ch1.file_no = TextBox16.Text;
                   
                    ch1.k_id = TextBox3.Text;
                    ch1.plac = DropDownList1.SelectedItem.Text;
                    ch1.adrs = TextBox4.Text;
                    ch1.phon1 = TextBox5.Text;
                    ch1.phon2 = TextBox6.Text;
                    ch1.qunt = short.Parse(DropDownList2.SelectedValue);
                    ch1.num = short.Parse(DropDownList3.SelectedItem.Text);
                    ch1.n_esal = TextBox8.Text;
                    ch1.nmc_elec = TextBox9.Text;
                    ch1.stat = DropDownList4.Text;
                    ch1.allow = CheckBox1.Checked;
                    ch1.file_no = TextBox16.Text;
                   
                    db.SaveChanges();
                }
                //   add.edtcart(TextBox3.Text, DropDownList1.SelectedItem.Text, TextBox4.Text, TextBox5.Text, TextBox6.Text, int.Parse(DropDownList2.Text), int.Parse(DropDownList3.Text), TextBox8.Text, TextBox9.Text, DropDownList4.Text, btn, CheckBox1.Checked);
            }
            cler();
            Button5.Enabled = false;
            MultiView1.ActiveViewIndex = 0;
            Response.Write("<script>alert('تم التعديل')</script>");
           
        }
        void CrtUpdated()
        {
            // TimeSpan t = TimeSpan.Parse(DateTime.Now.ToShortTimeString());
            //int x = int.Parse(TextBox1.Text);
            int x = btn;
            var d = db.carts2.FirstOrDefault(c => c.newid == x);
            if (d != null)
            {
                add.AddCartsUpdated(d.newid,int.Parse(d.krt_id.ToString()), d.nam, d.k_id, d.plac, d.adrs, d.phon1, d.phon2, int.Parse(d.qunt.ToString()), int.Parse(d.num.ToString()), d.dat_esh, d.n_esal, d.nmc_elec, d.stat,Boolean.Parse(d.allow.ToString()), Convert.ToString(Session["y"]), DateTime.Parse(DateTime.Now.ToShortDateString()), DateTime.Parse(DateTime.Now.ToShortTimeString()));
                /* CartsUpdated u = new CartsUpdated()
                {
                    newid = d.newid,
                    krt_id = d.krt_id,
                    nam = d.nam,
                    k_id = d.k_id,
                    plac = d.plac,
                    adrs = d.adrs,
                    phon1 = d.phon1,
                    phon2 = d.phon2,
                    qunt = d.qunt,
                    num = d.num,
                    dat_esh = d.dat_esh,
                    n_esal = d.n_esal,
                    nmc_elec = d.nmc_elec,
                    stat = d.stat,
                    allow = d.allow,
                    UserUpdate = Convert.ToString(Session["y"]),
                    CenterId = d.CenterId,
                    DateUpdate =DateTime.Parse(DateTime.Now.ToShortDateString()),
                    TimeUpdate =DateTime.Parse(DateTime.Now.ToShortTimeString())

            };


                db.CartsUpdated.Add(u);
                db.SaveChanges();*/
            }
        }
        protected void Page_UnLoad(object sender, EventArgs e)
        {
            if (cnn.State == ConnectionState.Open)
            {
                cnn.Close();
            }
        }

        protected void GridView1_SelectedIndexChanged(object sender, EventArgs e)
        {

        }

        protected void DropDownList5_SelectedIndexChanged(object sender, EventArgs e)
        {
            switch (DropDownList5.SelectedValue)
            {
                case "اسم العميل":
                    DropDownList6.Visible = false;
                    break;
                case "متشابهات الاسم":
                    DropDownList6.Visible = true;
                    break;
                case "رقم الكارتة":

                    DropDownList6.Visible = false;
                    break;
                case "الرقم الألي":
                    DropDownList6.Visible = false;
                    break;
                case "الرقم الطلب":
                    DropDownList6.Visible = false;
                    break;
                case "رقم شاسيه عداد الكهرباء":
                    DropDownList6.Visible = false;
                    break;
                default:
                    DropDownList6.Visible = false;
                    break;
            }

        }

        protected void DropDownList6_SelectedIndexChanged(object sender, EventArgs e)
        {

          
        }

        protected void Button6_Click(object sender, EventArgs e)
        {
            cart_hist c = new cart_hist();
            c.new_id = int.Parse(TextBox13.Text);
            c.cart_no = TextBox14.Text;
            c.date = DateTime.Now.Date;
            c.username = Session["y"].ToString();
            db.cart_hist.Add(c);
            db.SaveChanges();
            TextBox13.Text = TextBox14.Text = "";
        }

        protected void TextBox13_TextChanged(object sender, EventArgs e)
        {
            SqlDataSource3.DataBind();
            GridView2.DataBind();
        }

        protected void LinkButton3_Click(object sender, EventArgs e)
        {
            MultiView1.ActiveViewIndex = 2;
        }

        protected void Button7_Click(object sender, EventArgs e)
        {
            Response.Redirect("~/hsabat.aspx");
        }

        protected void Button8_Click(object sender, EventArgs e)
        {
            Response.Redirect("~/komy.aspx");
        }

        protected void Button9_Click(object sender, EventArgs e)
        {
            Response.Redirect("~/mnafth3.aspx");
        }
    }
}
 