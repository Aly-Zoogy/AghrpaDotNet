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
    public partial class kazrep : System.Web.UI.Page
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
            rd.Load(Server.MapPath("kzyn.rpt"));
            string sq;
               // sq = "SELECT * from kzy where dat='" + DateTime.Now.ToShortDateString() + "' and prv='" + Convert.ToString(Session["x"]) + "'";
            if (Convert.ToString(Session["x"]) != "morga")
            {
                sq = "set language british SELECT id,nam,num_tw,knd_tw,watrk,watrg,shpk,shpg,drypak,drypag,nklk,nklg,frokk,frokg,othrk,othrg,sm,FORMAT(dat, 'yyyy/MM/dd') as dat,prv from kzy where dat='" + Request.QueryString["dat"].ToString() + "' and prv='" + Convert.ToString(Session["x"]) + "' order by id";
            }
            else
            {
                sq = "set language british SELECT id,nam,num_tw,knd_tw,watrk,watrg,shpk,shpg,drypak,drypag,nklk,nklg,frokk,frokg,othrk,othrg,sm,FORMAT(dat, 'yyyy/MM/dd') as dat,prv from kzy where dat='" + Request.QueryString["dat"].ToString() + "' and prv='" + Request.QueryString["emp"].ToString() + "' order by id";
            }
            SqlDataAdapter ad = new SqlDataAdapter(sq, cn);
            DataSet ds = new DataSet();
            ad.Fill(ds, "kzy");
            rd.SetDataSource(ds);
            rd.PrintOptions.PaperOrientation = CrystalDecisions.Shared.PaperOrientation.DefaultPaperOrientation;
        //  rd.PrintToPrinter(1, true, 0, 0);

            CrystalReportViewer1.ReportSource = rd;
       //     CrystalReportViewer1.DataBind();
         //   CrystalReportViewer1.RefreshReport();
            cn.Close();
            ad.Dispose();
            ds.Dispose();
            /* SqlDataAdapter ad = new SqlDataAdapter(sq, cn);
                 DataSet ds = new DataSet();
                 ad.Fill(ds, "koraptmp");
                 rd.SetDataSource(ds);
                 //    rd.PrintOptions.PaperOrientation = CrystalDecisions.Shared.PaperOrientation.DefaultPaperOrientation;
                 rd.PrintToPrinter(1, true, 0, 0);*/
            //   rd.PrintToPrinter(1, true, 0, 0);
            //   CrystalReportViewer1.ReportSource = rd;
        }
    }
}