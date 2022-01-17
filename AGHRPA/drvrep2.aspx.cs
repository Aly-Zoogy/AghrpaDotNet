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
    public partial class drvrep2 : System.Web.UI.Page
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
            rd.Load(Server.MapPath("dri.rpt"));
           
            string sq;
            sq = "set language british SELECT id,nam,plac,adrs,qunt,ghrpt,drivr,dat_tw,dat_endtw,convert(varchar(5),DateDiff(s, tim_tw, tim_entw)/3600)+':'+convert(varchar(5),DateDiff(s, tim_tw, tim_entw)%3600/60)+':'+convert(varchar(5),(DateDiff(s, tim_tw, tim_entw)%60)) as dif FROM korap where convert(date,dat_endtw,103)='" + Request.QueryString["dat"].ToString() + "' and drivr='" + Request.QueryString["drv"].ToString() + "'";
           /* if (Convert.ToString(Session["x"]) != "morga")
            {
                sq = "set language british SELECT id,nam,num_tw,knd_tw,watrk,watrg,shpk,shpg,drypak,drypag,nklk,nklg,frokk,frokg,sm,FORMAT(dat, 'yyyy/MM/dd') as dat,prv from kzy where dat='" + Request.QueryString["dat"].ToString() + "' and prv='" + Convert.ToString(Session["x"]) + "' order by id";
            }
            else
            {
                sq = "set language british SELECT id,nam,num_tw,knd_tw,watrk,watrg,shpk,shpg,drypak,drypag,nklk,nklg,frokk,frokg,sm,FORMAT(dat, 'yyyy/MM/dd') as dat,prv from kzy where dat='" + Request.QueryString["dat"].ToString() + "' and prv='" + Request.QueryString["emp"].ToString() + "' order by id";
            }*/
            SqlDataAdapter ad = new SqlDataAdapter(sq, cn);
            DataSet ds = new DataSet();
            ad.Fill(ds, "korap");
            rd.SetDataSource(ds);
            rd.PrintOptions.PaperOrientation = CrystalDecisions.Shared.PaperOrientation.DefaultPaperOrientation;
            //  rd.PrintToPrinter(1, true, 0, 0);

            CrystalReportViewer1.ReportSource = rd;
            //     CrystalReportViewer1.DataBind();
            //   CrystalReportViewer1.RefreshReport();
            cn.Close();
            ad.Dispose();
            ds.Dispose();

          /*  ReportDocument rd = new ReportDocument();
            rd.Load(Server.MapPath("dri.rpt"));
            // string sq;
            //  sq = "SELECT id,nam,plac,adrs,qunt,ghrpt,drivr,dat_tw,dat_endtw,convert(varchar(5),DateDiff(s, tim_tw, tim_entw)/3600)+':'+convert(varchar(5),DateDiff(s, tim_tw, tim_entw)%3600/60)+':'+convert(varchar(5),(DateDiff(s, tim_tw, tim_entw)%60)) as dif FROM korap where convert(date,dat_endtw)='" + Request.QueryString["dat"].ToString() + "' and drivr='" + Request.QueryString["drv"].ToString() + "'";
            rd.SetDatabaseLogon("aly", "ASDzxc123", "41.39.56.50", "aghrpa");
       //  rd.SetDatabaseLogon("","","","")
            ParameterFields parameterFields = new ParameterFields();
            ParameterField parameterField = null;
            ParameterDiscreteValue parameterValue = null;

            parameterField = new ParameterField();
            parameterValue = new ParameterDiscreteValue();
            parameterField.Name = "@dat_endtw";
            parameterValue.Value = DateTime.Parse(Request.QueryString["dat"].ToString());
            parameterField.CurrentValues.Add(parameterValue);
            parameterFields.Add(parameterField);
            rd.SetParameterValue("@dat_endtw", parameterValue);
            ParameterField parameterField2 = null;
            ParameterDiscreteValue parameterValue2 = null;

            parameterField2 = new ParameterField();
            parameterValue2 = new ParameterDiscreteValue();
            parameterField2.Name = "@drivr";
            parameterValue2.Value = Request.QueryString["drv"].ToString();
            parameterField2.CurrentValues.Add(parameterValue2);
            parameterFields.Add(parameterField2);
            rd.SetParameterValue("@drivr", parameterValue2);
            CrystalReportViewer1.ReportSource = rd;
            cn.Close();*/
            //---------------------------------------------------------
            /* SqlDataAdapter ad = new SqlDataAdapter("driv", cn);
            ad.SelectCommand.CommandType = CommandType.StoredProcedure;
            ad.SelectCommand.Parameters.Add(new SqlParameter("@dat_endtw", SqlDbType.Date));
            ad.SelectCommand.Parameters["@dat_endtw"].Value = DateTime.Parse(Request.QueryString["dat"].ToString());
            ad.SelectCommand.Parameters.Add(new SqlParameter("@drivr", SqlDbType.NVarChar, 50));
            ad.SelectCommand.Parameters["@drivr"].Value = Request.QueryString["drv"].ToString();
            DataSet ds = new DataSet();
            ad.Fill(ds, "driv");

            /*  SqlCommand cmd = new SqlCommand("driv", cn);
            cmd.CommandType = CommandType.StoredProcedure;
            cmd.Parameters.AddWithValue("dat_endtw", DateTime.Parse(Request.QueryString["dat"].ToString()));
            cmd.Parameters.AddWithValue("drivr", Request.QueryString["drv"].ToString());
            /* ParameterField field1 = this.CrystalReportViewer1.ParameterFieldInfo(0);
            ParameterField field2 = this.ReportViewer1.ParameterFieldInfo(1);
            ParameterDiscreteValue val1 = new ParameterDiscreteValue();
            ParameterDiscreteValue val2 = new ParameterDiscreteValue();
            val1.Value = "value1";
            val2.Value = "value2";
            field1.CurrentValues.Add(val1);
            field2.CurrentValues.Add(val2);
            SqlDataAdapter ad = new SqlDataAdapter(cmd);
            DataSet ds = new DataSet();
            ad.Fill(ds);*/
           // rd.SetDataSource(ds);
           
            //ad.Dispose();
           // ds.Dispose();
        }
    }
}