using System.Data;
using System.Data.SqlClient;
using System.Configuration;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace AGHRPA
{

    public partial class deletesal : PClass
    {
        SqlConnection cn = new SqlConnection();
        SqlCommand cmd = new SqlCommand();
        aghrpaEntities1 db = new aghrpaEntities1();
        protected void Page_Load(object sender, EventArgs e)
        {
            if (Page.Request.UrlReferrer == null)
            {
                Response.Redirect("index.aspx");
            }



            if (cn.State == ConnectionState.Closed)
            {
                cn.ConnectionString = ConfigurationManager.ConnectionStrings["aghrpaConnectionString"].ConnectionString;
                cn.Open();

            }
            if (Session["z"].ToString() == "kzna")
            {
                Button1.Enabled = false;
                Button8.Enabled = false;
               // Button2.Enabled = false;
          //      Button3.Enabled = false;
              //  Button10.Enabled = true;

            }
            else if (Session["z"].ToString() == "mor")
            {
         //       Button10.Enabled = false;
                Button1.Enabled = true;
           //     Button2.Enabled = true;
            //    Button3.Enabled = false;
            }
            else if (Session["z"].ToString() == "kzna")
            {
            //    Button10.Enabled = false;
                Button1.Enabled = false;
            //    Button2.Enabled = false;
            //    Button3.Enabled = true;
            }
            else
            {
                Button1.Enabled = false;
              //  Button2.Enabled = false;
              //  Button3.Enabled = false;
              //  Button10.Enabled = false;
                Session.Abandon();
                Response.Redirect("index.aspx");
            }
        }

        protected void Button8_Click(object sender, EventArgs e)
        {
            int x = int.Parse(txtidop.Text);
            Boolean yn = false;
            // var q = db.QassOpp.Find(x);
            var k = db.KznaKass.FirstOrDefault(d => d.IdKzna == x);
            if (k != null)
            {
                txtidop0.Text =
                txtidop0.Text = k.IdOp.ToString();
                int y = int.Parse(k.IdOp.ToString());
                var q = db.QassOpp.FirstOrDefault(d => d.IdOp == y);
                txtid.Text = q.qaas.id.ToString();
                txtrname.Text = q.qaas.nam;
                txtradrs.Text = q.qaas.adrs;
                txtrcat.Text = q.qaas.QasCats.Cat;
                txtrsrf.Text = q.qaas.srf;
                txtkrdon.Text = q.qaas.krdon;
                txtdstnc.Text = q.qaas.dstnc.ToString();
                txtnkl.Text = q.TransportType.ToString();
                txtrdat.Text = q.dat;
                txtblncrcvd.Text = q.QntRsrvd.ToString();
                txtvlue.Text = q.pric.ToString();
                //    btnrcv.Enabled = true;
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
                ClearText();
            }

        }
        void ClearText()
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
            //   btnrcv.Enabled = false;
            txtkindpaynum.Text = "";
            txtkindpaystring.Text = "";
            txtnumorder.Text = "";
            txtdatconvrt.Text = "";
            txtblncrcvd.Text = "";
        }
        protected void Button10_Click(object sender, EventArgs e)
        {

        }

        protected void Button1_Click(object sender, EventArgs e)
        {
            int x = int.Parse(txtidop.Text);

            var d = db.KznaKass.FirstOrDefault(c => c.IdKzna == x);
            if (d != null)
            {
                var cop = db.CoponsHistory.FirstOrDefault(y => y.IdKzna == x);
                if (cop == null)
                {
                    Class1 add = new Class1();
                    add.AddEsaldeleted(d.IdKzna, int.Parse(d.id.ToString()), int.Parse(d.IdOp.ToString()), d.dat, d.tim, d.UserName, d.SrfCase, d.NkCase, int.Parse(d.CatId.ToString()), int.Parse(d.SecId.ToString()), d.Cat, decimal.Parse(d.MtrPrice.ToString()), decimal.Parse(d.Qunt.ToString()), decimal.Parse(d.total.ToString()), d.kindpaystring, int.Parse(d.kindpaynum.ToString()), d.ordernum, d.datconvert, d.bankname, Session["y"].ToString(), DateTime.Parse(DateTime.Now.ToShortDateString()), DateTime.Parse(DateTime.Now.ToShortTimeString()));

                    /*  Esaldeleted E = new Esaldeleted()
                      {
                          IdOp = d.IdOp,
                          id = d.id,
                          IdKzna = d.IdKzna,
                          dat = d.dat,
                          tim = d.tim,
                          UserName = d.UserName,
                          SrfCase = d.SrfCase,
                          NkCase = d.NkCase,
                          Cat = d.Cat,
                          CatId = d.CatId,

                          MtrPrice = d.MtrPrice,
                          Qunt = d.Qunt,
                          total = d.total,
                          kindpaystring = d.kindpaystring,
                          kindpaynum = d.kindpaynum,
                          ordernum = d.ordernum,
                          datconvert = d.datconvert,
                          bankname = d.bankname
                          /* MorgaUser
                           MgrKznaUser
                           GMgrUser
                      };


                      db.Esaldeleted.Add(E);
                      db.SaveChanges();
                  */

                    SqlCommand cmd = new SqlCommand("DeletCopons", cn);
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.CommandText = "dbo.DeletCopons";
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Add(new SqlParameter("@id", d.id));
                    cmd.Parameters.Add(new SqlParameter("@qunt", d.Qunt));
                    cmd.Parameters.Add(new SqlParameter("@IdKzna", d.IdKzna));
                    cmd.Parameters.Add(new SqlParameter("@IdOp", d.IdOp));
                    cmd.ExecuteNonQuery();
                    ClearText();
                    Response.Write("<script> alert ('تم الحذف ')</script>");


                }
                else
                { Response.Write("<script> alert ('لا يمكن الحذف لوجود بونات مصروفة لهذا الإيصال ')</script>"); }
            }
        }

        protected void LinkButton1_Click(object sender, EventArgs e)
        {
            if (Convert.ToString(Session["z"]) == "mor")
            {
                Response.Redirect("morga.aspx");
            }
        }
    }
}