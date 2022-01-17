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
    public partial class drvrep1 : System.Web.UI.Page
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
            rd.Load(Server.MapPath("driver.rpt"));
           // string sq;
          //  sq = "SELECT id,nam,plac,adrs,qunt,ghrpt,drivr,dat_tw,dat_endtw,convert(varchar(5),DateDiff(s, tim_tw, tim_entw)/3600)+':'+convert(varchar(5),DateDiff(s, tim_tw, tim_entw)%3600/60)+':'+convert(varchar(5),(DateDiff(s, tim_tw, tim_entw)%60)) as dif FROM korap where convert(date,dat_endtw)='" + Request.QueryString["dat"].ToString() + "' and drivr='" + Request.QueryString["drv"].ToString() + "'";
           
            SqlCommand cmd = new SqlCommand("driv", cn);
            cmd.CommandType = CommandType.StoredProcedure;
            cmd.Parameters.AddWithValue("@dat_endtw",DateTime.Parse(Request.QueryString["dat"].ToString()));
            cmd.Parameters.AddWithValue("@drivr", Request.QueryString["drv"].ToString());
             SqlDataAdapter ad = new SqlDataAdapter(cmd);
            DataSet ds = new DataSet();
            ad.Fill(ds, "korap");
            rd.SetDataSource(ds);
            CrystalReportViewer1.ReportSource = rd;
            cn.Close();
            ad.Dispose();
            ds.Dispose();
        }
        
    }
}