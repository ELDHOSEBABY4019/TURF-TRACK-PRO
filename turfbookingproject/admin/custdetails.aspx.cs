using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace turfbookingproject.admin
{
    public partial class custdetails : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            mainclass m2 = new mainclass();
            Repeater1.DataSource = m2.getcustdetails();
            Repeater1.DataBind();
        }
    }
}