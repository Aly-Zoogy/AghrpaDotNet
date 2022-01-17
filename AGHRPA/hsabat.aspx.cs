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
    public partial class hsabat : PClass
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
            
            cmd.CommandText = "update eshtrakat set phon1=@phon1,plac=@plac,phon2=@phon2,stat=@st,adrs=@adrs where esh_id='" + TextBox7.Text + "'";
            cmd.Parameters.AddWithValue("@plac", DropDownList2.Text);
            cmd.Parameters.AddWithValue("@adrs", TextBox11.Text);
            cmd.Parameters.AddWithValue("@phon1", TextBox12.Text);
            cmd.Parameters.AddWithValue("@phon2", TextBox13.Text);
            cmd.Parameters.AddWithValue("@st",st);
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
            if (Convert.ToString(Session["z"]) != "hs")
            {
                Session.Abandon();
                Response.Redirect("index.aspx");
            }
            if (Page.IsPostBack == false)
            {
                drop1();

            }

        }

        protected void Button1_Click(object sender, EventArgs e)
        {
            if (TextBox10.Text != "" && DropDownList1.Text == "مسموح")
            {
                // cl.cn.Open();
                cmd.Connection = cl.cn;
                string sq = "select isnull(DATEDIFF(DAY, dat_hgz, GETDATE()),0) as df from koraptmp where id=(select max(id) from koraptmp where  num='" + TextBox7.Text + "' and kind=2)";
                cmd.CommandText = sq;
                int df;
                df = (cmd.ExecuteScalar() == null) ? 30 : int.Parse(cmd.ExecuteScalar().ToString());
                cmd.Clone();
                sq = "select isnull(DATEDIFF(DAY, dat_hgz, GETDATE()),0) as df from korap where id=(select max(id) from korap where  num='" + TextBox7.Text + "' and kind=2)";
                cmd.CommandText = sq;
                int df2;
                df2 = (cmd.ExecuteScalar() == null) ? 30 : int.Parse(cmd.ExecuteScalar().ToString());
                cmd.Clone();
                sq = "select num from show_gt where id =4";
                cmd.CommandText = sq;
                int priod = int.Parse(cmd.ExecuteScalar().ToString());
                if (df < priod || df2 < priod)
                {
                    Button1.Enabled = false;
                    Response.Write("<script>alert(' لا يمكن الصرف لعدم تجاوز الفترة المحددة للسماح بالقطع')</script>");

                }
                else
                {
                    update_stat(1);
                }
            }
            else
            {
                cmd.Connection = cl.cn;
                update_stat(0);
                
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
        protected void Page_UnLoad(object sender, EventArgs e)
        {
            if (cl.cn.State == ConnectionState.Open)
            {
                cl.cn.Close();
            }
        }
    }
}