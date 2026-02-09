using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace AGHRPA
{
    public partial class ReviewMnsrfAhaly : System.Web.UI.Page
    {
        aghrpaEntities2 db = new aghrpaEntities2();
        protected void Page_Load(object sender, EventArgs e)
        {

        }

        protected void Button1_Click(object sender, EventArgs e)
        {
            int id = int.Parse(txtparcode.Text);
            int rowsAffected = db.Database.ExecuteSqlCommand("UPDATE [dbo].[korap] SET [review] = 1 WHERE id=@id", new SqlParameter("@id", id));

            if (rowsAffected > 0)
            {
                txtparcode.Text = "";
                txtparcode.Focus();
            }
            else
            {
                var rectmp = db.koraptmps.Find(id);
                if (rectmp != null)
                {
                    txtparcode.Text = "هذا الايصال لم يتم صرفه";
                }
                else
                {
                    txtparcode.Text = "رقم غير معروف";
                }
            }

        }

        protected void LinkButton1_Click(object sender, EventArgs e)
        {
            Response.Redirect("kaas.aspx");
        }
    }
}