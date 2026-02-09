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
        aghrpaEntities2 db = new aghrpaEntities2();
        int tst = 0;
        static decimal MtrPrice, water, tnzemy, srf, nkl, medria, tax, frok, total;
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
                if (Convert.ToString(Session["z"]) == "qaas" && Convert.ToString(Session["x"]) == "qaass")
                {
                    Button3.Enabled = true;
                    Button5.Enabled = true;
                    txtfinid.Enabled = true;
                }
                else
                {
                    Button3.Enabled = false;
                    Button5.Enabled = false;
                    txtfinid.Enabled = false;
                }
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
                var cont = db.QuntRsrvds.Where(x => x.id == id && x.dat == txtrdat.Text && x.done == false).Count();
                if (cont > 0)
                {
                    var sum = db.QuntRsrvds.Where(x => x.id == id && x.dat == txtrdat.Text && x.done == false).Sum(x => x.num * x.qunt);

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
            decimal dstnc = 0;
            var q1 = db.TarifaKasses.Find(1);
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
            int maxid = int.Parse(mxid.ToString()) + 1;
            //---------------------------get catid------------------------
            int secid = int.Parse(drpsection.SelectedValue);
            var sec = db.Sections.Find(secid);
            int catid = int.Parse(sec.CatId.ToString());
            //------------------------------------------------------------
            qaa q = new qaa() {
                id = maxid,
                nam = txtname.Text,
                adrs = txtadrs.Text,
                CatId = catid,
                SecId = int.Parse(drpsection.SelectedValue),
                srf = drpsrf.SelectedItem.Text,
                krdon = drpdstnc.SelectedItem.Text,
                dstnc = dstnc,
                blnc = double.Parse(txtblnc.Text),
                phon = txtphon.Text

            };
            db.qaas.Add(q);
            db.SaveChanges();
            //---------------------------------------------------------------
            ClearData();
            Label5.Visible = true;
            Label1.Visible = true;
            Label1.Text = maxid.ToString();

        }
        void ClearData()
        {
            txtid.Text = "";
            txtname.Text = "";
            txtadrs.Text = "";
            //  drpcat.SelectedValue="1";
            drpsection.SelectedValue = "0";
            drpsrf.SelectedValue = "0";
            drpdstnc.SelectedValue = "0";
            txtphon.Text = "";
            txtdstnc.Text = "";
            txtblnc.Text = "";
        }
        protected void LinkButton1_Click(object sender, EventArgs e)
        {
            MultiView1.ActiveViewIndex = 1;
            //    TextBox12.Visible = false;
            // cler();
            txtid.Enabled = true;
            txtname.Enabled = true;
            txtadrs.Enabled = true;
            Label1.Visible = false;
            Label5.Visible = false;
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

            if (txtdatfrom.Text == "" && txtdateto.Text == "")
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
            MultiView1.ActiveViewIndex = 4;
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

            int id = int.Parse(txtid.Text);
            qaa q = db.qaas.Find(id);
            if (q != null)
            { try
                {
                    EditIngInqaa ed = new EditIngInqaa();
                    ed.IdQaas = q.id;
                    ed.nam = q.nam;
                    ed.adrs = q.adrs;
                    ed.CatId = q.CatId;
                    ed.SecId = q.SecId;
                    ed.srf = q.srf;
                    ed.krdon = q.krdon;
                    ed.dstnc = q.dstnc;
                    ed.blnc = q.blnc;
                    ed.phon = q.phon;
                    ed.CreatedBy = Convert.ToString(Session["y"]);
                    ed.DateOfCreate = DateTime.Now;
                    db.EditIngInqaas.Add(ed);
                    q.nam = txtname.Text;
                    q.adrs = txtadrs.Text;
                    q.CatId = GetCatId(int.Parse(drpsection.SelectedValue));
                    q.SecId = int.Parse(drpsection.SelectedValue);
                    q.srf = drpsrf.SelectedItem.Text;
                    q.krdon = drpdstnc.SelectedItem.Text;
                    q.dstnc = decimal.Parse(txtdstnc.Text);
                    q.phon = txtphon.Text;
                    db.SaveChanges();
                    ClearData();
                }

                catch (Exception)
                {

                    throw;
                }
            }
            else
            {

            }
        }
        private int GetCatId(int secid)
        {
            // int secid = int.Parse(drpsection.SelectedValue);
            var sec = db.Sections.Find(secid);
            return int.Parse(sec.CatId.ToString());

        }
        protected void Button12_Click(object sender, EventArgs e)
        {
            string dat, kor;
            if (TextBox2.Text == "")
            {
                TextBox2.Text = DateTime.Now.ToShortDateString();
            }
            //  Response.Redirect("~/wtrmn.aspx?dat=" + TextBox2.Text + "&kor=" + DropDownList2.Text + "");
            Response.Redirect("~/rep_home_done.aspx?d=" + TextBox2.Text + "&k=" + DropDownList2.Text + "");

        }

        protected void LinkButton9_Click(object sender, EventArgs e)
        {
            Response.Redirect("MnsrfAhaly.aspx");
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
            var q = db.QassViews.FirstOrDefault(p => p.id == x);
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
                txtrname.Text = "";
                txtradrs.Text = "";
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

        protected void Button3_Click(object sender, EventArgs e)
        {
            Button5.Enabled = true;
            int id = int.Parse(txtfinid.Text);
            var rec = db.qaas.Find(id);
            if (rec != null)
            {

                txtid.Text = rec.id.ToString();
                txtname.Text = rec.nam;
                txtadrs.Text = rec.adrs;
                drpsection.SelectedValue = rec.SecId.ToString();
                drpsrf.SelectedItem.Text = rec.srf;
                drpdstnc.SelectedItem.Text = rec.krdon;
                txtdstnc.Text = rec.dstnc.ToString();
                txtblnc.Text = rec.blnc.ToString();
                txtphon.Text = rec.phon;
            }
            else
            {
                ClearData();
            }
        }

        protected void LinkButton10_Click(object sender, EventArgs e)
        {
            Response.Redirect("ReviewMnsrfAhaly.aspx");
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
                    done = false

                };
                db.QuntRsrvds.Add(q);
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
            if (grdrcvd.Rows.Count > 0)
            {
                var sum = db.QuntRsrvds.Where(x => x.id == id && x.dat == txtrdat.Text && x.done == false).Sum(x => x.num * x.qunt);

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
            var q1 = db.TarifaKasses.Find(1);
            var q2 = db.TarifaKasses.Find(2);
            var q3 = db.TarifaKasses.Find(3);
            var q4 = db.TarifaKasses.Find(4);
            var q5 = db.TarifaKasses.Find(7);
            var q6 = db.TarifaKasses.Find(8);
            var q7 = db.TarifaKasses.Find(9);
            decimal frok;
            frok = 0;
            tnzemy = decimal.Parse(q1.tnzemy.ToString()) * decimal.Parse(txtrblncrcvd.Text);
            //-----------------------------------------لحساب سعر المتر و قيمة المياه و الصرف-------------
            if (txtrcat0.Text == "2")
            {
                MtrPrice = decimal.Parse(q1.water.ToString());
                water = decimal.Parse(q1.water.ToString()) * decimal.Parse(txtrblncrcvd.Text);
                if (txtrsrf.Text == "صرف")
                {// srf = water * decimal.Parse(q1.srf.ToString()) / 100;
                    srf = decimal.Parse(txtrblncrcvd.Text) * decimal.Parse(q6.srf.ToString()) * decimal.Parse(q7.srf.ToString()) / 100;
                }
                else
                { srf = 0; }
            }
            else if (txtrcat0.Text == "3")
            {
                MtrPrice = decimal.Parse(q2.water.ToString());
                water = decimal.Parse(q2.water.ToString()) * decimal.Parse(txtrblncrcvd.Text);
                if (txtrsrf.Text == "صرف")
                { //srf = water * decimal.Parse(q2.srf.ToString()) / 100;
                    srf = decimal.Parse(txtrblncrcvd.Text) * decimal.Parse(q6.srf.ToString()) * decimal.Parse(q7.srf.ToString()) / 100;
                }
                else
                { srf = 0; }
            }
            else if (txtrcat0.Text == "4")
            {
                MtrPrice = decimal.Parse(q3.water.ToString());
                water = decimal.Parse(q3.water.ToString()) * decimal.Parse(txtrblncrcvd.Text);
                if (txtrsrf.Text == "صرف")
                { //srf = water * decimal.Parse(q3.srf.ToString()) / 100;
                    srf = decimal.Parse(txtrblncrcvd.Text) * decimal.Parse(q6.srf.ToString()) * decimal.Parse(q7.srf.ToString()) / 100;
                }
                else
                { srf = 0; }
            }
            else if (txtrcat0.Text == "6" && drpnkl.SelectedValue == "2")
            {
                MtrPrice = decimal.Parse(q5.water.ToString());
                water = decimal.Parse(q5.water.ToString()) * decimal.Parse(txtrblncrcvd.Text);

            }
            else if (txtrcat0.Text == "7") //مياه عكره
            {
                //    MtrPrice = decimal.Parse(q5.water.ToString());
                //   water = decimal.Parse(q5.water.ToString()) * decimal.Parse(txtrblncrcvd.Text);

            }
            else if (txtrcat0.Text == "6" && drpnkl.SelectedValue == "1")
            {
                MtrPrice = decimal.Parse(q6.water.ToString());
                //   water = decimal.Parse(q6.water.ToString()) * decimal.Parse(txtrblncrcvd.Text);
                water = MtrPrice;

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
                Response.Write("<script>alert('لم يتم تحديد فئة العميل')</script>");
                return;
            }

            //----------------------------------------------------------// نقل الشركة--------------------------------------------------------------------------------------------
            //----------------------------------------------------------// حساب النقل و المصاريف الإداريه--------------------------------------------------------------------------------------

            /*  if (drpnkl.SelectedValue == "1")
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

                      nkl = decimal.Parse(txtrblncrcvd.Text) * decimal.Parse(q4.nkl.ToString());
                      medria = 0;
                      if (txtkrdon.Text == "خارج الكردون")
                      { //nkl = decimal.Parse(txtrblncrcvd.Text) * decimal.Parse(txtrdstnc.Text * decimal.Parse(q4.nkl.ToString());
                          decimal m = 0;
                          m = (decimal.Parse(txtrblncrcvd.Text) * (decimal.Parse(txtrdstnc.Text) - decimal.Parse(q1.nkl.ToString())) * decimal.Parse(q3.nkl.ToString()));
                          nkl = nkl + m;

                          medria = m * decimal.Parse(q1.MsarifEdaria.ToString()) / 100;

                      }

                  }
              }*/
            if (drpnkl.SelectedValue == "1")
            {
                if (txtrcat0.Text == "1" || txtrcat0.Text == "2" || txtrcat0.Text == "3" || txtrcat0.Text == "4")
                {
                    if (txtkrdon.Text == "داخل الكردون")
                    {
                        nkl = decimal.Parse(txtrblncrcvd.Text) * decimal.Parse(q1.nkl.ToString()) * decimal.Parse(q2.nkl.ToString());
                        //medria = decimal.Parse(q2.MsarifEdaria.ToString());
                        medria = 1.4m;
                    }
                    else
                    { nkl = decimal.Parse(txtrblncrcvd.Text) * decimal.Parse(txtrdstnc.Text) * decimal.Parse(q2.nkl.ToString()); }
                    medria = nkl * decimal.Parse(q1.MsarifEdaria.ToString()) / 100;
                }
                if (txtrcat0.Text == "5")  //فئة الأهالي 
                {

                    nkl = decimal.Parse(txtrblncrcvd.Text) * decimal.Parse(q4.nkl.ToString());
                    medria = 0;
                    if (txtkrdon.Text == "خارج الكردون")
                    { //nkl = decimal.Parse(txtrblncrcvd.Text) * decimal.Parse(txtrdstnc.Text * decimal.Parse(q4.nkl.ToString());
                        decimal m = 0;
                        m = (decimal.Parse(txtrblncrcvd.Text) * (decimal.Parse(txtrdstnc.Text) - decimal.Parse(q1.nkl.ToString())) * decimal.Parse(q3.nkl.ToString()));
                        nkl = nkl + m;

                        medria = m * decimal.Parse(q1.MsarifEdaria.ToString()) / 100;

                    }

                }
            }
            //-----------------------------------------------------------------//نقل خاص---------------------------------------------------------------------------------------------------
            //----------------------------------------------------------// حساب النقل و المصاريف الإداريه-----------------------------------------------------------------
            else if (drpnkl.SelectedValue == "2")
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

            //-----------------------------------------------------------------------حساب الضريبه-------------------------------------------------------------
            /*    if (txtrcat0.Text != "5")//جميع الفئات ماعدا الأهالي
                { tax =(medria + tnzemy )* decimal.Parse(q1.tax.ToString()) / 100; }
                else
                {
                    if (drpnkl.SelectedValue == "1")
                    {
                        if (txtkrdon.Text == "خارج الكردون")
                        {
                            tax = (medria + tnzemy) * decimal.Parse(q1.tax.ToString()) / 100;
                        }
                        else
                        {
                            tax = 0;
                        }
                    }
                    else
                    {
                        tax = (medria + tnzemy) * decimal.Parse(q1.tax.ToString()) / 100;
                    }
                }*/
            if (txtrcat0.Text == "5")//جميع الفئات ماعدا الأهالي
            {
                if (drpnkl.SelectedValue == "1")
                {
                    if (txtkrdon.Text == "خارج الكردون")
                    {
                        tax = (medria + tnzemy) * decimal.Parse(q1.tax.ToString()) / 100;
                    }
                    else
                    {
                        tax = 0;
                    }
                }
                else
                {
                    tax = (medria + tnzemy) * decimal.Parse(q1.tax.ToString()) / 100;
                }
            }
            else if (txtrcat0.Text == "1" || txtrcat0.Text == "2" || txtrcat0.Text == "3" || txtrcat0.Text == "4")
            { tax = (medria + tnzemy) * decimal.Parse(q1.tax.ToString()) / 100; }
           
            /*  if (drpnkl.SelectedValue == "1")
              {
                  tax = 0;
              }*/
            if (txtrcat0.Text == "6") //تعاقد خاص
            { tnzemy = 0;
                water = decimal.Parse(q5.water.ToString());
                if (txtrsrf.Text == "صرف")
                { srf = decimal.Parse(q5.srf.ToString()); }
                else { srf = 0; }
                if (drpnkl.SelectedValue == "1")
                { nkl = decimal.Parse(q5.nkl.ToString()); }
                else
                { nkl = 0; }
              medria = decimal.Parse(q5.MsarifEdaria.ToString());
              tax = decimal.Parse(q5.tax.ToString());
              frok = decimal.Parse(q5.frok.ToString());
            }
            if (txtrcat0.Text == "7")  //مياه عكره
            { water = 3.96m; tnzemy = 0.01m; srf = 0; nkl = 0; medria = 1.60m; tax = .22m; frok = 0.00m; }
            /*  if (txtrcat0.Text != "7")
                  total = water + tnzemy + srf + nkl + medria + tax + frok;
              else
              {
                  total =( water + tnzemy + srf + nkl + medria + tax + frok) * decimal.Parse(txtrblncrcvd.Text);
              } */
            if (txtrcat0.Text == "7" || txtrcat0.Text == "6")
            { //total = (water + tnzemy + srf + nkl + medria + tax + frok) * decimal.Parse(txtrblncrcvd.Text);
                water = water * decimal.Parse(txtrblncrcvd.Text);
                tnzemy=tnzemy * decimal.Parse(txtrblncrcvd.Text);
                srf= srf * decimal.Parse(txtrblncrcvd.Text);
                nkl=nkl * decimal.Parse(txtrblncrcvd.Text);
                medria=medria * decimal.Parse(txtrblncrcvd.Text);
                tax=tax * decimal.Parse(txtrblncrcvd.Text);
                frok=frok * decimal.Parse(txtrblncrcvd.Text);
                total = (water + tnzemy + srf + nkl + medria + tax + frok);
            }


            else
            {


                total = water + tnzemy + srf + nkl + medria + tax + frok;
            }

            if (txtrcat0.Text != "5")//جميع الفئات ماعدا الأهالي
            {
                  ftotal = arrou21(total);
              //  ftotal = double.Parse(total.ToString());
               
            }
            else
            {
                if (txtkrdon.Text == "خارج الكردون")
                {
                     ftotal = arrou21(total);
                 //   ftotal = double.Parse(total.ToString());
                    frok = decimal.Parse(ftotal.ToString()) - total;
                }
                else
                {
                    // ftotal = double.Parse(total.ToString());
                    ftotal = arrou21(total);
                }
            }
            if (txtrcat0.Text != "5")//جميع الفئات ماعدا الأهالي
            { frok = decimal.Parse(ftotal.ToString()) - total; }
            else
            { frok = decimal.Parse(q3.MsarifEdaria.ToString()); }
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
        void ClearText()
        {
            txtid.Text = "";
            txtname.Text = "";
            txtadrs.Text = "";
            //  drpcat.SelectedValue="1";
            drpsection.SelectedValue = "0";
            drpsrf.SelectedValue = "0";
            drpdstnc.SelectedValue = "0";
            txtphon.Text = "";
            txtdstnc.Text = "";
            txtblnc.Text = "";
            Label5.Visible = true;
            Label1.Visible = true;
            //   Label1.Text = maxid.ToString();
        }

        protected void btnrcv_Click(object sender, EventArgs e)
        {
            if (double.Parse(txtvlue.Text) == 0)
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
            var mxid = db.QassOpps.Max(x => x.IdOp);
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
            db.QassOpps.Add(q);
            db.SaveChanges();
            int id = int.Parse(txtrid0.Text);
            var qr = db.QuntRsrvds.Where(p => p.id == id && p.dat==txtrdat.Text&&p.done==false).ToList();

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