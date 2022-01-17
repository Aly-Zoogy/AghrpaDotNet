using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Data;
using System.Data.SqlClient;
using System.Configuration;
using CrystalDecisions.Shared;
using CrystalDecisions.CrystalReports.Engine;

namespace AGHRPA
{
    public partial class wtrmn : System.Web.UI.Page
    {
        SqlConnection cn = new SqlConnection();
        protected void Page_Load(object sender, EventArgs e)
        {
            if (cn.State == ConnectionState.Closed)
            {
                cn.ConnectionString = ConfigurationManager.ConnectionStrings["aghrpaConnectionString"].ConnectionString;
                cn.Open();

            }
            
            ReportDocument rd = new ReportDocument();
            rd.Load(Server.MapPath("gmns2.rpt"));
            string sq;
         //   sq = "SELECT id,nam,qunt,ghrp,convert(date,dat_endtw) from korap where dat_endtw='" + Request.QueryString["dat"].ToString() + "' and ghrp='" + Request.QueryString["kor"].ToString() + "'";
            sq = "set language british SELECT id,nam,qunt,ghrp,dat_endtw from korap where convert(date,dat_endtw,103)='" + Request.QueryString["dat"].ToString() + "' and ghrpmnsrfn='" + Request.QueryString["kor"].ToString() + "'";
            SqlDataAdapter ad = new SqlDataAdapter(sq, cn);
            DataSet ds = new DataSet();
            ad.Fill(ds, "korap");
            rd.SetDataSource(ds);
            //rd.PrintOptions.PaperOrientation = CrystalDecisions.Shared.PaperOrientation.DefaultPaperOrientation;
           // rd.PrintToPrinter(1, true, 0, 0);
             //  rd.PrintToPrinter(1, true, 0, 0);
               CrystalReportViewer1.ReportSource = rd;
            cn.Close();
            ad.Dispose();
            ds.Dispose();
        }
    }
}