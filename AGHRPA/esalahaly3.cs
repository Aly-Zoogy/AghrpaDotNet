using System;
using System.Drawing;
using System.Collections;
using System.ComponentModel;
using DevExpress.XtraReports.UI;
using System.Web;

namespace AGHRPA
{
    public partial class esalahaly3 : DevExpress.XtraReports.UI.XtraReport
    {
        public esalahaly3()
        {
            InitializeComponent();
            this.DataSourceDemanded += esalahaly3_DataSourceDemanded;
        }

        private void esalahaly3_DataSourceDemanded(object sender, EventArgs e)
        {
            long id = Convert.ToInt64(this.Parameters["id"].Value);
            DateTime dat = Convert.ToDateTime(this.Parameters["dat"].Value);

            string connStr = System.Configuration.ConfigurationManager
                .ConnectionStrings["aghrpaConnectionString"].ConnectionString;

            using (var conn = new System.Data.SqlClient.SqlConnection(connStr))
            using (var cmd = new System.Data.SqlClient.SqlCommand(@"
                SELECT id, nam, num_tw, knd_tw, watrk, watrg, shpk, shpg, drypak, drypag,
                       nklk, nklg, frokk, frokg, othrk, othrg, sm, dat, prv, totalstring,
                       qunt, id_pk, sarf, address, phone, CenterId
                FROM dbo.kzy
                WHERE id = @id AND dat = @dat", conn))
            {
                cmd.Parameters.AddWithValue("@id", id);
                cmd.Parameters.AddWithValue("@dat", dat);

                var da = new System.Data.SqlClient.SqlDataAdapter(cmd);
                var dt = new System.Data.DataTable();
                da.Fill(dt);
                this.DataSource = dt;
            }
        }
    }
}