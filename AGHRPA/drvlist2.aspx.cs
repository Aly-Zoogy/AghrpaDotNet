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
using DevExpress.XtraReports.Web;

namespace AGHRPA
{
    public partial class drvlist2 : System.Web.UI.Page
    {
        SqlConnection cn = new SqlConnection();
      
        protected void Page_Load(object sender, EventArgs e)
        {
            //if (cn.State == ConnectionState.Closed)
            //{
            //    cn.ConnectionString = ConfigurationManager.ConnectionStrings["aghrpaConnectionString"].ConnectionString;
            //    cn.Open();

            //}

            //ReportDocument rd = new ReportDocument();
            //rd.Load(Server.MapPath("drvlist.rpt"));

            //string sq;
            //sq = "set language british SELECT id,nam,plac,adrs,phon,phon2,drivr,dat_tw FROM koraptmp where (isnull(DATEDIFF(DAY, dat_hgz, GETDATE()),0)<(select num from show_gt where id=1)) AND " +
            //    "flg =2 AND ghrp = '" + Request.QueryString["ghrp"].ToString() + "' AND qunt = '" + int.Parse(Request.QueryString["qunt"].ToString()) + "' " +
            //    "AND nots is null and id>='" + int.Parse(Request.QueryString["num1"].ToString()) + "' and id<='" + int.Parse(Request.QueryString["num2"].ToString()) + "'";
            //SqlDataAdapter ad = new SqlDataAdapter(sq, cn);
            //DataSet ds = new DataSet();
            //ad.Fill(ds, "koraptmp");
            //rd.SetDataSource(ds);
            ////rd.PrintOptions.PaperOrientation = CrystalDecisions.Shared.PaperOrientation.DefaultPaperOrientation;
            //rd.PrintOptions.PaperOrientation = CrystalDecisions.Shared.PaperOrientation.Landscape;
            ////    rd.PrintToPrinter(1, true, 0, 0);

            //CrystalReportViewer1.ReportSource = rd;
            ////     CrystalReportViewer1.DataBind();
            ////   CrystalReportViewer1.RefreshReport();
            //cn.Close();
            //ad.Dispose();
            //ds.Dispose();


            driverrep2 rp = new driverrep2();
            //  int x = int.Parse(Request.QueryString["kz"].ToString());
            rp.Parameters["num1"].Value = Request.QueryString["num1"].ToString();
            rp.Parameters["cont"].Value = Request.QueryString["qunt"].ToString();

            rp.Parameters["num2"].Value = Request.QueryString["num2"].ToString();
            rp.Parameters["go"].Value = Request.QueryString["ghrp"].ToString();
            //Convert.ToInt32(Request.QueryString["parameter1"]);
            ASPxWebDocumentViewer1.OpenReport(new CachedReportSourceWeb(rp));


        }

        protected void LinkButton1_Click(object sender, EventArgs e)
        {
            Response.Redirect("morghorap.aspx");
        }
    }
}