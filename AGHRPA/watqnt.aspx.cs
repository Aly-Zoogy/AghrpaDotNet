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
    public partial class watqnt : System.Web.UI.Page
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
            string sq;
            sq = "";
            switch (Request.QueryString["btn"].ToString())
            {
                case "l1":
                    rd.Load(Server.MapPath("wtrqnt2.rpt"));
                    sq = "SELECT qunt,ghrpt,dat_endtw FROM korap  WHERE MONTH (CONVERT(DATE,dat_endtw,103))='" + int.Parse(Request.QueryString["mn"].ToString()) + "' ORDER BY dat_endtw,ghrpt";
                    break;
                case "l2":
                    rd.Load(Server.MapPath("mnscnt.rpt"));
                    sq = "SELECT id,ghrpt,dat_endtw FROM korap  WHERE MONTH (CONVERT(DATE,dat_endtw,103))='" + int.Parse(Request.QueryString["mn"].ToString()) + "' ORDER BY dat_endtw,ghrpt";
                    break;
                case "l3":
                    rd.Load(Server.MapPath("mhcnt.rpt"));
                    sq = "SELECT id,ghrpt,dat_hgz FROM koraptmp  WHERE MONTH (CONVERT(DATE,dat_hgz,103))='" + int.Parse(Request.QueryString["mn"].ToString()) + "' ORDER BY dat_hgz,ghrpt";
                    break;
                default:
                    Response.Redirect("~/morga.aspx");

                    break;

            }
            
            
            //sq = "SELECT id,nam,qunt,ghrp,dat_endtw from korap where dat_endtw='" + Request.QueryString["dat"].ToString() + "' and ghrp='" + Request.QueryString["kor"].ToString() + "'";
            

            SqlDataAdapter ad = new SqlDataAdapter(sq, cn);
            DataSet ds = new DataSet();
            if (Request.QueryString["btn"].ToString() == "l3")
            {
                ad.Fill(ds, "koraptmp");
            }
            else
            {
                ad.Fill(ds, "korap");
            }
                rd.SetDataSource(ds);
            //rd.PrintOptions.PaperOrientation = CrystalDecisions.Shared.PaperOrientation.DefaultPaperOrientation;
            rd.PrintOptions.PaperOrientation = CrystalDecisions.Shared.PaperOrientation.Portrait;
            // rd.PrintToPrinter(1, true, 0, 0);
             //  rd.PrintToPrinter(1, true, 0, 0);
               CrystalReportViewer1.ReportSource = rd;
            cn.Close();
            ad.Dispose();
            ds.Dispose();
        }
        }
    }
