using System;
using System.Data;
using System.Data.SqlClient;
using System.Configuration;

namespace AGHRPA
{
    public partial class drverlist_html : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                LoadHeader();
                LoadData();
            }
        }

        private void LoadHeader()
        {
            if (Request.QueryString["drv"] != null)
                lblDriver.Text = Request.QueryString["drv"];

            if (Request.QueryString["dat"] != null)
                lblDate.Text = Request.QueryString["dat"];

            if (Request.QueryString["gharb"] != null)
                lblGharb.Text = Request.QueryString["gharb"];
        }


        private void LoadData()
        {
            if (Request.QueryString["dat"] == null || Request.QueryString["drv"] == null)
            {
                
                Response.Write("بيانات التقرير غير مكتملة");
                Response.End();
                return;
            }

            string dat = Request.QueryString["dat"];
            string drv = Request.QueryString["drv"];

            DataTable dt = new DataTable();

            string sq = "set language british " +
                        "SELECT id, nam, plac, adrs, phon, phon2, drivr, dat_tw " +
                        "FROM koraptmp " +
                        "where convert(date, dat_tw, 103) = '" + dat +
                        "' and drivr = '" + drv + "'";

            using (SqlConnection con = new SqlConnection(
                ConfigurationManager.ConnectionStrings["aghrpaConnectionString"].ConnectionString))
            {
                using (SqlCommand cmd = new SqlCommand(sq, con))
                {
                    using (SqlDataAdapter da = new SqlDataAdapter(cmd))
                    {
                        da.Fill(dt);
                    }
                }
            }

            rptData.DataSource = dt;
            rptData.DataBind();
        }


    }
}
