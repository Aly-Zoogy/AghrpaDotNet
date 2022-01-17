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
    public partial class moragatahaly : System.Web.UI.Page
    {
        SqlConnection cn = new SqlConnection();
        SqlCommand cmd = new SqlCommand();
        protected void Page_Load(object sender, EventArgs e)
        {
            if (Page.Request.UrlReferrer == null)
            {
                Response.Redirect("index.aspx");
            }
            if (Convert.ToString(Session["z"]) == "qaas")
            {
            }
            else
            {
                Session.Abandon();
                Response.Redirect("index.aspx");
            }
           
            if (cn.State == ConnectionState.Closed)
            {
                cn.ConnectionString = ConfigurationManager.ConnectionStrings["aghrpaConnectionString"].ConnectionString;
                cn.Open();

            }
            cmd.Connection = cn;
            this.Page.SetFocus(txtidop);

        }

        protected void LinkButton1_Click(object sender, EventArgs e)
        {
            Response.Redirect("MnsrfAhaly.aspx");
        }

        protected void Button8_Click(object sender, EventArgs e)
        {
            SqlDataReader r;
            cmd.CommandText = "select review from korap where id=" + txtidop.Text + "";
            r = cmd.ExecuteReader();
            if (r.HasRows)
            {
                while (r.Read())
                {
                    if (int.Parse(r["review"].ToString()) == 1)
                    {
                        Response.Write("<script>alert('تم تكرار المراجعة لهذا الإيصال')</script>");
                        return;
                    }
                }
            }
            int i;
            cmd.CommandText = "update korap set review=1  where id=" + txtidop.Text + " ";
           
            cmd.ExecuteNonQuery();
            i = cmd.ExecuteNonQuery();
            if (i == 1)
            {
                txtidop.Text = "";
                Response.Write("<script>alert('تم المراجعة')</script>");
            }
            else
            {
                Response.Write("<script>alert('رقم غير موجود')</script>");
            }
        }

        protected void LinkButton2_Click(object sender, EventArgs e)
        {
            Response.Redirect("kaas.aspx");
        }
    }
}