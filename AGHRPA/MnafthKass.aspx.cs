using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Globalization;

namespace AGHRPA
{
    public partial class MnafthKass : System.Web.UI.Page
    {
        aghrpaEntities2 db = new aghrpaEntities2();
        protected void Page_Load(object sender, EventArgs e)
        {

            if (Page.Request.UrlReferrer == null)
            {
                Response.Redirect("index.aspx");
            }
      /*      if (Convert.ToString(Session["z"]) != "qaas")
            {
                Session.Abandon();
                Response.Redirect("index.aspx");
            }*/
            if (Page.IsPostBack == false)
            {
             //   txtdatsrf.Text = DateTime.Now.Date.ToString("dd/MM/yyyy");
                drpmnfth.DataSource = db.kors.ToList();
                drpmnfth.DataValueField = "id";
                drpmnfth.DataTextField = "korn";
                drpmnfth.DataBind();
                drpmnfth.Items.Add("اختر الغراب");
                drpmnfth.SelectedValue = "اختر الغراب";
                if (Session["x"].ToString() != "all")
                {

                    //  tt = 0;
                    //     tt = int.Parse(Session["x"].ToString());
                    //     tt = 0;
                    drpmnfth.SelectedValue = Session["x"].ToString();
                    //    tt = int.Parse(DropDownList2.SelectedValue.ToString());
                    drpmnfth.Enabled = false;
                    //    tt = 0;
                    //    tt = int.Parse(Session["x"].ToString());
                }
            }
        }

      
       

        protected void Button8_Click(object sender, EventArgs e)
        {
            string x = txtidop.Text;

            // var q = db.QassOpp.Find(x);
         //        var q = db.CoponsView.FirstOrDefault(p=>p.parcode==x);

           var qa = db.Copones.ToList();
            foreach (var q in qa)
            {
                if (Convert.ToString(q.IdKzna) + Convert.ToString(q.IdCopon) == x && q.srf == false)

                //   txtid.Text =( p.IdKzna + p.IdCopon);
                {
                    if (q != null)
                    {
                        txtidop0.Text = x;
                        txtid.Text = q.id.ToString();
                        txtrname.Text = q.qaa.nam;
                        txtradrs.Text = q.qaa.adrs;
                       // txtrcat.Text = q.qaas.QasCats.Cat;
                        txtrcat.Text = q.qaa.QasCat.Cat;
                        txtrsrf.Text = q.qaa.srf;
                        txtkrdon.Text = q.qaa.krdon;
                        txtdstnc.Text = q.qaa.dstnc.ToString();
                        txtnkl.Text = q.QassOpp.TransportType.ToString();
                        txtrdat.Text = q.DatHgz;
                        txtlod.Text = q.qunt.ToString();
                        txtblncrcvd.Text = q.qaa.blnc.ToString();
                        //  txtrdat.Text = DateTime.Now.ToString("dd/mm/yyyy");
                      //  txtdatsrf.Text= DateTime.Now.ToString("dd/MM/yyyy");
                        btnrcv.Enabled = true;
                        return;
                    }
                }
                else
                {
                    Clean();
               
                   
                }
            }

        }
        void Clean()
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
            txtlod.Text = "";
            txtblncrcvd.Text = "";
            btnrcv.Enabled = false;
            txtcar.Text = "";
            lblError.Visible = false;
        }
        public bool CheckVoucherExpiry(string voucherDate)
        {

            //    DateTime voucherDateTime = DateTime.Parse(voucherDate);
            DateTime voucherDateTime;
            if (!LegacyDateHelper.TryParse(voucherDate, out voucherDateTime))
            {
                Response.Write("<script>alert('صيغة التاريخ غير صحيحة')</script>");
                return false;
            }


            DateTime today = DateTime.Now;

            
            int daysDifference = (int)(today - voucherDateTime).TotalDays;

            
            var allowedDaysRecord = db.TarifaKasses.Find(6);
            int allowedDays = 0;
               allowedDays= (int)allowedDaysRecord.water;
            
            if (daysDifference > allowedDays)
            {
                
                Response.Write("<script>alert('تاريخ الصرف تجاوز الفتره المسموح بها')</script>");
                return false;
            }
            else
            {
                return true; 
            }
        }

        protected void btnrcv_Click(object sender, EventArgs e)
        {
            bool c = CheckVoucherExpiry(txtdatsrf.Text);
            //           if (!c && Session["x"].ToString() != "all") return;
            if (c || Session["x"].ToString() == "all")
            {
                int b = int.Parse(txtblncrcvd.Text) - int.Parse(txtlod.Text);
                if (b >= 0 && int.Parse(txtblncrcvd.Text) >= 0)
                {
                    string x = txtidop0.Text;
                    var qa = db.Copones.ToList();
                    foreach (var q in qa)
                    {
                        if (Convert.ToString(q.IdKzna) + Convert.ToString(q.IdCopon) == x && q.srf == false)


                        {
                            if (q != null)
                            {

                                // DateTime dateee = DateTime.Parse(txtdatsrf.Text);
                                DateTime dateee;
                                if (!LegacyDateHelper.TryParse(txtdatsrf.Text, out dateee))
                                {
                                    lblError.Visible = true;
                                    lblError.Text = "صيغة التاريخ غير صحيحة، الرجاء الإدخال بصيغة (يوم/شهر/سنة)";
                                    return;
                                }

                               
                                CoponsHistory cop = new CoponsHistory()
                                {

                                    IdKzna = q.IdKzna,
                                    IdOp = q.IdOp,
                                    IdCopon = q.IdCopon,
                                    id = q.id,
                                    CatId = q.CatId,
                                    SecId = q.SecId,
                                    prvblnc = int.Parse(txtblncrcvd.Text),
                                    qunt = q.qunt,
                                    crntblnc = b,
                                    DateHgz = q.DateHgz,
                                    srf = true,
                                    DatSrf = dateee.ToString("dd/MM/yyyy"),
                                    DateSrf = DateTime.Now.Date,
                                    Mnfth = drpmnfth.SelectedItem.Text,
                                    NklKind = int.Parse(txtnkl.Text),
                                    CarNum = txtcar.Text,
                                    review = 0
                                    //   DateSrf=DateTime.Parse( txtdatsrf.Text)


                                };
                                db.CoponsHistories.Add(cop);
                                db.SaveChanges();
                                db.Copones.Remove(q);
                                db.SaveChanges();
                                /* q.srf = true;
                                q.DatSrf = txtdatsrf.Text;
                                db.SaveChanges();*/

                                int id = int.Parse(txtid.Text);
                                var d = db.qaas.Find(id);
                                int blnc;
                                blnc = int.Parse(d.blnc.ToString()) - int.Parse(q.qunt.ToString());
                                d.blnc = blnc;
                                db.SaveChanges();
                                Clean();
                                txtidop.Text = ""; txtidop.Focus();
                                return;
                            }
                        }

                    }
                }
                else
                {
                    Response.Write("<script>alert('لا يمكن الصرف لعدم سماح الرصيد')</script>");
                }
            }
        }

        protected void LinkButton1_Click(object sender, EventArgs e)
        {
            Response.Redirect("MnsrfKas.aspx");
        }
    }
}