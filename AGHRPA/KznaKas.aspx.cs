using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Threading;
using System.Threading.Tasks;
namespace AGHRPA
{
    public partial class KznaKas : System.Web.UI.Page
    {
        aghrpaEntities2 db = new aghrpaEntities2();
      protected  string lblkzyna2;
        protected string lblname2;
        protected string lbllod2;
        protected string lbldate2;
        protected string lblvlue;
        protected string lblgnh ;
        protected string lblkrsh ;
        protected void Page_Load(object sender, EventArgs e)
        {
            if (Page.Request.UrlReferrer == null)
            {
                Response.Redirect("index.aspx");
            }
           
           lblprnt.Text = "";
            Literal1.Text = "";

            int postBackCount = (Session["postbacks"] == null) ? 0 : (int)Session["postbacks"];
            if (Page.IsPostBack)
            {
                if (postBackCount >= 1)
                {
                    btnrcv.Enabled = false;
                }
                else
                {
                    if (Convert.ToString(Session["z"]) != "kzna")
                    {
                        Session.Abandon();
                        Response.Redirect("index.aspx");
                    }
                    Session["update"] = Server.UrlEncode(System.DateTime.Now.ToString());

                    
                }
                Session["postbacks"] = postBackCount + 1;
            }
            else
            {
                clear();
                Session["postbacks"] = 0;
            }

        }
        protected void page_PreRender(object sender, EventArgs e)
        {
            ViewState["update"] = Session["update"];
        }
        bool ChekIdOpIsExistInKznaKass()
        {
            int id = int.Parse(txtidop0.Text);
            var p = db.KznaKasses.FirstOrDefault(x => x.IdOp == id);
            return p != null ? true : false;

        }
        private string GetDateAfter12PM()
        {
            TimeSpan TimeCompaer = new TimeSpan(12, 59, 59);
            string CurentDate;

            if (DateTime.Now.TimeOfDay > TimeCompaer)
            {  
                CurentDate = DateTime.Now.AddDays(1).ToString("d/M/yyyy");
            }
            else
            {
                CurentDate = DateTime.Now.ToString("d/M/yyyy");  
            }
            return CurentDate;
        }
        protected void btnrcv_Click(object sender, EventArgs e)
        {
            if (ChekIdOpIsExistInKznaKass()) return;
            if (Session["update"].ToString() == ViewState["update"].ToString())
            {
                if (txtidop.Text == txtidop0.Text)
                {
                    //------------------------edit kzna in QassOpp---------------------
                    int idop = int.Parse(txtidop0.Text);
                    var p = db.QassOpps.Find(idop);
                    p.kzna = true;
                    db.SaveChanges();
                    //------------------------add in KznaKass--------------------------------
                    var mxid = db.KznaKasses.Max(x => x.IdKzna);
                    int maxid = int.Parse(mxid.ToString()) + 1;
                   // if (p.qaas.SecId != 1)
             //       {
                        alphapetecal();
                    KznaKass k = new KznaKass()
                    {
                        IdKzna = maxid,
                        IdOp = int.Parse(txtidop0.Text),
                        id = int.Parse(txtid.Text),
                        // dat = txtrdat.Text,
                            dat = DateTime.Now.ToString("d/M/yyyy"),
                     //   dat = GetDateAfter12PM(),
                            tim = DateTime.Now.ToShortTimeString(),
                            UserName = Convert.ToString(Session["y"]),
                            SrfCase = txtrsrf.Text,
                            NkCase = txtnkl.Text,
                            CatId= p.qaa.CatId,
                            SecId=p.qaa.SecId,
                            Cat = txtrcat.Text,
                            MtrPrice = p.MtrPrice,
                            Qunt = decimal.Parse(txtblncrcvd.Text),
                            water = p.water,
                            tnzemy = p.tnzemy,
                            srf = p.srf,
                            nkl = p.nkl,
                            MEdaria = p.MEdaria,
                            tax = p.tax,
                            frok = p.frok,
                            total = decimal.Parse(txtvlue.Text),
                            pound=int.Parse(lblgnh),
                            cent=int.Parse(lblkrsh),
                            totalstring=lblvlue,
                            kindpaystring = txtkindpaystring.Text ,
                            kindpaynum = int.Parse(txtkindpaynum.Text),
                            ordernum = txtnumorder.Text,
                            datconvert = txtdatconvrt.Text,
                            bankname = txtbnk.Text


                        };


                        db.KznaKasses.Add(k);
                        db.SaveChanges();

                        lblkzyna2 = maxid.ToString();
                        lblname2 = txtrname.Text;
                        lbllod2 = txtblncrcvd.Text;
                        lbldate2 = txtrdat.Text;
                        
                //        Task ts = new Task(prn);
                  //      ts.Start();
                  //      ts.Wait();
                    //    Literal1.Text = " <script type='text/javascript'>CallPrint('dv4');</script>";
                    //    Thread.Sleep(10000);
                 //   }
             /*       else if(p.qaas.SecId==1)
                    {
                        KznaKass k = new KznaKass()
                        {
                            IdKzna = maxid,
                            IdOp = int.Parse(txtidop0.Text),
                            id = int.Parse(txtid.Text),
                            dat = txtrdat.Text,
                            tim = DateTime.Now.ToShortTimeString(),
                            UserName = Convert.ToString(Session["y"]),
                            SrfCase = txtrsrf.Text,
                            NkCase = txtnkl.Text,
                            CatId = p.qaas.CatId,
                            SecId = p.qaas.SecId,
                            Cat = txtrcat.Text,
                            MtrPrice = p.MtrPrice,
                            Qunt = decimal.Parse(txtblncrcvd.Text),
                            water = 0,
                            tnzemy = 0,
                            srf = 0,
                            nkl = 0,
                            MEdaria = 0,
                            tax = 0,
                            frok = 0,
                            total = 0

                        };


                        db.KznaKass.Add(k);
                        db.SaveChanges();
                    }*/
                    //------------------------------add in Copons---------------------------------------------------------------------
                    int id = int.Parse(txtidop0.Text);
                    var qr = db.QuntRsrvds.Where(s => s.IdOp == id && s.dat == txtrdat.Text).ToList();
                    DataTable dt=new DataTable();
                    dt.Columns.AddRange(new DataColumn[] { new DataColumn("lblnum"), new DataColumn("lblname"), new DataColumn("lbllod"), new DataColumn("lblkzyna"), new DataColumn("lbldat"), new DataColumn("lbladrs"), new DataColumn("lblbarcode") });
                    if (qr != null)
                    {
                        var mxcpon = db.TableMaxIds.Find(1);
                                // var mxcpon = db.Copons.Max(x => x.IdCopon);
                                int maxcpon = int.Parse(mxcpon.IdKzna.ToString());

                        foreach (var i in qr)
                        {
                            for (int n = 0; n < i.num; n++)
                            {
                                maxcpon = maxcpon + 1;

                             

                              Copones cop = new Copones()
                                {

                                    IdKzna = maxid,
                                    IdOp = i.IdOp,
                                    IdCopon = maxcpon,
                                    id = i.id,
                                    CatId=p.qaa.CatId,
                                    SecId=p.qaa.SecId,
                                    qunt = i.qunt,
                                    DatHgz = txtrdat.Text,
                                    //  DateHgz=DateTime.Parse(txtrdat.Text),
                                    DateHgz = DateTime.Now.Date,
                                    srf = false,
                                    NklKind= int.Parse(txtnkl.Text)

                                };
                                db.Copones.Add(cop);
                                db.SaveChanges();
                                //lblnum.Text = maxcpon.ToString();
                                //lblname.Text = txtrname.Text;
                                //lbllod.Text = i.qunt.ToString();
                                //lblkzyna.Text = maxid.ToString();
                            //  dt.Rows.Add(maxcpon.ToString(), txtrname.Text, i.qunt.ToString(), maxid.ToString(), txtrdat.Text,txtradrs.Text, maxid.ToString()+ maxcpon.ToString());


                                //  lblprnt.Text = "";
                            }
                        }
                        mxcpon.IdKzna = maxcpon;
                        db.SaveChanges();

                    }
                    //------------------------edit blnc in Qaas---------------------

                    int idqaas = int.Parse(txtid.Text);
                    var qas = db.qaas.Find(idqaas);
                    int blnc;
                    blnc = int.Parse(qas.blnc.ToString()) + int.Parse(txtblncrcvd.Text);
                    qas.blnc = blnc;
                    db.SaveChanges();
                    //--------------------print pone----------------------------------------------

                    //--------------------clean---------------------------------------------------
                    string dathgz = txtrdat.Text;
                    clear();
                    btnrcv.Enabled = false;
                   
                //    try
              //      {
                        if (int.Parse(txtkindpaynum.Text) == 1)
                        {
                            Response.Redirect("~/kznakasesal.aspx?kz=" + maxid + "&dat=" + dathgz + "");
                        }
                        else
                        {
                            Response.Redirect("~/KznaKasCpons.aspx?kz=" + maxid + "&dat=" + dathgz + "");
                        }
                        /* Repeater1.DataSource = dt;
                          Repeater1.DataBind();
                          lblprnt.Text = "";
                          // lblprnt.Text = " <script type='text/javascript'>CallPrintn("+dt.Rows.Count+");</script>";
                          lblprnt.Text = "<script type='text/javascript'>CallPrint('dv3');</script>";*/

               //     }
             //       catch { Response.Write("<script>alrt('لم يتم الطباعة')</script>"); }

                    Session["update"] = Server.UrlEncode(System.DateTime.Now.ToString());

                }
                //--------------------if (txtidop.Text == txtidop0.Text)-------------------------------------------
                else
                { Response.Write("<script>alrt('رقم الحجز مخالف للبيانات المعروضة')</script>"); }
            }
        }
         void prn()
        {  Literal1.Text =  " <script type='text/javascript'>CallPrint('dv4');</script>"; }
        void clear()
        {
            txtidop.Text = "";
            txtidop0.Text = "";
            txtid.Text = "";
            txtrname.Text = "";
            txtradrs.Text = "";
            txtrcat.Text = "";
            txtkrdon.Text = "";
            txtdstnc.Text = "";
            txtrdat.Text = "";
            txtrsrf.Text = "";
            txtnkl.Text = "";
            txtblncrcvd.Text = "";
            txtvlue.Text = "";
            txtkindpaystring.Text = "";
          //  txtkindpaynum.Text="";
            txtnumorder.Text = "";
            txtdatconvrt.Text = "";
            txtbnk.Text = "";
            grdrcvd.Visible = false;
            btnrcv.Enabled = false;
        }
        void alphapetecal()
        {
            double x = double.Parse(txtvlue.Text);
            double y = int.Parse(x.ToString());//جنيه
            double z = x - y;//قرش
            
            if (z == 0)
            {
                lblvlue = (NumberstoAlpha.ConvertToArabic(ulong.Parse(y.ToString()))).ToString() + " جنية " ;
            }
            else
            { 
            lblvlue= (NumberstoAlpha.ConvertToArabic(ulong.Parse(y.ToString()))).ToString() + " جنية " + " و " + (NumberstoAlpha.ConvertToArabic(ulong.Parse(z.ToString()))).ToString() + "  قرِش ";
            }
         lblgnh = y.ToString();
         lblkrsh = z.ToString();
    }
        protected void Button8_Click(object sender, EventArgs e)
        {
            int x = int.Parse(txtidop.Text);
            Boolean yn=false;
            // var q = db.QassOpp.Find(x);
            var q = db.QassOpps.FirstOrDefault(d=>d.IdOp==x && d.kzna == yn);
            if (q != null)
            {
                txtidop0.Text=
                txtidop0.Text = q.IdOp.ToString();
                txtid.Text = q.qaa.id.ToString();
                txtrname.Text = q.qaa.nam;
                txtradrs.Text = q.qaa.adrs;
                txtrcat.Text = q.qaa.QasCat.Cat;
                txtrsrf.Text = q.qaa.srf;
                txtkrdon.Text = q.qaa.krdon;
                txtdstnc.Text = q.qaa.dstnc.ToString();
                txtnkl.Text = q.TransportType.ToString();
                txtrdat.Text = q.dat;
                txtblncrcvd.Text = q.QntRsrvd.ToString();
                txtvlue.Text = q.pric.ToString();
                btnrcv.Enabled = true;
                grdrcvd.Visible = true;
                //  txtrdat.Text = DateTime.Now.ToString("dd/mm/yyyy");
                txtkindpaynum.Text = q.kindpaynum.ToString();
                txtkindpaystring.Text = q.kindpaystring;
                txtnumorder.Text = q.ordernum;
                txtdatconvrt.Text = q.datconvert;
                txtbnk.Text = q.bankname;
            }
            else
            {
                txtid.Text = "";
                txtidop0.Text = "";
                txtrname.Text = "";
                txtradrs.Text = "";
                txtrcat.Text = "";
                txtrsrf.Text = "";
                txtkrdon.Text = "";
                txtdstnc.Text = "";
                txtnkl.Text = "";
                txtrdat.Text = "";
                txtblncrcvd.Text = "";
                txtvlue.Text = "";
                grdrcvd.Visible = false;
                btnrcv.Enabled = false;
                txtkindpaynum.Text = "";
                txtkindpaystring.Text = "";
                txtnumorder.Text = "";
                txtdatconvrt.Text = "";
                txtblncrcvd.Text = "";
            }

        }

        protected void Button9_Click(object sender, EventArgs e)
        {
            
        }

        protected void Button1_Click(object sender, EventArgs e)
        {
            if(txtdatrep.Text=="")
            { txtdatrep.Text = DateTime.Now.ToString("dd/MM/yyyy"); }
            Response.Redirect("~/KznaKasRep.aspx?emp=" + Session["y"] + "&dat=" + txtdatrep.Text + "");
        }

        protected void Button2_Click(object sender, EventArgs e)
        {
            if (txtdatrep.Text == "")
            { txtdatrep.Text = DateTime.Now.ToString("dd/MM/yyyy"); }
            Response.Redirect("~/KznaKasRepNotN.aspx?emp=" + Session["y"] + "&dat=" + txtdatrep.Text + "");
        }

        protected void LinkButton1_Click(object sender, EventArgs e)
        {
            Response.Redirect("~/Kzyna.aspx?emp=" + Session["y"] + "");
        }
    }
}