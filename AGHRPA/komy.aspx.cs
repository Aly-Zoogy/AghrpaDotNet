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
    public partial class komy : PClass
    {
        SqlDataReader dread;
        static int k;
        static string n;
        static int st;
        SqlDataReader dr;
        SqlCommand cmd = new SqlCommand();

        void drop1()
        {
            DropDownList1.Items.Add("حدد الصلاحية");
            DropDownList1.Items.Add("مسموح");
            DropDownList1.Items.Add("غير مسموح");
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
                    DropDownList2.Visible = false;
                    TextBox1.Visible = true;
                    TextBox1.Text = dr["plac"].ToString();
                    TextBox11.Text = dr["adrs"].ToString();
                    TextBox12.Text = dr["phon1"].ToString();
                    TextBox13.Text = dr["phon2"].ToString();
                    DropDownList1.Text = "غير مسموح";
                    DropDownList1.Enabled = false;
                    Button1.Enabled = false;
                    
                }
            }
            else
            {
                TextBox10.Text = "";
                DropDownList2.Visible = true;
                TextBox1.Visible= false;
                DropDownList2.Text = "اختر منطقة";
                TextBox11.Text = "";
                TextBox12.Text = "";
                TextBox13.Text = "";
                Response.Write("<script>alert('سجل غير موجود')</script>");
                Button1.Enabled = true;
                DropDownList1.Enabled = true;
            }

            cl.cn.Close();
        }

        void graptmp(int kind, string num)
        {
            cl.cn.Open();
            SqlCommand cmd = new SqlCommand("select qunt,ghrp,dat_hgz from koraptmp where kind=@kind and num=@num", cl.cn);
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

        void grap(int kind, string num)
        {
            cl.cn.Open();
            SqlCommand cmd = new SqlCommand("select qunt,ghrp,dat_hgz,dat_endtw from korap where kind=@kind and num=@num", cl.cn);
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
            if (Convert.ToString(Session["z"]) != "kom")
            {
                Session.Abandon();
                Response.Redirect("index.aspx");
            }
            if (Page.IsPostBack == false)
            {
              drop1();
                /* Label7.Text = Convert.ToString(Session["x"]);
                if (Page.PreviousPage != null)
                {
                    Label9.Text = ((Label)Page.PreviousPage.FindControl("Label2")).Text.ToString();//id
                    Label10.Text = ((Label)Page.PreviousPage.FindControl("Label3")).Text.ToString();//dep
                    Label11.Text = ((Label)Page.PreviousPage.FindControl("Label4")).Text.ToString();//name

                    
                }
                else
                {
                    Response.Redirect("index.aspx");
                }*/

            }

        }

        protected void Button1_Click(object sender, EventArgs e)
        {
            string sq = "select * from komy where kid=@id";
            SqlCommand cmd = new SqlCommand(sq, cl.cn);
            cmd.Parameters.AddWithValue("@id", TextBox9.Text);
            dr = cmd.ExecuteReader();
            if (dr.HasRows)
            {
                Button1.Enabled = false;
                DropDownList1.Enabled = false;
                Response.Write("<script>alert('السجل موجود و لا يمكن تكرار الصرف ')</script>");

            }
            else
            {
                dr.Close();

                if (TextBox10.Text == "" || TextBox11.Text == "" || DropDownList2.Text == "" || TextBox12.Text == "" || TextBox9.Text == "" || DropDownList1.Text == "غير مسموح" || DropDownList1.Text == "حدد الصلاحية")
                {
                    Response.Write("<script>alert('من فضللك استوفي إدخال البيانات')</script>");
                }
                else
                {
                    cmd.Connection = cl.cn;
                    cmd.CommandText = "insert into  komy(kid,nam,plac,adrs,phon1,phon2,stat) Values(@kid,@nam,@plac,@adrs,@phon1,@phon2,@stat)";
                    cmd.Parameters.AddWithValue("@kid", TextBox9.Text);
                    cmd.Parameters.AddWithValue("@nam", TextBox10.Text);
                    cmd.Parameters.AddWithValue("@plac", DropDownList2.Text);
                    cmd.Parameters.AddWithValue("@adrs", TextBox11.Text);
                    cmd.Parameters.AddWithValue("@phon1", TextBox12.Text);
                    cmd.Parameters.AddWithValue("@phon2", TextBox13.Text);
                    cmd.Parameters.AddWithValue("@stat", 1);
                    cmd.ExecuteNonQuery();
                    Button1.Enabled = false;
                    DropDownList2.Text = "اختر منطقة";
                    TextBox10.Text = "";
                    TextBox12.Text = "";
                    TextBox13.Text = "";
                    TextBox11.Text = "";
                    TextBox9.Text = "";

                    DropDownList1.Text = "حدد الصلاحية";
                }
            }
        }

        protected void Button2_Click(object sender, EventArgs e)
        {
            k = 3;
            n = TextBox9.Text;
            string sq = "select * from komy where kid=@id";
            veiwdata(sq,TextBox9.Text);
            graptmp(k, TextBox9.Text);
            grap(k, TextBox9.Text);
           // Button1.Enabled = true;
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