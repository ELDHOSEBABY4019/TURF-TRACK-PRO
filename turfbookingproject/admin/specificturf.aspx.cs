using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace turfbookingproject.admin
{
    public partial class specificturf : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            mainclass m=new mainclass();
            String str = Request.QueryString["id"].ToString();
            DataList1.DataSource = m.viewspecificturf(str);
            DataList1.DataBind();
        }
    }
}