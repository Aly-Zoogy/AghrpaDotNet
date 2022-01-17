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
    public partial class mnsrfbydate : System.Web.UI.Page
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
           
                sq = "set language british SELECT  [IdKzna],[IdOp],[IdCopon],[id],[nam],[CatId],[Cat],[SecId],[SecName],[qunt],FORMAT(DatHgz, 'yyyy/MM/dd') as dathgzz,[srf],FORMAT(DatSrf, 'yyyy/MM/dd') as datsrff FROM [aghrpa].[dbo].[CoponsView] where CONVERT(Date,DatSrf,111) between '" + Request.QueryString["datfrom"].ToString() + "' and '" + Request.QueryString["datto"].ToString() + "' order by id";

            SqlDataAdapter ad = new SqlDataAdapter(sq, cn);
            DataSet ds = new DataSet();
            ad.Fill(ds, "CoponsView");
            rd.SetDataSource(ds);
            rd.PrintOptions.PaperOrientation = CrystalDecisions.Shared.PaperOrientation.DefaultPaperOrientation;
            //  rd.PrintToPrinter(1, true, 0, 0);

            CrystalReportViewer1.ReportSource = rd;
            //     CrystalReportViewer1.DataBind();
            //   CrystalReportViewer1.RefreshReport();
            cn.Close();
            ad.Dispose();
            ds.Dispose();
        }
    }
}