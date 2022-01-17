using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace AGHRPA
{
    public partial class kaas : System.Web.UI.Page
    {
        aghrpaEntities1 db = new aghrpaEntities1();
        int tst=0;
      static  decimal MtrPrice,water, tnzemy, srf, nkl, medria, tax, frok, total;
        protected void Page_Load(object sender, EventArgs e)
        {
            if (Page.Request.UrlReferrer == null)
            {
                Response.Redirect("index.aspx");
            }
            if (Convert.ToString(Session["z"]) != "qaas")
            {
                Session.Abandon();
                Response.Redirect("index.aspx");
            }
            if (Page.IsPostBack == false)
            {

               /* drpcat.DataSource = db.QasCats.ToList();
                drpcat.DataValueField = "CatId";
                drpcat.DataTextField = "Cat";
                drpcat.DataBind();*/
                drpsection.DataSource = db.Sections.ToList();
                drpsection.DataValueField = "SecId";
                drpsection.DataTextField = "SecName";
                drpsection.DataBind();
                txtrdat.Text = DateTime.Now.ToString("d/M/yyyy");
            }
            
        }
        // protected void Page_UnLoad(object sender, EventArgs e)
        protected void page_PreRender(object sender, EventArgs e)
        {
            if (txtrid0.Text != "" && txtrdat.Text != "")
            {
                int id = int.Parse(txtrid0.Text);
                var cont = db.QuntRsrvd.Where(x => x.id == id && x.dat == txtrdat.Text && x.done == false).Count();
                if(cont>0)
                {
                var sum = db.QuntRsrvd.Where(x => x.id == id && x.dat == txtrdat.Text && x.done == false).Sum(x => x.num * x.qunt);
               
                txtrblncrcvd.Text = sum.ToString();
                    clc();
                }
                else
                {
                    txtrblncrcvd.Text = "0";
                    txtvlue.Text = "0";
                }
            }
        }
        protected void Button1_Click(object sender, EventArgs e)
        {
            decimal dstnc=0;
            var q1 = db.TarifaKass.Find(1);
            if (drpdstnc.SelectedValue == "1")
            { dstnc = decimal.Parse(q1.nkl.ToString()); }
            else
            {
                if (decimal.Parse(txtdstnc.Text) <= decimal.Parse(q1.nkl.ToString()))
                {
                    Response.Write("<script>alert('في حال خارج الكردون المسافة يجب ان تكون اكبر من ال 10')</script>");
                    return;
                }
                else
                { dstnc = decimal.Parse(txtdstnc.Text); }
            }
                var mxid = db.qaas.Max(x => x.id);
            int maxid = int.Parse(mxid.ToString())+1;
            //---------------------------get catid------------------------
            int secid = int.Parse(drpsection.SelectedValue);
            var sec = db.Sections.Find(secid);
            int catid = int.Parse(sec.CatId.ToString());
//------------------------------------------------------------
            qaas q = new qaas() {
                id = maxid,
                nam = txtname.Text,
                adrs = txtadrs.Text,
                CatId = catid,
                SecId=int.Parse(drpsection.SelectedValue),
                srf = drpsrf.SelectedItem.Text,
                krdon = drpdstnc.SelectedItem.Text,
                dstnc =dstnc ,
                blnc=double.Parse(txtblnc.Text),
                phon=txtphon.Text
                
            };
            db.qaas.Add(q);
            db.SaveChanges();
//---------------------------------------------------------------
            txtid.Text = "";
            txtname.Text = "";
            txtadrs.Text = "";
          //  drpcat.SelectedValue="1";
            drpsection.SelectedValue = "0";
            drpsrf.SelectedValue="0";
            drpdstnc.SelectedValue="0";
            txtphon.Text = "";
            txtdstnc.Text = "";
            txtblnc.Text = "";
            Label5.Visible = true;
            Label1.Visible = true;
            Label1.Text = maxid.ToString();
         
        }

        protected void LinkButton1_Click(object sender, EventArgs e)
        {
            MultiView1.ActiveViewIndex = 1;
        //    TextBox12.Visible = false;
           // cler();
            txtid.Enabled = true;
            txtname.Enabled = true;
            txtadrs.Enabled = true;
            Label1.Visible =false;
            Label5.Visible =false;
            Button1.Enabled = true;
            Button5.Enabled = false;
        }

        protected void LinkButton2_Click(object sender, EventArgs e)
        {
            MultiView1.ActiveViewIndex = 0;
        }
        /*
        protected void Button2_Click(object sender, EventArgs e)
        {

            var q = from p in db.qaas
                     select new { الكــود = p.id, الاســــم = p.nam,الفئة = p.QasCats.Cat,الكردون=p.krdon,المسافة=p.dstnc,حالةالصرف=p.srf,رصيدسابق=p.blnc  }; ;
            
            
            switch (DropDownList5.SelectedValue)
            {
                case "اسم العميل":
                    q = from p in db.qaas
                        where p.nam == TextBox10.Text
                        select new { الكــود = p.id, الاســــم = p.nam, الفئة = p.QasCats.Cat, الكردون = p.krdon, المسافة = p.dstnc, حالةالصرف = p.srf, رصيدسابق = p.blnc };
                    // n = 0;

                    break;
                case "متشابهات الاسم":
                    if (DropDownList6.SelectedItem.Text == "يبدأ بـ")
                    {
                         q = from p in db.qaas
                                where p.nam.StartsWith(TextBox10.Text)
                                select new { الكــود = p.id, الاســــم = p.nam, الفئة = p.QasCats.Cat, الكردون = p.krdon, المسافة = p.dstnc, حالةالصرف = p.srf, رصيدسابق = p.blnc };
                    }
                    else if (DropDownList6.SelectedItem.Text == "ينتهي بـ")
                    {
                        q = from p in db.qaas
                            where p.nam.EndsWith(TextBox10.Text)
                            select new { الكــود = p.id, الاســــم = p.nam, الفئة = p.QasCats.Cat, الكردون = p.krdon, المسافة = p.dstnc, حالةالصرف = p.srf, رصيدسابق = p.blnc };
                    }
                    else if (DropDownList6.SelectedItem.Text == "يحتوي علي")
                    {
                        q = from p in db.qaas
                            where p.nam.Contains(TextBox10.Text)
                            select new { الكــود = p.id, الاســــم = p.nam, الفئة = p.QasCats.Cat, الكردون = p.krdon, المسافة = p.dstnc, حالةالصرف = p.srf, رصيدسابق = p.blnc };
                    }
                    else
                    {
                        Label3.Visible = true;

                        Label3.Text = "حدد طريقة العرض";
                    }
                   // n = 0;

                    break;
                case "كود العميل":

                    int x=int.Parse(TextBox10.Text);
                    q = from p in db.qaas
                        where p.id==x
                        select new { الكــود = p.id, الاســــم = p.nam, الفئة = p.QasCats.Cat, الكردون = p.krdon, المسافة = p.dstnc, حالةالصرف = p.srf, رصيدسابق = p.blnc };
                    //  n = 0;

                    break;
               
                default:
                    Label3.Visible = true;

                    Label3.Text = "حدد طريقة العرض";
                    //n = 2;
                    break;

            }
     
            
            GridView1.DataSource = q.ToList();
            GridView1.DataBind();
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
                case "كود العميل":

                    DropDownList6.Visible = false;
                    break;
                
                default:
                    DropDownList6.Visible = false;
                    break;
            }
        }
        */
        protected void LinkButton3_Click(object sender, EventArgs e)
        {
            MultiView1.ActiveViewIndex = 2;
        }

        protected void LinkButton4_Click(object sender, EventArgs e)
        {
            // MultiView1.ActiveViewIndex = 3;
            Response.Redirect("MnsrfKas.aspx");
        }

        protected void btmdate_Click(object sender, EventArgs e)
        {
            /*  var q = from p in db.CoponsView
                     // Where(p => p.d > startDate && t.DATE < endDate)
                      where p.DatSrf ==TextBox10.Text
                      select new { ايصال = p.IdKzna, طلب = p.IdOp, كودالعميل = p.id, العميل = p.nam, الفئة = p.SecName, الحمولة = p.qunt, تاريخ_الحجز = p.DatHgz, تاريخ_الصرف = p.DatSrf }; ;
              grdmnsrf.DataSource = q.ToList();
              grdmnsrf.DataBind();*/
            string datfrom, datto;

            if (txtdatfrom.Text == "" && txtdateto.Text=="")
            {
                txtdatfrom.Text = DateTime.Now.ToShortDateString();
                txtdateto.Text = DateTime.Now.ToShortDateString();
            }

            Response.Redirect("~/mnsrfbydate.aspx?datfrom=" + txtdatfrom.Text + "&datto=" + txtdateto.Text + "");
        }

        protected void LinkButton5_Click(object sender, EventArgs e)
        {
            //  Response.Redirect("MoragetMonsrf.aspx");
            Response.Redirect("RservedCopons.aspx");
        }

        protected void LinkButton6_Click(object sender, EventArgs e)
        {
            // Response.Redirect("moragatahaly.aspx");
            Response.Redirect("ReservedAhaly.aspx");
        }

        protected void LinkButton7_Click(object sender, EventArgs e)
        {
            Response.Redirect("MnsrfAhaly.aspx");
        }
        protected void LinkButton8_Click(object sender, EventArgs e)
        {
            Response.Redirect("KazynaKasSerch.aspx");
        }
        protected void Button2_Click(object sender, EventArgs e)
        {
            ASPxGridViewExporter1.WritePdfToResponse();
        }

        protected void Button5_Click(object sender, EventArgs e)
        {

        }

        protected void Button8_Click(object sender, EventArgs e)
        {
            lblidop.Text = "";
            lblidop.Visible = false;
            int x = int.Parse(txtrid.Text);
            /* var q = from p in db.qaas
                     where p.id == x
                     select p;*/
            //   var q = db.qaas.First(p => p.id == x);
            //     var q = db.QassView.Find(x);
            var q = db.QassView.FirstOrDefault(p => p.id == x);
            if (q != null)
            {
                tst = 1;
                txtrid0.Text = q.id.ToString();
                txtrname.Text = q.nam;
                txtradrs.Text = q.adrs;
                txtrblnc.Text = q.blnc.ToString();
                txtrcat0.Text = q.CatId.ToString();
               // txtrcat.Text = q.QasCats.Cat;
               txtrcat.Text = q.SecName;
                txtrsrf.Text = q.srf;
                txtkrdon.Text = q.krdon;
                txtrdstnc.Text = q.dstnc.ToString();
             //     txtrdat.Text = DateTime.Now.ToString("dd/MM/yyy");
                Button11.Enabled = true;
                FillGrid();
            }
            else
            {
                tst = 0;
                txtrid0.Text = "";
                txtrname.Text ="";
                txtradrs.Text ="";
                txtrblnc.Text = "";
                txtrcat.Text = "";
                txtrsrf.Text = "";
                txtkrdon.Text = "";
                txtdstnc.Text = "";
                txtqnt.Text = "";
                txtrdat.Text = "";
                drpnkl.SelectedValue = "0";
                txtnum.Text = "";
                txtrblncrcvd.Text = "";
                txtvlue.Text = "";
                grdrcvd.Visible = false;
                 // txtrdat.Text = DateTime.Now.ToString("dd/mm/yyyy");
            }

           
        }

        protected void Button11_Click(object sender, EventArgs e)
        {

            // qaas q = new qaas()
            //  DateTime d= DateTime.Parse(txtrdat.Text.ToShortDateString());
try
            { 
            QuntRsrvd q = new QuntRsrvd()
            {
                id = int.Parse(txtrid0.Text),
                dat = txtrdat.Text,
                qunt = int.Parse(txtqnt.Text),
                num = int.Parse(txtnum.Text),
                done=false
  
            };
            db.QuntRsrvd.Add(q);
            db.SaveChanges();
            FillGrid();
            grdrcvd.Visible = true;
            clc();
                btnrcv.Enabled = true;
            }
catch
            {
                Response.Write("<script>alert('اختر العميل أولا')</script>");
            }
        }
        void FillGrid()
        {
            grdrcvd.DataBind();
            int id = int.Parse(txtrid0.Text);
           if( grdrcvd.Rows.Count>0)
            { 
            var sum = db.QuntRsrvd.Where(x => x.id == id && x.dat == txtrdat.Text && x.done==false).Sum(x => x.num * x.qunt);
           
             txtrblncrcvd.Text = sum.ToString(); 
            }
           else
            { 
                txtrblncrcvd.Text = "0";
            txtvlue.Text = "0";
            }
        }
        void clc()
        {
            double ftotal = 0;
            var q1 = db.TarifaKass.Find(1);
            var q2 = db.TarifaKass.Find(2);
            var q3 = db.TarifaKass.Find(3);
            var q4 = db.TarifaKass.Find(4);
            decimal frok ;
            frok = 0;
            tnzemy =decimal.Parse(q1.tnzemy.ToString()) * decimal.Parse(txtrblncrcvd.Text);
            //---------------------------------------لحساب سعر المتر و قيمة المياه و الصرف-------------
            if (txtrcat0.Text == "2")
            {
                MtrPrice = decimal.Parse(q1.water.ToString());
                water = decimal.Parse(q1.water.ToString()) * decimal.Parse(txtrblncrcvd.Text);
                if (txtrsrf.Text == "صرف")
                { srf = water * decimal.Parse(q1.srf.ToString()) / 100; }
                else
                { srf = 0; }
            }
            else if (txtrcat0.Text == "3")
            {
                MtrPrice = decimal.Parse(q2.water.ToString());
                water = decimal.Parse(q2.water.ToString()) * decimal.Parse(txtrblncrcvd.Text);
                if (txtrsrf.Text == "صرف")
                { srf = water * decimal.Parse(q2.srf.ToString()) / 100; }
                else
                { srf = 0; }
            }
            else if (txtrcat0.Text == "4")
            {
                MtrPrice = decimal.Parse(q3.water.ToString());
                water = decimal.Parse(q3.water.ToString()) * decimal.Parse(txtrblncrcvd.Text);
                if (txtrsrf.Text == "صرف")
                { srf = water * decimal.Parse(q3.srf.ToString()) / 100; }
                else
                { srf = 0; }
            }
            else if (txtrcat0.Text == "5")
            {
                MtrPrice = decimal.Parse(q4.water.ToString());
                water = decimal.Parse(q4.water.ToString()) * decimal.Parse(txtrblncrcvd.Text);
                if (txtrsrf.Text == "صرف")
                {
                    //srf = decimal.Parse(txtrblncrcvd.Text) * decimal.Parse(q4.srf.ToString()) ; 
                    srf = water * decimal.Parse(q4.srf.ToString()) / 100;
                    // frok = decimal.Parse(txtrblncrcvd.Text) * decimal.Parse(q3.srf.ToString());
                    if (drpnkl.SelectedValue == "1")
                    {
                        frok = decimal.Parse(q1.frok.ToString()) * decimal.Parse(txtrblncrcvd.Text); //قيمة الفروق=فروق أهالي بنقل الشركة وصرف* كمية المياه المحجوزة
                    }
                    else
                    {
                        frok = decimal.Parse(q3.frok.ToString()) * decimal.Parse(txtrblncrcvd.Text); //قيمة الفروق=فروق أهالي بنقل الشركة * كمية المياه المحجوزة
                    }
                }
                else
                { srf = 0;
                    //   frok = decimal.Parse(txtrblncrcvd.Text) * decimal.Parse(q4.srf.ToString());
                    if (drpnkl.SelectedValue == "1")
                    {
                        frok = decimal.Parse(q2.frok.ToString()) * decimal.Parse(txtrblncrcvd.Text); //قيمة الفروق=فروق أهالي بنقل الشركة دون صرف * كمية المياه المحجوزة
                    }
                    else
                    {
                        frok = decimal.Parse(q4.frok.ToString()) * decimal.Parse(txtrblncrcvd.Text); //قيمة الفروق=فروق أهالي بنقل خاص دون صرف * كمية المياه المحجوزة
                    }
                }
                
            }
            else
            {
                Response.Write("<script>alert('لم يتم حديد فئة العميل')</script>");
                return;
            }

            //-----------------------------------------// نقل الشركة------------------
            if (drpnkl.SelectedValue=="1") 
            {
                if (txtrcat0.Text != "5")//جميع الفئات ماعدا الأهالي
                {
                    if (txtkrdon.Text == "داخل الكردون")
                    { nkl = decimal.Parse(txtrblncrcvd.Text) * decimal.Parse(q1.nkl.ToString()) * decimal.Parse(q2.nkl.ToString());
                        //medria = decimal.Parse(q2.MsarifEdaria.ToString());
                    }
                    else
                    { nkl = decimal.Parse(txtrblncrcvd.Text) * decimal.Parse(txtrdstnc.Text) * decimal.Parse(q2.nkl.ToString()); }
                    medria = nkl * decimal.Parse(q1.MsarifEdaria.ToString()) / 100;
                }
                else //فئة الأهالي 
                {
                   
                     nkl = decimal.Parse(txtrblncrcvd.Text)  * decimal.Parse(q4.nkl.ToString());
                     medria = 0;
                    if (txtkrdon.Text == "خارج الكردون")
                    { //nkl = decimal.Parse(txtrblncrcvd.Text) * decimal.Parse(txtrdstnc.Text * decimal.Parse(q4.nkl.ToString());
                        decimal m=0;
                        m = (decimal.Parse(txtrblncrcvd.Text) * (decimal.Parse(txtrdstnc.Text) - decimal.Parse(q1.nkl.ToString())) * decimal.Parse(q3.nkl.ToString()));
                        nkl =nkl+m ;

                        medria = m * decimal.Parse(q1.MsarifEdaria.ToString()) / 100;

                    }
                    
                }
            }
            //----------------------------------------------//نقل خاص---------------------------------------------
            else if (drpnkl.SelectedValue=="2")
            {
                
                    nkl = 0;
                if (txtrcat0.Text != "5")//جميع الفئات ماعدا الأهالي
                {
                    medria = decimal.Parse(q2.MsarifEdaria.ToString()) * decimal.Parse(txtrblncrcvd.Text);
                }
                else
                {
                    medria = decimal.Parse(q2.MsarifEdaria.ToString()) * decimal.Parse(txtrblncrcvd.Text);
                }
            }
           else
            {
                Response.Write("<script>alert('حدد نوع النقل')</script>");
                return;
            }

            //------------------------------------------------------------
            if (txtrcat0.Text != "5")//جميع الفئات ماعدا الأهالي
            { tax = medria * decimal.Parse(q1.tax.ToString()) / 100; }
            else
            {
                if (drpnkl.SelectedValue == "1")
                {
                    if (txtkrdon.Text == "خارج الكردون")
                    {
                        tax = medria * decimal.Parse(q1.tax.ToString()) / 100;
                    }
                    else
                    {
                        tax = 0;
                    }
                }
                else
                {
                    tax = medria * decimal.Parse(q1.tax.ToString()) / 100;
                }
            }
          /*  if (drpnkl.SelectedValue == "1")
            {
                tax = 0;
            }*/
            total = water + tnzemy + srf + nkl + medria + tax + frok;

            if (txtrcat0.Text != "5")//جميع الفئات ماعدا الأهالي
            {
                 ftotal = arrou21(total);
            }
            else
            {
                if (txtkrdon.Text == "خارج الكردون")
                {
                    ftotal = arrou21(total);
                    frok = decimal.Parse(ftotal.ToString()) - total;
                }
                else
                {
                    ftotal = double.Parse(total.ToString());
                }
            }
            if (txtrcat0.Text != "5")//جميع الفئات ماعدا الأهالي
            { frok = decimal.Parse(ftotal.ToString()) - total; }
           /* else
            { frok = decimal.Parse(q3.MsarifEdaria.ToString()); }*/
                txtvlue.Text = ftotal.ToString();
            }

        double arrou21(decimal v)
        {
            var v1 = (Math.Ceiling(v / Convert.ToDecimal(1)));
            double v2 = 1 * Convert.ToDouble(v1);
            return v2;
        }
        double arrou(decimal v)
        {

            var v1 = (Math.Ceiling(v / Convert.ToDecimal(0.01)));
            double v2 = 0.01 * Convert.ToDouble(v1);
            return v2;
        }
        protected void Button10_Click(object sender, EventArgs e)
        {

        }

        protected void btnrcv_Click(object sender, EventArgs e)
        {
            if (int.Parse(txtvlue.Text) == 0)
            {
                return;
            }
            if (int.Parse(drppaykind.SelectedValue)==0)
            {
                return;
            }
            if (int.Parse(drppaykind.SelectedValue) == 2 && (txtnumorder.Text==string.Empty || txtbnk.Text==string.Empty))
            {
                Response.Write("<script>alert('يجب إدخال كل من اسم البنك و رقم الشيك')</script>");
                return;
            }
            var mxid = db.QassOpp.Max(x => x.IdOp);
            int maxid = int.Parse(mxid.ToString()) + 1;
            QassOpp q = new QassOpp()
            {
                IdOp=maxid,
                id = int.Parse(txtrid0.Text),
                dat= txtrdat.Text,
                tim = DateTime.Now.ToShortTimeString(),
                TransportType = int.Parse(drpnkl.SelectedValue),
                QntRsrvd = int.Parse(txtrblncrcvd.Text),
                pric =decimal.Parse( txtvlue.Text),
                EmpMnafth = Convert.ToString(Session["y"]),
                MtrPrice=MtrPrice,
                water =water,
                tnzemy=tnzemy,
                srf =srf,
                nkl=nkl,
                MEdaria=medria,
                tax=tax,
                frok=frok,
                kzna=false,
                kindpaystring=drppaykind.SelectedItem.Text,
                kindpaynum=int.Parse(drppaykind.SelectedValue),
                ordernum=txtnumorder.Text,
                datconvert=txtdatconvrt.Text,
                bankname=txtbnk.Text

            };
            db.QassOpp.Add(q);
            db.SaveChanges();
            int id = int.Parse(txtrid0.Text);
            var qr = db.QuntRsrvd.Where(p => p.id == id && p.dat==txtrdat.Text&&p.done==false).ToList();

            if (qr != null)
            {
                foreach (var i in qr)
                { 
                    i.IdOp = maxid;
                    i.done = true;
                }
             //   qr.ForEach(a => a.IdOp);
            }
            db.SaveChanges();
            lblidop.Visible = true;
            lblidop.Text ="تم الحفظ برقم "+ maxid.ToString();
            txtrid0.Text = "";
            txtrid.Text = "";
            txtrname.Text = "";
            txtrblnc.Text = "";
            txtrcat.Text = "";
            txtradrs.Text = "";
            txtrsrf.Text = "";
            txtkrdon.Text = "";
            txtrdstnc.Text = "";
            drpnkl.SelectedValue="0";
            txtrblncrcvd.Text = "";
            txtvlue.Text = "";
            txtnum.Text = "";
            txtqnt.Text = "";
            txtbnk.Text = "";
            txtnumorder.Text = "";
            txtdatconvrt.Text = "";
            grdrcvd.Visible = false;
            btnrcv.Enabled = false;
            Button11.Enabled = false;
            
        }
    }
}