using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace AGHRPA
{
    public partial class MoragetMonsrf : System.Web.UI.Page
    {
        aghrpaEntities2 db = new aghrpaEntities2();
        protected void Page_Load(object sender, EventArgs e)
        {
            this.Page.SetFocus(txtidop);
        }

        protected void Button8_Click(object sender, EventArgs e)
        {
            string x = txtidop.Text;

            // var q = db.QassOpp.Find(x);
            //        var q = db.CoponsView.FirstOrDefault(p=>p.parcode==x);

            var qa = db.CoponsHistoryViews.ToList();
            foreach (var q in qa)
            {
                if (Convert.ToString(q.IdKzna) + Convert.ToString(q.IdCopon) == x && q.review == false)

                //   txtid.Text =( p.IdKzna + p.IdCopon);
                {
                    if (q != null)
                    {
                        q.review = true;
                        db.SaveChanges();
                        txtidop.Text = "";
                        Response.Write("<script>alert('تم المراجعة')</script>");
                    }
                }
            }
            /*       else if (Convert.ToString(q.IdKzna) + Convert.ToString(q.IdCopon) == x && q.review == 1)
               {
                   Response.Write("<script>alert('تم تكرار المراجعة')</script>");
                   return;
               }
               else
               {
                   Response.Write("<script>alert('بون غير موجود')</script>");
                   return;
               }
           }

       }*/
        }

        protected void LinkButton1_Click(object sender, EventArgs e)
        {
            Response.Redirect("MnsrfKas.aspx");
        }

        protected void LinkButton2_Click(object sender, EventArgs e)
        {
            Response.Redirect("kaas.aspx");
        }

       
    }
}