using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Data;
using System.Configuration;
using System.Collections;
using CrystalDecisions.CrystalReports.Engine;
using CrystalDecisions.Shared;
using System.Data.SqlClient;
using System.Web.Security;

namespace AGHRPA
{
    public partial class rp1 : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
          /*  ReportDocument rd = new ReportDocument();
            rd.Load(Server.MapPath("CrystalReport1.rpt"));
            string sq;
            sq = "SELECT id,nam,plac,adrs,phon,phon2,qunt,ghrp,dat_hgz,tim_hgz from koraptmp where id=41";
          //  string consting;
          //  OleDbConnection cn = new OleDbConnection();
            SqlConnection cn = new SqlConnection();
            cn.ConnectionString = ConfigurationManager.ConnectionStrings["aghrpaConnectionString"].ConnectionString;
            cn.Open();
            SqlDataAdapter ad = new SqlDataAdapter(sq,cn);
            DataSet ds = new DataSet();
            ad.Fill(ds, "koraptmp");
            rd.SetDataSource(ds);
        //    rd.PrintOptions.PaperOrientation = CrystalDecisions.Shared.PaperOrientation.DefaultPaperOrientation;
            rd.PrintToPrinter(1,true,0,0);
           // CrystalReportViewer1.ReportSource = rd;
            cn.Close();
            ad.Dispose();
            ds.Dispose();*/
           

        }
    }
}