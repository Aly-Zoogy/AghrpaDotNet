using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace AGHRPA
{
    public partial class WebForm1 : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            DateTime nd = DateTime.Now;
            TimeSpan ts = new TimeSpan( 12, 59, 59);
            if (DateTime.Now.TimeOfDay > ts)
            {
                Label1.Text = DateTime.Now.AddDays(1).ToString();
                Label2.Text = DateTime.Now.AddDays(1).ToString();
            }
            else
            {
                Label1.Text = DateTime.Now.ToString();
                Label2.Text = DateTime.Now.ToString();
            }
        }
    }
}