using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Data;
using System.Data.SqlClient;

namespace AGHRPA
{
    public class PClass:Page
    {
        protected Class1 cl = new Class1();
        protected void Page_UnLoad(object sender, EventArgs e)
        {
            cl.closecon();
        }
    }
}