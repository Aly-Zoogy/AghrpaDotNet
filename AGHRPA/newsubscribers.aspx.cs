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
    public partial class newsubscribers : PClass
    {
        SqlDataReader dread;
        SqlDataReader dr;
        SqlCommand cmd = new SqlCommand();
        void veiwdata(string sq, string id)
        {
            SqlCommand cmd = new SqlCommand(sq, cl.cn);
            cmd.Parameters.AddWithValue("@id", id);
            dr = cmd.ExecuteReader();
            if (dr.HasRows)
            {
                while (dr.Read())
                {
                    Response.Write("<script>alert('رقم غير مسموح')</script>");
                    TextBox10.Text = dr["nam"].ToString();
                  //  DropDownList1.Text = dr["plac"].ToString();
                    TextBox11.Text = dr["adrs"].ToString();
                    TextBox12.Text = dr["phon1"].ToString();
                    TextBox13.Text = dr["phon2"].ToString();
                    Button1.Enabled = false;
                }
            }
            else
            {
                TextBox10.Text = "";
                
                TextBox11.Text = "";
                TextBox12.Text = "";
                TextBox13.Text = "";
                Response.Write("<script>alert('رقم مسموح')</script>");
                Button1.Enabled = true;
            }

            cl.cn.Close();
        }

        protected void Page_Load(object sender, EventArgs e)
        {
            if (Page.Request.UrlReferrer == null)
            {
                Response.Redirect("index.aspx");
            }
            if (Convert.ToString(Session["z"]) != "newsub")
            {
                Session.Abandon();
                Response.Redirect("index.aspx");
            }

        }

        protected void Button1_Click(object sender, EventArgs e)
        {
            cmd.Connection = cl.cn;
            cmd.CommandText = "INSERT INTO eshtrakat(esh_id,nam,plac,adrs,phon1,phon2,stat)VALUES(@esh_id,@nam,@plac,@adrs,@phon1,@phon2,@stat)";
            cmd.Parameters.AddWithValue("@esh_id", TextBox7.Text);
            cmd.Parameters.AddWithValue("@nam", TextBox10.Text);
            cmd.Parameters.AddWithValue("@plac", DropDownList1.Text);
            cmd.Parameters.AddWithValue("@adrs", TextBox11.Text);
            cmd.Parameters.AddWithValue("@phon1", TextBox12.Text);
            cmd.Parameters.AddWithValue("@phon2", TextBox13.Text);
            cmd.Parameters.AddWithValue("@stat", 0);
            cmd.ExecuteNonQuery();
            Response.Write("<script>alert('تم الحفظ')</script>");
            Button1.Enabled = false;
            TextBox10.Text = "";
            TextBox12.Text = "";
            TextBox13.Text = "";
            TextBox11.Text = "";
            TextBox7.Text = "";
            cl.cn.Close();

        }

        protected void Button2_Click(object sender, EventArgs e)
        {
            string sq = "select * from eshtrakat where esh_id=@id";
            veiwdata(sq, TextBox7.Text);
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