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
    public partial class index : System.Web.UI.Page
    {
        SqlConnection cn = new SqlConnection();
        SqlCommand cmd = new SqlCommand();
        SqlDataReader dread;

        protected void Page_Load(object sender, EventArgs e)
        {
           try
            {
                if (cn.State == ConnectionState.Closed)
                {
                    cn.ConnectionString = ConfigurationManager.ConnectionStrings["aghrpaConnectionString"].ConnectionString;
                    cn.Open();

                }
                cmd.Connection = cn;
                cmd.CommandText = "";
                dread = null;
            }
           catch
            {
                Response.Redirect("~/NoConnection.aspx");
            }
        }

        protected void Button1_Click(object sender, EventArgs e)
        {
            cmd.CommandText = " select * from login where u_name=@u_name and pass =@pass";
            cmd.Parameters.AddWithValue("@u_name", TextBox2.Text);
            cmd.Parameters.AddWithValue("@pass", TextBox1.Text);
            dread = cmd.ExecuteReader();
            dread.Read();

            if (dread.HasRows)
            {
                Label2.Text = dread["id"].ToString();
                Label3.Text = dread["dep"].ToString();
                Label4.Text = dread["name"].ToString();
                Label5.Text = dread["prev"].ToString();

                /* Session.Add("w", dread["id"]);
                 Session.Add("x", dread["dep"]);
                 Session.Add("y", dread["name"]);
                 Session.Add("z", dread["prev"]);*/
                Session["v"] = dread["CenterId"];
                Session["w"]= dread["id"];
                Session["x"]= dread["dep"];
                Session["y"]= dread["name"];
                Session["z"]=dread["prev"];
               
                //HttpCookie cok=new HttpCookie("cokprv",dread["prev"].ToString());
                
                
                switch (dread["prev"].ToString())
                {
                    case "ghrap":
                        Response.Redirect("~/morghorap.aspx") ;
                     
                        break;
                    case "folow":

                        Response.Redirect("~/morghorap.aspx");
                        break;
                    case "kzna":
                        Response.Redirect("~/kzyna.aspx");
                        break;
                    case "crt":
                    case "crtt":
                        Response.Redirect("~/mnafth3.aspx");
                        break;
                    case "mng":
                        Response.Redirect("~/allowsubscribers.aspx");
                        break;
                    case "hs":
                        Response.Redirect("~/hsabat.aspx");
                        break;
                    case "kom":
                        Response.Redirect("~/komy.aspx");
                        break;
                    case "mor":
                        Response.Redirect("~/morga.aspx");
                        break;
                    case "agh":
                        Response.Redirect("~/morga.aspx");
                        break;
                    case "newsub":
                        Response.Redirect("~/newsubscribers.aspx");
                        break;
                    case "hml":
                        Response.Redirect("~/hmla.aspx");
                        break;
                    case "re":
                        Response.Redirect("~/query.aspx");
                        break;
                    case "qaas":
                        Response.Redirect("~/kaas.aspx");
                        break;
                    case "kznakas":
                        Response.Redirect("~/kznakas.aspx");
                        break;

                    default:
                        Response.Redirect("~/index.aspx");
                       
                        break;

                }
            }
           else
                {
                Label1.Visible = true;
                }
               
            
        }
        protected void Page_UnLoad(object sender, EventArgs e)
        {
            if (cn.State == ConnectionState.Open)
            {
                cn.Close();
            }
        }
    }
}