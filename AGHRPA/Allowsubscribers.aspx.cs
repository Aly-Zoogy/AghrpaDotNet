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
namespace AGHRPA
{
    public partial class Allowsubscribers :PClass
    {
        SqlDataReader dread;
        static int k;
        static string n;
        SqlDataReader dr;
        SqlCommand cmd = new SqlCommand();
     
        void drop1()
        {    
            DropDownList1.Items.Add("حدد الصلاحية");
            DropDownList1.Items.Add("مسموح");
            DropDownList1.Items.Add("غير مسموح");
        }
        void update_stat(int st)
        {
            //cl.cn.Open();
            cmd.Connection = cl.cn;
            cmd.CommandText = "update eshtrakat set plac=@plac,phon1=@phon1,phon2=@phon2,stat=@st where esh_id='" + TextBox7.Text + "'";
            cmd.Parameters.AddWithValue("@plac", DropDownList2.Text);
            cmd.Parameters.AddWithValue("@phon1", TextBox12.Text);
            cmd.Parameters.AddWithValue("@phon2", TextBox13.Text);
            cmd.Parameters.AddWithValue("@st", st);
            cmd.ExecuteNonQuery();
            Button1.Enabled = false;
            DropDownList2.Text = "اختر منطقة";
            TextBox10.Text = "";
            TextBox12.Text = "";
            TextBox13.Text = "";
            TextBox11.Text = "";
            TextBox7.Text = "";
            GridView1.Visible = false;
            GridView2.Visible = false;

            DropDownList1.Text = "حدد الصلاحية";
            cl.cn.Close();
        }
        void veiwdata(string sq, string id)
        {
            SqlCommand cmd = new SqlCommand(sq, cl.cn);
            cmd.Parameters.AddWithValue("@id", id);
            dr = cmd.ExecuteReader();
            if (dr.HasRows)
            {
                while (dr.Read())
                {
                    TextBox10.Text = dr["nam"].ToString();
                    if (dr["plac"].ToString() == "")
                    { DropDownList2.Text = "اختر منطقة"; }
                    else
                    { DropDownList2.Text = dr["plac"].ToString(); }
                    TextBox11.Text = dr["adrs"].ToString();
                    TextBox12.Text = dr["phon1"].ToString();
                    TextBox13.Text = dr["phon2"].ToString();
                }
            }
            else
            {
                TextBox10.Text = "";
                DropDownList2.Text = "اختر منطقة";
                TextBox11.Text = "";
                TextBox12.Text = "";
                TextBox13.Text = "";
                Response.Write("<script>alert('سجل غير موجود')</script>");
            }

            cl.cn.Close();
        }

        void graptmp(int kind, string num)
        {
            cl.cn.Open();
            SqlCommand cmd = new SqlCommand("select TOP 7 qunt,ghrpt,dat_hgz from koraptmp where kind=@kind and num=@num", cl.cn);
            cmd.Parameters.AddWithValue("@kind", kind);
            cmd.Parameters.AddWithValue("@num", num);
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
        void crdt(int kind, string num)
        {
            cl.cn.Open();
            SqlCommand cmd = new SqlCommand("select from collect where FILE_NO=@num", cl.cn);
            cmd.Parameters.AddWithValue("@num", num);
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
        void grap(int kind, string num)
        {
            cl.cn.Open();
            SqlCommand cmd = new SqlCommand("select TOP 7 qunt,ghrpt,dat_hgz,dat_endtw from korap where kind=@kind and num=@num", cl.cn);
            cmd.Parameters.AddWithValue("@kind", kind);
            cmd.Parameters.AddWithValue("@num", num);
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
            cl.cn.Close();
        }
        protected void Page_Load(object sender, EventArgs e)
        {
            if (Page.Request.UrlReferrer == null)
            {
                Response.Redirect("index.aspx");
            }
            if (Convert.ToString(Session["z"]) != "mng")
            {
                Session.Abandon();
                Response.Redirect("index.aspx");
            }
            if (Page.IsPostBack == false)
            {
                drop1();

            }

        }

        protected void Button2_Click(object sender, EventArgs e)
        {
            k = 2;
            n = TextBox7.Text;
            string sq = "select * from eshtrakat where esh_id=@id";
            veiwdata(sq, TextBox7.Text);
            graptmp(k, TextBox7.Text);
            grap(k, TextBox7.Text);
            Button1.Enabled = true;
        }

        protected void Button1_Click(object sender, EventArgs e)
        {
            if (TextBox10.Text != "" && DropDownList1.Text == "مسموح")
            {
                // cl.cn.Open();
                
                    update_stat(1);
            }
            else
            {
                cmd.Connection = cl.cn;
                update_stat(0);

            }
        }
        protected void Page_UnLoad(object sender, EventArgs e)
        {
            if (cl.cn.State == ConnectionState.Open)
            {
                cl.cn.Close();
            }
        }
    }
}